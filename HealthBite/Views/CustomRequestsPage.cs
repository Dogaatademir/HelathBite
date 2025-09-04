// Dosya: Views/CustomRequestsPage.cs (YENİ DOSYA)

using Microsoft.Maui.Controls;

namespace HealthBite.Views
{
    public class CustomRequestsPage : ContentPage
    {
        private Editor textEditor;
        public CustomRequestsPage()
        {
            Title = "Özel İsteklerim";
            BackgroundColor = Color.FromRgb(246, 247, 249);

            textEditor = new Editor
            {
                Placeholder = "Örnek: Sadece hafta içi antrenman yapmak istiyorum. Cumartesi ve Pazar günleri dinlenme günü olmalı. Kardiyo antrenmanlarına ağırlık verilsin.",
                AutoSize = EditorAutoSizeOption.TextChanges,
                HeightRequest = 250,
                Margin = 20,
                BackgroundColor = Colors.White
            };
            textEditor.Text = Preferences.Get("CustomRequests", "");
            Content = new ScrollView { Content = textEditor };
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            // Sayfadan çıkılırken girilen metni kaydet
            Preferences.Set("CustomRequests", textEditor.Text);
        }
    }
}