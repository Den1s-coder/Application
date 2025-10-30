

namespace EventApp.Application.Interfaces.Service
{
    public interface IAuthService
    {
        public Task<string?> LoginAsync(string name, string password);
        public Task RegisterAsync(string name, string email, string password);
    }
}
