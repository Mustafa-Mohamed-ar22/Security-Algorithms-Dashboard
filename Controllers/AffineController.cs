using Microsoft.AspNetCore.Mvc;
using SecurityAlgorithmsDashboard.Services;
using SecurityAlgorithmsDashboard.ViewModels;

namespace SecurityAlgorithmsDashboard.Controllers
{
    public class AffineController : Controller
    {
        private readonly AffineService _affineService;

        public AffineController(AffineService affineService)
        {
            _affineService = affineService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new AffineViewModel());
        }

        [HttpPost]
        public IActionResult Index(AffineViewModel model, string action)
        {
            if (!ModelState.IsValid) 
                return View(model);

            if (action == "Encrypt")
            {
                model.OutputText = _affineService.Encrypt(model.InputText ?? "", model.KeyA, model.KeyB);
                model.ActionType = "Encrypt";
            }
            else if (action == "Decrypt")
            {
                model.OutputText = _affineService.Decrypt(model.InputText ?? "", model.KeyA, model.KeyB);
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
