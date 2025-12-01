namespace log.api.Models
{
    public class Empolyees
    {
        public int code { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public Departments Departments { get; set; }
        public Stations Stations { get; set; }

    }
}
