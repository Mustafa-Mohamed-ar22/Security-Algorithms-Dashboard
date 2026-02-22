using Microsoft.AspNetCore.Mvc;
using SecurityAlgorithmsDashboard.Services;
using SecurityAlgorithmsDashboard.ViewModels;

namespace SecurityAlgorithmsDashboard.Controllers
{
    public class RowTranspositionController : Controller
    {
        private readonly RowTranspositionService _service;

        public RowTranspositionController(RowTranspositionService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new RowTranspositionViewModel());
        }

        [HttpPost]
        public IActionResult Index(RowTranspositionViewModel model, string action)
        {
            if (!ModelState.IsValid) return View(model);

            if (action == "Encrypt")
            {
                model.OutputText = _service.Encrypt(model.InputText ?? "", model.Key);
                model.ActionType = "Encrypt";
            }
            else if (action == "Decrypt")
            {
                model.OutputText = _service.Decrypt(model.InputText ?? "", model.Key);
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
