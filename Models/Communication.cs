namespace StudyAbroad.Models
{
    public class Communication:BaseEntity
    {
        public string Name {  get; set; }
        public string SurName { get; set; }
        public string Phone {  get; set; }
        public string Message {  get; set; }
        public bool Called {  get; set; } = false;
    }
}
