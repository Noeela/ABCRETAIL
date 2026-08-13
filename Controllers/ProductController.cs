using ABCRetail.Models;
using ABCRetail.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Controllers
{
    // CRUD for product / inventory records, stored in the "Products" Azure
    // Table. Product images are stored separately in Blob Storage and linked
    // via ImageBlobName.
    public class ProductController : Controller
    {
        private readonly ITableStorageService<Product> _service;
        private readonly IBlobStorageService _blobs;

        public ProductController(ITableStorageService<Product> service, IBlobStorageService blobs)
        {
            _service = service;
            _blobs = blobs;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _service.GetAllAsync();
            var imageUrls = products
                .Where(p => !string.IsNullOrEmpty(p.ImageBlobName))
                .ToDictionary(p => p.RowKey, p => _blobs.GetBlobUrl(p.ImageBlobName!));
            ViewBag.ImageUrls = imageUrls;
            return View(products);
        }

        public IActionResult Create() => View(new Product());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(model);

            model.PartitionKey = "Product";
            model.RowKey = Guid.NewGuid().ToString();

            if (imageFile is { Length: > 0 })
            {
                using var stream = imageFile.OpenReadStream();
                model.ImageBlobName = await _blobs.UploadAsync(stream, imageFile.FileName, imageFile.ContentType);
            }

            await _service.AddAsync(model);
            TempData["Success"] = "Product created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(string partitionKey, string rowKey)
        {
            var product = await _service.GetAsync(partitionKey, rowKey);
            if (product == null) return NotFound();
            ViewBag.ImageUrl = product.ImageBlobName != null ? _blobs.GetBlobUrl(product.ImageBlobName) : null;
            return View(product);
        }

        public async Task<IActionResult> Edit(string partitionKey, string rowKey)
        {
            var product = await _service.GetAsync(partitionKey, rowKey);
            if (product == null) return NotFound();
            ViewBag.ImageUrl = product.ImageBlobName != null ? _blobs.GetBlobUrl(product.ImageBlobName) : null;
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(model);

            if (imageFile is { Length: > 0 })
            {
                using var stream = imageFile.OpenReadStream();
                model.ImageBlobName = await _blobs.UploadAsync(stream, imageFile.FileName, imageFile.ContentType);
            }

            await _service.UpdateAsync(model);
            TempData["Success"] = "Product updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string partitionKey, string rowKey)
        {
            var product = await _service.GetAsync(partitionKey, rowKey);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string partitionKey, string rowKey)
        {
            var product = await _service.GetAsync(partitionKey, rowKey);
            if (product?.ImageBlobName != null)
            {
                await _blobs.DeleteAsync(product.ImageBlobName);
            }
            await _service.DeleteAsync(partitionKey, rowKey);
            TempData["Success"] = "Product deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
