using Microsoft.AspNetCore.Mvc;
using SecurityAlgorithmsDashboard.Services;
using SecurityAlgorithmsDashboard.ViewModels;

namespace SecurityAlgorithmsDashboard.Controllers
{
    public class VernamController : Controller
    {
        private readonly VernamService _vernamService;

        public VernamController(VernamService vernamService)
        {
            _vernamService = vernamService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new VernamViewModel());
        }

        [HttpPost]
        public IActionResult Index(VernamViewModel model, string action)
        {
            if (!ModelState.IsValid) return View(model);

            if (action == "Encrypt")
            {
                model.OutputText = _vernamService.Encrypt(model.InputText , model.Key);
                model.ActionType = "Encrypt";
            }
            else if (action == "Decrypt")
            {
                model.OutputText = _vernamService.Encrypt(model.InputText , model.Key);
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
