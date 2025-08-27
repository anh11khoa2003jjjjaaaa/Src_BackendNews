using AppCoreProject.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppCoreProject.Entities;
//using static System.Net.Mime.MediaTypeNames;

namespace AppCoreProject.Services
{
    public class ImageService
    {
        private readonly IImageRepository _imageRepository;

        public ImageService(IImageRepository imageRepository)
        {
            _imageRepository = imageRepository;
        }

        public async Task AddImageAsync(Image image)
        {
            await _imageRepository.AddAsync(image);
        }

        public async Task RemoveImageAsync(int imageId)
        {
            var image = await _imageRepository.GetByIdAsync(imageId);
            if (image != null)
            {
                await _imageRepository.RemoveAsync(image);
            }
        }

        public async Task<IEnumerable<Image>> GetImageByArcticleIDAsync(int id)
        {
            return await _imageRepository.GetImageByArcticleIDAsync(id);

        }
    }
}
