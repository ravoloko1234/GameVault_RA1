namespace Modelo.Contracts;
public record LoginRequest(string Username, string Password);
public record RegisterRequest(string Username, string Password);
public record AuthResponse(string Token, DateTime ExpiresAt, string Username);
public record GameImportResult(int Imported, string Message);
public record NaturalQueryRequest(string Prompt);
public record NaturalQueryResponse(string Answer, string Route);
