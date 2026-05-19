using p10_http_client.Models;
using p10_http_client.Db;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace p10_http_client.ViewModels
{
    public class MainViewModel : BindableBase
    {
        private readonly RestService rest = new RestService();

        public ObservableCollection<Workout> Workouts { get; } = new ObservableCollection<Workout>();

        private string _filterActivity = string.Empty;
        public string FilterActivity
        {
            get => _filterActivity;
            set
            {
                if (SetProperty(ref _filterActivity, value))
                {
                    _ = LoadWorkoutsAsync();
                }
            }
        }

        private int _minCalories;
        public int MinCalories
        {
            get => _minCalories;
            set { if (SetProperty(ref _minCalories, value)) _ = LoadWorkoutsAsync(); }
        }

        // Properties for add form
        private string _newActivity = string.Empty;
        public string NewActivity { get => _newActivity; set => SetProperty(ref _newActivity, value); }
        private int _newDuration;
        public int NewDuration { get => _newDuration; set => SetProperty(ref _newDuration, value); }
        private double _newDistance;
        public double NewDistance { get => _newDistance; set => SetProperty(ref _newDistance, value); }
        private int _newCalories;
        public int NewCalories { get => _newCalories; set => SetProperty(ref _newCalories, value); }
        private DateTime _newDate = DateTime.Now;
        public DateTime NewDate { get => _newDate; set => SetProperty(ref _newDate, value); }
        private string? _newNotes;
        public string? NewNotes { get => _newNotes; set => SetProperty(ref _newNotes, value); }

        public async Task LoadWorkoutsAsync()
        {
            try
            {
                var items = await rest.GetWorkoutsAsync();
                var filtered = items.Where(w => (string.IsNullOrWhiteSpace(FilterActivity) || w.ActivityType.Contains(FilterActivity, StringComparison.OrdinalIgnoreCase))
                    && w.CaloriesBurned >= MinCalories)
                    .OrderByDescending(w => w.WorkoutDate)
                    .ToList();

                Workouts.Clear();
                foreach (var w in filtered) Workouts.Add(w);
            }
            catch { }
        }

        public async Task AddWorkoutAsync()
        {
            var workout = new Workout
            {
                ActivityType = NewActivity,
                DurationMinutes = NewDuration,
                DistanceKm = NewDistance,
                CaloriesBurned = NewCalories,
                WorkoutDate = NewDate,
                Notes = NewNotes
            };
            await rest.CreateWorkoutAsync(workout);
            await LoadWorkoutsAsync();
        }
    }
}