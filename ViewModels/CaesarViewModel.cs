using System.ComponentModel.DataAnnotations;

namespace SecurityAlgorithmsDashboard.ViewModels
{
    public class CaesarViewModel
    {
        [Display(Name = "Input Text")]
        public string InputText { get; set; } = string.Empty;

        [Display(Name = "Shift Key")]
        public int Shift { get; set; }

        [Display(Name = "Result Text")]
        public string OutputText { get; set; } = string.Empty;
        public string ActionType { get; set; } = "Encrypt"; 
    }
}
