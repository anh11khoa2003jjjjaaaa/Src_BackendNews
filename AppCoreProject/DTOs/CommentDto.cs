using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppCoreProject.DTOs
{
    public class CommentDto
    {
        public int Id { get; set; } 
        public int ArticleId { get; set; } 
        public int UserId { get; set; }
        public string Content { get; set; } = string.Empty; 
        public DateTime? CreateAt { get; set; } 
    }
}
