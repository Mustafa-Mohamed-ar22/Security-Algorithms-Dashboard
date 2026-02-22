using Microsoft.AspNetCore.Mvc;
using SecurityAlgorithmsDashboard.Services;
using SecurityAlgorithmsDashboard.ViewModels;

namespace SecurityAlgorithmsDashboard.Controllers
{
    public class VigenereController : Controller
    {
        private readonly VigenereService _vigenereService;

        public VigenereController(VigenereService vigenereService)
        {
            _vigenereService = vigenereService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new VigenereViewModel());
        }

        [HttpPost]
        public IActionResult Index(VigenereViewModel model, string action)
        {
            if (!ModelState.IsValid) return View(model);

            if (!model.Key.All(char.IsLetter))
            {
                ModelState.AddModelError("Key", "Key must be alphabetic.");
                return View(model);
            }

            if (action == "Encrypt")
            {
                model.OutputText = _vigenereService.Encrypt(model.InputText, model.Key);
                model.ActionType = "Encrypt";
            }
            else if (action == "Decrypt")
            {
                model.OutputText = _vigenereService.Decrypt(model.InputText, model.Key);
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
