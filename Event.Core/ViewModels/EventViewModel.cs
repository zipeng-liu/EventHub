using System.ComponentModel.DataAnnotations;

namespace Event.Core.ViewModels
{
    public class EventViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Range(0, 10000)]
        public decimal Price { get; set; }

        [Required]
        [Range(1, 10000)]
        [Display(Name = "Maximum Attendees")]
        public int MaxAttendees { get; set; }

        [Display(Name = "Image URL")]
        [Url]
        public string ImageUrl { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public int AvailableSpots { get; set; }

        public List<string> Tags { get; set; } = new List<string>();
    }
}