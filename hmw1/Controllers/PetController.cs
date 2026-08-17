using Microsoft.AspNetCore.Mvc;
using hmw1.Models;

namespace hmw1.Controllers
{
    public class PetController : Controller
    {
        private readonly Pet pet = new Pet
        {
            Name = "Mika",
            Age = 5,
            Type = "Dog",
            Breed = "Yorkshire Terrier"
        };

        public IActionResult Index()
        {
            return View(pet);
        }
    }
}
