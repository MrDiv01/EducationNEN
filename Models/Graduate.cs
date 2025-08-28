using System.ComponentModel.DataAnnotations.Schema;

namespace StudyAbroad.Models
{
    public class Graduate:BaseEntity
    {
        public string Naeme {  get; set; }
        public string Degree {  get; set; }
        public string Description {  get; set; }
        public string Image {  get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
