using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AppCoreProject.Entities;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime? Birthday { get; set; }

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public DateTime? CreateAt { get; set; }
    [JsonIgnore]
    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
    [JsonIgnore]
    public virtual ICollection<Article> Articles { get; set; } = new List<Article>();
    [JsonIgnore]
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
