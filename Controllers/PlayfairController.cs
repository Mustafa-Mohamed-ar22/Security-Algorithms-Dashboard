using Microsoft.AspNetCore.Mvc;
using SecurityAlgorithmsDashboard.Services;
using SecurityAlgorithmsDashboard.ViewModels;

namespace SecurityAlgorithmsDashboard.Controllers
{
    public class PlayfairController : Controller
    {
        private readonly PlayfairService _service;

        public PlayfairController(PlayfairService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new PlayfairViewModel());
        }

        [HttpPost]
        public IActionResult Index(PlayfairViewModel model, string action)
        {
            if (!ModelState.IsValid) return View(model);

            if (action == "Encrypt")
            {
                model.OutputText = _service.Encrypt(model.InputText, model.Key);
                model.ActionType = "Encrypt";
            }
            else if (action == "Decrypt")
            {
                model.OutputText = _service.Decrypt(model.InputText, model.Key);
                model.ActionType = "Decrypt";
            }

            if (!string.IsNullOrEmpty(model.OutputText))
            {
                TempData["success"] = "Algorithm executed successfully.";
            }
            return View(model);
        }
    }
}
