using HealthBite.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HealthBite.Data
{
    public static class Database
    {
        private static SQLiteAsyncConnection db;
        private static List<DietModel> diets = new();

public static async Task DeleteUserAndData(int userId)
        {
            Init();
            // İlişkili verileri sil
            await db.Table<WeightEntryModel>().Where(x => x.UserId == userId).DeleteAsync();
            await db.Table<WaterIntakeModel>().Where(x => x.UserId == userId).DeleteAsync();
            await db.Table<DietProgressModel>().Where(x => x.UserId == userId).DeleteAsync();
            await db.Table<TrainingProgressModel>().Where(x => x.UserId == userId).DeleteAsync();
            
            // Ana kullanıcı kaydını sil
            await db.Table<UserModel>().Where(x => x.Id == userId).DeleteAsync();
        }
        public static void Init()
        {
            if (db != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "HealthBite.db3");

            db = new SQLiteAsyncConnection(dbPath);
            db.CreateTableAsync<UserModel>().Wait();
            db.CreateTableAsync<DietProgressModel>().Wait();
            db.CreateTableAsync<WaterIntakeModel>().Wait();
            db.CreateTableAsync<WeightEntryModel>().Wait();
            db.CreateTableAsync<TrainingProgressModel>().Wait();

            diets = DietData.GetPredefinedDiets();
        }

        #region User Operations
        public static async Task<int> AddUser(UserModel user) { Init(); return await db.InsertAsync(user); }
        
        public static async Task<bool> IDExists(string id) { Init(); var count = await db.Table<UserModel>().Where(u => u.IDNumber == id).CountAsync(); return count > 0; }
        
        // YENİ METOT: Belirtilen e-posta adresinin zaten kayıtlı olup olmadığını kontrol eder.
        public static async Task<bool> EmailExists(string email) { Init(); var count = await db.Table<UserModel>().Where(u => u.Email == email).CountAsync(); return count > 0; }

        public static async Task<UserModel> GetUserById(string id) { Init(); return await db.Table<UserModel>().Where(u => u.IDNumber == id).FirstOrDefaultAsync(); }
        
        // YENİ METOT: Kullanıcıyı e-posta adresine göre getirir. Giriş işlemi için kullanılır.
        public static async Task<UserModel> GetUserByEmail(string email) { Init(); return await db.Table<UserModel>().Where(u => u.Email == email).FirstOrDefaultAsync(); }

        public static async Task<int> UpdateUser(UserModel user) { Init(); return await db.UpdateAsync(user); }
        #endregion

        #region Diet Operations
        public static List<DietModel> GetAllDiets() { Init(); return diets; }
        #endregion

        #region WeightEntry Operations
        public static async Task AddWeightEntry(WeightEntryModel entry) { Init(); var startDate = entry.DateRecorded.Date; var endDate = startDate.AddDays(1); var existingEntry = await db.Table<WeightEntryModel>().Where(w => w.UserId == entry.UserId && w.DateRecorded >= startDate && w.DateRecorded < endDate).FirstOrDefaultAsync(); if (existingEntry != null) { existingEntry.WeightInKg = entry.WeightInKg; await db.UpdateAsync(existingEntry); } else { await db.InsertAsync(entry); } var user = await db.Table<UserModel>().Where(u => u.Id == entry.UserId).FirstOrDefaultAsync(); if (user != null) { user.Weight = entry.WeightInKg; await UpdateUser(user); } }
        public static async Task<List<WeightEntryModel>> GetWeightEntriesForUser(int userId) { Init(); return await db.Table<WeightEntryModel>().Where(w => w.UserId == userId).OrderByDescending(w => w.DateRecorded).ToListAsync(); }
        #endregion

        #region DietProgress Operations

        public static async Task<DietProgressModel> GetOrCreateMealProgress(int userId, int dietId, DateTime date)
        {
            Init();
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);
            var record = await db.Table<DietProgressModel>().Where(p => p.UserId == userId && p.DietId == dietId && p.Date >= startDate && p.Date < endDate).FirstOrDefaultAsync();

            if (record == null)
            {
                record = new DietProgressModel { UserId = userId, DietId = dietId, Date = date.Date, CompletedMealsJson = "[]" };
                await db.InsertAsync(record);
            }
            return record;
        }

        public static async Task UpdateMealProgress(DietProgressModel progress)
        {
            Init();
            await db.UpdateAsync(progress);
        }

        // --- DEĞİŞTİ: Metodun tamamı yenilendi ---
        public static async Task<int> GetDailyMealProgress(int userId, int dietId, DateTime date)
        {
            Init();
            var diet = diets.FirstOrDefault(d => d.Id == dietId);
            if (diet == null || !diet.DailyMealPlans.Any()) return 0;

            // O günkü öğün planını al (şimdilik her zaman 1. gün)
            var currentDayMeals = diet.DailyMealPlans[0];

            // 1. O günkü toplam puanı (ağırlığı) hesapla
            double totalWeightUnits = 0;
            foreach (var mealKey in currentDayMeals.Keys)
            {
                // Ana öğünler 2 puan, ara öğünler 1 puan değerindedir.
                if (mealKey.Contains("Snack"))
                    totalWeightUnits += 1;
                else
                    totalWeightUnits += 2;
            }

            if (totalWeightUnits == 0) return 0;

            // 2. Kullanıcının tamamladığı öğünlerin kaydını al
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);
            var record = await db.Table<DietProgressModel>().Where(p => p.UserId == userId && p.DietId == dietId && p.Date >= startDate && p.Date < endDate).FirstOrDefaultAsync();

            if (record == null) return 0;

            // 3. Tamamlanan öğünlere göre kazanılan puanı hesapla
            double achievedWeightUnits = 0;
            var completedMeals = record.CompletedMeals; // Bu, HashSet<string> döndürür.
            if (completedMeals != null)
            {
                foreach (var completedMealKey in completedMeals)
                {
                    // Tamamlanan öğünün ana veya ara öğün olmasına göre puan ekle
                    if (completedMealKey.Contains("Snack"))
                        achievedWeightUnits += 1;
                    else
                        achievedWeightUnits += 2;
                }
            }

            // 4. Yüzdeyi hesapla ve tam sayıya yuvarla
            double progressPercentage = (achievedWeightUnits / totalWeightUnits) * 100.0;
            return (int)Math.Round(progressPercentage);
        }

        public static async Task<(double Calories, double Protein, double Fat, double Carbohydrates)> GetTodaysNutritionTotals(int userId, DateTime date)
        {
            Init();
            var user = await db.Table<UserModel>().Where(u => u.Id == userId).FirstOrDefaultAsync();
            if (user == null || !user.SelectedDietId.HasValue) return (0, 0, 0, 0);

            var startDate = date.Date;
            var endDate = startDate.AddDays(1);
            var progressRecord = await db.Table<DietProgressModel>().Where(p => p.UserId == userId && p.DietId == user.SelectedDietId.Value && p.Date >= startDate && p.Date < endDate).FirstOrDefaultAsync();
            if (progressRecord == null) return (0, 0, 0, 0);

            var diet = diets.FirstOrDefault(d => d.Id == user.SelectedDietId.Value);
            if (diet == null || !diet.DailyMealPlans.Any()) return (0, 0, 0, 0);

            var day1Meals = diet.DailyMealPlans[0];
            double totalCalories = 0, totalProtein = 0, totalFat = 0, totalCarbohydrates = 0;

            var completedMeals = progressRecord.CompletedMeals;
            foreach (var mealKey in completedMeals)
            {
                if (day1Meals.TryGetValue(mealKey, out var meal) && meal?.PrimaryFoodItems != null)
                {
                    totalCalories += meal.PrimaryFoodItems.Sum(f => f.Calories);
                    totalProtein += meal.PrimaryFoodItems.Sum(f => f.Protein);
                    totalFat += meal.PrimaryFoodItems.Sum(f => f.Fat);
                    totalCarbohydrates += meal.PrimaryFoodItems.Sum(f => f.Carbs);
                }
            }

            return (totalCalories, totalProtein, totalFat, totalCarbohydrates);
        }
        #endregion

        #region WaterIntake Operations
        public static async Task AddWaterIntake(int userId, DateTime date, double amountMl) { Init(); var startDate = date.Date; var endDate = startDate.AddDays(1); var existingRecord = await db.Table<WaterIntakeModel>().Where(w => w.UserId == userId && w.Date >= startDate && w.Date < endDate).FirstOrDefaultAsync(); if (existingRecord != null) { existingRecord.AmountMl += amountMl; await db.UpdateAsync(existingRecord); } else { await db.InsertAsync(new WaterIntakeModel { UserId = userId, Date = date.Date, AmountMl = amountMl }); } }
        public static async Task<double> GetDailyWaterIntake(int userId, DateTime date) { Init(); var startDate = date.Date; var endDate = startDate.AddDays(1); var records = await db.Table<WaterIntakeModel>().Where(w => w.UserId == userId && w.Date >= startDate && w.Date < endDate).ToListAsync(); return records.Sum(w => w.AmountMl); }
        #endregion

        #region TrainingProgress Operations
        public static async Task MarkTrainingDay(int userId, DateTime date, bool completed) { Init(); var record = await db.Table<TrainingProgressModel>().Where(p => p.UserId == userId && p.Date == date.Date).FirstOrDefaultAsync(); if (record != null) { record.IsCompleted = completed; await db.UpdateAsync(record); } else { await db.InsertAsync(new TrainingProgressModel { UserId = userId, Date = date.Date, IsCompleted = completed }); } }
        public static async Task<TrainingProgressModel> GetTrainingProgressForDay(int userId, DateTime date) { Init(); return await db.Table<TrainingProgressModel>().Where(p => p.UserId == userId && p.Date == date.Date).FirstOrDefaultAsync(); }
        public static async Task<int> GetTotalCompletedWorkouts(int userId, DateTime startDate) { Init(); return await db.Table<TrainingProgressModel>().Where(p => p.UserId == userId && p.Date >= startDate.Date && p.IsCompleted).CountAsync(); }
        #endregion
    }
}