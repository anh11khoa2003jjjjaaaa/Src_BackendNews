using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppCoreProject.Entities;

namespace AppCoreProject.Interfaces
{
    public interface IImageRepository
    {
        Task AddAsync(Image image);
        Task RemoveAsync(Image image);
        Task<Image> GetByIdAsync(int id);

        //Bổ sung hàm lấy hình ảnh theo bài viết
        Task<IEnumerable<Image>> GetImageByArcticleIDAsync(int id);
    }
}
