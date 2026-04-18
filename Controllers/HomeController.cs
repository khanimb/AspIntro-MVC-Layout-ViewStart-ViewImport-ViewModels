using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private List<Marka> _markalar = new List<Marka>
        {
            new Marka { Id = 1, Name = "BMW" },
            new Marka { Id = 2, Name = "Mercedes" },
            new Marka { Id = 3, Name = "Audi" }
        };
        public IActionResult Index()
        {
            return View(_markalar);
        }

    }
}
