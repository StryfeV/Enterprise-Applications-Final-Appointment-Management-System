using AppointmentManagementSystem.Backend.AppointmentApp.API.Contracts;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Models;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Repositories;
using AppointmentManagementSystem.Backend.AppointmentApp.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AppointmentManagementSystem.Backend.AppointmentApp.API.Controllers;

// Backend auth controller, inherits from controller base
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    // Grabs all interfaces related to the auth system
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<AuthController> _logger;
    private readonly IConfiguration _configuration;

    public AuthController(
        IUnitOfWork unitOfWork,
        IJwtTokenService jwtTokenService,
        ILogger<AuthController> logger,
        IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Register a new user
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest(new { message = "All fields are required." });
            }

            // Check if user already exists
            var existingUser = await _unitOfWork.Users.ExistsByEmailOrUsernameAsync(
                request.Email, request.Username, cancellationToken: cancellationToken);

            if (existingUser)
            {
                return Conflict(new { message = "Email or username already exists." });
            }

            // Hash password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            var expiryDays = int.TryParse(
                _configuration.GetSection("JwtSettings")["ExpiryDays"], out var days) ? days : 7;
            var expiresAt = DateTime.UtcNow.AddDays(expiryDays);
            var refreshToken = _jwtTokenService.GenerateRefreshToken();

            // Create new user
            var newUser = new UserModel
            {
                Name = request.Name,
                Email = request.Email,
                Username = request.Username,
                PasswordHash = passwordHash,
                Role = "User",
                CreatedAt = DateTime.UtcNow,
                RefreshToken = refreshToken,
                RefreshTokenExpiryTime = expiresAt
            };

            await _unitOfWork.Users.AddAsync(newUser, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Generate access token after Id is generated
            var accessToken = _jwtTokenService.GenerateAccessToken(
                newUser.Id, newUser.Username, newUser.Email, newUser.Role);

            _logger.LogInformation("User {Username} registered successfully", newUser.Username);

            return CreatedAtAction(nameof(Register), new AuthResponse(
                newUser.Id,
                newUser.Name,
                newUser.Email,
                newUser.Username,
                newUser.Role,
                accessToken,
                refreshToken,
                expiresAt));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during user registration");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred during registration." });
        }
    }

    /// <summary>
    /// Login with username and password
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Username and password are required." });
            }

            // Find user
            var user = await _unitOfWork.Users.GetByUsernameAsync(request.Username, cancellationToken);

            if (user == null)
            {
                _logger.LogWarning("Login attempt failed for non-existent user: {Username}", request.Username);
                return Unauthorized(new { message = "Invalid credentials." });
            }

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("Login attempt failed for user {Username}: invalid password", request.Username);
                return Unauthorized(new { message = "Invalid credentials." });
            }

            // Generate tokens
            var accessToken = _jwtTokenService.GenerateAccessToken(
                user.Id, user.Username, user.Email, user.Role);
            var refreshToken = _jwtTokenService.GenerateRefreshToken();

            var expiryDays = int.TryParse(
                _configuration.GetSection("JwtSettings")["ExpiryDays"], out var days) ? days : 7;
            var expiresAt = DateTime.UtcNow.AddDays(expiryDays);

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = expiresAt;
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {Username} logged in successfully", user.Username);

            return Ok(new AuthResponse(
                user.Id,
                user.Name,
                user.Email,
                user.Username,
                user.Role,
                accessToken,
                refreshToken,
                expiresAt));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred during login." });
        }
    }

    /// <summary>
    /// Refresh access token
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponse>> RefreshToken(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return BadRequest(new { message = "Refresh token is required." });
            }

            var user = await _unitOfWork.Users.GetByRefreshTokenAsync(request.RefreshToken, cancellationToken);
            if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return Unauthorized(new { message = "Invalid or expired refresh token." });
            }

            var newAccessToken = _jwtTokenService.GenerateAccessToken(
                user.Id, user.Username, user.Email, user.Role);
            var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

            var expiryDays = int.TryParse(
                _configuration.GetSection("JwtSettings")["ExpiryDays"], out var days) ? days : 7;
            var expiresAt = DateTime.UtcNow.AddDays(expiryDays);

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = expiresAt;
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Token refreshed for user {UserId}", user.Id);

            return Ok(new TokenResponse(newAccessToken, newRefreshToken, expiresAt));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred during token refresh." });
        }
    }

    /// <summary>
    /// Get current user information
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<CurrentUserResponse>> GetCurrentUser(CancellationToken cancellationToken)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new { message = "Invalid user claim." });
            }

            var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            return Ok(new CurrentUserResponse(
                user.Id,
                user.Name,
                user.Email,
                user.Username,
                user.Role));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred." });
        }
    }

    /// <summary>
    /// Authenticate with Google OAuth
    /// </summary>
    [HttpPost("google")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> GoogleAuth(
        [FromBody] GoogleAuthRequest request,
        [FromServices] IGoogleOAuthService googleOAuthService,
        CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.IdToken))
            {
                return BadRequest(new { message = "ID token is required." });
            }

            // Verify Google token
            var (email, name) = await googleOAuthService.VerifyTokenAsync(request.IdToken);

            // Check if user exists
            var user = await _unitOfWork.Users.GetByEmailAsync(email, cancellationToken);

            // If user doesn't exist, create new user
            if (user == null)
            {
                var username = email.Split('@')[0] + DateTime.UtcNow.Ticks;

                user = new UserModel
                {
                    Name = name,
                    Email = email,
                    Username = username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString()),
                    Role = "User",
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Users.AddAsync(user, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("New user created from Google OAuth: {Email}", email);
            }

            // Generate tokens
            var accessToken = _jwtTokenService.GenerateAccessToken(
                user.Id, user.Username, user.Email, user.Role);
            var refreshToken = _jwtTokenService.GenerateRefreshToken();

            var expiryDays = int.TryParse(
                _configuration.GetSection("JwtSettings")["ExpiryDays"], out var days) ? days : 7;
            var expiresAt = DateTime.UtcNow.AddDays(expiryDays);

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = expiresAt;
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User {Email} authenticated via Google OAuth", email);

            return Ok(new AuthResponse(
                user.Id,
                user.Name,
                user.Email,
                user.Username,
                user.Role,
                accessToken,
                refreshToken,
                expiresAt));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during Google authentication");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred during Google authentication." });
        }
    }
}

