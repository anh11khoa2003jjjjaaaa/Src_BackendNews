using System;
using System.Collections.Generic;

namespace AppCoreProject.Entities;

public partial class Image
{
    public int Id { get; set; }

    public string Url { get; set; } = null!;

    public int? ArticleId { get; set; }

    public virtual Article? Article { get; set; }
}
