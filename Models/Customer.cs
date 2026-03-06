using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Vorobev.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;     
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}