using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Vorobev.Models.Auth
{
    public class AuthResponse
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }
}