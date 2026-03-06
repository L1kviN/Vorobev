using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Vorobev.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;  
        public string Email { get; set; } = string.Empty;     
        public string PasswordHash { get; set; } = string.Empty; 
        public string? Address { get; set; }                  
        public DateTime? CreatedAt { get; set; }              
        public bool? IsActive { get; set; }                    
    }
}