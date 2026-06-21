using CongthuongHY.Core.Entities;
using CongthuongHY.Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CongthuongHY.Web.Extensions;

public static class FileUploadServiceExtensions
{
    public static Task<FileUpload> SaveAsync(this IFileUploadService svc, IFormFile file, int idNguoiUpload)
        => svc.SaveAsync(file.OpenReadStream(), file.FileName, file.ContentType, file.Length, idNguoiUpload);
}
