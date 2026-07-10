using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Application.Abstractions.IServices
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(string name, string email, string password);
        Task<string> LoginAsync(string email, string password);
    }
}
