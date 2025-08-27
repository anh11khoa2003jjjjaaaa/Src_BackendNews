using System;
using System.Collections.Generic;

namespace AppCoreProject.Entities;

public partial class Comment
{
    public int Id { get; set; }

    public int? ArticleId { get; set; }

    public int? UserId { get; set; }

    public string Content { get; set; } = null!;

    public DateTime? CreateAt { get; set; }

    public virtual Article? Article { get; set; }

    public virtual User? User { get; set; }
}
