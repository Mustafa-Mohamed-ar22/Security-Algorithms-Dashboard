using System.ComponentModel.DataAnnotations;

namespace SecurityAlgorithmsDashboard.ViewModels
{
    public class HillViewModel
    {
        [Display(Name = "Input Text")]
        public string InputText { get; set; } = string.Empty;

        [Display(Name = "Key Matrix (4 integers space separated for 2x2 matrix)")]
        [Required]
        public string KeyMatrix { get; set; }

        [Display(Name = "Result Text")]
        public string OutputText { get; set; } = string.Empty;

        public string ActionType { get; set; } = "Encrypt";
    }
}
