using System.ComponentModel.DataAnnotations.Schema;

namespace StudyAbroad.Models
{
    public class About:BaseEntity
    {
        public string Title {  get; set; }
        public string Description { get; set; }
        public string Image {  get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
