using System.Text.Json;
using final_project.Models;
using Microsoft.AspNetCore.Mvc;

namespace final_project.Controllers
{
    
    public class CheckoutController : Controller
    {
        [HttpGet]
        public IActionResult Index(string code)
        {
            var model = new purchaseForm { PurchaseCode = code };
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(purchaseForm form)
        {
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "App_Data");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var filePath = Path.Combine(folder, "purchaseData.json");

            List<purchaseForm> data = new();

            if (System.IO.File.Exists(filePath))
            {
                var json = System.IO.File.ReadAllText(filePath);
                if (!string.IsNullOrWhiteSpace(json))
                    data = JsonSerializer.Deserialize<List<purchaseForm>>(json) ?? new List<purchaseForm>();
            }

            data.Add(form);

            var updated = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(filePath, updated);

            TempData["Message"] = "Thank you! Your inquiry has been submitted.";

            return RedirectToAction("Index", new { code = form.PurchaseCode });
        }
    }
}


