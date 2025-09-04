using HealthBite.Data;
using HealthBite.Models;
using HealthBite.Services;
using System.Linq;
using System.Text;

namespace HealthBite.Views
{
    [QueryProperty(nameof(SelectedDiet), "SelectedDiet")]
    public class DietDetailPage : ContentPage
    {
        private DietModel _diet;
        private Label titleLabel, goalLabel, caloriesLabel, descriptionLabel;
        private StackLayout mealDetailsStackLayout;
        private Button selectDietButton;

        private readonly Color DarkPrimaryColor = Color.FromRgb(25, 54, 48);
        private readonly Color AccentColorPink = Color.FromRgb(228, 178, 179);
        private readonly Color LightBackgroundColor = Color.FromRgb(246, 247, 249);
        private readonly Color TextColorOnDark = Colors.White;
        private readonly Color SubtleGrayText = Color.FromRgb(120, 120, 120);

        public DietModel SelectedDiet
        {
            get => _diet;
            set
            {
                _diet = value;
                UpdatePageContent();
            }
        }

        public DietDetailPage()
        {
       // Navigasyon çubuğunun rengini sayfa ile uyumlu hale getirir.
            Shell.SetBackgroundColor(this, Color.FromRgb(246, 247, 249));
            // Geri oku ve başlık gibi öğelerin rengini ayarlar.
            Shell.SetForegroundColor(this, Color.FromHex("#343A40"));    

            this.BackgroundColor = LightBackgroundColor;
            Title = "";

            titleLabel = new Label { FontSize = 26, FontAttributes = FontAttributes.Bold, TextColor = DarkPrimaryColor, Margin = new Thickness(20, 20, 20, 5) };
            goalLabel = new Label { FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = AccentColorPink, Margin = new Thickness(20, 0, 20, 5) };
            caloriesLabel = new Label { FontSize = 16, FontAttributes = FontAttributes.Italic, TextColor = Colors.DarkSlateGray, Margin = new Thickness(20, 0, 20, 15) };
            descriptionLabel = new Label { FontSize = 16, TextColor = SubtleGrayText, Margin = new Thickness(20, 0, 20, 20) };
            var mealSectionTitle = new Label { Text = "🍽️ Örnek Öğünler", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = DarkPrimaryColor, Margin = new Thickness(20, 10, 20, 10) };
            mealDetailsStackLayout = new StackLayout { Margin = new Thickness(20, 0, 20, 20) };
            selectDietButton = new Button { Text = "Bu Diyeti Seç", FontAttributes = FontAttributes.Bold, FontSize = 18, BackgroundColor = DarkPrimaryColor, TextColor = TextColorOnDark, CornerRadius = 25, HeightRequest = 50, Margin = new Thickness(20, 15, 20, 30), VerticalOptions = LayoutOptions.End };
            selectDietButton.Clicked += SelectDietButton_Clicked;

            Content = new ScrollView
            {
                Content = new StackLayout
                {
                    Children =
                    {
                        titleLabel,
                        goalLabel,
                        caloriesLabel,
                        new BoxView { HeightRequest = 1, BackgroundColor = AccentColorPink, Margin = new Thickness(20,0) },
                        descriptionLabel,
                        mealSectionTitle,
                        mealDetailsStackLayout,
                        selectDietButton
                    }
                }
            };
        }

        private void UpdatePageContent()
        {
            if (_diet == null) return;

           // Title = _diet.Title;
            titleLabel.Text = _diet.Title;
            goalLabel.Text = $"🎯 Amaç: {_diet.Goal}";
            caloriesLabel.Text = $"🔥 Günlük Yaklaşık {_diet.Calories:F0} kcal";
            descriptionLabel.Text = _diet.Description;

            PopulateMealDetails();
        }

        private void PopulateMealDetails()
        {
            mealDetailsStackLayout.Clear();

            // DEĞİŞTİ: _diet.Meals yerine _diet.DailyMealPlans listesini kontrol et
            if (_diet.DailyMealPlans != null && _diet.DailyMealPlans.Any())
            {
                // YENİ: Örnek olarak 1. günün planını al
                var day1Meals = _diet.DailyMealPlans[0];

                // DEĞİŞTİ: 1. günün öğünleri üzerinde döngü kur
                foreach (var mealEntry in day1Meals.OrderBy(m => GetMealOrder(m.Key)))
                {
                    var mealTitle = new Label
                    {
                        Text = TranslateMealKey(mealEntry.Key),
                        FontSize = 18,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = DarkPrimaryColor,
                        Margin = new Thickness(0, 15, 0, 5)
                    };
                    mealDetailsStackLayout.Children.Add(mealTitle);

                    if (mealEntry.Value?.PrimaryFoodItems?.Any() == true)
                    {
                        foreach (var foodDetail in mealEntry.Value.PrimaryFoodItems)
                        {
                            var foodLabel = new Label
                            {
                                Text = $"  • {foodDetail?.Name ?? "N/A"} ({foodDetail?.Portion ?? "N/A"})",
                                FontSize = 15,
                                TextColor = SubtleGrayText
                            };
                            mealDetailsStackLayout.Children.Add(foodLabel);
                        }
                    }
                    else
                    {
                        mealDetailsStackLayout.Children.Add(new Label { Text = "  - Bu öğün için yiyecek belirtilmemiş.", FontSize = 14, TextColor = SubtleGrayText });
                    }
                }
            }
            else
            {
                mealDetailsStackLayout.Children.Add(new Label { Text = "Bu diyet için öğün bilgisi mevcut değil.", FontSize = 14, TextColor = SubtleGrayText });
            }
        }
        
        private async void SelectDietButton_Clicked(object sender, EventArgs e)
        {
            if (_diet == null) return;

            var user = SessionManager.GetCurrentUser();
            if (user != null)
            {
                user.SelectedDietId = _diet.Id;
                await Database.UpdateUser(user);
                SessionManager.SetCurrentUser(user);
                SessionManager.SetCurrentDiet(_diet);

                await Shell.Current.DisplayAlert("Seçildi!", $"{_diet.Title} adlı diyet programınız başarıyla seçildi.", "Harika!");
                await Shell.Current.GoToAsync($"//{nameof(DashboardPage)}");
            }
            else
            {
                await Shell.Current.DisplayAlert("Hata", "Diyeti seçmek için kullanıcı oturumu bulunamadı.", "Tamam");
                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
            }
        }

        private string TranslateMealKey(string mealKey) => mealKey switch { "Breakfast" => "Kahvaltı", "Lunch" => "Öğle Yemeği", "Dinner" => "Akşam Yemeği", "Snack1" => "Ara Öğün 1", "Snack2" => "Ara Öğün 2", "Snack" => "Ara Öğün", _ => mealKey };
        private int GetMealOrder(string mealKey) => mealKey switch { "Breakfast" => 1, "Snack1" => 2, "Lunch" => 3, "Snack2" => 4, "Dinner" => 5, "Snack" => 2, _ => 99 };
    }
}