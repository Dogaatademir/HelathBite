// HealthBite/Views/NutritionPopupPage.cs (YENİ DOSYA)

using Microsoft.Maui.Controls;
using System.Text;

namespace HealthBite.Views
{
    public class NutritionPopupPage : ContentPage
    {
        private readonly Color TextColorDark = Color.FromHex("#343A40");

        public NutritionPopupPage(double completedCalories, double totalCalories,
                                  double completedProtein, double totalProtein,
                                  double completedFat, double totalFat,
                                  double completedCarbs, double totalCarbs)
        {
            // Sayfanın arka planını yarı şeffaf yaparak "popup" hissi ver
            this.BackgroundColor = Colors.Black.WithAlpha(0.2f);

            // Başlık
            var titleLabel = new Label
            {
                Text = "Bugünkü Besin Değerleri",
                FontSize = 20,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromRgb(25, 54, 48), // PrimaryColor
                HorizontalOptions = LayoutOptions.Center, // Başlık ortalı
                Margin = new Thickness(0, 0, 0, 15)
            };

            // Ayırıcı çizgi
            var separator = new BoxView
            {
                HeightRequest = 1,
                Color = Color.FromRgb(228, 178, 179), // AccentColorPink
                Margin = new Thickness(0, 0, 0, 15)
            };

            // İçerik etiketlerini oluştur (sola yaslı)
            var caloriesLabel = CreateDetailLabel($"🔥 Toplam Kalori:", $"{completedCalories:F0} / {totalCalories:F0} kcal");
            var proteinLabel = CreateDetailLabel($"🥩 Toplam Protein:", $"{completedProtein:F1} / {totalProtein:F1} g");
            var fatLabel = CreateDetailLabel($"🥑 Toplam Yağ:", $"{completedFat:F1} / {totalFat:F1} g");
            var carbsLabel = CreateDetailLabel($"🍚 Toplam Karbonhidrat:", $"{completedCarbs:F1} / {totalCarbs:F1} g");

            // Kapat butonu
            var closeButton = new Button
            {
                Text = "Kapat",
                FontAttributes = FontAttributes.Bold,
                BackgroundColor = Color.FromRgb(25, 54, 48), // PrimaryColor
                TextColor = Colors.White,
                CornerRadius = 20,
                Margin = new Thickness(0, 20, 0, 0)
            };
            closeButton.Clicked += async (s, e) =>
            {
                // Modsal popup'ı kapat
                await Navigation.PopModalAsync(false);
            };

            // Tüm içeriği bir araya getir
            var contentLayout = new VerticalStackLayout
            {
                Children =
                {
                    titleLabel,
                    separator,
                    caloriesLabel,
                    proteinLabel,
                    fatLabel,
                    carbsLabel,
                    closeButton
                }
            };

            // İçeriği ortada duracak beyaz bir kart (Frame) içine koy
            Content = new Frame
            {
                Content = contentLayout,
                CornerRadius = 15,
                Padding = 20,
                BorderColor = Color.FromRgb(228, 178, 179),
                HasShadow = false,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(25)
            };
        }

        // Etiket oluşturmayı kolaylaştıran yardımcı metod
        private Label CreateDetailLabel(string title, string value)
        {
            var label = new Label
            {
                FormattedText = new FormattedString
                {
                    Spans =
                    {
                        new Span { Text = title + " ", TextColor = TextColorDark },
                        new Span { Text = value , TextColor = TextColorDark}
                    }
                },
                HorizontalOptions = LayoutOptions.Start, // Metni sola yasla
                FontSize = 16,
                Margin = new Thickness(0, 5)
            };
            return label;
        }

        // Android'de geri tuşuna basıldığında popup'ın kapanmasını engellemek için
        protected override bool OnBackButtonPressed()
        {
            return true;
        }
    }
}