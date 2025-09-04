// Dosya: Views/FoodPreferencesPage.cs (YENİ DOSYA)

using Microsoft.Maui.Controls;

namespace HealthBite.Views
{
    public class FoodPreferencesPage : ContentPage
    {
        private Editor textEditor;
        public FoodPreferencesPage()
        {
            Title = "Alerjiler ve Sevilmeyenler";
            BackgroundColor = Color.FromRgb(246, 247, 249);

            textEditor = new Editor
            {
                Placeholder = "Örnek: Yer fıstığına alerjim var. Pırasa ve bamya yemek istemiyorum.",
                AutoSize = EditorAutoSizeOption.TextChanges,
                HeightRequest = 250,
                Margin = 20,
                BackgroundColor = Colors.White
            };
            textEditor.Text = Preferences.Get("FoodPreferences", "");
            Content = new ScrollView { Content = textEditor };
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            // Sayfadan çıkılırken girilen metni kaydet
            Preferences.Set("FoodPreferences", textEditor.Text);
        }
    }
}