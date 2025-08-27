using AppCoreProject.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AppCoreProject.Entities;

namespace WebNewsApi.Controllers
{
    [Route("image")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        private readonly ImageService _imageService;

        public ImageController(ImageService imageService)
        {
            _imageService = imageService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> AddImage([FromBody] Image image)
        {
            if (image == null)
            {
                return BadRequest("Invalid image data.");
            }

            await _imageService.AddImageAsync(image);
            return Ok("Image added successfully.");
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> RemoveImage(int id)
        {
            await _imageService.RemoveImageAsync(id);
            return Ok("Image removed successfully.");
        }

        // Bổ sung hàm lấy hình ảnh theo bài viết
        [HttpGet("getImagesByArticleId/{articleId}")]
        public async Task<ActionResult<IEnumerable<Image>>> GetImagesByArcticleIDAsync(int articleId)
        {
            var images = await _imageService.GetImageByArcticleIDAsync(articleId);

            if (images == null || !images.Any())
            {
                return NotFound("No images found for this article.");
            }

            return Ok(images);
        }
    }
}
