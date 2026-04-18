using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    public class MadelController: Controller
    {
        private List<Madel> _madeller = new List<Madel>
        {
            new Madel { Id = 1, Name = "X5", MarkaId = 1 },
            new Madel { Id = 2, Name = "C200", MarkaId = 2 },
            new Madel { Id = 3, Name = "A4", MarkaId = 3 }
        };
        public IActionResult Index(int markaId)
        {
            if (_madeller.Any(m => m.MarkaId == markaId))
            {
                var madels = _madeller.FindAll(m => m.MarkaId == markaId);
                return View(madels);
            }
            return View(new List<Madel>());
        }
    }
}
