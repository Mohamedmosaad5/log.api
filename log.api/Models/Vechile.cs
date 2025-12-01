namespace log.api.Models
{
    public class Vechile
    {
        public int Id { get; set; }
        public string Name { get; set; }
         public int Size { get; set; }
        public string Type { get; set; }
        public Driver Driver { get; set; }
        public Road Road { get; set; }



    }
}