using System.ComponentModel.DataAnnotations;

namespace SecurityAlgorithmsDashboard.ViewModels
{
    public class RailFenceViewModel
    {
        [Display(Name = "Input Text")]
        public string InputText { get; set; } = string.Empty;

        [Display(Name = "Depth (Number of Rails)")]
        [Range(2, 100)]
        public int Rails { get; set; } = 3;

        [Display(Name = "Result Text")]
        public string OutputText { get; set; } = string.Empty;

        public string ActionType { get; set; } = "Encrypt";
    }
}
