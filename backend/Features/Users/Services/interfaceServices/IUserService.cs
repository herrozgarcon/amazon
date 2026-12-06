using amazon.Features.Users.DTOs;

namespace amazon.Features.Users.Services.interfaceServices;

public interface IUserService
{
    Task<UserResponse> RegisterAsync(RegisterUserRequest request);
    
    Task<LoginResponse> LoginAsync(LoginRequest request);
}