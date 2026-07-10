using EgyptHeritage.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace EgyptHeritage.Domain.Entites
{
    public class User : EntityBase
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
    }
}
