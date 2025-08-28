using System.ComponentModel.DataAnnotations.Schema;

namespace StudyAbroad.Dtos
{
    public class CountryDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
