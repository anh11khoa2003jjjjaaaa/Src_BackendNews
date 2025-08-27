using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCoreProject.DTOs
{
    public class ResetPasswordRequestDto
    {
        public string Username { get; set; }
        public string OtpCode { get; set; }
        public string NewPassword { get; set; }
    }
}
