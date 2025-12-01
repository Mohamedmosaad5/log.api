namespace log.api.Models
{
    public class Stations
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Vechile Vechiles { get; set; }
        public Road Roads { get; set; }

    }
}