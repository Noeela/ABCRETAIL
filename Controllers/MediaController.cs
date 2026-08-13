using ABCRetail.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Controllers
{
    // Browse, upload and delete multimedia content (images, video, etc.)
    // stored in the "media" Blob container.
    public class MediaController : Controller
    {
        private readonly IBlobStorageService _blobs;

        public MediaController(IBlobStorageService blobs)
        {
            _blobs = blobs;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _blobs.ListAsync();
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file is { Length: > 0 })
            {
                using var stream = file.OpenReadStream();
                await _blobs.UploadAsync(stream, file.FileName, file.ContentType);
                TempData["Success"] = $"'{file.FileName}' uploaded to Blob Storage.";
            }
            else
            {
                TempData["Error"] = "Please choose a file to upload.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string name)
        {
            await _blobs.DeleteAsync(name);
            TempData["Success"] = "File deleted from Blob Storage.";
            return RedirectToAction(nameof(Index));
        }
    }
}
