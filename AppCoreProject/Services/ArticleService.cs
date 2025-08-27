using AppCoreProject.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppCoreProject.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AppCoreProject.Services
{
    public class ArticleService
    {
        private readonly IArticleRepository _articleRepository;
        private readonly IImageRepository _imageRepository;

        public ArticleService(IArticleRepository articleRepository, IImageRepository imageRepository)
        {
            _articleRepository = articleRepository;
            _imageRepository = imageRepository;
        }

        public async Task<IEnumerable<Article>> GetAllArticlesAsync(int pageNumber, int pageSize)
        {
            return await _articleRepository.GetAllArticlesAsync(pageNumber, pageSize);
        }

        public async Task<IEnumerable<Article>> GetAllArticlesNoPageAsync()
        {
            return await _articleRepository.GetAllArticlesNoPageAsync();
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _articleRepository.GetTotalCountAsync();
        }

        public async Task<Article> GetArticleByIdAsync(int id)
        {
            return await _articleRepository.GetArticleByIdAsync(id);
        }

        public async Task AddArticleAsync(Article article)
        {
            await _articleRepository.AddArticleAsync(article);
        }

        public async Task UpdateArticleAsync(Article article)
        {
            await _articleRepository.UpdateArticleAsync(article);
        }

        public async Task DeleteArticleAsync(int id)
        {
            await _articleRepository.DeleteArticleAsync(id);
        }

        public async Task RemoveImageFromArticle(Image image)
        {
            if (image != null)
            {
                await _imageRepository.RemoveAsync(image); 
            }
        }

        //Bổ sung service hiện thi bài viết theo danh mục
        public async Task<IEnumerable<Article>> GetArticlesByCategoryID(int id)
        {
           return  await _articleRepository.GetArticlesByCategoryID(id);
        }
        //Bổ sung service lấy bài viết có nhiều lượt xem nhất
      
        public async Task<IEnumerable<Article>> GetTopViewedArticlesAsync(int top)
        {
            return await _articleRepository.GetTopViewedArticlesAsync(top);
        }

    }
}
