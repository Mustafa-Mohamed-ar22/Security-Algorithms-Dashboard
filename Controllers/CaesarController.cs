using Microsoft.AspNetCore.Mvc;
using SecurityAlgorithmsDashboard.Services;
using SecurityAlgorithmsDashboard.ViewModels;
namespace SecurityAlgorithmsDashboard.Controllers
{
    public class CaesarController : Controller
    {
        private readonly CaesarService _caesarService;

        public CaesarController(CaesarService caesarService)
        {
            _caesarService = caesarService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new CaesarViewModel());
        }

        [HttpPost]
        public IActionResult Index(CaesarViewModel model, string action)
        {
            if (string.IsNullOrEmpty(model.InputText))
            {
                return View(model);
            }
            if (action == "Encrypt")
            {
                model.OutputText = _caesarService.Encrypt(model.InputText, model.Shift);
                model.ActionType = "Encrypt";
            }
            else if (action == "Decrypt")
            {
                model.OutputText = _caesarService.Decrypt(model.InputText, model.Shift);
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