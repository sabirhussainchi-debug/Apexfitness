using Microsoft.AspNetCore.Mvc;

namespace ApexFitness.Controllers
{
    public class ComingSoonController : Controller
    {
        // /ComingSoon?feature=Trainers
        public IActionResult Index(string feature = "This feature")
        {
            ViewData["Title"] = feature;
            ViewBag.Feature = feature;
            return View();
        }
    }
}
