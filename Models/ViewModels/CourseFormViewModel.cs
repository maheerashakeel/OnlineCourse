using System.ComponentModel.DataAnnotations;

namespace OnlineCourse.Models.ViewModels
{
    public class CourseFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        public string? ShortDescription { get; set; }

        [Required(ErrorMessage = "Instructor is required")]
        public string Instructor { get; set; } = string.Empty;

        public string? Duration { get; set; }

        [Range(0, 99999, ErrorMessage = "Price must be between 0 and 99999")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; } = true;

        // For image upload
        public IFormFile? ImageFile { get; set; }
        public string? ExistingImagePath { get; set; }

        // For dropdown
        public List<Category> Categories { get; set; } = new();
    }
}