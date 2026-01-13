using Microsoft.AspNetCore.Mvc;
using final_project.Service;
using final_project.Models;

namespace final_project.Components
{
    public class WeatherViewComponent : ViewComponent
    {
        private readonly RapidService _service;

        public WeatherViewComponent(RapidService service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var weather = await _service.GetData();
            return View(weather);
        }
    }
}
