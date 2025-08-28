namespace StudyAbroad.Models
{
    public class CallHistory:BaseEntity
    {
        public string Name { get; set; }
        public string SurName { get; set; }
        public string Phone { get; set; }
        public string Message { get; set; }
        public DateTime CalledTime {  get; set; }

    }
}
