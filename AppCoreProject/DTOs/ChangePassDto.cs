using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCoreProject.DTOs
{
    public class ChangePassDto
    {
        public string CurrenPassword {get;set;}
        public string PassWordNew { get; set; }
        public string ConfirmPassWord { get; set; }
    }
}
