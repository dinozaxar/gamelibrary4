namespace gamelibrary4.Models
{
    public class AppSettings
    {
        public double Volume { get; set; } = 0.5;
        public bool Shuffle { get; set; } = false;
        public string LastTrackPath { get; set; } = "";
        public double LastPositionSeconds { get; set; } = 0;
        public bool MusicMuted { get; set; } = false;
        public string Theme { get; set; } = "Dark";

        // ↓ НОВОЕ
        public string Language { get; set; } = "Russian";
    }
}
