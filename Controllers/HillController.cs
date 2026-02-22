using Microsoft.AspNetCore.Mvc;
using SecurityAlgorithmsDashboard.Services;
using SecurityAlgorithmsDashboard.ViewModels;

namespace SecurityAlgorithmsDashboard.Controllers
{
    public class HillController : Controller
    {
        private readonly HillService _hillService;

        public HillController(HillService hillService)
        {
            _hillService = hillService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new HillViewModel());
        }

        [HttpPost]
        public IActionResult Index(HillViewModel model, string action)
        {
            if (!ModelState.IsValid) return View(model);

            if (action == "Encrypt")
            {
                model.OutputText = _hillService.Encrypt(model.InputText ?? "", model.KeyMatrix);
                model.ActionType = "Encrypt";
            }
            else if (action == "Decrypt")
            {
                model.OutputText = _hillService.Decrypt(model.InputText ?? "", model.KeyMatrix);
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
