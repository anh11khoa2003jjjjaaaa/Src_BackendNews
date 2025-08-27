using Microsoft.EntityFrameworkCore;
using AppCoreProject.Entities;
using AppCoreProject.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfraProject.Repository
{
    public class ArticleRepository : IArticleRepository
    {
        private readonly AppDbContext _context;

        public ArticleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Article>> GetAllArticlesAsync(int pageNumber, int pageSize)
        {
            var query = _context.Articles.AsQueryable();

            query = query.OrderByDescending(a => a.PublishedAt);

            return await query.Skip((pageNumber - 1) * pageSize)
                              .Take(pageSize)
                              .Include(a => a.Category)
                              .Include(a => a.User)
                              .ToListAsync();
        }

        public async Task<IEnumerable<Article>> GetAllArticlesNoPageAsync()
        {
            return await _context.Articles
                .Include(a => a.Category)
                .Include(a => a.User)
                .ToListAsync();
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Articles.CountAsync();
        }

        public async Task<Article> GetArticleByIdAsync(int id)
        {
            return await _context.Articles.Include(a => a.Category).Include(a => a.User)
                                          .Include(a => a.Images)
                                          .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task AddArticleAsync(Article article)
        {
            await _context.Articles.AddAsync(article);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateArticleAsync(Article article)
        {
            _context.Articles.Update(article);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteArticleAsync(int id)
        {
            var article = await GetArticleByIdAsync(id);
            if (article != null)
            {
                _context.Articles.Remove(article);
                await _context.SaveChangesAsync();
            }
        }

        //Bổ sung hàm lấy bài viết theo danh mục
        public async Task<IEnumerable<Article>> GetArticlesByCategoryID(int categoryId)
        {
            return await _context.Articles
                .Where(a => a.CategoryId == categoryId) 
                .Include(a => a.Category) 
                .ToListAsync(); 
        }

        // Bổ sung hàm lấy bài viết có nhiều lượt xem nhất
        public async Task<IEnumerable<Article>> GetTopViewedArticlesAsync(int top)
        {
            return await _context.Articles
                .OrderByDescending(a => a.Views) // Sắp xếp giảm dần theo lượt xem
                .Take(top)                      // Giới hạn số lượng bài viết trả về
                .Include(a => a.Category)       // Bao gồm thông tin danh mục (nếu cần)
                .Include(a => a.User)           // Bao gồm thông tin người dùng (nếu cần)
                .ToListAsync();
        }
    }
}
