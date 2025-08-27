using Microsoft.EntityFrameworkCore;
using AppCoreProject.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppCoreProject.Entities;

namespace InfraProject.Repository
{
    public class ImageRepository : IImageRepository
    {
        private readonly AppDbContext _context;

        public ImageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Image image)
        {
            _context.Images.Add(image);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(Image image)
        {
            _context.Images.Remove(image);
            await _context.SaveChangesAsync();
        }

        public async Task<Image> GetByIdAsync(int id)
        {
            return await _context.Images.FindAsync(id);
        }

        //Bổ sung hàm lấy hình ảnh theo bài viết
        public async Task<IEnumerable<Image>> GetImageByArcticleIDAsync(int id)
        {
          
            return await _context.Images
                                 .Where(image => image.ArticleId == id)
                                 .ToListAsync();
        }
    }
}
