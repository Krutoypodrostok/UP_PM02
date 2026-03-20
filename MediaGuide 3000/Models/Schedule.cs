using System;

namespace MediaGuide_3000.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public int ProgramId { get; set; }
        public int ChannelId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int? EpisodeNumber { get; set; }
        public int? SeasonNumber { get; set; }
        public bool IsLive { get; set; }

        public Program Program { get; set; }
        public Channel Channel { get; set; }
    }
}