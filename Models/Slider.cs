using System.ComponentModel.DataAnnotations.Schema;

namespace StudyAbroad.Models
{
    public class Slider:BaseEntity
    {
        public string Title {  get; set; }
        public string Image { get; set; }
        public string Description {  get; set; }
        public string ButtonUrl {  get; set; }
        public string ButtonText { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
