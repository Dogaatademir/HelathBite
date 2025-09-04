// Models/DietModel.cs
using System.Collections.Generic;

namespace HealthBite.Models
{
    public class DietModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Goal { get; set; } // "Kilo Verme", "Kilo Alma", "Kilo Koruma"
        public string Description { get; set; }
        public double Calories { get; set; } // Günlük ortalama kalori

        // --- DEĞİŞİKLİK ---
        // 'Meals' özelliğini, birden fazla günü destekleyecek bir liste ile değiştiriyoruz.
        // public Dictionary<string, MealPlan> Meals { get; set; } // ESKİ YAPI
        public List<Dictionary<string, MealPlan>> DailyMealPlans { get; set; } // YENİ YAPI
    }
}