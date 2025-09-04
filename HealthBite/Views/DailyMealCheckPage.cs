using HealthBite.Data;
using HealthBite.Models;
using HealthBite.Services;
using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HealthBite.Views
{
    public class DailyMealCheckPage : ContentPage
    {
        // Renk Tanımlamaları
        private readonly Color DarkPrimaryColor = Color.FromRgb(25, 54, 48);
        private readonly Color AccentColorPink = Color.FromRgb(228, 178, 179);
        private readonly Color LightBackgroundColor = Color.FromRgb(246, 247, 249);
        private readonly Color TextColorOnDark = Colors.White;
        private readonly Color SubtleGrayBorder = Color.FromRgb(220, 220, 220);
        private readonly Color CardBackgroundColor = Colors.White;

        // UI Elementleri
        private Label totalCaloriesLabel;
        private VerticalStackLayout allMealsLayout;
        private StackLayout noDietContentLayout;
        private ActivityIndicator loadingIndicator;
        private Label pageTitleLabel; // Tanımlaması burada kalıyor.

        // Durum ve Veri Değişkenleri
        private Dictionary<string, bool> _isShowingAlternative = new();
        private DietProgressModel _currentProgress;
        private readonly List<string> motivationalMessages = new() { "Harika gidiyorsun, devam et! 💪", "Bir adım daha hedefine yaklaştın! ✨", "Sağlıklı seçimlerin için tebrikler! 🥗", "Bu enerjiyle her şeyi başarırsın! 🚀", "Kendine yaptığın bu iyilik paha biçilemez! ❤️", "Unutma, her sağlıklı öğün bir zaferdir! 🏆" };
        private readonly Random random = new();

        public DailyMealCheckPage()
        {
            Shell.SetBackgroundColor(this, Color.FromRgb(246, 247, 249));
            Shell.SetForegroundColor(this, Color.FromHex("#343A40"));
            BackgroundColor = LightBackgroundColor;

            // --- 1. Diyet Seçilmediğinde Gösterilecek Arayüz ---
            var noDietIcon = new Label { Text = "🥗", FontSize = 48, HorizontalOptions = LayoutOptions.Center };
            var noDietLabel = new Label { Text = "Henüz bir diyet programı seçmediniz.", FontSize = 18, TextColor = DarkPrimaryColor, HorizontalTextAlignment = TextAlignment.Center, HorizontalOptions = LayoutOptions.Center };
            var goToDietsButton = new Button { Text = "Diyet Programlarını Görüntüle", BackgroundColor = AccentColorPink, TextColor = DarkPrimaryColor, FontAttributes = FontAttributes.Bold, CornerRadius = 25, HeightRequest = 50, Padding = new Thickness(20, 0), Margin = new Thickness(0, 20, 0, 0) };
            goToDietsButton.Clicked += async (s, e) => await Shell.Current.GoToAsync($"//{nameof(DietProgramsPage)}");
            noDietContentLayout = new StackLayout { Spacing = 15, VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.Fill, Padding = 30, IsVisible = false, Children = { noDietIcon, noDietLabel, goToDietsButton } };

            // --- 2. Öğünler Gösterildiğinde Kullanılacak Arayüz ---
            
            // DEĞİŞİKLİK: Başlık metni güncellendi.
            pageTitleLabel = new Label { Text = "Bugünkü Öğünlerin", FontSize = 24, FontAttributes = FontAttributes.Bold, TextColor = DarkPrimaryColor, HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 20, 0, 20) };
            
            totalCaloriesLabel = new Label { FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = DarkPrimaryColor, HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 20, 0, 10) };
            allMealsLayout = new VerticalStackLayout { Spacing = 15 };
            var mainContentStack = new StackLayout
            {
                Padding = 20,
                Spacing = 0,
                Children = { pageTitleLabel, allMealsLayout, totalCaloriesLabel }
            };
            var mealContentLayout = new ScrollView { Content = mainContentStack };

            loadingIndicator = new ActivityIndicator
            {
                IsRunning = true,
                IsVisible = true,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Color = DarkPrimaryColor
            };

            Content = new Grid
            {
                Children = { mealContentLayout, noDietContentLayout, loadingIndicator }
            };
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadDailyMeals();
        }

        private async Task LoadDailyMeals()
        {
            loadingIndicator.IsVisible = true;
            // DEĞİŞİKLİK: Başlangıçta başlığı gizle
            pageTitleLabel.IsVisible = false;

            var user = SessionManager.GetCurrentUser();
            if (user == null)
            {
                await DisplayAlert("Hata", "Öğünleri görüntülemek için lütfen giriş yapın.", "Tamam");
                loadingIndicator.IsVisible = false;
                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
                return;
            }

            var diet = SessionManager.GetCurrentDiet();
            if (diet == null || diet.DailyMealPlans == null || !diet.DailyMealPlans.Any())
            {
                Title = "";
                allMealsLayout.IsVisible = false;
                noDietContentLayout.IsVisible = true;
                loadingIndicator.IsVisible = false;
                // DEĞİŞİKLİK: Başlığın gizli kaldığından emin ol
                pageTitleLabel.IsVisible = false;
                return;
            }
            
            // DEĞİŞİKLİK: Diyet varsa başlığı göster
            pageTitleLabel.IsVisible = true;

            Title = "";
            allMealsLayout.IsVisible = true;
            noDietContentLayout.IsVisible = false;
            allMealsLayout.Children.Clear();

            _currentProgress = await Database.GetOrCreateMealProgress(user.Id, diet.Id, DateTime.Today);
            totalCaloriesLabel.Text = $"Günlük Hedef: {diet.Calories:F0} kcal";

            var day1Meals = diet.DailyMealPlans[0];

            foreach (var mealEntry in day1Meals.OrderBy(m => GetMealOrder(m.Key)))
            {
                var mealKey = mealEntry.Key;
                var mealPlan = mealEntry.Value;

                var foodsLayout = new VerticalStackLayout { Spacing = 5 };
                var altButton = CreateAlternativeButton(mealKey);
                var completeButton = CreateMealCompleteButton(mealKey);

                altButton.Clicked += (s, e) =>
                {
                    if (!_isShowingAlternative.ContainsKey(mealKey)) _isShowingAlternative[mealKey] = false;
                    _isShowingAlternative[mealKey] = !_isShowingAlternative[mealKey];
                    PopulateMealLayout(foodsLayout, mealPlan, mealKey, altButton);
                };

                UpdateButtonAppearance(completeButton, _currentProgress.IsMealCompleted(mealKey));
                PopulateMealLayout(foodsLayout, mealPlan, mealKey, altButton);

                var mealSection = CreateMealSectionView(TranslateMealKey(mealKey), GetMealIcon(mealKey), foodsLayout, altButton, completeButton);
                allMealsLayout.Children.Add(mealSection);
                allMealsLayout.Children.Add(CreateSeparator());
                
                await Task.Delay(50);
            }

            if (allMealsLayout.Children.Count > 0)
            {
                allMealsLayout.Children.RemoveAt(allMealsLayout.Children.Count - 1);
            }

            loadingIndicator.IsVisible = false;
        }

        private async void OnMealCompleteButtonClicked(object sender, EventArgs e)
        {
            if (sender is not Button clickedButton || clickedButton.CommandParameter is not string mealKey) return;
            if (_currentProgress == null) { await DisplayAlert("Hata", "İlerleme verisi bulunamadı.", "Tamam"); return; }

            bool wasCompleted = _currentProgress.IsMealCompleted(mealKey);
            _currentProgress.ToggleMealCompletion(mealKey);

            UpdateButtonAppearance(clickedButton, !wasCompleted);
            await Database.UpdateMealProgress(_currentProgress);

            if (!wasCompleted)
            {
                string randomMessage = motivationalMessages[random.Next(motivationalMessages.Count)];
                await DisplayAlert("Tebrikler!", randomMessage, "Süper!");
            }
        }

        private void PopulateMealLayout(VerticalStackLayout foodsLayout, MealPlan mealPlan, string mealKey, Button altButton)
        {
            foodsLayout.Children.Clear();
            if (!_isShowingAlternative.ContainsKey(mealKey)) _isShowingAlternative[mealKey] = false;

            List<FoodDetailModel> foodsToShow;
            bool isShowingAlt = _isShowingAlternative[mealKey];

            if (isShowingAlt && mealPlan.HasAlternative)
            {
                foodsToShow = mealPlan.AlternativeFoodItems;
                altButton.Text = "Ana Öğünü Göster";
            }
            else
            {
                foodsToShow = mealPlan.PrimaryFoodItems;
                altButton.Text = "Alternatifi Göster";
            }

            if (foodsToShow == null || !foodsToShow.Any())
            {
                foodsLayout.Children.Add(new Label { Text = "Bu öğün için yiyecek listesi boş." });
            }
            else
            {
                foreach (var food in foodsToShow)
                    foodsLayout.Children.Add(CreateFoodDetailView(food));
            }

            altButton.IsVisible = mealPlan.HasAlternative;
        }

        private Button CreateMealCompleteButton(string mealKey)
        {
            var button = new Button
            {
                HeightRequest = 40,
                CornerRadius = 20,
                FontAttributes = FontAttributes.Bold,
                FontSize = 14,
                Padding = new Thickness(15, 0),
                HorizontalOptions = LayoutOptions.End,
                CommandParameter = mealKey
            };
            button.Clicked += OnMealCompleteButtonClicked;
            return button;
        }

        private Button CreateAlternativeButton(string mealKey)
        {
            return new Button
            {
                Text = "Alternatifi Göster",
                FontSize = 12,
                BackgroundColor = AccentColorPink,
                TextColor = DarkPrimaryColor,
                Padding = new Thickness(10, 5),
                HeightRequest = 38,
                CornerRadius = 19,
                Margin = new Thickness(0, 8, 0, 8),
                HorizontalOptions = LayoutOptions.End,
                CommandParameter = mealKey
            };
        }

        private void UpdateButtonAppearance(Button button, bool isCompleted)
        {
            if (isCompleted)
            {
                button.Text = "Tamamlandı ✔";
                button.BackgroundColor = DarkPrimaryColor;
                button.TextColor = TextColorOnDark;
                button.BorderColor = Colors.Transparent;
                button.BorderWidth = 0;
            }
            else
            {
                button.Text = "Tamamla";
                button.BackgroundColor = CardBackgroundColor;
                button.TextColor = DarkPrimaryColor;
                button.BorderColor = DarkPrimaryColor;
                button.BorderWidth = 1.5;
            }
        }

        private View CreateFoodDetailView(FoodDetailModel food)
        {
            var grid = new Grid();
            var namePortionStack = new VerticalStackLayout { Spacing = 0 };
            namePortionStack.Children.Add(new Label { Text = food.Name, FontAttributes = FontAttributes.Bold, TextColor = DarkPrimaryColor });
            namePortionStack.Children.Add(new Label { Text = $"Porsiyon: {food.Portion}", FontSize = 12, TextColor = Colors.DarkSlateGray });
            grid.Add(namePortionStack, 0, 0);
            var macrosStack = new VerticalStackLayout { Spacing = 0, HorizontalOptions = LayoutOptions.End };
            macrosStack.Children.Add(new Label { Text = $"🔥 {food.Calories:F0} kcal", FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = AccentColorPink, HorizontalTextAlignment = TextAlignment.End });
            var pcfStack = new StackLayout { Orientation = StackOrientation.Horizontal, Spacing = 8, HorizontalOptions = LayoutOptions.End };
            pcfStack.Children.Add(new Label { Text = $"P: {food.Protein:F0}g", FontSize = 11, TextColor = Color.FromHex("#4CAF50") });
            pcfStack.Children.Add(new Label { Text = $"C: {food.Carbs:F0}g", FontSize = 11, TextColor = Color.FromHex("#2196F3") });
            pcfStack.Children.Add(new Label { Text = $"F: {food.Fat:F0}g", FontSize = 11, TextColor = Color.FromHex("#FFC107") });
            macrosStack.Children.Add(pcfStack);
            grid.Add(macrosStack, 1, 0);
            return new Frame { CornerRadius = 8, Padding = new Thickness(10, 8), BackgroundColor = CardBackgroundColor, BorderColor = SubtleGrayBorder, HasShadow = false, Content = grid };
        }

        private StackLayout CreateMealSectionView(string title, string icon, View foodsView, Button altButton, Button completeButton)
        {
            var headerStack = new StackLayout { Orientation = StackOrientation.Horizontal, Spacing = 10, HorizontalOptions = LayoutOptions.Start, Children = { new Label { Text = icon, FontSize = 22, VerticalOptions = LayoutOptions.Center }, new Label { Text = title, FontSize = 20, FontAttributes = FontAttributes.Bold, TextColor = DarkPrimaryColor, VerticalOptions = LayoutOptions.Center } } };
            var buttonGrid = new Grid { ColumnSpacing = 10, ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto }, new ColumnDefinition { Width = GridLength.Auto } } };
            Grid.SetColumn(altButton, 1);
            buttonGrid.Children.Add(altButton);
            if (completeButton != null)
            {
                Grid.SetColumn(completeButton, 2);
                buttonGrid.Children.Add(completeButton);
            }
            return new StackLayout { Spacing = 10, Children = { headerStack, new Frame { CornerRadius = 12, Padding = 15, BackgroundColor = CardBackgroundColor, HasShadow = false, BorderColor = AccentColorPink, Content = new StackLayout { Spacing = 10, Children = { foodsView, buttonGrid } } } } };
        }

        private BoxView CreateSeparator() => new BoxView { Color = SubtleGrayBorder, HeightRequest = 1, Margin = new Thickness(0, 10, 0, 10) };
        private string TranslateMealKey(string mealKey) => mealKey switch { "Breakfast" => "Kahvaltı", "Lunch" => "Öğle Yemeği", "Dinner" => "Akşam Yemeği", "Snack1" => "Ara Öğün 1", "Snack2" => "Ara Öğün 2", "Snack" => "Ara Öğün", _ => mealKey };
        private int GetMealOrder(string mealKey) => mealKey switch { "Breakfast" => 1, "Snack1" => 2, "Lunch" => 3, "Snack2" => 4, "Dinner" => 5, "Snack" => 2, _ => 99 };
        private string GetMealIcon(string mealKey) => mealKey switch { "Breakfast" => "☀️", "Lunch" => "🍽️", "Dinner" => "🌙", "Snack1" => "🍎", "Snack2" => "🥜", "Snack" => "🍏", _ => "🍴" };
    }
}