using SQLite;
using System;
using System.Collections.Generic;
using System.Text.Json; // JSON işlemleri için bu using ifadesini ekleyin

namespace HealthBite.Models
{
    public class DietProgressModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int DietId { get; set; }
        public DateTime Date { get; set; }

        // --- DEĞİŞİKLİK ---
        // Eski bool alanlar kaldırıldı.
        // public bool Breakfast { get; set; }
        // public bool Lunch { get; set; }
        // public bool Dinner { get; set; }

        // YENİ: Tamamlanan öğünlerin anahtarlarını (örn: "Breakfast", "Snack1")
        // bir JSON listesi olarak tutacak alan.
        public string CompletedMealsJson { get; set; } = "[]"; // Varsayılan olarak boş bir liste olsun

        // --- YARDIMCI METODLAR ---
        // Bu metodlar, JSON string'i ile C# Listesi arasında kolayca geçiş yapmamızı sağlar.

        [Ignore] // Bu alanın veritabanına kaydedilmesini engeller
        public HashSet<string> CompletedMeals
        {
            get => JsonSerializer.Deserialize<HashSet<string>>(CompletedMealsJson ?? "[]");
            set => CompletedMealsJson = JsonSerializer.Serialize(value);
        }

        public void ToggleMealCompletion(string mealKey)
        {
            var completed = CompletedMeals;
            if (completed.Contains(mealKey))
            {
                completed.Remove(mealKey);
            }
            else
            {
                completed.Add(mealKey);
            }
            CompletedMeals = completed;
        }

        public bool IsMealCompleted(string mealKey)
        {
            return CompletedMeals.Contains(mealKey);
        }
    }
}