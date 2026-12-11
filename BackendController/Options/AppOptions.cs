namespace BackendController.Options;
public class PersistenceOptions { public string Mode { get; set; } = "DataSet"; }
public class JwtOptions { public string Issuer { get; set; } = ""; public string Audience { get; set; } = ""; public string Key { get; set; } = ""; public int Minutes { get; set; } = 90; }
public class McpOptions { public string BaseUrl { get; set; } = "http://localhost:5090"; public string Router { get; set; } = "Rules"; public string ApiKey { get; set; } = ""; }
public class LlmOptions { public string BaseUrl { get; set; } = ""; public string ApiKey { get; set; } = ""; public string Model { get; set; } = "gpt-4o-mini"; }
