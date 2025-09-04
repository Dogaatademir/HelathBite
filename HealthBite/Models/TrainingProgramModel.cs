using System.Collections.Generic;

namespace HealthBite.Models
{
    public class TrainingProgramModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Location { get; set; } 
        public string Category { get; set; } 
        public string Description { get; set; }
        public int DurationInWeeks { get; set; }
        public List<WorkoutDay> WeeklySchedule { get; set; }

        // Bu antrenman için önerilen diyetin ID'sini tutar.
        public int? RecommendedDietId { get; set; }
    }

    public class WorkoutDay
    {
        public string DayName { get; set; }
        public List<Exercise> Exercises { get; set; } = new List<Exercise>();
    }

    public class Exercise
    {
        public string Name { get; set; }
        public string Sets { get; set; }
        public string Reps { get; set; }
        public string RestPeriod { get; set; }
        public string Location { get; set; }
    }
}