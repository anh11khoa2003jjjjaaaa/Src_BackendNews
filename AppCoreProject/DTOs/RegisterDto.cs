using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCoreProject.DTOs
{
    public class RegisterDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;

        public string Name { get; set; } = null!;
        public DateTime? Birthday { get; set; }
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }

        public int RoleId { get; set; }
    }
}
