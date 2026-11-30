using System.ComponentModel.DataAnnotations;

namespace Assignment3.ViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;
        [Required(ErrorMessage = "Description is required!")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Length has to be between 5 and 200 characters!")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "Duration date is required!")]
        [Range(1,365,ErrorMessage = "Duration date has to be between 1 and 365 days!")]
        [Display(Name = "Duration (days)")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price date is required!")]
        [Display(Name = "Price (EGP)")]
        [Range(1, 10000,ErrorMessage = "Price has to be greater than 0 and less than 10000")]
        public decimal Price { get; set; }
    }
}
