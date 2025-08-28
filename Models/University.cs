using System.ComponentModel.DataAnnotations.Schema;

namespace StudyAbroad.Models
{
    public class University:BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public int CountryId {  get; set; }
        public Country Country { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
