using HealthBite.Models;
using System.Collections.Generic;

namespace HealthBite.Data
{
    public static class TrainingData
    {
        public static List<TrainingProgramModel> GetPredefinedTrainingPrograms()
        {
            return new List<TrainingProgramModel>
            {
                // --- PROGRAM 1: SPOR SALONU - BAŞLANGIÇ (TÜM VÜCUT) ---
                new TrainingProgramModel
                {
                    Id = 1,
                    Title = "Salona Yeni Başlayanlar İçin Temel",
                    Location = "Spor Salonunda",
                    Category = "Başlangıç",
                    Description = "Spor salonuna yeni başlayanlar için temel hareketleri öğreten ve tüm vücudu çalıştıran 3 günlük bir program.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 11,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Antrenman A", Exercises = new List<Exercise> {
                            new Exercise { Name = "Goblet Squat", Sets = "3", Reps = "10-12", RestPeriod = "60-90 sn" },
                            new Exercise { Name = "Push-up (Dizde veya Normal)", Sets = "3", Reps = "Maksimum", RestPeriod = "60 sn" },
                            new Exercise { Name = "Seated Cable Row", Sets = "3", Reps = "10-12", RestPeriod = "60 sn" },
                            new Exercise { Name = "Plank", Sets = "3", Reps = "30-60 saniye", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "3. Gün: Antrenman B", Exercises = new List<Exercise> {
                            new Exercise { Name = "Leg Press", Sets = "3", Reps = "12-15", RestPeriod = "60-90 sn" },
                            new Exercise { Name = "Lat Pulldown", Sets = "3", Reps = "10-12", RestPeriod = "60 sn" },
                            new Exercise { Name = "Dumbbell Overhead Press", Sets = "3", Reps = "10-12", RestPeriod = "60 sn" },
                            new Exercise { Name = "Leg Raises", Sets = "3", Reps = "15-20", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "4. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "5. Gün: Antrenman A (Tekrar)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Goblet Squat", Sets = "3", Reps = "10-12", RestPeriod = "60-90 sn" },
                            new Exercise { Name = "Push-up (Dizde veya Normal)", Sets = "3", Reps = "Maksimum", RestPeriod = "60 sn" },
                            new Exercise { Name = "Seated Cable Row", Sets = "3", Reps = "10-12", RestPeriod = "60 sn" },
                            new Exercise { Name = "Plank", Sets = "3", Reps = "30-60 saniye", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                // --- PROGRAM 2: EVDE - VÜCUT AĞIRLIĞI (BAŞLANGIÇ) ---
                new TrainingProgramModel
                {
                    Id = 2,
                    Title = "Evde Ekipmansız Başlangıç",
                    Location = "Evde",
                    Category = "Başlangıç",
                    Description = "Hiçbir ekipmana ihtiyaç duymadan, evde tüm vücudu çalıştırmak için tasarlanmış temel bir program.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 12,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Alt Vücut & Karın", Exercises = new List<Exercise> {
                            new Exercise { Name = "Bodyweight Squat", Sets = "3", Reps = "15-20", RestPeriod = "60 sn" },
                            new Exercise { Name = "Walking Lunges", Sets = "3", Reps = "10 (her bacak)", RestPeriod = "60 sn" },
                            new Exercise { Name = "Glute Bridge", Sets = "3", Reps = "20", RestPeriod = "45 sn" },
                            new Exercise { Name = "Crunches", Sets = "3", Reps = "20-25", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "3. Gün: Üst Vücut & Kardiyo", Exercises = new List<Exercise> {
                            new Exercise { Name = "Incline Push-up (Yükseltide)", Sets = "3", Reps = "10-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Pike Push-up", Sets = "3", Reps = "Maksimum", RestPeriod = "60 sn" },
                            new Exercise { Name = "Jumping Jacks", Sets = "4", Reps = "45 saniye", RestPeriod = "15 sn" },
                            new Exercise { Name = "Plank to Downward Dog", Sets = "3", Reps = "10-12", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "4. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "5. Gün: Tüm Vücut", Exercises = new List<Exercise> {
                            new Exercise { Name = "Bodyweight Squat", Sets = "3", Reps = "15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Incline Push-up (Yükseltide)", Sets = "3", Reps = "12", RestPeriod = "60 sn" },
                            new Exercise { Name = "Glute Bridge", Sets = "3", Reps = "20", RestPeriod = "45 sn" },
                            new Exercise { Name = "Plank", Sets = "3", Reps = "45 saniye", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                // --- PROGRAM 3: SPOR SALONU - PUSH/PULL/LEGS ---
                new TrainingProgramModel
                {
                    Id = 3,
                    Title = "Klasik Push/Pull/Legs",
                    Location = "Spor Salonunda",
                    Category = "Hipertrofi",
                    Description = "Kas kazanımı için en popüler metotlardan biri olan İtme/Çekme/Bacak bölünmüş antrenman programı.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 1,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: İtme (Göğüs/Omuz/Triceps)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Bench Press", Sets = "4", Reps = "8-12", RestPeriod = "90 sn" },
                            new Exercise { Name = "Seated Dumbbell Shoulder Press", Sets = "3", Reps = "10-12", RestPeriod = "75 sn" },
                            new Exercise { Name = "Incline Dumbbell Fly", Sets = "3", Reps = "12-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Triceps Pushdown", Sets = "3", Reps = "10-15", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Çekme (Sırt/Biceps)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Pull-up (Yardımlı/Normal)", Sets = "4", Reps = "Maksimum", RestPeriod = "90 sn" },
                            new Exercise { Name = "Barbell Row", Sets = "3", Reps = "8-12", RestPeriod = "75 sn" },
                            new Exercise { Name = "Face Pulls", Sets = "3", Reps = "15-20", RestPeriod = "60 sn" },
                            new Exercise { Name = "Dumbbell Curl", Sets = "3", Reps = "10-15", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "3. Gün: Bacak", Exercises = new List<Exercise> {
                            new Exercise { Name = "Barbell Squat", Sets = "4", Reps = "8-12", RestPeriod = "90 sn" },
                            new Exercise { Name = "Romanian Deadlift", Sets = "3", Reps = "10-12", RestPeriod = "75 sn" },
                            new Exercise { Name = "Leg Extension", Sets = "3", Reps = "15-20", RestPeriod = "60 sn" },
                            new Exercise { Name = "Calf Raises", Sets = "4", Reps = "15-20", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "4. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "5. Gün: İtme (Tekrar)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Dumbbell Bench Press", Sets = "4", Reps = "8-12", RestPeriod = "90 sn" },
                            new Exercise { Name = "Arnold Press", Sets = "3", Reps = "10-12", RestPeriod = "75 sn" },
                            new Exercise { Name = "Cable Crossover", Sets = "3", Reps = "12-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Overhead Triceps Extension", Sets = "3", Reps = "10-15", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Çekme (Tekrar)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Lat Pulldown", Sets = "4", Reps = "10-12", RestPeriod = "90 sn" },
                            new Exercise { Name = "T-Bar Row", Sets = "3", Reps = "8-12", RestPeriod = "75 sn" },
                            new Exercise { Name = "Reverse Pec-Deck", Sets = "3", Reps = "15-20", RestPeriod = "60 sn" },
                            new Exercise { Name = "Hammer Curl", Sets = "3", Reps = "10-15", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                // ... Diğer programlar ...
                new TrainingProgramModel
                {
                    Id = 4,
                    Title = "Evde Yağ Yakıcı HIIT & Karın",
                    Location = "Evde",
                    Category = "Kardiyo",
                    Description = "Yüksek yoğunluklu interval antrenman (HIIT) ile yağ yakımını hızlandıran ve karın kaslarını hedefleyen program.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 10,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: HIIT & Karın A", Exercises = new List<Exercise> {
                            new Exercise { Name = "Burpees", Sets = "4", Reps = "40 sn çalışma", RestPeriod = "20 sn dinlenme" },
                            new Exercise { Name = "Mountain Climbers", Sets = "4", Reps = "40 sn çalışma", RestPeriod = "20 sn dinlenme" },
                            new Exercise { Name = "Russian Twist", Sets = "3", Reps = "45 sn", RestPeriod = "15 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Aktif Dinlenme (Yürüyüş)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Tempolu Yürüyüş", Sets = "1", Reps = "30-45 dakika", RestPeriod = "Yok" }
                        }},
                        new WorkoutDay { DayName = "3. Gün: HIIT & Karın B", Exercises = new List<Exercise> {
                            new Exercise { Name = "Squat Jumps", Sets = "4", Reps = "40 sn çalışma", RestPeriod = "20 sn dinlenme" },
                            new Exercise { Name = "High Knees", Sets = "4", Reps = "40 sn çalışma", RestPeriod = "20 sn dinlenme" },
                            new Exercise { Name = "Plank Jacks", Sets = "3", Reps = "45 sn", RestPeriod = "15 sn" },
                        }},
                        new WorkoutDay { DayName = "4. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "5. Gün: HIIT & Karın A (Tekrar)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Burpees", Sets = "4", Reps = "40 sn çalışma", RestPeriod = "20 sn dinlenme" },
                            new Exercise { Name = "Mountain Climbers", Sets = "4", Reps = "40 sn çalışma", RestPeriod = "20 sn dinlenme" },
                            new Exercise { Name = "Russian Twist", Sets = "3", Reps = "45 sn", RestPeriod = "15 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                new TrainingProgramModel
                {
                    Id = 5,
                    Title = "Orta Seviye Üst/Alt Vücut",
                    Location = "Spor Salonunda",
                    Category = "Güç",
                    Description = "Hem güç hem de kas kazanımı için dengeli bir ilerleme sağlayan 4 günlük popüler bir antrenman programı.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 14,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Üst Vücut Güç", Exercises = new List<Exercise> {
                            new Exercise { Name = "Incline Bench Press", Sets = "4", Reps = "6-10", RestPeriod = "90 sn" },
                            new Exercise { Name = "Weighted Chin-up", Sets = "4", Reps = "6-10", RestPeriod = "90 sn" },
                            new Exercise { Name = "Seated Cable Row", Sets = "3", Reps = "8-12", RestPeriod = "75 sn" },
                            new Exercise { Name = "Lateral Raises", Sets = "3", Reps = "12-15", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Alt Vücut Güç", Exercises = new List<Exercise> {
                            new Exercise { Name = "Front Squat", Sets = "4", Reps = "6-10", RestPeriod = "90 sn" },
                            new Exercise { Name = "Glute Ham Raise", Sets = "3", Reps = "8-12", RestPeriod = "75 sn" },
                            new Exercise { Name = "Bulgarian Split Squat", Sets = "3", Reps = "8-12 (her bacak)", RestPeriod = "75 sn" },
                        }},
                        new WorkoutDay { DayName = "3. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "4. Gün: Üst Vücut Hacim", Exercises = new List<Exercise> {
                            new Exercise { Name = "Flat Dumbbell Press", Sets = "4", Reps = "10-15", RestPeriod = "75 sn" },
                            new Exercise { Name = "Lat Pulldown", Sets = "4", Reps = "10-15", RestPeriod = "75 sn" },
                            new Exercise { Name = "Dumbbell Curl", Sets = "3", Reps = "12-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Skullcrushers", Sets = "3", Reps = "12-15", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "5. Gün: Alt Vücut Hacim", Exercises = new List<Exercise> {
                            new Exercise { Name = "Leg Press", Sets = "4", Reps = "15-20", RestPeriod = "75 sn" },
                            new Exercise { Name = "Leg Extension", Sets = "3", Reps = "15-20", RestPeriod = "60 sn" },
                            new Exercise { Name = "Seated Leg Curl", Sets = "3", Reps = "15-20", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                new TrainingProgramModel
                {
                    Id = 6,
                    Title = "Evde Sadece Dumbbell",
                    Location = "Evde",
                    Category = "Orta Seviye",
                    Description = "Sadece bir çift ayarlanabilir dumbbell ile evde tüm vücut kaslarını hedef alan etkili bir program.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 13,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Antrenman A", Exercises = new List<Exercise> {
                            new Exercise { Name = "Dumbbell Goblet Squat", Sets = "4", Reps = "10-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Dumbbell Floor Press", Sets = "3", Reps = "10-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Single Arm Dumbbell Row", Sets = "3", Reps = "10-12 (her kol)", RestPeriod = "60 sn" },
                            new Exercise { Name = "Dumbbell Bicep Curls", Sets = "3", Reps = "12-15", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "3. Gün: Antrenman B", Exercises = new List<Exercise> {
                            new Exercise { Name = "Dumbbell Lunges", Sets = "3", Reps = "10-12 (her bacak)", RestPeriod = "60 sn" },
                            new Exercise { Name = "Dumbbell Overhead Press", Sets = "3", Reps = "10-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Dumbbell Bent Over Row", Sets = "3", Reps = "10-12", RestPeriod = "60 sn" },
                            new Exercise { Name = "Dumbbell Tricep Extension", Sets = "3", Reps = "12-15", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "4. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "5. Gün: Antrenman A (Tekrar)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Dumbbell Goblet Squat", Sets = "4", Reps = "10-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Dumbbell Floor Press", Sets = "3", Reps = "10-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Single Arm Dumbbell Row", Sets = "3", Reps = "10-12 (her kol)", RestPeriod = "60 sn" },
                            new Exercise { Name = "Dumbbell Bicep Curls", Sets = "3", Reps = "12-15", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                new TrainingProgramModel
                {
                    Id = 7,
                    Title = "Kadınlar İçin Glute Odaklı Program",
                    Location = "Spor Salonunda",
                    Category = "Hipertrofi",
                    Description = "Öncelikli olarak kalça ve bacak kaslarını şekillendirmeyi hedefleyen, üst vücudu da ihmal etmeyen program.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 2,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Ağır Glute & Hamstring", Exercises = new List<Exercise> {
                            new Exercise { Name = "Barbell Hip Thrust", Sets = "4", Reps = "8-12", RestPeriod = "90 sn" },
                            new Exercise { Name = "Romanian Deadlift", Sets = "3", Reps = "10-12", RestPeriod = "75 sn" },
                            new Exercise { Name = "Cable Kickback", Sets = "3", Reps = "15-20 (her bacak)", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Üst Vücut & Karın", Exercises = new List<Exercise> {
                            new Exercise { Name = "Lat Pulldown", Sets = "3", Reps = "12-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Dumbbell Bench Press", Sets = "3", Reps = "12-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Lateral Raises", Sets = "3", Reps = "15-20", RestPeriod = "45 sn" },
                            new Exercise { Name = "Hanging Knee Raises", Sets = "3", Reps = "Maksimum", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "3. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "4. Gün: Hafif Glute & Quadriceps", Exercises = new List<Exercise> {
                            new Exercise { Name = "Bulgarian Split Squat", Sets = "3", Reps = "12-15 (her bacak)", RestPeriod = "75 sn" },
                            new Exercise { Name = "Leg Press (Yüksek & Geniş Ayak)", Sets = "4", Reps = "15-20", RestPeriod = "75 sn" },
                            new Exercise { Name = "Abduction Machine", Sets = "3", Reps = "20-25", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "5. Gün: Üst Vücut & Kardiyo", Exercises = new List<Exercise> {
                            new Exercise { Name = "Assisted Pull-up", Sets = "3", Reps = "10-12", RestPeriod = "60 sn" },
                            new Exercise { Name = "Push-ups", Sets = "3", Reps = "Maksimum", RestPeriod = "60 sn" },
                            new Exercise { Name = "Plank", Sets = "3", Reps = "1 dakika", RestPeriod = "45 sn" },
                            new Exercise { Name = "Koşu Bandı (Interval)", Sets = "1", Reps = "15 dakika", RestPeriod = "Yok" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                new TrainingProgramModel
                {
                    Id = 8,
                    Title = "Powerlifting Temel Programı",
                    Location = "Spor Salonunda",
                    Category = "İleri Seviye",
                    Description = "Squat, Bench Press ve Deadlift odaklı, maksimal gücü artırmaya yönelik bir powerlifting programı.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 3,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Ağır Squat & Aksesuar", Exercises = new List<Exercise> {
                            new Exercise { Name = "Barbell Squat", Sets = "5", Reps = "5", RestPeriod = "3-5 dk" },
                            new Exercise { Name = "Paused Squat", Sets = "3", Reps = "3", RestPeriod = "2-3 dk" },
                            new Exercise { Name = "Leg Press", Sets = "3", Reps = "8-10", RestPeriod = "90 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Ağır Bench Press & Aksesuar", Exercises = new List<Exercise> {
                            new Exercise { Name = "Bench Press", Sets = "5", Reps = "5", RestPeriod = "3-5 dk" },
                            new Exercise { Name = "Close Grip Bench Press", Sets = "3", Reps = "6-8", RestPeriod = "2 dk" },
                            new Exercise { Name = "Dumbbell Overhead Press", Sets = "3", Reps = "8-10", RestPeriod = "90 sn" },
                        }},
                        new WorkoutDay { DayName = "3. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "4. Gün: Ağır Deadlift & Aksesuar", Exercises = new List<Exercise> {
                            new Exercise { Name = "Conventional Deadlift", Sets = "5", Reps = "3-5", RestPeriod = "3-5 dk" },
                            new Exercise { Name = "Barbell Row", Sets = "4", Reps = "6-8", RestPeriod = "2 dk" },
                            new Exercise { Name = "Lat Pulldown", Sets = "3", Reps = "8-10", RestPeriod = "90 sn" },
                        }},
                        new WorkoutDay { DayName = "5. Gün: Aksesuar & Hafif Bench", Exercises = new List<Exercise> {
                            new Exercise { Name = "Bench Press (Hafif)", Sets = "3", Reps = "8-10", RestPeriod = "90 sn" },
                            new Exercise { Name = "Pull-ups", Sets = "3", Reps = "Maksimum", RestPeriod = "90 sn" },
                            new Exercise { Name = "Bicep Curls & Tricep Extensions (Superset)", Sets = "3", Reps = "10-12", RestPeriod = "75 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                new TrainingProgramModel
                {
                    Id = 9,
                    Title = "Direnç Bandı ile Ev Antrenmanı",
                    Location = "Evde",
                    Category = "Orta Seviye",
                    Description = "Sadece direnç bantları kullanarak kasları çalıştırmayı ve sıkılaşmayı hedefleyen pratik bir program.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 12,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Tüm Vücut A", Exercises = new List<Exercise> {
                            new Exercise { Name = "Banded Squats", Sets = "3", Reps = "15-20", RestPeriod = "60 sn" },
                            new Exercise { Name = "Banded Push-ups", Sets = "3", Reps = "Maksimum", RestPeriod = "60 sn" },
                            new Exercise { Name = "Banded Rows", Sets = "3", Reps = "15-20", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "3. Gün: Tüm Vücut B", Exercises = new List<Exercise> {
                            new Exercise { Name = "Banded Glute Bridges", Sets = "3", Reps = "20-25", RestPeriod = "45 sn" },
                            new Exercise { Name = "Banded Overhead Press", Sets = "3", Reps = "15-20", RestPeriod = "60 sn" },
                            new Exercise { Name = "Banded Bicep Curls", Sets = "3", Reps = "15-20", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "4. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "5. Gün: Tüm Vücut A (Tekrar)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Banded Squats", Sets = "3", Reps = "15-20", RestPeriod = "60 sn" },
                            new Exercise { Name = "Banded Push-ups", Sets = "3", Reps = "Maksimum", RestPeriod = "60 sn" },
                            new Exercise { Name = "Banded Rows", Sets = "3", Reps = "15-20", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                new TrainingProgramModel
                {
                    Id = 10,
                    Title = "Fonksiyonel Fitness Başlangıç",
                    Location = "Spor Salonunda",
                    Category = "Fonksiyonel",
                    Description = "Günlük yaşam gücünü ve genel kondisyonu artırmak için tasarlanmış fonksiyonel hareketler içeren program.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 14,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: WOD A", Exercises = new List<Exercise> {
                            new Exercise { Name = "Kettlebell Swings", Sets = "5", Reps = "20", RestPeriod = "60 sn" },
                            new Exercise { Name = "Box Jumps", Sets = "5", Reps = "10", RestPeriod = "60 sn" },
                            new Exercise { Name = "Farmer's Walk", Sets = "3", Reps = "30 metre", RestPeriod = "90 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "3. Gün: WOD B", Exercises = new List<Exercise> {
                            new Exercise { Name = "Wall Balls", Sets = "4", Reps = "15", RestPeriod = "75 sn" },
                            new Exercise { Name = "Burpee Over Bar", Sets = "4", Reps = "10", RestPeriod = "75 sn" },
                            new Exercise { Name = "Toes-to-Bar", Sets = "4", Reps = "Maksimum", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "4. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "5. Gün: WOD C (AMRAP)", Exercises = new List<Exercise> {
                            new Exercise { Name = "15 Dakika AMRAP", Sets = "1", Reps = "Mümkün olduğunca çok tur", RestPeriod = "Tur içinde yok" },
                            new Exercise { Name = "8 x Push Press", Sets = "-", Reps = "-", RestPeriod = "-" },
                            new Exercise { Name = "10 x Kettlebell Goblet Squat", Sets = "-", Reps = "-", RestPeriod = "-" },
                            new Exercise { Name = "12 x Calorie Row", Sets = "-", Reps = "-", RestPeriod = "-" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                new TrainingProgramModel
                {
                    Id = 11,
                    Title = "Park & Bahçe (Kalisteni & Koşu)",
                    Location = "Dışarıda",
                    Category = "Orta Seviye",
                    Description = "Parklardaki aletleri kullanarak vücut ağırlığı antrenmanı ve koşuyu birleştiren bir program.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 13,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Güç A", Exercises = new List<Exercise> {
                            new Exercise { Name = "Barfiks (Geniş Tutuş)", Sets = "4", Reps = "Maksimum", RestPeriod = "90 sn" },
                            new Exercise { Name = "Dips (Paralel Bar)", Sets = "4", Reps = "Maksimum", RestPeriod = "90 sn" },
                            new Exercise { Name = "Pistol Squat (Destekli)", Sets = "3", Reps = "5-8 (her bacak)", RestPeriod = "75 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Kardiyo (Interval Koşu)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Interval Koşu", Sets = "1", Reps = "5dk ısınma, 8x(1dk hızlı, 2dk yavaş), 5dk soğuma", RestPeriod = "Yok" }
                        }},
                        new WorkoutDay { DayName = "3. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "4. Gün: Güç B", Exercises = new List<Exercise> {
                            new Exercise { Name = "Chin-up (Dar Tutuş)", Sets = "4", Reps = "Maksimum", RestPeriod = "90 sn" },
                            new Exercise { Name = "Push-ups", Sets = "4", Reps = "Maksimum", RestPeriod = "90 sn" },
                            new Exercise { Name = "Hanging Leg Raises", Sets = "3", Reps = "10-15", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "5. Gün: Kardiyo (Uzun Mesafe Koşu)", Exercises = new List<Exercise> {
                             new Exercise { Name = "Orta Tempo Koşu", Sets = "1", Reps = "30-45 dakika", RestPeriod = "Yok" }
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                new TrainingProgramModel
                {
                    Id = 12,
                    Title = "Patlayıcı Güç ve Atletik Performans",
                    Location = "Spor Salonunda",
                    Category = "İleri Seviye",
                    Description = "Hız ve patlayıcı kuvveti artırmak için Pliometrik ve Olimpik kaldırış temelli hareketler içeren program.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 4,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Patlayıcı Bacak", Exercises = new List<Exercise> {
                            new Exercise { Name = "Hang Clean", Sets = "5", Reps = "3", RestPeriod = "2 dk" },
                            new Exercise { Name = "Box Jump (Yüksek)", Sets = "5", Reps = "5", RestPeriod = "90 sn" },
                            new Exercise { Name = "Broad Jump", Sets = "3", Reps = "5", RestPeriod = "90 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "3. Gün: Patlayıcı Üst Vücut", Exercises = new List<Exercise> {
                            new Exercise { Name = "Push Press", Sets = "5", Reps = "5", RestPeriod = "2 dk" },
                            new Exercise { Name = "Plyometric Push-up", Sets = "5", Reps = "8-10", RestPeriod = "90 sn" },
                            new Exercise { Name = "Medicine Ball Slams", Sets = "4", Reps = "10", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "4. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "5. Gün: Tüm Vücut Kondisyon", Exercises = new List<Exercise> {
                            new Exercise { Name = "Kettlebell Swing", Sets = "10", Reps = "10", RestPeriod = "Her dakika başı (EMOM)" },
                            new Exercise { Name = "Burpees", Sets = "5", Reps = "10", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                new TrainingProgramModel
                {
                    Id = 13,
                    Title = "Evde Yoga ve Esneklik",
                    Location = "Evde",
                    Category = "Sağlık",
                    Description = "Vücut farkındalığını, esnekliği ve dengeyi artırmak için tasarlanmış temel yoga pozlarını içeren program.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 11,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Vinyasa Akışı", Exercises = new List<Exercise> {
                            new Exercise { Name = "Güneşe Selam Serisi", Sets = "5", Reps = "Tur", RestPeriod = "30 sn" },
                            new Exercise { Name = "Savaşçı 1-2-3 Pozları", Sets = "3", Reps = "30 sn (her poz)", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "3. Gün: Derin Esneme (Yin Yoga)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Kelebek Pozu", Sets = "1", Reps = "3-5 dakika", RestPeriod = "60 sn" },
                            new Exercise { Name = "Uyuyan Kuğu Pozu", Sets = "1", Reps = "3-5 dakika (her bacak)", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "4. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "5. Gün: Güç ve Denge Pozları", Exercises = new List<Exercise> {
                            new Exercise { Name = "Ağaç Pozu", Sets = "3", Reps = "30-60 sn (her bacak)", RestPeriod = "45 sn" },
                            new Exercise { Name = "Sandalye Pozu", Sets = "3", Reps = "45-60 sn", RestPeriod = "45 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                new TrainingProgramModel
                {
                    Id = 14,
                    Title = "Estetik Vücut (V-Taper)",
                    Location = "Spor Salonunda",
                    Category = "Hipertrofi",
                    Description = "Geniş omuzlar ve sırt, ince bir bel görünümü hedefleyen, estetik odaklı V-şekli antrenman programı.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 5,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Omuz & Karın", Exercises = new List<Exercise> {
                            new Exercise { Name = "Dumbbell Lateral Raises", Sets = "5", Reps = "12-20", RestPeriod = "60 sn" },
                            new Exercise { Name = "Seated Overhead Press", Sets = "4", Reps = "8-12", RestPeriod = "75 sn" },
                            new Exercise { Name = "Hanging Windshield Wipers", Sets = "3", Reps = "Maksimum", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Sırt Genişliği", Exercises = new List<Exercise> {
                            new Exercise { Name = "Wide Grip Pull-ups", Sets = "5", Reps = "Maksimum", RestPeriod = "90 sn" },
                            new Exercise { Name = "Wide Grip Lat Pulldown", Sets = "4", Reps = "10-15", RestPeriod = "75 sn" },
                            new Exercise { Name = "Single Arm Dumbbell Row", Sets = "3", Reps = "8-12", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "3. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "4. Gün: Göğüs & Kollar", Exercises = new List<Exercise> {
                            new Exercise { Name = "Incline Bench Press", Sets = "4", Reps = "8-12", RestPeriod = "75 sn" },
                            new Exercise { Name = "Cable Fly", Sets = "3", Reps = "12-15", RestPeriod = "60 sn" },
                            new Exercise { Name = "Preacher Curl", Sets = "3", Reps = "10-12", RestPeriod = "60 sn" },
                            new Exercise { Name = "Dips", Sets = "3", Reps = "Maksimum", RestPeriod = "75 sn" },
                        }},
                        new WorkoutDay { DayName = "5. Gün: Bacak", Exercises = new List<Exercise> {
                            new Exercise { Name = "Hack Squat", Sets = "4", Reps = "10-15", RestPeriod = "75 sn" },
                            new Exercise { Name = "Leg Press", Sets = "4", Reps = "15-20", RestPeriod = "75 sn" },
                            new Exercise { Name = "Leg Curls", Sets = "3", Reps = "12-15", RestPeriod = "60 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                },
                new TrainingProgramModel
                {
                    Id = 15,
                    Title = "Hibrit Program (2 Gün Salon, 2 Gün Ev)",
                    Location = "Hibrit",
                    Category = "Orta Seviye",
                    Description = "Zamanı kısıtlı olanlar için 2 gün ağır salon antrenmanı ile 2 gün hafif ev antrenmanını birleştiren program.",
                    DurationInWeeks = 4,
                    RecommendedDietId = 15,
                    WeeklySchedule = new List<WorkoutDay>
                    {
                        new WorkoutDay { DayName = "1. Gün: Salon (Ağır Bacak)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Barbell Squat", Sets = "4", Reps = "6-10", RestPeriod = "90 sn" },
                            new Exercise { Name = "Romanian Deadlift", Sets = "3", Reps = "8-12", RestPeriod = "75 sn" },
                            new Exercise { Name = "Leg Press", Sets = "3", Reps = "10-15", RestPeriod = "75 sn" },
                        }},
                        new WorkoutDay { DayName = "2. Gün: Ev (Üst Vücut Vücut Ağırlığı)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Push-ups", Sets = "4", Reps = "Maksimum", RestPeriod = "60 sn" },
                            new Exercise { Name = "Inverted Row (Masa Altı)", Sets = "4", Reps = "Maksimum", RestPeriod = "60 sn" },
                            new Exercise { Name = "Pike Push-ups", Sets = "3", Reps = "Maksimum", RestPeriod = "75 sn" },
                        }},
                        new WorkoutDay { DayName = "3. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "4. Gün: Salon (Ağır Üst Vücut)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Bench Press", Sets = "4", Reps = "6-10", RestPeriod = "90 sn" },
                            new Exercise { Name = "Barbell Row", Sets = "4", Reps = "6-10", RestPeriod = "90 sn" },
                            new Exercise { Name = "Overhead Press", Sets = "3", Reps = "8-12", RestPeriod = "75 sn" },
                        }},
                        new WorkoutDay { DayName = "5. Gün: Ev (Kardiyo & Karın)", Exercises = new List<Exercise> {
                            new Exercise { Name = "Jumping Jacks", Sets = "3", Reps = "60 sn", RestPeriod = "30 sn" },
                            new Exercise { Name = "Burpees", Sets = "3", Reps = "45 sn", RestPeriod = "30 sn" },
                            new Exercise { Name = "Plank", Sets = "3", Reps = "60 sn", RestPeriod = "30 sn" },
                        }},
                        new WorkoutDay { DayName = "6. Gün: Dinlenme" },
                        new WorkoutDay { DayName = "7. Gün: Dinlenme" },
                    }
                }
            };
        }
    }
}