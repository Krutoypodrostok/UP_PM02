using System;

namespace MediaGuide_3000.Models
{
    public class ViewHistory
    {
        public int Id { get; set; }
        public int ProgramId { get; set; }
        public DateTime ViewDate { get; set; }
        public int WatchDuration { get; set; }
        public bool IsCompleted { get; set; }

        public Program Program { get; set; }
    }
}