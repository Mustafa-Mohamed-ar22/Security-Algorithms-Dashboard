using System.ComponentModel.DataAnnotations;

namespace SecurityAlgorithmsDashboard.ViewModels
{
    public class PlayfairViewModel
    {
        [Display(Name = "Input Text")]
        public string InputText { get; set; } = string.Empty;

        [Display(Name = "Key (Keyword)")]
        [Required]
        public string Key { get; set; } = "KEYWORD";

        [Display(Name = "Result Text")]
        public string OutputText { get; set; } = string.Empty;

        public string ActionType { get; set; } = "Encrypt";
    }
}
