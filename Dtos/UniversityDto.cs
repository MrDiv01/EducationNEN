using StudyAbroad.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudyAbroad.Dtos
{
    public class UniversityDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public int CountryId { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
