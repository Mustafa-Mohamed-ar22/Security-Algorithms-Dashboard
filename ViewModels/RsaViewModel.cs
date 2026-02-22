using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace SecurityAlgorithmsDashboard.ViewModels
{
    public class RsaViewModel
    {
        [Display(Name = "P (Prime 1)")]
        public int? P { get; set; } 



        [Display(Name = "Q (Prime 2)")]
        public int? Q { get; set; }


        [Display(Name = "Public Key (e)")]
        public int E { get; set; }



        [Display(Name = "N = P*Q")]
        public int? N { get; set; }



        [Display(Name = "phay = (P-1)*(Q-1)")]
        public int? phay { get; set; }


        [Display(Name = "D = E^-1 % phay ")]
        public int? D { get; set; }



        [Display(Name = "Input Message / Ciphertext")]
        public string InputText { get; set; }



        [Display(Name = "Result")]
        public string? OutputText { get; set; }



        public string? ActionType { get; set; }
    }
}
