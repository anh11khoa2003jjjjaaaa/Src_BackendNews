using AppCoreProject.Entities;
using AppCoreProject.Interfaces;
using AppCoreProject.Services;
using InfraProject.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using static System.Net.Mime.MediaTypeNames;
using static System.Reflection.Metadata.BlobBuilder;

namespace WebNewsApi.Controllers
{
    [Route("articles")]
    [ApiController]
    public class ArticlesController : ControllerBase
    {
        private readonly ArticleService _articleService;
        private readonly IWebHostEnvironment _hostEnvironment;
        

        public ArticlesController(ArticleService articleService, IWebHostEnvironment hostEnvironment)
        {
            _articleService = articleService;
            _hostEnvironment = hostEnvironment;
           
        }

        [HttpGet("getAll")]
        public async Task<ActionResult<IEnumerable<Article>>> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var articles = await _articleService.GetAllArticlesAsync(pageNumber, pageSize);
            var totalCount = await _articleService.GetTotalCountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return Ok(new
            {
                articles,
                totalCount,
                totalPages
            });
        }

        [HttpGet("getAllNoPage")]
        public async Task<ActionResult<IEnumerable<Article>>> GetAllNoPage()
        {
            var articles = await _articleService.GetAllArticlesNoPageAsync();

            return Ok(articles);
        }

        [HttpGet("getById/{id}")]
        public async Task<ActionResult<Article>> GetById(int id)
        {
            var article = await _articleService.GetArticleByIdAsync(id);
            if (article == null)
            {
                return NotFound();
            }



            var articleWithImages = new
            {
                article.Id,
                article.Title,
                article.Content,
                article.CategoryId,
                article.PublishedAt,
                article.Views,
                Images = article.Images.Select(img => img.Url).ToList()
            };


            return Ok(articleWithImages);
        }
       


        [HttpPost("create")]
        public async Task<ActionResult> Create([FromForm] Article article, [FromForm] List<IFormFile> newImages)
        {
            article.PublishedAt = DateTime.Now;
            article.Views = 0;

            if (newImages != null && newImages.Any())
            {
                var uploadResult = await UploadImages(newImages);
                foreach (var imageUrl in uploadResult)
                {
                    article.Images.Add(new AppCoreProject.Entities.Image { Url = imageUrl });
                }
            }
            await _articleService.AddArticleAsync(article);
            return CreatedAtAction(nameof(GetById), new { id = article.Id }, article);
        }

        private async Task<List<string>> UploadImages(List<IFormFile> files)
        {
            var fileUrls = new List<string>();

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    var fileExtension = Path.GetExtension(file.FileName);
                    var fileName = $"{Guid.NewGuid()}_{DateTime.Now:yyyyMMddHHmmssfff}{fileExtension}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var fileUrl = $"/Uploads/{fileName}";
                    fileUrls.Add(fileUrl);
                }
            }

            return fileUrls;
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult> Update(int id, [FromForm] Article updatedArticle, [FromForm] List<IFormFile> newImages, [FromForm] List<string> imageIdsToDelete)
        {
            if (id != updatedArticle.Id)
            {
                return BadRequest();
            }

            var existingArticle = await _articleService.GetArticleByIdAsync(id);
            if (existingArticle == null)
            {
                return NotFound();
            }

            existingArticle.Title = updatedArticle.Title;
            existingArticle.Content = updatedArticle.Content;
            existingArticle.CategoryId = updatedArticle.CategoryId;
            existingArticle.UserId = updatedArticle.UserId;

            if (imageIdsToDelete != null && imageIdsToDelete.Any())
            {
                foreach (var imageUrl in imageIdsToDelete)
                {
                    var imageToDelete = existingArticle.Images.FirstOrDefault(img => img.Url == imageUrl);
                    if (imageToDelete != null)
                    {
                        await _articleService.RemoveImageFromArticle(imageToDelete);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", Path.GetFileName(imageToDelete.Url));
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                    }
                }
            }

            if (newImages != null && newImages.Any())
            {
                var uploadResult = await UploadImages(newImages);
                foreach (var imageUrl in uploadResult)
                {
                    existingArticle.Images.Add(new AppCoreProject.Entities.Image { Url = imageUrl });
                }
            }

            await _articleService.UpdateArticleAsync(existingArticle);

            return NoContent();
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var article = await _articleService.GetArticleByIdAsync(id);
            if (article == null)
            {
                return NotFound();
            }

            await _articleService.DeleteArticleAsync(id);

            foreach (var image in article.Images)
            {
                await _articleService.RemoveImageFromArticle(image);

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", Path.GetFileName(image.Url));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            return NoContent();
        }


        //Bổ sung API lấy bài viết theo danh mục
        [HttpGet("getArticleByCategoryID/{id}")]
        public async Task<IActionResult> GetArticlesByCategory(int id)
        {
            var articles = await _articleService.GetArticlesByCategoryID(id);

            if (articles == null || !articles.Any())
            {
                return NotFound("No articles found for the given category.");
            }

            return Ok(articles); // Trả về danh sách bài viết
        }

        // Bổ sung API tính lượt xem của bài viết
        [HttpPost("incrementViews/{id}")]
        public async Task<IActionResult> IncrementViews(int id)
        {
            var article = await _articleService.GetArticleByIdAsync(id);
            if (article == null)
            {
                return NotFound();
            }

            article.Views += 1;
            await _articleService.UpdateArticleAsync(article);

            return Ok(new { article.Id, article.Title, article.Views });
        }
        // Bổ sung API tìm kiếm lượt xem cao nhất của bài viết
        [HttpGet("getTopViewed")]
        public async Task<IActionResult> GetTopViewedArticles([FromQuery] int top = 5)
        {
            var articles = await _articleService.GetTopViewedArticlesAsync(top);

            if (articles == null || !articles.Any())
            {
                return NotFound("No articles found.");
            }

            return Ok(articles.Select(article => new
            {
                article.Id,
                article.Title,
                article.Content,
                article.Views,
                article.PublishedAt,
                Category = article.Category?.Name, // Tùy chọn trả về tên danh mục
                 
            }));
        }



    }
}
