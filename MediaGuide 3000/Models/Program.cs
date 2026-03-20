using System.Collections.Generic;

namespace MediaGuide_3000.Models
{
    public class Program
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string OriginalTitle { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
        public int Duration { get; set; }
        public double Rating { get; set; }
        public string PosterUrl { get; set; }
        public string TrailerUrl { get; set; }
        public string AgeRating { get; set; }
        public bool IsMovie { get; set; }
        public int? ChannelId { get; set; }

        public List<Genre> Genres { get; set; }
        public Channel Channel { get; set; }
    }
}