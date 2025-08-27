using AppCoreProject.DTOs;
using AppCoreProject.Entities;
using AppCoreProject.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebNewsApi.Controllers
{
    [ApiController]
    [Route("comments")]
    public class CommentController : ControllerBase
    {
        private readonly CommentService _commentService;

        public CommentController(CommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllComments()
        {
            var comments = await _commentService.GetAllComments();
            return Ok(comments);
        }

        [HttpGet("article/{articleId}")]
        public async Task<IActionResult> GetCommentsByArticleId(int articleId)
        {
            var comments = await _commentService.GetCommentsByArticleId(articleId);
            return Ok(comments);
        }


        [HttpPost("create")]
        public async Task<IActionResult> CreateComment([FromBody] CommentDto commentDto)
        {
            if (commentDto == null)
            {
                return BadRequest("Comment cannot be null");
            }

            await _commentService.Create(commentDto);
            return Ok("Comment created successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            await _commentService.Delete(id);
            return Ok("Comment deleted successfully");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(int id, [FromBody] CommentDto commentDto)
        {
            if (commentDto == null)
            {
                return BadRequest("Comment data cannot be null");
            }

            try
            {
                await _commentService.Update(id, commentDto);
                return Ok("Comment updated successfully");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

    }
}