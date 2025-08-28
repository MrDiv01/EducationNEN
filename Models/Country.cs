using System.ComponentModel.DataAnnotations.Schema;

namespace StudyAbroad.Models
{
    public class Country:BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Image {  get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
