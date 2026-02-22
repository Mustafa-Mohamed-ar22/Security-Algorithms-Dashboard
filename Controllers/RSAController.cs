using Microsoft.AspNetCore.Mvc;
using SecurityAlgorithmsDashboard.Services;
using SecurityAlgorithmsDashboard.ViewModels;

namespace SecurityAlgorithmsDashboard.Controllers
{
    public class RSAController : Controller
    {
        private readonly RsaService _rsaService;

        public RSAController(RsaService rsaService)
        {
            _rsaService = rsaService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new RsaViewModel());
        }

        [HttpPost]
        public IActionResult Index(RsaViewModel model, string action)
        {
            
            if (action == "Encrypt")
            {
                model.OutputText = _rsaService.Encrypt(model.InputText, (int)model.P, (int)model.Q,model.E);
                model.ActionType = "Encrypt";
                model.phay = (model.P - 1) * (model.Q - 1);
                model.N= (model.P ) * (model.Q );
            }
            else if (action == "Decrypt")
            {
                model.OutputText = _rsaService.Decrypt(model.InputText, (int)model.N, (int)model.D);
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
