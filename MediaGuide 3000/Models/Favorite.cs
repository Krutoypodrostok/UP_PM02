using System;

namespace MediaGuide_3000.Models
{
    public class Favorite
    {
        public int Id { get; set; }
        public int ProgramId { get; set; }
        public DateTime AddedDate { get; set; }
        public string Notes { get; set; }
        public string Category { get; set; }

        public Program Program { get; set; }
    }
}