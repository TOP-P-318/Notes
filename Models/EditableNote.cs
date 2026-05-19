using System.ComponentModel.DataAnnotations;

namespace Notes.Models
{
    public class EditableNote 
    {
        [Required(ErrorMessage = "Title field is required")]
        public string? Title { get; set; }
        public string? Description { get; set; }
        [Url(ErrorMessage = "ImageUrl field must be a valid URL")]
        public string? ImageUrl { get; set; }
    }
}
