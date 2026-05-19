using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p10_http_client.Models
{
    public class Workout
    {
        public int WorkoutId { get; set; }
        public string ActivityType { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public double DistanceKm { get; set; }
        public int CaloriesBurned { get; set; }
        public DateTime WorkoutDate { get; set; } = DateTime.Now;
        public string? Notes { get; set; }
    }
}
