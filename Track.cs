using System;

namespace ACCfuelcalc
{
    public class Track
    {
        public string Name { get; set; } = string.Empty;
        public double LapLength { get; set; }           // km
        public double LapTimeSeconds { get; set; }      // typical lap time in seconds (optional, for info)

        public override string ToString()
        {
            string time = LapTimeSeconds > 0 ? $" - {FormatSeconds(LapTimeSeconds)}" : string.Empty;
            return $"{Name} ({LapLength:0.000} km{time})";
        }

        private static string FormatSeconds(double sec)
        {
            TimeSpan ts = TimeSpan.FromSeconds(sec);
            if (ts.Hours > 0) return ts.ToString(@"h\:mm\:ss");
            return ts.ToString(@"m\:ss");
        }
    }
}
