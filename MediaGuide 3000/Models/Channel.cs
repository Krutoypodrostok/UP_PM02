namespace MediaGuide_3000.Models
{
    public class Channel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Logo { get; set; }
        public string Description { get; set; }
        public string Country { get; set; }
        public string Language { get; set; }
        public bool IsActive { get; set; }
    }
}