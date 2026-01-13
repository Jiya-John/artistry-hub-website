using final_project.Models;
//using final_project.Service;
using Microsoft.AspNetCore.Mvc;

namespace final_project.Controllers
{
    public class GalleryController : Controller
    {
        public IActionResult Index()
        {
            var paintings = new List<painting>
            {
                new painting { Id = 1, Title = "Morning View", Description = "Its a painting of morning view", ImageUrl = "/images/morning_view.jpg", Price = 120 },
                new painting { Id = 2, Title = "Floral", Description = "Its a painting of flowers", ImageUrl = "/images/floral.png", Price = 140 },
                new painting { Id = 3, Title = "Mountains", Description = "Its a painting of mountains", ImageUrl = "/images/mountains.jpg", Price = 130 },
                new painting { Id = 4, Title = "Camp site", Description = "Its a painting of camp site", ImageUrl = "/images/camp_site.png", Price = 110 },
                new painting { Id = 5, Title = "Beach", Description = "Its a painting of beach", ImageUrl = "/images/beach.png", Price = 120 },
                new painting { Id = 6, Title = "Thick forest", Description = "Its a painting of thick forect", ImageUrl = "/images/thick_forest.png", Price = 150 }
            };
            return View(paintings);
        }
    }
}
