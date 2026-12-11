
using System.Collections.ObjectModel;
using System.Net.Http.Json;

namespace FrontendMAUI;

public class GamesPage : ContentPage
{
    private readonly HttpClient api;
    private readonly ObservableCollection<GameDto> games = new();

    private readonly CollectionView list;
    private readonly Label status;
    private readonly Button loadMoreButton;
    private readonly Entry searchEntry;

    private const int PageSize = 50;
    private int currentPage = 1;
    private bool loaded;
    private bool loading;
    private bool hasMore = true;
    private string activeSearch = "";

    public GamesPage(HttpClient http)
    {
        api = http;
        Title = "Videojuegos";

        status = new Label
        {
            Text = "Preparando catálogo...",
            TextColor = Colors.Gray
        };

        // Buscador
        searchEntry = new Entry
        {
            Placeholder = "Nombre, plataforma, género o distribuidora",
            HorizontalOptions = LayoutOptions.FillAndExpand,
            ReturnType = ReturnType.Search,
            ClearButtonVisibility = ClearButtonVisibility.WhileEditing
        };

        // Ejecutar búsqueda al pulsar Enter
        searchEntry.Completed += async (_, _) => await SearchGames();

        var searchButton = new Button
        {
            Text = "Buscar"
        };
        searchButton.Clicked += async (_, _) => await SearchGames();

        var clearButton = new Button
        {
            Text = "Limpiar"
        };
        clearButton.Clicked += async (_, _) =>
        {
            searchEntry.Text = "";
            activeSearch = "";
            await LoadGames();
        };

        // Lista de videojuegos
        list = new CollectionView
        {
            ItemsSource = games,
            ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical)
            {
                ItemSpacing = 10
            },
            SelectionMode = SelectionMode.None,
            VerticalOptions = LayoutOptions.Fill,
            ItemTemplate = new DataTemplate(() =>
            {
                var name = new Label
                {
                    FontAttributes = FontAttributes.Bold,
                    FontSize = 17
                };
                name.SetBinding(Label.TextProperty, nameof(GameDto.Name));

                var platform = new Label();
                platform.SetBinding(Label.TextProperty, nameof(GameDto.Platform));

                var genre = new Label();
                genre.SetBinding(Label.TextProperty, nameof(GameDto.Genre));

                var publisher = new Label
                {
                    FontSize = 12,
                    TextColor = Colors.Gray
                };
                publisher.SetBinding(Label.TextProperty, nameof(GameDto.Publisher));

                var sales = new Label();
                sales.SetBinding(
                    Label.TextProperty,
                    new Binding(
                        nameof(GameDto.GlobalSales),
                        stringFormat: "Ventas globales: {0:F2} M"
                    )
                );

                var edit = new Button { Text = "Editar" };
                edit.Clicked += async (sender, args) =>
                {
                    if ((sender as Button)?.BindingContext is GameDto game)
                        await OpenDetail(game);
                };

                var delete = new Button
                {
                    Text = "Eliminar",
                    BackgroundColor = Colors.MistyRose,
                    TextColor = Colors.DarkRed
                };

                delete.Clicked += async (sender, args) =>
                {
                    if ((sender as Button)?.BindingContext is GameDto game)
                        await Delete(game);
                };

                return new Border
                {
                    Stroke = Color.FromArgb("#D6DCE8"),
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle
                    {
                        CornerRadius = 12
                    },
                    Padding = 12,
                    Content = new VerticalStackLayout
                    {
                        Spacing = 6,
                        Children =
                        {
                            name,
                            platform,
                            genre,
                            publisher,
                            sales,
                            new HorizontalStackLayout
                            {
                                Spacing = 8,
                                Children = { edit, delete }
                            }
                        }
                    }
                };
            })
        };

        // Botones principales
        var refresh = new Button
        {
            Text = "Actualizar catálogo"
        };
        refresh.Clicked += async (_, _) => await LoadGames();

        var add = new Button
        {
            Text = "Nuevo videojuego"
        };
        add.Clicked += async (_, _) => await OpenDetail(null);

        var ask = new Button
        {
            Text = "Abrir pantalla MCP / IA"
        };
        ask.Clicked += async (_, _) =>
            await Navigation.PushAsync(new McpPage(api));

        // Paginación
        loadMoreButton = new Button
        {
            Text = "Cargar 50 más",
            IsVisible = false
        };
        loadMoreButton.Clicked += async (_, _) => await LoadGames(true);

        ToolbarItems.Add(new ToolbarItem(
            "Asistente MCP",
            null,
            async () => await Navigation.PushAsync(new McpPage(api)),
            ToolbarItemOrder.Secondary
        ));

        ToolbarItems.Add(new ToolbarItem(
            "Nuevo",
            null,
            async () => await OpenDetail(null),
            ToolbarItemOrder.Secondary
        ));

        // Cabecera
        var header = new VerticalStackLayout
        {
            Spacing = 8,
            Children =
            {
                new Label
                {
                    Text = "CATÁLOGO DE VIDEOJUEGOS",
                    FontSize = 22,
                    FontAttributes = FontAttributes.Bold
                },

                new HorizontalStackLayout
                {
                    Spacing = 8,
                    Children = { refresh, add }
                },

                // Campo y botones del buscador
                new HorizontalStackLayout
                {
                    Spacing = 5,
                    Children =
                    {
                        searchEntry,
                        searchButton,
                        clearButton
                    }
                },

                ask,
                status
            }
        };

        // Distribución de pantalla:
        // cabecera, lista desplazable y botón de paginación.
        Content = new Grid
        {
            Padding = 12,
            RowSpacing = 8,
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star),
                new RowDefinition(GridLength.Auto)
            },
            Children =
            {
                header,
                list,
                loadMoreButton
            }
        };

        Grid.SetRow(header, 0);
        Grid.SetRow(list, 1);
        Grid.SetRow(loadMoreButton, 2);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!loaded)
        {
            loaded = true;
            await LoadGames();
        }
    }

    private async Task SearchGames()
    {
        activeSearch = searchEntry.Text?.Trim() ?? "";
        await LoadGames();
    }

    private async Task LoadGames(bool append = false)
    {
        if (loading || (!hasMore && append))
            return;

        loading = true;
        loadMoreButton.IsEnabled = false;

        try
        {
            if (!append)
            {
                currentPage = 1;
                hasMore = true;
                games.Clear();
                loadMoreButton.IsVisible = false;
            }

            status.Text = "Buscando videojuegos...";

            string url =
                $"/api/games?page={currentPage}&pageSize={PageSize}";

            if (!string.IsNullOrWhiteSpace(activeSearch))
            {
                url += "&search=" + Uri.EscapeDataString(activeSearch);
            }

            var result =
                await api.GetFromJsonAsync<List<GameDto>>(url)
                ?? new List<GameDto>();

            foreach (var game in result)
                games.Add(game);

            currentPage++;
            hasMore = result.Count == PageSize;

            if (games.Count == 0)
            {
                status.Text = "No se encontraron videojuegos.";
            }
            else if (!string.IsNullOrWhiteSpace(activeSearch))
            {
                status.Text =
                    $"Resultados de «{activeSearch}»: {games.Count}";
            }
            else
            {
                status.Text = $"Videojuegos cargados: {games.Count}";
            }

            loadMoreButton.IsVisible = hasMore;
        }
        catch (Exception ex)
        {
            status.Text = "Error al cargar: " + ex.Message;
            loadMoreButton.IsVisible = true;
        }
        finally
        {
            loading = false;
            loadMoreButton.IsEnabled = true;
        }
    }

    private async Task OpenDetail(GameDto? game)
    {
        await Navigation.PushAsync(
            new GameDetailPage(api, game, () => LoadGames())
        );
    }

    private async Task Delete(GameDto game)
    {
        bool confirm = await DisplayAlert(
            "Eliminar",
            $"¿Eliminar «{game.Name}»?",
            "Eliminar",
            "Cancelar"
        );

        if (!confirm)
            return;

        var response = await api.DeleteAsync($"/api/games/{game.Id}");

        if (!response.IsSuccessStatusCode)
        {
            await DisplayAlert(
                "Error",
                await response.Content.ReadAsStringAsync(),
                "Cerrar"
            );
            return;
        }

        games.Remove(game);
        status.Text = $"Videojuegos cargados: {games.Count}";
    }

    public record GameDto(
        int Id,
        string Name,
        string Platform,
        string Genre,
        string Publisher,
        int? Year,
        double NorthAmericaSales,
        double EuropeSales,
        double JapanSales,
        double OtherSales,
        double GlobalSales
    );
}
