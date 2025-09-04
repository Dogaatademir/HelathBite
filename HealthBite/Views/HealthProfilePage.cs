// Dosya: Views/HealthProfilePage.cs (YENİ DOSYA)

using Microsoft.Maui.Controls;

namespace HealthBite.Views
{
    public class HealthProfilePage : ContentPage
    {
        // Tema Renkleri
        private readonly Color DarkPrimaryColor = Color.FromRgb(25, 54, 48);
        private readonly Color AccentColorPink = Color.FromRgb(228, 178, 179);
        private readonly Color LightBackgroundColor = Color.FromRgb(246, 247, 249);

        public HealthProfilePage()
        {
            Title = "Sağlık Profilim";
            BackgroundColor = LightBackgroundColor;

            var titleLabel = new Label
            {
                Text = "Yapay Zeka Destekli Plan Oluşturucu",
                FontSize = 22,
                FontAttributes = FontAttributes.Bold,
                TextColor = DarkPrimaryColor,
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(20, 30, 20, 10)
            };

            var descriptionLabel = new Label
            {
                Text = "Size en uygun diyet ve antrenman programını oluşturabilmemiz için lütfen aşağıdaki bilgileri eksiksiz doldurun.",
                FontSize = 16,
                TextColor = Colors.DarkSlateGray,
                HorizontalTextAlignment = TextAlignment.Center,
                Margin = new Thickness(20, 0, 20, 30)
            };

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Spacing = 15,
                    Padding = 20,
                    Children =
                    {
                        titleLabel,
                        descriptionLabel,
                        CreateNavButton("Hastalıklarım", "Varsa teşhis konmuş hastalıklarınızı belirtin.", "MedicalConditionsPage"),
                        CreateNavButton("Alerjilerim ve Sevemediklerim", "Tüketmek istemediğiniz veya alerjiniz olan gıdaları listeleyin.", "FoodPreferencesPage"),
                        CreateNavButton("Özel İsteklerim", "Antrenman günleri gibi özel tercihlerinizi belirtin.", "CustomRequestsPage"),
                        CreateGeneratePlanButton()
                    }
                }
            };
        }

        private Frame CreateNavButton(string title, string description, string targetPage)
        {
            var button = new Frame
            {
                Padding = 20,
                CornerRadius = 15,
                BackgroundColor = Colors.White,
                BorderColor = AccentColorPink,
                HasShadow = false,
                Content = new VerticalStackLayout
                {
                    Spacing = 5,
                    Children =
                    {
                        new Label { Text = title, FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = DarkPrimaryColor },
                        new Label { Text = description, FontSize = 14, TextColor = Colors.DarkSlateGray }
                    }
                }
            };

            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += async (s, e) => await Shell.Current.GoToAsync(targetPage);
            button.GestureRecognizers.Add(tapGesture);

            return button;
        }

        private Button CreateGeneratePlanButton()
        {
            var button = new Button
            {
                Text = "Planımı Oluşturmaya Başla",
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.White,
                BackgroundColor = DarkPrimaryColor,
                HeightRequest = 55,
                CornerRadius = 25,
                Margin = new Thickness(0, 20, 0, 0)
            };

            button.Clicked += async (s, e) =>
            {
                // Bu butona tıklandığında, tüm verileri toplayıp AI servisine gönderecek olan
                // yeni bir sayfaya yönlendireceğiz. Bu sayfayı sonraki adımlarda oluşturacağız.
                await Shell.Current.GoToAsync("GeneratePlanPage");
            };
            return button;
        }
    }
}