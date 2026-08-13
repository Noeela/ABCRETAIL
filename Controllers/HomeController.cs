using System.Diagnostics;
using ABCRetail.Models;
using ABCRetail.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITableStorageService<CustomerProfile> _customers;
        private readonly ITableStorageService<Product> _products;
        private readonly IBlobStorageService _blobs;
        private readonly IQueueStorageService _queue;
        private readonly IFileStorageService _files;

        public HomeController(
            ITableStorageService<CustomerProfile> customers,
            ITableStorageService<Product> products,
            IBlobStorageService blobs,
            IQueueStorageService queue,
            IFileStorageService files)
        {
            _customers = customers;
            _products = products;
            _blobs = blobs;
            _queue = queue;
            _files = files;
        }

        // Dashboard: shows a quick count from each Azure Storage service so the
        // user can see, at a glance, that every service is wired up correctly.
        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel();
            try { vm.CustomerCount = (await _customers.GetAllAsync()).Count(); } catch { }
            try { vm.ProductCount = (await _products.GetAllAsync()).Count(); } catch { }
            try { vm.MediaCount = (await _blobs.ListAsync()).Count(); } catch { }
            try { vm.QueueMessageCount = (await _queue.PeekMessagesAsync()).Count(); } catch { }
            try { vm.FileCount = (await _files.ListAsync()).Count(); } catch { }

            return View(vm);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }

    public class DashboardViewModel
    {
        public int CustomerCount { get; set; }
        public int ProductCount { get; set; }
        public int MediaCount { get; set; }
        public int QueueMessageCount { get; set; }
        public int FileCount { get; set; }
    }
}

