using System;
using System.Collections.Generic;

namespace AppCoreProject.Entities;

public partial class Account
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int? UserId { get; set; }

    public int? RoleId { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<Otptoken> Otptokens { get; set; } = new List<Otptoken>();

    public virtual Role? Role { get; set; }

    public virtual User? User { get; set; }
}
