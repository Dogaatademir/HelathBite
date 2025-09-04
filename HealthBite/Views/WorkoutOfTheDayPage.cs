using HealthBite.Data;
using HealthBite.Models;
using HealthBite.Services;
using Microsoft.Maui.Controls;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HealthBite.Views
{
    public class WorkoutOfTheDayPage : ContentPage
    {
        private WorkoutDay _workoutDay;
        private Button completeButton;
        private bool _isCompleted = false;

        // UI Elementleri
        private ActivityIndicator loadingIndicator;
        private StackLayout noProgramContentLayout;
        private StackLayout restDayContentLayout;
        private Grid mainWorkoutContentLayout;

        // Tema Renkleri
        private readonly Color PrimaryColor = Color.FromRgb(25, 54, 48);
        private readonly Color AccentColorPink = Color.FromRgb(228, 178, 179);
        private readonly Color PageBackgroundColor = Color.FromRgb(246, 247, 249);
        private readonly Color CardBackgroundColor = Colors.White;
        private readonly Color ShadowColor = Color.FromHex("#E0E0E0");
        private readonly Color CompletedColor = Color.FromHex("#4CAF50");

        public WorkoutOfTheDayPage()
        {
            Shell.SetBackgroundColor(this, PageBackgroundColor);
            Shell.SetForegroundColor(this, Color.FromHex("#343A40"));
            Title = "";
            BackgroundColor = PageBackgroundColor;

            loadingIndicator = new ActivityIndicator { IsRunning = true, IsVisible = true, Color = PrimaryColor, VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.Center };

            var noProgramIcon = new Label { Text = "🏋️‍♂️", FontSize = 48, HorizontalOptions = LayoutOptions.Center };
            var noProgramLabel = new Label { Text = "Henüz bir antrenman programı seçmediniz.", FontSize = 18, TextColor = PrimaryColor, HorizontalTextAlignment = TextAlignment.Center };
            var goToProgramsButton = new Button { Text = "Antrenman Programlarını Görüntüle", BackgroundColor = AccentColorPink, TextColor = PrimaryColor, FontAttributes = FontAttributes.Bold, CornerRadius = 25, HeightRequest = 50, Margin = new Thickness(0, 20, 0, 0) };
            goToProgramsButton.Clicked += async (s, e) => await Shell.Current.GoToAsync($"//{nameof(TrainingProgramsPage)}");
            noProgramContentLayout = new StackLayout { Spacing = 15, VerticalOptions = LayoutOptions.Center, Padding = 30, IsVisible = false, Children = { noProgramIcon, noProgramLabel, goToProgramsButton } };

            restDayContentLayout = new StackLayout { IsVisible = false };
            mainWorkoutContentLayout = new Grid { IsVisible = false };
            
            Content = new Grid
            {
                Children = { mainWorkoutContentLayout, restDayContentLayout, noProgramContentLayout, loadingIndicator }
            };
        }
        
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            loadingIndicator.IsVisible = true;
            mainWorkoutContentLayout.IsVisible = false;
            restDayContentLayout.IsVisible = false;
            noProgramContentLayout.IsVisible = false;

            var user = SessionManager.GetCurrentUser();
            if (user == null)
            {
                await Shell.Current.GoToAsync($"//{nameof(LoginPage)}");
                loadingIndicator.IsVisible = false;
                return;
            }

            var trainingProgram = SessionManager.GetCurrentTrainingProgram();
            if (trainingProgram == null)
            {
                loadingIndicator.IsVisible = false;
                noProgramContentLayout.IsVisible = true;
                return;
            }

            var startDate = Preferences.Get($"TrainingProgramStartDate_{user.Id}", DateTime.MinValue);
            if (startDate == DateTime.MinValue)
            {
                await DisplayAlert("Program Başlamamış", "Seçili programınız henüz başlamadı. Lütfen programı başlatın.", "Tamam");
                await Shell.Current.GoToAsync($"//{nameof(TrainingProgramsPage)}");
                loadingIndicator.IsVisible = false;
                return;
            }

            int daysIntoProgram = (DateTime.Today - startDate.Date).Days;
            int dayOfWeekIndex = daysIntoProgram % 7;
            WorkoutDay todayWorkout = (dayOfWeekIndex >= 0 && dayOfWeekIndex < trainingProgram.WeeklySchedule.Count)
                                      ? trainingProgram.WeeklySchedule[dayOfWeekIndex]
                                      : null;

            if (todayWorkout != null && todayWorkout.Exercises.Any())
            {
                BuildUserInterface(todayWorkout);
                await LoadCompletionStatus();
            }
            else
            {
                BuildRestDayInterface();
            }

            loadingIndicator.IsVisible = false;
        }

        private void BuildUserInterface(WorkoutDay workoutDay)
        {
            _workoutDay = workoutDay;
            
            var exerciseTemplate = new DataTemplate(() =>
            {
                var nameLabel = new Label { FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = PrimaryColor };
                nameLabel.SetBinding(Label.TextProperty, nameof(Exercise.Name));
                var setsLabel = new Label { FontSize = 16 };
                setsLabel.SetBinding(Label.TextProperty, nameof(Exercise.Sets), stringFormat: "Set: {0}");
                var repsLabel = new Label { FontSize = 16 };
                repsLabel.SetBinding(Label.TextProperty, nameof(Exercise.Reps), stringFormat: "Tekrar: {0}");
                var restLabel = new Label { FontSize = 16 };
                restLabel.SetBinding(Label.TextProperty, nameof(Exercise.RestPeriod), stringFormat: "Dinlenme: {0}");
                var exerciseDetailsLayout = new VerticalStackLayout { Spacing = 8, Children = { setsLabel, repsLabel, restLabel } };

                return new Frame { Padding = 15, Margin = new Thickness(0), CornerRadius = 12, BackgroundColor = CardBackgroundColor, BorderColor = AccentColorPink, HasShadow = false, Content = new VerticalStackLayout { Spacing = 10, Children = { nameLabel, new BoxView { HeightRequest = 1, Color = ShadowColor }, exerciseDetailsLayout } } };
            });

            var collectionView = new CollectionView { ItemsSource = _workoutDay.Exercises, ItemTemplate = exerciseTemplate, SelectionMode = SelectionMode.None, Margin = new Thickness(20, 0), ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical) { ItemSpacing = 20 } };
            var headerLayout = new VerticalStackLayout { Padding = 20, Children = { new Label { Text = _workoutDay.DayName, FontSize = 26, FontAttributes = FontAttributes.Bold, TextColor = PrimaryColor, HorizontalOptions = LayoutOptions.Center }, new Label { Text = "Bugünkü hedeflerini tamamla!", FontSize = 16, TextColor = Color.FromHex("#6C757D"), HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 0, 0, 10) } } };
            
            completeButton = new Button { FontAttributes = FontAttributes.Bold, TextColor = PrimaryColor, Margin = 20, HeightRequest = 50, CornerRadius = 25 };
            completeButton.Clicked += OnCompleteButtonClicked;

            var mainGrid = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Star),
                    new RowDefinition(GridLength.Auto)
                }
            };

            var scrollableContent = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Children = { headerLayout, collectionView }
                }
            };

            // ====================== DÜZELTME ======================
            // Elemanlar, yan yana değil, alt alta durmaları için
            // Grid'in 0. sütununa ve farklı satırlarına eklendi.
            mainGrid.Add(scrollableContent, 0, 0); // Sütun 0, Satır 0
            mainGrid.Add(completeButton, 0, 1);    // Sütun 0, Satır 1
            // ====================== DÜZELTME SONU =================

            mainWorkoutContentLayout.Children.Clear();
            mainWorkoutContentLayout.Children.Add(mainGrid);
            mainWorkoutContentLayout.IsVisible = true;
        }

        private void BuildRestDayInterface()
        {
            var content = new VerticalStackLayout
            {
                VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.Center, Spacing = 15, Padding = 30,
                Children = { new Label { Text = "🧘‍♂️", FontSize = 48, HorizontalOptions = LayoutOptions.Center }, new Label { Text = "Bugün Dinlenme Günü", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = PrimaryColor }, new Label { Text = "Vücudunun yenilenmesi için dinlenmek de antrenmanın bir parçasıdır. İyi dinlenmeler!", FontSize = 16, HorizontalTextAlignment = TextAlignment.Center } }
            };
            
            restDayContentLayout.Children.Clear();
            restDayContentLayout.Children.Add(content);
            restDayContentLayout.IsVisible = true;
        }

        private async Task LoadCompletionStatus()
        {
            if (_workoutDay == null || completeButton == null) return;
            var user = SessionManager.GetCurrentUser();
            if (user == null) return;
            var progress = await Database.GetTrainingProgressForDay(user.Id, DateTime.Today);
            _isCompleted = progress?.IsCompleted ?? false;
            UpdateButtonAppearance();
        }

        private void UpdateButtonAppearance()
        {
            if (completeButton == null) return;
            if (_isCompleted) { completeButton.Text = "Antrenman Tamamlandı ✔"; completeButton.BackgroundColor = CompletedColor; completeButton.TextColor = Colors.White; }
            else { completeButton.Text = "Antrenmanı Tamamla"; completeButton.BackgroundColor = AccentColorPink; completeButton.TextColor = PrimaryColor; }
        }

        private async void OnCompleteButtonClicked(object sender, EventArgs e)
        {
            var user = SessionManager.GetCurrentUser();
            if (user == null) return;

            _isCompleted = !_isCompleted;
            await Database.MarkTrainingDay(user.Id, DateTime.Today, _isCompleted);
            UpdateButtonAppearance();

            if (_isCompleted) { await DisplayAlert("Tebrikler!", "Bugünkü antrenmanını tamamladın. Harika iş!", "Tamam"); }
            
            MessagingCenter.Send(this, "UpdateTrainingProgress");

            if (Navigation.NavigationStack.Count > 1) { await Navigation.PopAsync(); }
        }
    }
}