namespace StudyAbroad.Dtos
{
    public class AboutDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public IFormFile? ImageFile { get; set; }

    }
}
