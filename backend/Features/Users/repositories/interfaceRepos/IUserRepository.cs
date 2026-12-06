namespace amazon.Features.Users.repositories.interfaceRepos;
using amazon.Features.Users.Models;
public interface IUserRepository
{
    Task<bool> EmailExists(string email);
    
    Task<Users> CreateAsync(Users user);
    
    Task<Users?> GetByEmailAsync(string email);
}