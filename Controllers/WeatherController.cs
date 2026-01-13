using final_project.Service;
using Microsoft.AspNetCore.Mvc;

namespace final_project.Controllers
{
    public class WeatherController : Controller
    {
        public RapidService service { get; set; }
        public WeatherController(RapidService service_)
        {
            service = service_;
        }
        public async Task<IActionResult> Index()
        {
            var body = await service.GetData();
            return View(body);
        }
    }
}
