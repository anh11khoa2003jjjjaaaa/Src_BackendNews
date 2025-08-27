using AppCoreProject.DTOs;
using AppCoreProject.Entities;
using AppCoreProject.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppCoreProject.Services
{
    public class CommentService
    {
        private readonly ICommentRepository _commentRepository;

        public CommentService(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<IEnumerable<Comment>> GetAllComments()
        {
            return await _commentRepository.GetAllComments();
        }

        public async Task<IEnumerable<Comment>> GetCommentsByArticleId(int articleId)
        {
            return await _commentRepository.GetCommentsByArticleId(articleId);
        }

        public async Task Create(CommentDto commentDtot)
        {
            await _commentRepository.CreateComment(commentDtot);
        }

        public async Task Delete(int id)
        {
            await _commentRepository.DeleteComment(id);
        }

        public async Task Update(int id, CommentDto commentDto)
        {
            try
            {
                await _commentRepository.UpdateComment(id, commentDto);
            }
            catch (KeyNotFoundException ex)
            {
                throw new Exception($"Unable to update comment: {ex.Message}");
            }
        }

    }
}