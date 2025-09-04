// HealthBite/Views/RecommendedDietPage.cs (YENİ DOSYA)

using HealthBite.Data;
using HealthBite.Models;
using HealthBite.Services;
using System.Linq;
using System.Threading.Tasks;

namespace HealthBite.Views
{
    // Navigasyonla gönderilen verileri almak için attribute'lar
    [QueryProperty(nameof(SelectedProgram), "SelectedProgram")]
    [QueryProperty(nameof(RecommendedDiet), "RecommendedDiet")]
    public class RecommendedDietPage : ContentPage
    {
        private TrainingProgramModel _selectedProgram;
        private DietModel _recommendedDiet;

        // UI Elemanları
        private Label dietTitleLabel, goalLabel, caloriesLabel, descriptionLabel;
        private VerticalStackLayout mealDetailsStackLayout;

        // Tema Renkleri
        private readonly Color DarkPrimaryColor = Color.FromRgb(25, 54, 48);
        private readonly Color AccentColorPink = Color.FromRgb(228, 178, 179);

        // Navigasyondan gelen verileri alan property'ler
        public TrainingProgramModel SelectedProgram { get => _selectedProgram; set => _selectedProgram = value; }
        public DietModel RecommendedDiet { get => _recommendedDiet; set { _recommendedDiet = value; UpdatePageContent(); } }
        
        public RecommendedDietPage()
        {

              // Navigasyon çubuğunun rengini sayfa ile uyumlu hale getirir.
            Shell.SetBackgroundColor(this, Color.FromRgb(246, 247, 249));
            // Geri oku ve başlık gibi öğelerin rengini ayarlar.
            Shell.SetForegroundColor(this, Color.FromHex("#343A40"));  
            BackgroundColor = Color.FromHex("#F8F9FA");
            Title = "";

            var recommendationTitle = new Label { Text = "Bu Antrenman İçin Harika Bir Diyet Önerimiz Var!", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = DarkPrimaryColor, HorizontalTextAlignment = TextAlignment.Center, Margin = new Thickness(20, 20, 20, 10) };
            
            dietTitleLabel = new Label { FontSize = 26, FontAttributes = FontAttributes.Bold, TextColor = DarkPrimaryColor, Margin = new Thickness(0, 0, 0, 10) };
            descriptionLabel = new Label { FontSize = 16, TextColor = Colors.DarkSlateGray };
            caloriesLabel = new Label { FontSize = 14, FontAttributes = FontAttributes.Italic, TextColor = Colors.Gray };
            mealDetailsStackLayout = new VerticalStackLayout { Spacing = 10, Margin = new Thickness(0, 15, 0, 0) };

            var dietDetailsFrame = new Frame
            {
                Padding = 20, CornerRadius = 15, Margin = new Thickness(0, 10),BorderColor=Color.FromRgb(228, 178, 179),
                Content = new VerticalStackLayout { Children = { dietTitleLabel, descriptionLabel, caloriesLabel, new BoxView { HeightRequest = 1, Color = AccentColorPink, Margin = new Thickness(0, 10) }, mealDetailsStackLayout } }
            };

            var selectDietButton = new Button { Text = "Bu Diyeti de Seç", BackgroundColor = DarkPrimaryColor, TextColor = Colors.White, FontAttributes = FontAttributes.Bold, HeightRequest = 50, CornerRadius = 25 };
            selectDietButton.Clicked += OnSelectBothClicked;

            var continueButton = new Button { Text = "Mevcut Diyetimle Devam Et", BackgroundColor = Colors.Transparent, TextColor = DarkPrimaryColor, BorderColor = DarkPrimaryColor, BorderWidth = 2, FontAttributes = FontAttributes.Bold, HeightRequest = 50, CornerRadius = 25 };
            continueButton.Clicked += OnSelectTrainingOnlyClicked;
            
            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Padding = 20, Spacing = 15,
                    Children = { recommendationTitle, dietDetailsFrame, selectDietButton, continueButton }
                }
            };
        }

        private void UpdatePageContent()
        {
            if (_recommendedDiet == null) return;
            dietTitleLabel.Text = _recommendedDiet.Title;
            descriptionLabel.Text = _recommendedDiet.Description;
            caloriesLabel.Text = $"🔥 Günlük Yaklaşık {_recommendedDiet.Calories:F0} kcal";
            PopulateMealDetails();
        }

        private void PopulateMealDetails()
        {
            mealDetailsStackLayout.Children.Clear();
            if (_recommendedDiet.DailyMealPlans != null && _recommendedDiet.DailyMealPlans.Any())
            {
                var day1Meals = _recommendedDiet.DailyMealPlans[0];
                foreach (var mealEntry in day1Meals.OrderBy(m => GetMealOrder(m.Key)))
                {
                    var mealTitle = new Label { Text = TranslateMealKey(mealEntry.Key), FontAttributes = FontAttributes.Bold, FontSize = 16 };
                    mealDetailsStackLayout.Children.Add(mealTitle);
                    if (mealEntry.Value?.PrimaryFoodItems?.Any() == true)
                    {
                        foreach (var food in mealEntry.Value.PrimaryFoodItems)
                        {
                            mealDetailsStackLayout.Children.Add(new Label { Text = $"  • {food.Name} ({food.Portion})" });
                        }
                    }
                }
            }
        }

        private async void OnSelectBothClicked(object sender, EventArgs e)
        {
            var user = SessionManager.GetCurrentUser();
            if (user == null || _selectedProgram == null || _recommendedDiet == null) return;

            user.SelectedTrainingId = _selectedProgram.Id;
            user.SelectedDietId = _recommendedDiet.Id;
            await Database.UpdateUser(user);
            
            SessionManager.SetCurrentUser(user);
            SessionManager.SetCurrentTrainingProgram(_selectedProgram);
            SessionManager.SetCurrentDiet(_recommendedDiet);
            Preferences.Set($"TrainingProgramStartDate_{user.Id}", DateTime.Today);

            await DisplayAlert("Harika Seçim!", $"'{_selectedProgram.Title}' antrenmanı ve '{_recommendedDiet.Title}' diyeti başarıyla seçildi.", "Tamamdır!");
            await Shell.Current.GoToAsync($"//{nameof(DashboardPage)}");
        }

        private async void OnSelectTrainingOnlyClicked(object sender, EventArgs e)
        {
            var user = SessionManager.GetCurrentUser();
            if (user == null || _selectedProgram == null) return;
            
            user.SelectedTrainingId = _selectedProgram.Id;
            await Database.UpdateUser(user);

            SessionManager.SetCurrentUser(user);
            SessionManager.SetCurrentTrainingProgram(_selectedProgram);
            Preferences.Set($"TrainingProgramStartDate_{user.Id}", DateTime.Today);

            await DisplayAlert("Seçildi!", $"'{_selectedProgram.Title}' antrenmanı başarıyla seçildi.", "Harika!");
            await Shell.Current.GoToAsync($"//{nameof(DashboardPage)}");
        }

        private string TranslateMealKey(string mealKey) => mealKey switch { "Breakfast" => "Kahvaltı", "Lunch" => "Öğle Yemeği", "Dinner" => "Akşam Yemeği", "Snack1" => "Ara Öğün 1", "Snack2" => "Ara Öğün 2", "Snack" => "Ara Öğün", _ => mealKey };
        private int GetMealOrder(string mealKey) => mealKey switch { "Breakfast" => 1, "Snack1" => 2, "Lunch" => 3, "Snack2" => 4, "Dinner" => 5, "Snack" => 2, _ => 99 };
    }
}