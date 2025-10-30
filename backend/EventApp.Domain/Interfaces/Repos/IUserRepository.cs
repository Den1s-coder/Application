using EventApp.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Domain.Interfaces.Repos
{
    public interface IUserRepository: IGenerycRepository<User>
    {
        public Task<User?> GetByUserNameAsync(string username);
    }
}
