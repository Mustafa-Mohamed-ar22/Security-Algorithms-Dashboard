using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace SecurityAlgorithmsDashboard.ViewModels
{
    public class AffineViewModel
    {
        [Display(Name = "Input Text")]
        public string InputText { get; set; } = string.Empty;

        [Display(Name = "Key A (must be coprime to 26)")]
        [Remote(controller:"Remote",action:"isCoprime")]
        [Range(1, 100)]
        public int KeyA { get; set; } = 5;

        [Display(Name = "Key B")]
        [Range(0, 100)]
        public int KeyB { get; set; } = 8;

        [Display(Name = "Result Text")]
        public string OutputText { get; set; } = string.Empty;

        public string ActionType { get; set; } = "Encrypt";
    }
}
