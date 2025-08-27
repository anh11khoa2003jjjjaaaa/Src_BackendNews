using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AppCoreProject.Entities;

public partial class Article
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public int? UserId { get; set; }

    public int? CategoryId { get; set; }

    public DateTime? PublishedAt { get; set; }

    public int? Views { get; set; }

    public virtual Category? Category { get; set; }
    [JsonIgnore]

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    [JsonIgnore]
    public virtual ICollection<Image> Images { get; set; } = new List<Image>();

    public virtual User? User { get; set; }
}
