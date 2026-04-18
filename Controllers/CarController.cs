using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    public class CarController : Controller
    {
        private List<Car> _cars = new List<Car>
        {
            new Car { Id = 1, Name = "X5", MadelId = 1 },
            new Car { Id = 2, Name = "C200", MadelId = 2 },
            new Car { Id = 3, Name = "A4", MadelId = 3 }
        };

        public IActionResult Index(int madelId)
        {
            if (_cars.Any(c => c.MadelId == madelId))
            {
                var cars = _cars.FindAll(c => c.MadelId == madelId);
                return View(cars);
            }
            return View();
        }
        public IActionResult Details(int id)
        {
            var car = _cars.FirstOrDefault(c => c.Id == id);
            if (car != null)
            {
                return View(car);
            }
            return NotFound();
        }
    }
}
