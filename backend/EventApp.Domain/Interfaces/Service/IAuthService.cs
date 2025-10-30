using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Domain.Interfaces.Service
{
    public interface IAuthService
    {
        public Task<string?> LoginAsync(string name, string password);
        public Task RegisterAsync(string name, string email, string password);
    }
}
