using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AppCoreProject.Entities;

public partial class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<Article> Articles { get; set; } = new List<Article>();
}
