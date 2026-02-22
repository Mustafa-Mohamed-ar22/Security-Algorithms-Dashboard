using System.ComponentModel.DataAnnotations;

namespace SecurityAlgorithmsDashboard.ViewModels
{
    public class RowTranspositionViewModel
    {
        [Display(Name = "Input Text")]
        public string InputText { get; set; } = string.Empty;

        [Display(Name = "Key (Space-separated integers e.g., '4 3 1 2' OR Keyword e.g., 'ZEBRA')")]
        [Required]
        public string Key { get; set; } = "4 3 1 2 5 6 7";

        [Display(Name = "Result Text")]
        public string OutputText { get; set; } = string.Empty;

        public string ActionType { get; set; } = "Encrypt";
    }
}
