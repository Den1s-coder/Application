using EventApp.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventApp.Domain.Interfaces
{
    public interface IJwtProvider
    {
        string Generate(User user);
    }
}
