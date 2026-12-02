using InventoryManagement.Data;
using InventoryManagement.Models;
using InventoryManagement.Services;
using InventoryManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace InventoryManagement.Controllers
{
    public class AIController : Controller
    {
        private readonly InventoryContext db;
        private readonly AIService aiService;

        public AIController(
            InventoryContext db,
            AIService aiService)
        {
            this.db = db;
            this.aiService = aiService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new AIViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Ask(AIViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            List<Product> products = db.Products
                .Include(p => p.Category)
                .ToList();

            StringBuilder inventoryData =
                new StringBuilder();

            foreach (Product product in products)
            {
                inventoryData.AppendLine(
                    $"Product: {product.Title}");

                inventoryData.AppendLine(
                    $"Price: {product.Price}");

                inventoryData.AppendLine(
                    $"Quantity: {product.Quantity}");

                inventoryData.AppendLine(
                    $"Description: {product.Description}");

                inventoryData.AppendLine(
                    $"Category: {product.Category?.Name}");

                inventoryData.AppendLine(
                    "-------------------------");
            }

            try
            {
                model.Answer =
                    await aiService.AskAsync(
                        inventoryData.ToString(),
                        model.Question);
            }
            catch (Exception ex)
            {
                model.Answer =
                    "AI Error: " + ex.Message;
            }

            return View("Index", model);
        }
    }
}