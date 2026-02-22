using Microsoft.AspNetCore.Mvc;
using SecurityAlgorithmsDashboard.Services;
using SecurityAlgorithmsDashboard.ViewModels;

namespace SecurityAlgorithmsDashboard.Controllers
{
    public class RailFenceController : Controller
    {
        private readonly RailFenceService _railFenceService;

        public RailFenceController(RailFenceService railFenceService)
        {
            _railFenceService = railFenceService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new RailFenceViewModel());
        }

        [HttpPost]
        public IActionResult Index(RailFenceViewModel model, string action)
        {
            if (!ModelState.IsValid) return View(model);

            if (action == "Encrypt")
            {
                model.OutputText = _railFenceService.Encrypt(model.InputText, model.Rails);
                model.ActionType = "Encrypt";
            }
            else if (action == "Decrypt")
            {
                model.OutputText = _railFenceService.Decrypt(model.InputText, model.Rails);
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
