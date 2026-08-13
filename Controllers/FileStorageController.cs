using ABCRetail.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Controllers
{
    // Browse, upload, download and delete log files stored in the
    // "logs" Azure File Share.
    public class FileStorageController : Controller
    {
        private readonly IFileStorageService _files;

        public FileStorageController(IFileStorageService files)
        {
            _files = files;
        }

        public async Task<IActionResult> Index()
        {
            var files = await _files.ListAsync();
            return View(files);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file is { Length: > 0 })
            {
                using var stream = file.OpenReadStream();
                await _files.UploadAsync(stream, file.FileName);
                TempData["Success"] = $"'{file.FileName}' uploaded to Azure Files.";
            }
            else
            {
                TempData["Error"] = "Please choose a file to upload.";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Download(string name)
        {
            var stream = await _files.DownloadAsync(name);
            if (stream == null) return NotFound();
            return File(stream, "application/octet-stream", name);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string name)
        {
            await _files.DeleteAsync(name);
            TempData["Success"] = "File deleted from Azure Files.";
            return RedirectToAction(nameof(Index));
        }
    }
}
