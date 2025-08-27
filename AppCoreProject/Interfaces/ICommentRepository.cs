using AppCoreProject.DTOs;
using AppCoreProject.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppCoreProject.Interfaces
{
    public interface ICommentRepository
    {
        Task<IEnumerable<Comment>> GetAllComments();
        Task<IEnumerable<Comment>> GetCommentsByArticleId(int articleId);
        Task CreateComment(CommentDto commentDto);

        Task UpdateComment( int id,CommentDto commentDto);
        Task DeleteComment(int id);
    }
}