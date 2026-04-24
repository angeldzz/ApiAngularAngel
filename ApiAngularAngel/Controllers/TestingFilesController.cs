using ApiAngularAngel.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FileInfoResponse = ApiAngularAngel.Models.FileInfo;
using FileModelRequest = ApiAngularAngel.Models.FileModel;

namespace ApiAngularAngel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestingFilesController : ControllerBase
    {
        [HttpPost]
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromBody] FileModelRequest model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Filecontent))
                return BadRequest("No file uploaded.");

            var rawContent = model.Filecontent.Trim();
            var commaIndex = rawContent.IndexOf(',');
            var base64Content = commaIndex >= 0 ? rawContent[(commaIndex + 1)..] : rawContent;

            byte[] fileBytes;
            try
            {
                fileBytes = Convert.FromBase64String(base64Content);
            }
            catch
            {
                return BadRequest("Invalid base64 content.");
            }

            var extension = Path.GetExtension(model.Filename).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            if (string.IsNullOrWhiteSpace(extension) || !allowedExtensions.Contains(extension))
                return BadRequest("Invalid file type.");

            var baseName = Path.GetFileNameWithoutExtension(model.Filename);
            if (string.IsNullOrWhiteSpace(baseName))
                baseName = Guid.NewGuid().ToString();

            var fileName = $"{baseName}{extension}";

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);
            await System.IO.File.WriteAllBytesAsync(filePath, fileBytes);

            var response = new FileInfoResponse
            {
                FileName = fileName,
                UrlPath = $"{Request.Scheme}://{Request.Host}/Images/{fileName}"
            };

            return Ok(response);
        }

        [HttpGet("images")]
        public IActionResult GetImages()
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images");
            if (!Directory.Exists(folderPath))
                return Ok(Array.Empty<FileInfoResponse>());

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

            var images = Directory.GetFiles(folderPath)
                .Where(path => allowedExtensions.Contains(Path.GetExtension(path).ToLowerInvariant()))
                .Select(Path.GetFileName)
                .Where(fileName => !string.IsNullOrWhiteSpace(fileName))
                .Select(fileName => new FileInfoResponse
                {
                    FileName = fileName!,
                    UrlPath = $"{Request.Scheme}://{Request.Host}/Images/{fileName}"
                })
                .ToList();

            return Ok(images);
        }
    }
}
