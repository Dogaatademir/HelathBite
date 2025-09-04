// Dosya: AppShell.cs (Tam ve Güncel Hali)

using HealthBite.Views;
using HealthBite.Services;
using Microsoft.Maui.Controls.Shapes;

namespace HealthBite;

public class AppShell : Shell
{
    public AppShell()
    {
        // 1. Rota Kayıtları (Tüm sayfalar, yeniler dahil)
        Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
        Routing.RegisterRoute(nameof(SignupPage), typeof(SignupPage));
        Routing.RegisterRoute(nameof(SignupDetailsPage), typeof(SignupDetailsPage));
        Routing.RegisterRoute(nameof(DashboardPage), typeof(DashboardPage));
        Routing.RegisterRoute(nameof(DietProgramsPage), typeof(DietProgramsPage));
        Routing.RegisterRoute(nameof(DailyMealCheckPage), typeof(DailyMealCheckPage));
        Routing.RegisterRoute(nameof(WelcomePage), typeof(WelcomePage));
        Routing.RegisterRoute(nameof(WeightHistoryPage), typeof(WeightHistoryPage));
        Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
        Routing.RegisterRoute(nameof(ChangePasswordPage), typeof(ChangePasswordPage));
        Routing.RegisterRoute(nameof(ChangeEmailPage), typeof(ChangeEmailPage));
        Routing.RegisterRoute(nameof(TrainingProgramsPage), typeof(TrainingProgramsPage));
        Routing.RegisterRoute(nameof(TrainingProgramDetailPage), typeof(TrainingProgramDetailPage));
        Routing.RegisterRoute(nameof(WorkoutOfTheDayPage), typeof(WorkoutOfTheDayPage));
        Routing.RegisterRoute(nameof(WaterIntakeDetailPage), typeof(WaterIntakeDetailPage));
        Routing.RegisterRoute(nameof(EmailCheckPage), typeof(EmailCheckPage));
        Routing.RegisterRoute(nameof(ForgotPasswordEnterEmailPage), typeof(ForgotPasswordEnterEmailPage));
        Routing.RegisterRoute(nameof(ForgotPasswordVerifyCodePage), typeof(ForgotPasswordVerifyCodePage));
        Routing.RegisterRoute(nameof(ForgotPasswordResetPasswordPage), typeof(ForgotPasswordResetPasswordPage));
        Routing.RegisterRoute(nameof(Views.DietDetailPage), typeof(Views.DietDetailPage));
        Routing.RegisterRoute(nameof(NutritionPopupPage), typeof(NutritionPopupPage));
        Routing.RegisterRoute(nameof(Views.RecommendedDietPage), typeof(Views.RecommendedDietPage));
        Routing.RegisterRoute(nameof(ChangeEmailVerifyCodePage), typeof(ChangeEmailVerifyCodePage));
        
        // Yapay Zeka Planlayıcı Sayfaları için Rota Kayıtları
        Routing.RegisterRoute(nameof(HealthProfilePage), typeof(HealthProfilePage));
        Routing.RegisterRoute(nameof(MedicalConditionsPage), typeof(MedicalConditionsPage));
        Routing.RegisterRoute(nameof(FoodPreferencesPage), typeof(FoodPreferencesPage));
        Routing.RegisterRoute(nameof(CustomRequestsPage), typeof(CustomRequestsPage));
        

        // 2. Genel Shell Ayarları
        this.FlyoutBehavior = FlyoutBehavior.Flyout;
        this.FlyoutWidth = DeviceInfo.Platform == DevicePlatform.WinUI ? 350 : 280;
        this.FlyoutBackgroundColor = Color.FromHex("#29443F");
        this.FlyoutBackdrop = new SolidColorBrush(Color.FromRgba(0, 0, 0, 0.6));

        // 3. Flyout Header (Başlık Alanı)
        var flyoutHeader = new StackLayout
        {
            Padding = new Thickness(20, 40, 20, 20),
            BackgroundColor = Color.FromHex("#29443F"),
            Children =
            {
                new Label
                {
                    Text = "HealthBite",
                    TextColor = Color.FromHex("#E4C2C1"),
                    FontSize = 28,
                    FontAttributes = FontAttributes.Bold,
                    HorizontalTextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 10, 0, 0)
                },
                new Label
                {
                     Text = "Fuel Your Body, Nourish Your Life.",
                    TextColor = Colors.WhiteSmoke,
                    FontSize = 14,
                    HorizontalTextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 3, 0, 0)
                }
            }
        };
        this.FlyoutHeader = flyoutHeader;

        // 4. Flyout Footer (Alt Alan - Çıkış Yap Butonu)
        var logoutButton = new Button
        {
            Text = "Çıkış Yap",
            TextColor = Colors.Red,
            BackgroundColor = Colors.Transparent,
            FontAttributes = FontAttributes.Bold,
            FontSize = 16,
            Margin = new Thickness(20, 10, 20, 20),
            HeightRequest = 45,
            CornerRadius = 22,
            BorderColor = Colors.Red,
            BorderWidth = 1
        };
        logoutButton.Clicked += async (s, e) =>
        {
            bool confirm = await Shell.Current.DisplayAlert("Çıkış", "Uygulamadan çıkmak istediğinizden emin misiniz?", "Evet", "Hayır");
            if (confirm)
            {
                SessionManager.ClearSession();
                await Shell.Current.GoToAsync($"//{nameof(WelcomePage)}");
                Shell.Current.FlyoutIsPresented = false;
            }
        };
        this.FlyoutFooter = new StackLayout { Children = { logoutButton } };

        // 5. ItemTemplate (Menü Öğesi Şablonu)
        var flyoutItemTemplate = new DataTemplate(() =>
        {
            var grid = new Grid
            {
                ColumnSpacing = 15,
                Padding = new Thickness(25, 18),
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = 0 },
                    new ColumnDefinition { Width = GridLength.Star }
                }
            };

            var label = new Label
            {
                VerticalTextAlignment = TextAlignment.Center,
                TextColor = Color.FromHex("#E4C2C1"),
                FontSize = 17,
                FontAttributes = FontAttributes.None
            };
            label.SetBinding(Label.TextProperty, nameof(FlyoutItem.Title));

            grid.Children.Add(label);
            Grid.SetColumn(label, 1);

            return grid;
        });
        this.ItemTemplate = flyoutItemTemplate;

        // 6. Shell Öğeleri (WelcomePage ve Flyout Menü Öğeleri)
        var welcomeShellContent = new ShellContent
        {
            Title = "Welcome",
            Route = nameof(WelcomePage),
            ContentTemplate = new DataTemplate(typeof(WelcomePage))
        };
        Shell.SetFlyoutItemIsVisible(welcomeShellContent, false);
        Items.Add(welcomeShellContent);

        // Anasayfa
        var dashboardFlyoutItem = new FlyoutItem
        {
            Title = "Anasayfa",
            Route = nameof(DashboardPage),
            Items =
            {
                new ShellContent
                {
                    Title = "Anasayfa",
                    ContentTemplate = new DataTemplate(typeof(DashboardPage)),
                    Route = nameof(DashboardPage)
                }
            }
        };
        Shell.SetNavBarIsVisible(dashboardFlyoutItem, true);
        Items.Add(dashboardFlyoutItem);
        
        // --- YENİ EKLENEN MENÜ ÖĞESİ ---
        // Kişisel Plan Oluşturucu (AI)
        var aiPlannerFlyoutItem = new FlyoutItem
        {
            Title = "✨ Kişisel Plan Oluştur (AI)",
            Route = nameof(HealthProfilePage),
            Items =
            {
                new ShellContent
                {
                    Title = "Kişisel Plan Oluşturucu",
                    ContentTemplate = new DataTemplate(typeof(HealthProfilePage)),
                    Route = nameof(HealthProfilePage)
                }
            }
        };
        Items.Add(aiPlannerFlyoutItem);
        // --- YENİ ÖĞE SONU ---

        // Diğer menü öğeleri
        Items.Add(new FlyoutItem { Title = "Diyet Programlarım", Route = nameof(DietProgramsPage), Items = { new ShellContent { Title = "Diyet Programlarım", ContentTemplate = new DataTemplate(typeof(DietProgramsPage)), Route = nameof(DietProgramsPage) } } });
        Items.Add(new FlyoutItem { Title = "Günlük Öğün Takibi", Route = nameof(DailyMealCheckPage), Items = { new ShellContent { Title = "Günlük Öğün Takibi", ContentTemplate = new DataTemplate(typeof(DailyMealCheckPage)), Route = nameof(DailyMealCheckPage) } } });
        Items.Add(new FlyoutItem { Title = "Antrenman Programları", Route = nameof(TrainingProgramsPage), Items = { new ShellContent { Title = "Antrenman Programları", ContentTemplate = new DataTemplate(typeof(TrainingProgramsPage)), Route = nameof(TrainingProgramsPage) } } });
        Items.Add(new FlyoutItem { Title = "Günlük Antrenman Takibi", Route = nameof(WorkoutOfTheDayPage), Items = { new ShellContent { Title = "Günlük Antrenman Takibi", ContentTemplate = new DataTemplate(typeof(WorkoutOfTheDayPage)), Route = nameof(WorkoutOfTheDayPage) } } });
        Items.Add(new FlyoutItem { Title = "Kilo Geçmişim", Route = nameof(WeightHistoryPage), Items = { new ShellContent { Title = "Kilo Geçmişim", ContentTemplate = new DataTemplate(typeof(WeightHistoryPage)), Route = nameof(WeightHistoryPage) } } });
        Items.Add(new FlyoutItem { Title = "Ayarlar", Route = nameof(SettingsPage), Items = { new ShellContent { Title = "Ayarlar", ContentTemplate = new DataTemplate(typeof(SettingsPage)), Route = nameof(SettingsPage) } } });
    }
}