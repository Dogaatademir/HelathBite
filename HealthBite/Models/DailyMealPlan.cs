// Models/DailyMealPlan.cs
using System.Collections.Generic;

namespace HealthBite.Models
{
    public class DailyMealPlan
    {
        public string DayName { get; set; } // Örn: "1. Gün", "Pazartesi"
        public Dictionary<string, MealPlan> Meals { get; set; }

        public DailyMealPlan()
        {
            Meals = new Dictionary<string, MealPlan>();
        }
    }
}