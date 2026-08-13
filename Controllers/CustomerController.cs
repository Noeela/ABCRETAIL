using ABCRetail.Models;
using ABCRetail.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Controllers
{
    // CRUD for customer profiles, stored in the "CustomerProfiles" Azure Table.
    public class CustomerController : Controller
    {
        private readonly ITableStorageService<CustomerProfile> _service;

        public CustomerController(ITableStorageService<CustomerProfile> service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _service.GetAllAsync();
            return View(customers);
        }

        public IActionResult Create() => View(new CustomerProfile());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerProfile model)
        {
            if (!ModelState.IsValid) return View(model);

            model.PartitionKey = "Customer";
            model.RowKey = Guid.NewGuid().ToString();
            await _service.AddAsync(model);

            TempData["Success"] = "Customer profile created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(string partitionKey, string rowKey)
        {
            var customer = await _service.GetAsync(partitionKey, rowKey);
            if (customer == null) return NotFound();
            return View(customer);
        }

        public async Task<IActionResult> Edit(string partitionKey, string rowKey)
        {
            var customer = await _service.GetAsync(partitionKey, rowKey);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CustomerProfile model)
        {
            if (!ModelState.IsValid) return View(model);

            await _service.UpdateAsync(model);
            TempData["Success"] = "Customer profile updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string partitionKey, string rowKey)
        {
            var customer = await _service.GetAsync(partitionKey, rowKey);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string partitionKey, string rowKey)
        {
            await _service.DeleteAsync(partitionKey, rowKey);
            TempData["Success"] = "Customer profile deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
