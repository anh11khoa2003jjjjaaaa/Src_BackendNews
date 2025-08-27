using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppCoreProject.Entities;

namespace AppCoreProject.Interfaces
{
    public interface IArticleRepository
    {
        Task<IEnumerable<Article>> GetAllArticlesAsync(int pageNumber, int pageSize);
        Task<IEnumerable<Article>> GetAllArticlesNoPageAsync();
        Task<int> GetTotalCountAsync();
        Task<Article> GetArticleByIdAsync(int id);
        Task AddArticleAsync(Article article);
        Task UpdateArticleAsync(Article article);
        Task DeleteArticleAsync(int id);

        //Bổ sung thêm interface lấy bài viết theo danh mục
        Task<IEnumerable<Article>> GetArticlesByCategoryID(int id);

        //Bổ sung thêm interface lấy bài viết có lượt xem nhiều nhất
        //Task<Article> GetTopViewedArticlesAsync(int id);
        Task<IEnumerable<Article>> GetTopViewedArticlesAsync(int top);

    }
}