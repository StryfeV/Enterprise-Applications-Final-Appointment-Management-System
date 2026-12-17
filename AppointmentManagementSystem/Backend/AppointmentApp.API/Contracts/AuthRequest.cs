namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Contracts;

// Sealed record auth requests.
// The records are sealed to prevent other classes from inheriting it
public sealed record RegisterRequest(
    string Name,
    string Email,
    string Username,
    string Password);

public sealed record LoginRequest(
    string Username,
    string Password);

public sealed record GoogleAuthRequest(
    string IdToken);

public sealed record AuthResponse(
    int Id,
    string Name,
    string Email,
    string Username,
    string Role,
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt);

public sealed record RefreshTokenRequest(
    string RefreshToken);

public sealed record TokenResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt);

public sealed record CurrentUserResponse(
    int Id,
    string Name,
    string Email,
    string Username,
    string Role);
