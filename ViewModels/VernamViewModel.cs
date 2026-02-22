using System.ComponentModel.DataAnnotations;

namespace SecurityAlgorithmsDashboard.ViewModels
{
    public class VernamViewModel
    {
        [Display(Name = "Input Text (example : 11001010)")]
        public string InputText { get; set; } = string.Empty;

        [Display(Name = "Key")]
        [Required]
        public string Key { get; set; } = string.Empty;

        [Display(Name = "Result")]
        public string OutputText { get; set; } = string.Empty;
        public string ActionType { get; set; } = "Encrypt";
    }
}
