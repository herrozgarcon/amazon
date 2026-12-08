using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using amazon.Features.Users.DTOs;
using amazon.Features.Users.repositories.interfaceRepos;
using amazon.Features.Users.Services.interfaceServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace amazon.Features.Users.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<Models.Users> _passwordHasher;
    private readonly IConfiguration _configuration;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher<Models.Users> passwordHasher,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task<UserResponse> RegisterAsync(RegisterUserRequest request)
    {
        // 1. Validate input
        if (string.IsNullOrWhiteSpace(request.FullName))
            throw new ArgumentException("Full name is required.");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ArgumentException("Email is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Password is required.");

        // 2. Normalize email
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        // 3. Check duplicate email
        if (await _userRepository.EmailExists(normalizedEmail))
            throw new InvalidOperationException("Email is already registered.");

        // 4. Create user entity
        var user = new Models.Users
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PhoneNumber = request.PhoneNumber?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        // 5. Hash password
        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password
        );

        // 6. Save user
        var createdUser = await _userRepository.CreateAsync(user);

        // 7. Return response DTO
        return new UserResponse
        {
            UserId = createdUser.UsersId,
            FullName = createdUser.FullName,
            Email = createdUser.Email,
            PhoneNumber = createdUser.PhoneNumber,
            CreatedAt = createdUser.CreatedAt
        };
    }
    
    
public async Task<LoginResponse> LoginAsync(LoginRequest request)
{
    if (string.IsNullOrWhiteSpace(request.Email) ||
        string.IsNullOrWhiteSpace(request.Password))
    {
        throw new ArgumentException("Email and password are required.");
    }

    var email = request.Email.Trim().ToLowerInvariant();

    var user = await _userRepository.GetByEmailAsync(email);

    if (user == null)
        throw new UnauthorizedAccessException("Invalid email or password.");

    var passwordResult = _passwordHasher.VerifyHashedPassword(
        user,
        user.PasswordHash,
        request.Password
    );

    if (passwordResult == PasswordVerificationResult.Failed)
        throw new UnauthorizedAccessException("Invalid email or password.");
    
    if (!user.IsActive)
    {
        throw new UnauthorizedAccessException(
            "Your account is inactive. Please contact support."
        );
    }

    var jwtSettings = _configuration.GetSection("Jwt");

    var key = jwtSettings["Key"]
        ?? throw new InvalidOperationException("JWT Key is missing.");

    var issuer = jwtSettings["Issuer"];
    var audience = jwtSettings["Audience"];

    var expiryInMinutes = int.Parse(
        jwtSettings["ExpiryInMinutes"] ?? "60"
    );

    var securityKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(key)
    );

    var credentials = new SigningCredentials(
        securityKey,
        SecurityAlgorithms.HmacSha256
    );
    
    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.UsersId.ToString()),
        new Claim(ClaimTypes.Name, user.FullName),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

    var expiresAt = DateTime.UtcNow.AddMinutes(expiryInMinutes);

    var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        expires: expiresAt,
        signingCredentials: credentials
    );

    var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

    return new LoginResponse
    {
        UserId = user.UsersId,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role,
        Token = tokenString,
        ExpiresAt = expiresAt
    };
}

}