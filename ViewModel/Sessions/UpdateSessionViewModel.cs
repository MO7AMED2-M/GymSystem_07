using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.SessionViewModels
{
	public class UpdateSessionViewModel
	{
        public int Id { get; set; }
        [Required(ErrorMessage = "Description is required")]
		[StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 500 characters")]
		public string Description { get; set; } = default!;

		[Required(ErrorMessage = "Start date is required")]
		[Display(Name = "Start Date & Time")]
		public DateTime StartDate { get; set; }

		[Required(ErrorMessage = "End date is required")]
		[Display(Name = "End Date & Time")]
		public DateTime EndDate { get; set; }

		[Range(1, int.MaxValue, ErrorMessage = "Please choose a trainer")]
		[Display(Name = "Trainer")]
		public int TrainerId { get; set; }

	}
}
