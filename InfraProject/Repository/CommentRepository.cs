using AppCoreProject.DTOs;
using AppCoreProject.Entities;
using AppCoreProject.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InfraProject.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly AppDbContext _context;

        public CommentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Comment>> GetAllComments()
        {
            return await _context.Comments
                .Include(c => c.User) // Nếu cần load thông tin người dùng
                .Include(c => c.Article) // Nếu cần load thông tin bài viết
                .ToListAsync();
        }

        public async Task<IEnumerable<Comment>> GetCommentsByArticleId(int articleId)
        {
            return await _context.Comments
                .Where(c => c.ArticleId == articleId)
                .Include(c => c.User)
                .Include(c => c.Article)
                .ToListAsync();
        }

        public async Task CreateComment(CommentDto commentDto)
        {
            if (commentDto == null)
                throw new ArgumentNullException(nameof(commentDto));

            // Chuyển đổi CommentDto thành Comment entity
            var comment = new Comment
            {
                ArticleId = commentDto.ArticleId,
                UserId = commentDto.UserId,
                Content = commentDto.Content,
                CreateAt = DateTime.UtcNow  // Gán thời gian hiện tại
            };

            // Thêm comment vào cơ sở dữ liệu
            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();
        }


        public async Task DeleteComment(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment != null)
            {
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateComment(int id, CommentDto commentDto)
        {
            var comment = await _context.Comments.FindAsync(id);

            if (comment == null)
            {
                throw new KeyNotFoundException($"Comment with ID {id} not found.");
            }

            // Cập nhật các thuộc tính từ DTO
            comment.Content = commentDto.Content;
            comment.CreateAt = DateTime.UtcNow; // Giả sử bạn có cột `UpdatedAt` để lưu thời gian cập nhật
            comment.UserId = commentDto.UserId; // Cập nhật tác giả nếu có thay đổi
            comment.ArticleId = commentDto.ArticleId; // Cập nhật bài viết liên quan

            _context.Comments.Update(comment);
            await _context.SaveChangesAsync();
        }



    }
}