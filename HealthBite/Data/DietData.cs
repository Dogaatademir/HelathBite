// Data/DietData.cs
using HealthBite.Models;
using System.Collections.Generic;

namespace HealthBite.Data
{
    public static class DietData
    {
        public static List<DietModel> GetPredefinedDiets()
        {
            return new List<DietModel>
            {
                // ---- Kategori: Kilo Alma ----
                new DietModel {
                    Id = 1, Title = "Kas Yapıcı Güç Diyeti", Goal = "Kilo Alma", Description = "Protein ağırlıklı kas gelişimini destekleyen diyet.", Calories = 2500,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            { "Breakfast", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Yulaf Ezmesi", Portion = "1 kase (50g)", Calories = 190, Protein = 7, Carbs = 33, Fat = 4 }, new FoodDetailModel { Name = "Protein Tozu", Portion = "1 ölçek", Calories = 120, Protein = 24, Carbs = 3, Fat = 1 }, new FoodDetailModel { Name = "Muz", Portion = "1 adet orta", Calories = 105, Protein = 1, Carbs = 27, Fat = 0 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Tam Buğday Ekmeği", Portion = "2 dilim", Calories = 160, Protein = 8, Carbs = 30, Fat = 2 }, new FoodDetailModel { Name = "Yumurta (Haşlanmış)", Portion = "3 adet", Calories = 234, Protein = 18, Carbs = 2, Fat = 15 }}
                            }},
                            { "Lunch", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Tavuk Göğsü (Izgara)", Portion = "200g", Calories = 330, Protein = 62, Carbs = 0, Fat = 7 }, new FoodDetailModel { Name = "Esmer Pirinç", Portion = "150g (pişmiş)", Calories = 170, Protein = 4, Carbs = 35, Fat = 2 }, new FoodDetailModel { Name = "Brokoli (Haşlanmış)", Portion = "1 kase", Calories = 55, Protein = 4, Carbs = 11, Fat = 1 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Kırmızı Mercimek Yemeği", Portion = "1 büyük kase", Calories = 300, Protein = 20, Carbs = 45, Fat = 5 }, new FoodDetailModel { Name = "Bulgur Pilavı", Portion = "1 tabak", Calories = 200, Protein = 6, Carbs = 40, Fat = 2 }}
                            }},
                            { "Snack1", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Sade Yoğurt", Portion = "1 kase", Calories = 150, Protein = 12, Carbs = 10, Fat = 7 }, new FoodDetailModel { Name = "Ceviz", Portion = "1 avuç", Calories = 185, Protein = 4, Carbs = 4, Fat = 18 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Süzme Peynir", Portion = "100g", Calories = 100, Protein = 12, Carbs = 5, Fat = 4 }, new FoodDetailModel { Name = "Badem", Portion = "1 avuç", Calories = 160, Protein = 6, Carbs = 6, Fat = 14 }}
                            }},
                            { "Dinner", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Somon (Fırında)", Portion = "150g", Calories = 310, Protein = 30, Carbs = 0, Fat = 20 }, new FoodDetailModel { Name = "Tatlı Patates (Fırında)", Portion = "1 adet orta", Calories = 100, Protein = 2, Carbs = 24, Fat = 0 }, new FoodDetailModel { Name = "Yeşil Salata (Zeytinyağlı)", Portion = "Büyük kase", Calories = 150, Protein = 3, Carbs = 10, Fat = 12 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Hindi Füme", Portion = "150g", Calories = 180, Protein = 30, Carbs = 2, Fat = 6 }, new FoodDetailModel { Name = "Kinoa Salatası", Portion = "1 kase", Calories = 220, Protein = 8, Carbs = 35, Fat = 5 }}
                            }}
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                            { "Breakfast", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Menemen (3 yumurtalı, peynirli)", Portion = "1 büyük porsiyon", Calories = 400, Protein = 25, Carbs = 15, Fat = 28 },
                                    new FoodDetailModel { Name = "Tam buğday ekmeği", Portion = "2 dilim", Calories = 160, Protein = 8, Carbs = 30, Fat = 2 }
                                },
                                AlternativeFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Lor Peyniri (200g)", Portion = "1 kase", Calories = 200, Protein = 24, Carbs = 10, Fat = 8 },
                                    new FoodDetailModel { Name = "Zeytin, ceviz ve domates", Portion = "1 porsiyon", Calories = 250, Protein = 6, Carbs = 10, Fat = 22 }
                                }
                            }},
                            { "Lunch", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Dana Biftek (Izgara)", Portion = "180g", Calories = 400, Protein = 48, Carbs = 0, Fat = 22 },
                                    new FoodDetailModel { Name = "Patates Püresi (sütlü)", Portion = "1 kase", Calories = 200, Protein = 5, Carbs = 35, Fat = 4 },
                                    new FoodDetailModel { Name = "Mevsim Salata", Portion = "1 kase", Calories = 100, Protein = 3, Carbs = 12, Fat = 5 }
                                },
                                AlternativeFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Kuzu Pirzola (Fırında)", Portion = "200g", Calories = 500, Protein = 45, Carbs = 2, Fat = 35 },
                                    new FoodDetailModel { Name = "Nohutlu Pilav", Portion = "1 tabak", Calories = 350, Protein = 12, Carbs = 60, Fat = 8 }
                                }
                            }},
                             { "Snack1", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Protein Shake (Süt ve Muzlu)", Portion = "1 büyük bardak", Calories = 350, Protein = 30, Carbs = 45, Fat = 5 }
                                },
                                AlternativeFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Fıstık Ezmeli Elma Dilimleri", Portion = "1 elma, 2 kaşık ezme", Calories = 300, Protein = 9, Carbs = 30, Fat = 18 }
                                }
                            }},
                            { "Dinner", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Izgara Tavuk But", Portion = "2 adet", Calories = 400, Protein = 45, Carbs = 5, Fat = 20 },
                                    new FoodDetailModel { Name = "Bulgur Pilavı", Portion = "1 tabak", Calories = 200, Protein = 6, Carbs = 40, Fat = 2 }
                                },
                                AlternativeFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Ton Balığı (kendi yağında)", Portion = "1 büyük konserve", Calories = 300, Protein = 40, Carbs = 0, Fat = 15 },
                                    new FoodDetailModel { Name = "Haşlanmış Yeşil Fasulye", Portion = "1 tabak", Calories = 100, Protein = 5, Carbs = 20, Fat = 1 }
                                }
                            }}
                        }
                    }
                },
                new DietModel {
                    Id = 2, Title = "Hacim Kazandıran Plan", Goal = "Kilo Alma", Description = "Yüksek kalori ve karbonhidrat içerikli plan.", Calories = 3000,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            { "Breakfast", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Tam Tahıllı Ekmek", Portion = "2 dilim", Calories = 180, Protein = 8, Carbs = 34, Fat = 2 }, new FoodDetailModel { Name = "Fıstık Ezmesi", Portion = "2 yemek kaşığı", Calories = 190, Protein = 8, Carbs = 7, Fat = 16 }, new FoodDetailModel { Name = "Tam Yağlı Süt", Portion = "1 bardak", Calories = 150, Protein = 8, Carbs = 12, Fat = 8 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Granola (Ballı)", Portion = "1 kase", Calories = 400, Protein = 10, Carbs = 60, Fat = 15 }, new FoodDetailModel { Name = "Meyveli Yoğurt", Portion = "1 büyük kase", Calories = 250, Protein = 12, Carbs = 40, Fat = 5 }}
                            }},
                            { "Lunch", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Kırmızı Et (Biftek)", Portion = "200g", Calories = 450, Protein = 50, Carbs = 0, Fat = 28 }, new FoodDetailModel { Name = "Makarna (Tam Buğday)", Portion = "200g (pişmiş)", Calories = 300, Protein = 12, Carbs = 60, Fat = 2 }, new FoodDetailModel { Name = "Karışık Sebzeler (Sote)", Portion = "1 kase", Calories = 100, Protein = 3, Carbs = 15, Fat = 4 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Tavuk But (Fırında)", Portion = "2 adet", Calories = 400, Protein = 45, Carbs = 5, Fat = 20 }, new FoodDetailModel { Name = "Patates Püresi", Portion = "1 büyük tabak", Calories = 250, Protein = 5, Carbs = 45, Fat = 5 }}
                            }},
                            { "Snack1", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Avokado Tost", Portion = "1 dilim ekmek, yarım avokado", Calories = 250, Protein = 6, Carbs = 22, Fat = 16 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Protein Bar", Portion = "1 adet", Calories = 220, Protein = 20, Carbs = 25, Fat = 8 }}
                            }},
                            { "Dinner", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Tavuk But (Haşlama)", Portion = "250g", Calories = 380, Protein = 45, Carbs = 0, Fat = 20 }, new FoodDetailModel { Name = "Pirinç Pilavı", Portion = "200g", Calories = 260, Protein = 5, Carbs = 58, Fat = 1 }, new FoodDetailModel { Name = "Yoğurt", Portion = "1 kase", Calories = 120, Protein = 10, Carbs = 15, Fat = 3 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Balık (Levrek Izgara)", Portion = "200g", Calories = 300, Protein = 40, Carbs = 0, Fat = 15 }, new FoodDetailModel { Name = "Nohutlu Pilav", Portion = "1 tabak", Calories = 350, Protein = 12, Carbs = 60, Fat = 8 }}
                            }}
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                            { "Breakfast", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Pankek (akçaağaç şurubu ile)", Portion = "3 adet", Calories = 450, Protein = 10, Carbs = 80, Fat = 10 },
                                    new FoodDetailModel { Name = "Kırmızı Meyveler", Portion = "1 kase", Calories = 80, Protein = 1, Carbs = 18, Fat = 0 }
                                },
                                AlternativeFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Peynirli Poğaça", Portion = "2 adet", Calories = 500, Protein = 15, Carbs = 50, Fat = 25 }
                                }
                            }},
                            { "Lunch", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Lazanya (Kıymalı)", Portion = "1 büyük dilim", Calories = 600, Protein = 35, Carbs = 50, Fat = 30 },
                                    new FoodDetailModel { Name = "Yeşil Salata", Portion = "1 kase", Calories = 50, Protein = 2, Carbs = 8, Fat = 1 }
                                },
                                AlternativeFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Tavuklu Mantarlı Makarna (kremalı)", Portion = "1 büyük tabak", Calories = 650, Protein = 40, Carbs = 60, Fat = 28 }
                                }
                            }},
                            { "Snack1", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Kuru Meyve ve Kuruyemiş Karışımı", Portion = "1 büyük avuç", Calories = 300, Protein = 8, Carbs = 35, Fat = 16 }
                                },
                                AlternativeFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Tahin Pekmez ve Ekmek", Portion = "2 dilim", Calories = 400, Protein = 10, Carbs = 50, Fat = 18 }
                                }
                            }},
                            { "Dinner", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "İskender Kebap", Portion = "1 porsiyon", Calories = 750, Protein = 40, Carbs = 60, Fat = 40 },
                                    new FoodDetailModel { Name = "Ayran", Portion = "1 bardak", Calories = 80, Protein = 5, Carbs = 7, Fat = 4 }
                                },
                                AlternativeFoodItems = new List<FoodDetailModel> {
                                    new FoodDetailModel { Name = "Pizza (Karışık)", Portion = "2 büyük dilim", Calories = 700, Protein = 30, Carbs = 80, Fat = 30 }
                                }
                            }}
                        }
                    }
                },
                
                // ... DİĞER TÜM DİYETLER DE AYNI ŞEKİLDE GÜNCELLENMİŞTİR ...
                // Aşağısı projenize kopyalanmaya hazırdır.
                
                new DietModel {
                    Id = 3, Title = "Hardgainer Beslenme Programı", Goal = "Kilo Alma", Description = "Zor kilo alanlar için özel beslenme.", Calories = 3200,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yulaf (fıstık ezmeli)", Portion="1.5 kase", Calories=450, Protein=20, Carbs=70, Fat=12}, new FoodDetailModel { Name="Tam Yağlı Süt", Portion="1.5 bardak", Calories=225, Protein=12, Carbs=18, Fat=12}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Muzlu Protein Shake", Portion="2 bardak", Calories=500, Protein=40, Carbs=60, Fat=10}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Kuzu Pirzola", Portion="250g", Calories=600, Protein=50, Carbs=5, Fat=40}, new FoodDetailModel { Name="Bulgur Pilavı", Portion="1 tabak", Calories=250, Protein=8, Carbs=50, Fat=3}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Dana Antrikot", Portion="200g", Calories=550, Protein=45, Carbs=2, Fat=38}, new FoodDetailModel { Name = "Fırında Patates", Portion = "büyük porsiyon", Calories = 200, Protein = 5, Carbs = 45, Fat = 1 }}
                            }},
                            {"Snack1", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Kuruyemiş (karışık)", Portion = "2 avuç", Calories = 350, Protein = 10, Carbs = 15, Fat = 30 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Tahin Pekmez ve Ekmek", Portion = "2 dilim ekmek", Calories = 400, Protein = 10, Carbs = 50, Fat = 18 }}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Köfte (dana, yağlı)", Portion="200g", Calories=450, Protein=40, Carbs=10, Fat=30}, new FoodDetailModel { Name="Beyaz Pirinç Pilavı", Portion="1.5 tabak", Calories=300, Protein=6, Carbs=65, Fat=2}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Lazanya (kıymalı)", Portion="1 büyük dilim", Calories=600, Protein=35, Carbs=50, Fat=30}}
                            }},
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                           {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Sucuklu Yumurta (3 yumurta)", Portion="1 porsiyon", Calories=450, Protein=25, Carbs=5, Fat=35}, new FoodDetailModel { Name="Beyaz Ekmek", Portion="2 dilim", Calories=150, Protein=5, Carbs=30, Fat=2}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Gözleme (peynirli)", Portion="1 adet", Calories=500, Protein=20, Carbs=60, Fat=22}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tavuk Döner (dürüm, bol malzemeli)", Portion="1 adet", Calories=600, Protein=35, Carbs=55, Fat=28}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Kıymalı Pide", Portion="1 adet", Calories=650, Protein=30, Carbs=70, Fat=30}}
                            }},
                            {"Snack1", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Meyveli Süt", Portion = "1 büyük kutu", Calories = 250, Protein = 8, Carbs = 40, Fat = 6 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Cheesecake", Portion = "1 dilim", Calories = 400, Protein = 8, Carbs = 45, Fat = 22 }}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Tavuk But (derili)", Portion="2 adet", Calories=500, Protein=50, Carbs=5, Fat=30}, new FoodDetailModel { Name="Makarna (kremalı)", Portion="1 tabak", Calories=350, Protein=10, Carbs=50, Fat=12}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Adana Kebap (dürüm)", Portion="1 adet", Calories=700, Protein=35, Carbs=60, Fat=35}}
                            }},
                        }
                    }
                },
                 new DietModel {
                    Id = 4, Title = "Vücut Geliştirici Öğünler", Goal = "Kilo Alma", Description = "Kas kazanımı için optimize edilmiş menü.", Calories = 2800,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Omlet (4 yumurta, peynirli)", Portion="1 porsiyon", Calories=380, Protein=30, Carbs=3, Fat=28}, new FoodDetailModel { Name="Tam Buğday Ekmeği", Portion="1 dilim", Calories=80, Protein=4, Carbs=15, Fat=1}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Lor Peyniri (200g)", Portion="1 kase", Calories=200, Protein=25, Carbs=8, Fat=8}, new FoodDetailModel { Name = "Zeytin ve Domates", Portion = "birkaç adet", Calories = 100, Protein = 2, Carbs = 8, Fat = 8 }}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Ton Balığı (zeytinyağlı)", Portion="1 büyük konserve", Calories=300, Protein=40, Carbs=0, Fat=15}, new FoodDetailModel { Name="Haşlanmış Patates", Portion="2 orta boy", Calories=180, Protein=4, Carbs=40, Fat=0}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Tavuk Göğsü", Portion="200g", Calories=330, Protein=62, Carbs=0, Fat=7}, new FoodDetailModel { Name = "Yeşil Mercimek Salatası", Portion = "1 kase", Calories = 250, Protein = 15, Carbs = 35, Fat = 5 }}
                            }},
                            {"Snack1", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Muzlu Süt", Portion = "1 büyük bardak", Calories = 250, Protein = 10, Carbs = 40, Fat = 5 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Elma ve Fıstık Ezmesi", Portion = "1 elma, 1 kaşık ezme", Calories = 200, Protein = 4, Carbs = 25, Fat = 9 }}
                            }},
                            {"Dinner", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tavuk Sote (bol sebzeli)", Portion="200g tavuk", Calories=400, Protein=45, Carbs=15, Fat=18}, new FoodDetailModel { Name="Bulgur Pilavı", Portion="1 tabak", Calories=200, Protein=6, Carbs=40, Fat=2}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Alabalık", Portion="200g", Calories=350, Protein=40, Carbs=2, Fat=20}, new FoodDetailModel { Name = "Kinoa", Portion = "1 kase", Calories = 220, Protein = 8, Carbs = 39, Fat = 4 }}
                            }},
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yulaf Ezmesi & Protein Tozu", Portion="1 kase yulaf, 1 ölçek toz", Calories=400, Protein=35, Carbs=45, Fat=8}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Çırpılmış Yumurta (4 adet) & Sosis", Portion="1 tabak", Calories=450, Protein=30, Carbs=5, Fat=35}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Kırmızı Et", Portion="200g", Calories=450, Protein=50, Carbs=0, Fat=28}, new FoodDetailModel { Name="Esmer Pirinç", Portion="1 tabak", Calories=200, Protein=5, Carbs=42, Fat=2}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Somon", Portion="200g", Calories=410, Protein=40, Carbs=0, Fat=28}, new FoodDetailModel { Name = "Makarna", Portion = "1 tabak", Calories = 280, Protein = 10, Carbs = 55, Fat = 2 }}
                            }},
                            {"Snack1", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Süzme Yoğurt ve Bal", Portion = "1 kase", Calories = 250, Protein = 15, Carbs = 30, Fat = 8 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Badem ve Kuru Üzüm", Portion = "1 avuç", Calories = 280, Protein = 7, Carbs = 35, Fat = 14 }}
                            }},
                            {"Dinner", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Hindi Göğüs (fırında)", Portion="200g", Calories=300, Protein=50, Carbs=0, Fat=10}, new FoodDetailModel { Name="Fırınlanmış Kök Sebzeler", Portion="1 tabak", Calories=150, Protein=4, Carbs=30, Fat=2}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tavuk Ciğeri Sote", Portion="200g", Calories=350, Protein=40, Carbs=8, Fat=18}, new FoodDetailModel { Name = "Mercimekli Bulgur Pilavı", Portion = "1 tabak", Calories = 250, Protein = 12, Carbs = 45, Fat = 3 }}
                            }},
                        }
                    }
                },
                new DietModel {
                    Id = 5, Title = "Besin Yoğunluğu Diyeti", Goal = "Kilo Alma", Description = "Yüksek enerji içerikli doğal besinler.", Calories = 2950,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Sütlaç (ev yapımı)", Portion="1 kase", Calories=300, Protein=8, Carbs=50, Fat=8}, new FoodDetailModel { Name="Ceviz & Badem", Portion="1 avuç", Calories=200, Protein=5, Carbs=7, Fat=18}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Pekmezli Yoğurt", Portion="1 kase", Calories=280, Protein=12, Carbs=45, Fat=6}, new FoodDetailModel { Name="Fındık", Portion="1 avuç", Calories=200, Protein=4, Carbs=5, Fat=18}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Kuzu İncik (haşlama)", Portion="200g", Calories=500, Protein=40, Carbs=5, Fat=35}, new FoodDetailModel { Name="Erişte", Portion="1 tabak", Calories=250, Protein=8, Carbs=50, Fat=2}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Ciğer Sote", Portion="200g", Calories=450, Protein=40, Carbs=10, Fat=28}, new FoodDetailModel { Name="Tereyağlı Pirinç Pilavı", Portion="1 tabak", Calories=300, Protein=5, Carbs=60, Fat=5}}
                            }},
                             {"Snack1", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Kuru İncir ve Kaymak", Portion = "3 adet incir, 1 kaşık kaymak", Calories = 300, Protein = 4, Carbs = 40, Fat = 15 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Hurma ve Tahin", Portion = "4 adet hurma, 1 kaşık tahin", Calories = 280, Protein = 3, Carbs = 45, Fat = 10 }}
                            }},
                            {"Dinner", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Tavuk (bütün but)", Portion="250g", Calories=450, Protein=50, Carbs=0, Fat=25}, new FoodDetailModel { Name="Elma Dilim Patates (fırında)", Portion="1 porsiyon", Calories=180, Protein=4, Carbs=40, Fat=1}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Ördek But (fırında)", Portion="200g", Calories=550, Protein=45, Carbs=2, Fat=40}, new FoodDetailModel { Name="İç Pilav", Portion="1 tabak", Calories=280, Protein=7, Carbs=50, Fat=6}}
                            }},
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Köy Kahvaltısı", Portion="1 tabak (peynir, zeytin, bal-kaymak, ekmek)", Calories=600, Protein=20, Carbs=60, Fat=30}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Mıhlama (Kuymak)", Portion="1 porsiyon", Calories=550, Protein=15, Carbs=40, Fat=35}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Etli Güveç", Portion="1 porsiyon", Calories=550, Protein=40, Carbs=30, Fat=30}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Karnıyarık (kıymalı)", Portion="2 adet", Calories=500, Protein=25, Carbs=20, Fat=38}}
                            }},
                             {"Snack1", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Ballı Muz", Portion = "1 muz, 1 kaşık bal", Calories = 180, Protein = 1, Carbs = 45, Fat = 0 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Tam Yağlı Meyveli Yoğurt", Portion = "1 kase", Calories = 220, Protein = 8, Carbs = 30, Fat = 8 }}
                            }},
                            {"Dinner", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Somon", Portion="200g", Calories=410, Protein=40, Carbs=0, Fat=28}, new FoodDetailModel { Name="Avokado Salatası", Portion="1 kase", Calories=250, Protein=4, Carbs=15, Fat=20}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Kaşarlı Mantar", Portion="1 porsiyon", Calories=350, Protein=15, Carbs=10, Fat=28}, new FoodDetailModel { Name="Kremalı Tavuk", Portion="200g", Calories=400, Protein=45, Carbs=5, Fat=22}}
                            }},
                        }
                    }
                },
                
                // ---- Kategori: Kilo Verme ----
                new DietModel {
                    Id = 6, Title = "Ketojenik Yağ Yakım Diyeti", Goal = "Kilo Verme", Description = "Düşük karbonhidrat, yüksek yağ esaslı diyet.", Calories = 1800,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            { "Breakfast", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Yumurtalı Omlet (2 yumurta, peynirli)", Portion = "1 porsiyon", Calories = 300, Protein = 20, Carbs = 3, Fat = 23 }, new FoodDetailModel { Name = "Avokado", Portion = "Yarım", Calories = 160, Protein = 2, Carbs = 9, Fat = 15 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Hindi Füme & Peynir Tabağı", Portion = "100g hindi, 50g peynir", Calories = 350, Protein = 30, Carbs = 2, Fat = 25 }, new FoodDetailModel { Name = "Zeytin", Portion = "10-15 adet", Calories = 100, Protein = 1, Carbs = 2, Fat = 10 }}
                            }},
                            { "Lunch", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Izgara Tavuk Salatası (bol yeşillik, zeytinyağlı)", Portion = "1 büyük kase", Calories = 450, Protein = 40, Carbs = 10, Fat = 28 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Ton Balıklı Salata (mayonezsiz)", Portion = "1 büyük kase", Calories = 350, Protein = 35, Carbs = 8, Fat = 20 }}
                            }},
                             { "Snack1", new MealPlan {
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Ceviz", Portion = "1 avuç", Calories = 185, Protein = 4, Carbs = 4, Fat = 18 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Peynir Küpleri", Portion = "50g", Calories = 200, Protein = 12, Carbs = 1, Fat = 16 }}
                             }},
                            { "Dinner", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Somon Fırında (yanında kuşkonmaz)", Portion = "150g somon, 1 demet kuşkonmaz", Calories = 400, Protein = 35, Carbs = 8, Fat = 25 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Köri Soslu Tavuk (kremasız, yanında karnabahar püresi)", Portion = "150g tavuk", Calories = 380, Protein = 38, Carbs = 12, Fat = 20 }}
                            }}
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                            { "Breakfast", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Çırpılmış Yumurta (3 adet, tereyağlı)", Portion = "1 porsiyon", Calories = 350, Protein = 20, Carbs = 3, Fat = 28 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Badem Unlu Krep (şekersiz)", Portion = "2 adet", Calories = 300, Protein = 10, Carbs = 8, Fat = 25 }}
                            }},
                            { "Lunch", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Kıyma ve Karnabahar Pilavı", Portion = "150g kıyma", Calories = 400, Protein = 30, Carbs = 12, Fat = 28 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Zeytinyağlı Kabak Yemeği", Portion = "1 tabak", Calories = 300, Protein = 8, Carbs = 15, Fat = 24 }}
                            }},
                             { "Snack1", new MealPlan {
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Avokado", Portion = "yarım", Calories = 160, Protein = 2, Carbs = 9, Fat = 15 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Siyah Zeytin", Portion = "15-20 adet", Calories = 150, Protein = 2, Carbs = 3, Fat = 15 }}
                             }},
                            { "Dinner", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Izgara Biftek ve Mantar Sote", Portion = "150g biftek", Calories = 450, Protein = 40, Carbs = 10, Fat = 30 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Fırında Tavuk But ve Brokoli", Portion = "1 adet but", Calories = 400, Protein = 35, Carbs = 8, Fat = 26 }}
                            }}
                        }
                    }
                },
                new DietModel {
                    Id = 7, Title = "Intermittent Fasting Planı", Goal = "Kilo Verme", Description = "Aralıklı oruç ile kalori kısıtlaması.", Calories = 1500,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Sade Kahve/Çay", Portion="Limitsiz", Calories=5, Protein=0, Carbs=1, Fat=0}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Bitki Çayı", Portion="Limitsiz", Calories=5, Protein=0, Carbs=1, Fat=0}}
                            }},
                            {"Lunch", new MealPlan{ // İlk öğün (ör. saat 12:00)
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Hindi Fümeli Bol Yeşillikli Salata", Portion="1 büyük kase", Calories=400, Protein=30, Carbs=15, Fat=20}, new FoodDetailModel { Name="Ayran", Portion="1 bardak", Calories=80, Protein=5, Carbs=7, Fat=4}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Mercimek Çorbası", Portion="1 büyük kase", Calories=300, Protein=15, Carbs=45, Fat=5}, new FoodDetailModel { Name="Yoğurt", Portion="1 kase", Calories=120, Protein=10, Carbs=15, Fat=3}}
                            }},
                            {"Dinner", new MealPlan{ // Son öğün (ör. saat 20:00)
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Haşlanmış Sebzeler ve Izgara Tavuk", Portion="150g tavuk", Calories=450, Protein=40, Carbs=20, Fat=20}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Balık ve Yeşil Salata", Portion="150g balık", Calories=400, Protein=35, Carbs=10, Fat=25}}
                            }},
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Sade Filtre Kahve", Portion="Limitsiz", Calories=5, Protein=0, Carbs=1, Fat=0}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yeşil Çay", Portion="Limitsiz", Calories=0, Protein=0, Carbs=0, Fat=0}}
                            }},
                            {"Lunch", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Köfte (150g)", Portion="5-6 adet", Calories=400, Protein=30, Carbs=10, Fat=28}, new FoodDetailModel { Name="Piyaz (az taneli)", Portion="1 kase", Calories=150, Protein=8, Carbs=20, Fat=4}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Nohut Yemeği", Portion="1 tabak", Calories=400, Protein=18, Carbs=50, Fat=12}, new FoodDetailModel { Name="Bulgur Pilavı", Portion="yarım tabak", Calories=150, Protein=4, Carbs=30, Fat=1}}
                            }},
                            {"Dinner", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Sebzeli Tavuk Sote", Portion="1 tabak", Calories=450, Protein=40, Carbs=25, Fat=20}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Zeytinyağlı Enginar", Portion="2 adet", Calories=250, Protein=6, Carbs=25, Fat=15}, new FoodDetailModel { Name="Izgara Hellim Peyniri", Portion="100g", Calories=300, Protein=20, Carbs=2, Fat=24}}
                            }},
                        }
                    }
                },
                new DietModel {
                    Id = 8, Title = "Detoks ve Temiz Beslenme", Goal = "Kilo Verme", Description = "Vücudu arındıran sebze ağırlıklı program.", Calories = 1400,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yeşil Smoothie (ıspanak, salatalık, elma)", Portion="1 büyük bardak", Calories=200, Protein=5, Carbs=40, Fat=2}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Sade Yulaf Lapası", Portion="küçük kase", Calories=150, Protein=5, Carbs=28, Fat=3}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Zeytinyağlı Enginar", Portion="2 adet", Calories=250, Protein=6, Carbs=25, Fat=15}, new FoodDetailModel { Name="Cacık", Portion="1 kase", Calories=80, Protein=6, Carbs=8, Fat=2}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Zeytinyağlı Taze Fasulye", Portion="1 tabak", Calories=200, Protein=5, Carbs=20, Fat=12}}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Mercimek Çorbası (bol limonlu)", Portion="1 büyük kase", Calories=300, Protein=15, Carbs=45, Fat=5}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Kremasız Sebze Çorbası", Portion="1 büyük kase", Calories=250, Protein=8, Carbs=35, Fat=7}}
                            }},
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                           {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Meyve Salatası (limon sıkılmış)", Portion="1 büyük kase", Calories=180, Protein=3, Carbs=45, Fat=1}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Haşlanmış Yumurta ve Yeşillik", Portion="1 yumurta", Calories=150, Protein=8, Carbs=10, Fat=10}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Kırmızı Lahana Salatası (narlı, cevizli)", Portion="1 büyük kase", Calories=300, Protein=8, Carbs=25, Fat=20}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Semizotu Salatası (yoğurtlu)", Portion="1 büyük tabak", Calories=250, Protein=10, Carbs=20, Fat=15}}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Kök Sebzeler (pancar, havuç, patates)", Portion="1 tabak", Calories=350, Protein=8, Carbs=60, Fat=8}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Zeytinyağlı Pırasa Yemeği", Portion="1 tabak", Calories=250, Protein=5, Carbs=30, Fat=13}}
                            }},
                        }
                    }
                },
                new DietModel {
                    Id = 9, Title = "Glisemik Kontrol Diyeti", Goal = "Kilo Verme", Description = "Kan şekeri dengesi odaklı menü.", Calories = 1700,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yulaf Lapası (tarçınlı, meyvesiz)", Portion="1 kase", Calories=200, Protein=7, Carbs=35, Fat=4}, new FoodDetailModel { Name="Haşlanmış Yumurta", Portion="1 adet", Calories=78, Protein=6, Carbs=1, Fat=5}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tam Buğday Ekmeği ve Peynir", Portion="1 dilim ekmek, 1 dilim peynir", Calories=200, Protein=10, Carbs=20, Fat=9}}
                            }},
                            {"Lunch", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Nohut Yemeği (etli veya etsiz)", Portion="1 tabak", Calories=400, Protein=18, Carbs=50, Fat=12}, new FoodDetailModel { Name="Bulgur Pilavı", Portion="yarım tabak", Calories=150, Protein=4, Carbs=30, Fat=1}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Kuru Fasulye Yemeği", Portion="1 tabak", Calories=380, Protein=16, Carbs=48, Fat=10}}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Sebzeler ve Balık", Portion="150g balık", Calories=450, Protein=35, Carbs=15, Fat=25}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Tavuk ve Salata", Portion="150g tavuk", Calories=400, Protein=40, Carbs=10, Fat=20}}
                            }},
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Mercimek Çorbası", Portion="1 kase", Calories=250, Protein=12, Carbs=35, Fat=5}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Sade Omlet (2 yumurta) ve Salatalık", Portion="1 porsiyon", Calories=200, Protein=14, Carbs=5, Fat=15}}
                            }},
                            {"Lunch", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Zeytinyağlı Barbunya", Portion="1 tabak", Calories=350, Protein=15, Carbs=40, Fat=15}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yeşil Mercimek Yemeği", Portion="1 tabak", Calories=320, Protein=18, Carbs=45, Fat=8}}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Köfte (150g) ve Bol Yeşillik", Portion="1 porsiyon", Calories=400, Protein=30, Carbs=10, Fat=28}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tavuk Şiş ve Közlenmiş Biber", Portion="150g tavuk", Calories=350, Protein=35, Carbs=15, Fat=15}}
                            }},
                        }
                    }
                },
                new DietModel {
                    Id = 10, Title = "FitForm Yağ Yakıcı Plan", Goal = "Kilo Verme", Description = "Metabolizmayı hızlandıran haftalık plan.", Calories = 1600,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Haşlanmış Yumurta", Portion="2 adet", Calories=156, Protein=12, Carbs=1, Fat=10}, new FoodDetailModel { Name="Salatalık & Domates", Portion="Limitsiz", Calories=50, Protein=2, Carbs=10, Fat=0}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Lor Peyniri (100g) ve Yeşillik", Portion="1 kase", Calories=180, Protein=15, Carbs=8, Fat=10}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tavuklu Yeşil Salata (nar ekşili)", Portion="1 büyük kase", Calories=400, Protein=38, Carbs=15, Fat=20}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Köfte (120g) ve Piyaz", Portion="1 porsiyon", Calories=420, Protein=30, Carbs=20, Fat=25}}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Sebzeli Balık Buğulama", Portion="200g balık", Calories=350, Protein=40, Carbs=10, Fat=18}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Zeytinyağlı Pırasa", Portion="1 tabak", Calories=200, Protein=4, Carbs=25, Fat=10}, new FoodDetailModel { Name="Yoğurt", Portion="1 kase", Calories=120, Protein=10, Carbs=15, Fat=3}}
                            }},
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                           {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Sade Omlet (2 yumurta) ve Avokado", Portion="1 porsiyon, yarım avokado", Calories=350, Protein=16, Carbs=12, Fat=28}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yoğurt (sade) ve Chia Tohumu", Portion="1 kase", Calories=250, Protein=15, Carbs=15, Fat=14}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yeşil Mercimek Çorbası", Portion="1 büyük kase", Calories=350, Protein=18, Carbs=50, Fat=7}, new FoodDetailModel { Name="Salata", Portion="1 kase", Calories=50, Protein=2, Carbs=10, Fat=1}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Kinoa Salatası ve Izgara Hellim", Portion="1 porsiyon", Calories=450, Protein=25, Carbs=35, Fat=22}}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Tavuk Göğsü (150g) ve Buharda Pişmiş Brokoli", Portion="1 porsiyon", Calories=350, Protein=40, Carbs=10, Fat=15}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Hindi But (derisiz) ve Yeşil Salata", Portion="150g hindi", Calories=320, Protein=35, Carbs=8, Fat=16}}
                            }},
                        }
                    }
                },
                
                // ---- Kategori: Kilo Koruma ----
                 new DietModel {
                    Id = 11, Title = "Akdeniz Kilo Koruma Diyeti", Goal = "Kilo Koruma", Description = "Zeytinyağı ve sebze ağırlıklı dengeli beslenme.", Calories = 2000,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            { "Breakfast", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Tam Buğday Ekmeği", Portion = "1 dilim", Calories = 80, Protein = 4, Carbs = 15, Fat = 1 }, new FoodDetailModel { Name = "Beyaz Peynir", Portion = "50g", Calories = 130, Protein = 7, Carbs = 1, Fat = 11 }, new FoodDetailModel { Name = "Domates, Salatalık, Zeytin", Portion = "Bolca", Calories = 100, Protein = 2, Carbs = 10, Fat = 7 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Menemen (2 yumurtalı)", Portion = "1 porsiyon", Calories = 250, Protein = 15, Carbs = 10, Fat = 18 }}
                            }},
                            { "Lunch", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Zeytinyağlı Enginar", Portion = "1 adet büyük", Calories = 200, Protein = 5, Carbs = 20, Fat = 12 }, new FoodDetailModel { Name = "Tam Tahıllı Makarna Salatası", Portion = "1 kase", Calories = 350, Protein = 12, Carbs = 50, Fat = 10 }, new FoodDetailModel { Name = "Yoğurt", Portion = "1 kase", Calories = 120, Protein = 10, Carbs = 15, Fat = 3 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Izgara Köfte ve Piyaz", Portion = "150g köfte, 1 kase piyaz", Calories = 450, Protein = 30, Carbs = 25, Fat = 25 }}
                            }},
                            { "Snack1", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Meyve Salatası", Portion = "1 kase", Calories = 150, Protein = 2, Carbs = 35, Fat = 1 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Sade Kefir", Portion = "1 bardak", Calories = 120, Protein = 10, Carbs = 12, Fat = 3 }}
                            }},
                            { "Dinner", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Izgara Balık (Levrek/Çipura)", Portion = "150-200g", Calories = 300, Protein = 40, Carbs = 0, Fat = 15 }, new FoodDetailModel { Name = "Roka Salatası (Narlı)", Portion = "Büyük kase", Calories = 150, Protein = 3, Carbs = 15, Fat = 9 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Sebzeli Tavuk Sote", Portion = "1 tabak", Calories = 350, Protein = 35, Carbs = 20, Fat = 15 }}
                            }}
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                            { "Breakfast", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Yulaf Lapası (ballı, cevizli)", Portion = "1 kase", Calories = 350, Protein = 10, Carbs = 50, Fat = 12 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Gevrek ve Süt", Portion = "1 kase", Calories = 300, Protein = 8, Carbs = 60, Fat = 4 }}
                            }},
                            { "Lunch", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Zeytinyağlı Barbunya Pilaki", Portion = "1 tabak", Calories = 350, Protein = 15, Carbs = 40, Fat = 15 }, new FoodDetailModel { Name = "Cacık", Portion = "1 kase", Calories = 80, Protein = 6, Carbs = 8, Fat = 2 }},
                                AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Ispanak Yemeği (yumurtalı)", Portion = "1 tabak", Calories = 300, Protein = 18, Carbs = 20, Fat = 18 }}
                            }},
                            { "Snack1", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Fındık ve Kuru Üzüm", Portion = "1 avuç", Calories = 200, Protein = 4, Carbs = 25, Fat = 10 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Elma", Portion = "1 adet", Calories = 95, Protein = 1, Carbs = 25, Fat = 0 }}
                            }},
                            { "Dinner", new MealPlan {
                                PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Tavuk Şiş ve Közlenmiş Sebzeler", Portion = "150g tavuk", Calories = 400, Protein = 35, Carbs = 20, Fat = 18 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Fırında Mücver", Portion = "3 dilim", Calories = 350, Protein = 12, Carbs = 25, Fat = 22 }, new FoodDetailModel { Name = "Yoğurt", Portion = "1 kase", Calories = 100, Protein = 8, Carbs = 10, Fat = 3 }}
                            }}
                        }
                    }
                },
                new DietModel {
                    Id = 12, Title = "Ofis İçin Pratik Koruma Planı", Goal = "Kilo Koruma", Description = "Yoğun tempoda kolayca uygulanabilen öğünler.", Calories = 1900,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Peynirli Tam Buğday Sandviç", Portion="1 adet", Calories=350, Protein=20, Carbs=40, Fat=12}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Simit ve Peynir", Portion="yarım simit, 1 dilim peynir", Calories=320, Protein=15, Carbs=45, Fat=10}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Ton Balıklı Salata (hazır paket veya ev yapımı)", Portion="1 büyük kase", Calories=400, Protein=30, Carbs=20, Fat=20}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tavuklu Wrap (Dürüm)", Portion="1 adet", Calories=450, Protein=35, Carbs=40, Fat=18}}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Sebzeli Omlet (2 yumurta)", Portion="1 porsiyon", Calories=300, Protein=18, Carbs=10, Fat=22}, new FoodDetailModel { Name="Yoğurt (yarım yağlı)", Portion="1 kase", Calories=100, Protein=8, Carbs=12, Fat=2}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Menemen", Portion="1 porsiyon", Calories=250, Protein=15, Carbs=10, Fat=18}}
                            }},
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yoğurt, Yulaf ve Meyve Karışımı", Portion="1 kase", Calories=350, Protein=15, Carbs=55, Fat=8}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Haşlanmış Yumurta (2 adet) ve Zeytin", Portion="1 porsiyon", Calories=250, Protein=14, Carbs=2, Fat=20}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Mercimek Çorbası ve Salata", Portion="1 kase çorba, 1 kase salata", Calories=400, Protein=20, Carbs=60, Fat=8}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Dışarıdan Tavuklu Salata", Portion="1 porsiyon", Calories=450, Protein=35, Carbs=25, Fat=22}}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Tavuk ve Salata", Portion="150g tavuk", Calories=400, Protein=40, Carbs=10, Fat=20}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Balık ve Haşlanmış Sebze", Portion="150g balık", Calories=380, Protein=35, Carbs=15, Fat=20}}
                            }},
                        }
                    }
                },
                new DietModel {
                    Id = 13, Title = "Haftalık Dengeli Beslenme", Goal = "Kilo Koruma", Description = "Her gün farklı ve dengeli besinler içeren menü.", Calories = 2100,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yulaf Ezmesi (meyveli, cevizli)", Portion="1 kase", Calories=380, Protein=12, Carbs=60, Fat=10}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Klasik Türk Kahvaltısı", Portion="1 tabak (az porsiyon)", Calories=450, Protein=20, Carbs=25, Fat=28}}
                            }},
                            {"Lunch", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Sebzeli Tavuk Sote & Bulgur Pilavı", Portion="1 tabak", Calories=500, Protein=40, Carbs=55, Fat=15}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Köfte, Salata ve Ayran", Portion="1 porsiyon", Calories=550, Protein=35, Carbs=30, Fat=30}}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Zeytinyağlı Taze Fasulye & Cacık", Portion="1 tabak fasulye, 1 kase cacık", Calories=400, Protein=10, Carbs=40, Fat=22}, new FoodDetailModel { Name="Tam Buğday Ekmeği", Portion="1 dilim", Calories=80, Protein=4, Carbs=15, Fat=1}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Ispanak Yemeği (kıymalı)", Portion="1 tabak", Calories=350, Protein=20, Carbs=25, Fat=20}}
                            }},
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                           {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Peynirli Omlet (2 yumurta) ve Yeşillik", Portion="1 porsiyon", Calories=300, Protein=20, Carbs=5, Fat=22}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tam Buğday Tost (avokadolu)", Portion="1 adet", Calories=320, Protein=10, Carbs=35, Fat=16}}
                            }},
                            {"Lunch", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Balık ve Patates Salatası", Portion="150g balık, 1 kase salata", Calories=500, Protein=35, Carbs=40, Fat=20}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Etli Nohut Yemeği ve Pirinç Pilavı", Portion="1 porsiyon", Calories=600, Protein=30, Carbs=70, Fat=22}}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Mercimek Çorbası ve Tam Buğday Ekmeği", Portion="1 kase çorba, 2 dilim ekmek", Calories=450, Protein=20, Carbs=70, Fat=10}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tavuklu Sezar Salata", Portion="1 büyük kase", Calories=500, Protein=40, Carbs=30, Fat=25}}
                            }},
                        }
                    }
                },
                new DietModel {
                    Id = 14, Title = "Sporcu Koruma Menüsü", Goal = "Kilo Koruma", Description = "Aktif kişiler için dengeli protein-karbonhidrat.", Calories = 2300,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yumurtalı Kahvaltı Tabağı (3 yumurta, bol yeşillik, peynir)", Portion="1 tabak", Calories=450, Protein=30, Carbs=15, Fat=30}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Yulaf ve Protein Tozu", Portion="1 kase yulaf, 1 ölçek toz", Calories=400, Protein=35, Carbs=45, Fat=8}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tavuklu Kinoa Salatası (bol malzemeli)", Portion="1 büyük kase", Calories=550, Protein=45, Carbs=50, Fat=20}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Dana Biftek ve Esmer Pirinç", Portion="150g et, 1 kase pirinç", Calories=600, Protein=40, Carbs=45, Fat=28}}
                            }},
                            {"Snack1", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Pirinç Patlağı ve Hindi Füme", Portion = "3 adet patlak, 50g füme", Calories = 200, Protein = 15, Carbs = 30, Fat = 2 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Sade Yoğurt ve Meyve", Portion = "1 kase", Calories = 220, Protein = 12, Carbs = 35, Fat = 4 }}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Somon ve Brokoli", Portion="200g somon, bol brokoli", Calories=500, Protein=45, Carbs=15, Fat=30}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Tavuk But ve Tatlı Patates", Portion="200g tavuk, 1 orta patates", Calories=550, Protein=45, Carbs=30, Fat=28}}
                            }},
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Proteinli Pankek", Portion="3 adet", Calories=450, Protein=30, Carbs=50, Fat=12}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Ton Balıklı Sandviç", Portion="1 adet", Calories=400, Protein=35, Carbs=40, Fat=10}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Kırmızı Etli Wrap (Dürüm)", Portion="1 adet", Calories=550, Protein=40, Carbs=45, Fat=22}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tavuklu Noodle", Portion="1 büyük kase", Calories=600, Protein=45, Carbs=65, Fat=18}}
                            }},
                            {"Snack1", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Süzme Peynir ve Salatalık", Portion = "150g peynir", Calories = 180, Protein = 20, Carbs = 8, Fat = 8 }},
                                 AlternativeFoodItems = new List<FoodDetailModel> { new FoodDetailModel { Name = "Protein Bar", Portion = "1 adet", Calories = 220, Protein = 20, Carbs = 25, Fat = 8 }}
                            }},
                            {"Dinner", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Köfte ve Bulgur Pilavı", Portion="150g köfte, 1 kase pilav", Calories=600, Protein=35, Carbs=50, Fat=28}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Tavuk Göğsü ve Kök Sebzeler", Portion="200g tavuk", Calories=500, Protein=55, Carbs=30, Fat=15}}
                            }},
                        }
                    }
                },
                new DietModel {
                    Id = 15, Title = "Günlük Kalori Dengesi Diyeti", Goal = "Kilo Koruma", Description = "Her öğünde eşit makro dağılımı.", Calories = 2050,
                    DailyMealPlans = new List<Dictionary<string, MealPlan>>
                    {
                        // --- GÜN 1 ---
                        new Dictionary<string, MealPlan> {
                            {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tam Tahıllı Tost (peynirli, domatesli)", Portion="2 dilim ekmek", Calories=350, Protein=18, Carbs=35, Fat=15}, new FoodDetailModel { Name="Süt (laktozsuz)", Portion="1 bardak", Calories=120, Protein=8, Carbs=12, Fat=5}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Çırpılmış Yumurta (2 yumurta) ve Avokado", Portion="1 porsiyon, yarım avokado", Calories=400, Protein=16, Carbs=12, Fat=30}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Haşlanmış Sebzeli Izgara Tavuk Göğsü", Portion="150g tavuk", Calories=450, Protein=40, Carbs=30, Fat=18}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Somonlu Salata", Portion="1 büyük kase", Calories=480, Protein=35, Carbs=20, Fat=28}}
                            }},
                            {"Dinner", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Mevsim Sebzeleri Çorbası (kremasız)", Portion="1 büyük kase", Calories=250, Protein=8, Carbs=35, Fat=8}, new FoodDetailModel { Name="Kuru Fasulye (etsiz)", Portion="Yarım tabak", Calories=300, Protein=15, Carbs=50, Fat=5}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Nohut Yemeği ve Cacık", Portion="1 tabak, 1 kase", Calories=500, Protein=20, Carbs=60, Fat=18}}
                            }},
                        },
                        // --- GÜN 2 ---
                        new Dictionary<string, MealPlan> {
                           {"Breakfast", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Granola, Yoğurt ve Meyve", Portion="1 kase", Calories=400, Protein=15, Carbs=60, Fat=12}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Menemen (2 yumurta) ve 1 dilim ekmek", Portion="1 porsiyon", Calories=350, Protein=18, Carbs=25, Fat=20}}
                            }},
                            {"Lunch", new MealPlan{
                                PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Izgara Köfte, Salata ve Ayran", Portion="120g köfte", Calories=500, Protein=30, Carbs=25, Fat=30}},
                                AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Tavuklu ve Sebzeli Wrap (Dürüm)", Portion="1 adet", Calories=480, Protein=35, Carbs=45, Fat=18}}
                            }},
                            {"Dinner", new MealPlan{
                                 PrimaryFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Zeytinyağlı Ispanak Yemeği", Portion="1 tabak", Calories=250, Protein=8, Carbs=20, Fat=16}, new FoodDetailModel { Name="Yoğurt", Portion="1 kase", Calories=120, Protein=10, Carbs=15, Fat=3}},
                                 AlternativeFoodItems = new List<FoodDetailModel>{ new FoodDetailModel { Name="Fırında Balık ve Roka Salatası", Portion="150g balık", Calories=450, Protein=38, Carbs=15, Fat=25}}
                            }},
                        }
                    }
                },
            };
        }
    }
}