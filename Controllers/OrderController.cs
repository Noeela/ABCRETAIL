using ABCRetail.Models;
using ABCRetail.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Controllers
{
    // Sends and processes order / inventory transaction messages using the
    // "order-processing" Azure Queue.
    public class OrderController : Controller
    {
        private readonly IQueueStorageService _queue;

        public OrderController(IQueueStorageService queue)
        {
            _queue = queue;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await _queue.PeekMessagesAsync();
            return View(messages);
        }

        public IActionResult Create() => View(new OrderMessage());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderMessage model)
        {
            if (!ModelState.IsValid) return View(model);

            await _queue.SendMessageAsync(model);
            TempData["Success"] = $"Order/inventory transaction '{model.OrderId}' queued successfully.";
            return RedirectToAction(nameof(Index));
        }

        // Simulates a worker picking up and completing the oldest queued message.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessNext()
        {
            var success = await _queue.CompleteNextMessageAsync();
            TempData[success ? "Success" : "Error"] =
                success ? "Next transaction processed and removed from the queue." : "Queue is empty.";
            return RedirectToAction(nameof(Index));
        }
    }
}
