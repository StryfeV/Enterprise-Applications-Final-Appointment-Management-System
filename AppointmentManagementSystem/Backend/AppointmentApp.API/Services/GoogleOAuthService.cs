namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Services;

public interface IGoogleOAuthService
{
    Task<(string Email, string Name)> VerifyTokenAsync(string idToken);
}

public class GoogleOAuthService : IGoogleOAuthService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<GoogleOAuthService> _logger;
    private readonly HttpClient _httpClient;

    public GoogleOAuthService(IConfiguration configuration, ILogger<GoogleOAuthService> logger, HttpClient httpClient)
    {
        _configuration = configuration;
        _logger = logger;
        _httpClient = httpClient;
    }

    public async Task<(string Email, string Name)> VerifyTokenAsync(string idToken)
    {
        try
        {
            var googleSettings = _configuration.GetSection("Authentication:Google");
            var clientId = googleSettings["ClientId"];

            if (string.IsNullOrEmpty(clientId))
            {
                throw new InvalidOperationException("Google ClientId is not configured");
            }

            var url = $"https://oauth2.googleapis.com/tokeninfo?id_token={idToken}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                _logger.LogError("Google token verification failed: {Content}", content);
                throw new InvalidOperationException("Invalid Google token");
            }

            var json = await response.Content.ReadAsStringAsync();
            var document = System.Text.Json.JsonDocument.Parse(json);
            var root = document.RootElement;

            var email = root.GetProperty("email").GetString() ?? throw new InvalidOperationException("Email not found in Google token");
            var name = root.TryGetProperty("name", out var nameEl) && nameEl.ValueKind == System.Text.Json.JsonValueKind.String
                ? nameEl.GetString() ?? "Google User"
                : "Google User";
            var emailVerified = false;
            if (root.TryGetProperty("email_verified", out var verifiedEl))
            {
                emailVerified = verifiedEl.ValueKind == System.Text.Json.JsonValueKind.True ||
                    (verifiedEl.ValueKind == System.Text.Json.JsonValueKind.String &&
                     bool.TryParse(verifiedEl.GetString(), out var parsed) && parsed);
            }

            if (!emailVerified)
            {
                _logger.LogWarning("Google email not verified for token");
                throw new InvalidOperationException("Email not verified with Google");
            }

            return (email, name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying Google token");
            throw;
        }
    }
}
