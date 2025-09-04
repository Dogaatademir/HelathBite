// Dosya: Views/MedicalConditionsPage.cs (DÜZELTİLMİŞ HALİ)

using Microsoft.Maui.Controls;
using Microsoft.Maui.Layouts; // <--- HATA İÇİN BU SATIRI EKLEYİN
using System.Collections.Generic;
using System.Linq;

namespace HealthBite.Views
{
    public class MedicalConditionsPage : ContentPage
    {
        private readonly List<string> _allConditions = new List<string>
        {
            "Diyabet (Tip 2)", "Yüksek Tansiyon (Hipertansiyon)", "Polikistik Over Sendromu (PCOS)",
            "İnsülin Direnci", "Yüksek Kolesterol", "Hipotiroidi", "Çölyak Hastalığı", "Laktoz İntoleransı"
        };
        private FlexLayout flexLayout;

        public MedicalConditionsPage()
        {
            Title = "Hastalıklarım";
            BackgroundColor = Color.FromRgb(246, 247, 249);

            flexLayout = new FlexLayout
            {
                // Artık bu satırlar hata vermeyecektir.
                Direction = FlexDirection.Row,
                Wrap = FlexWrap.Wrap,
                JustifyContent = FlexJustify.Start,
                AlignItems = FlexAlignItems.Start,
                Margin = new Thickness(10)
            };

            // Kaydedilmiş seçimleri yükle
            var savedConditions = Preferences.Get("MedicalConditions", "").Split(';', System.StringSplitOptions.RemoveEmptyEntries);

            foreach (var condition in _allConditions)
            {
                flexLayout.Children.Add(CreateCheckableButton(condition, savedConditions.Contains(condition)));
            }

            Content = new ScrollView { Content = flexLayout };
        }

        private View CreateCheckableButton(string text, bool isChecked)
        {
            var button = new Button
            {
                Text = text,
                CornerRadius = 15,
                Margin = 5,
                BindingContext = isChecked // Başlangıç durumunu saklamak için
            };

            UpdateAppearance(button, isChecked);

            button.Clicked += (sender, args) =>
            {
                var btn = (Button)sender;
                bool currentState = (bool)btn.BindingContext;
                btn.BindingContext = !currentState;
                UpdateAppearance(btn, !currentState);
                SaveSelection();
            };
            return button;
        }

        private void UpdateAppearance(Button button, bool isSelected)
        {
            if (isSelected)
            {
                button.BackgroundColor = Color.FromRgb(25, 54, 48); // DarkPrimaryColor
                button.TextColor = Colors.White;
                button.BorderWidth = 0;
            }
            else
            {
                button.BackgroundColor = Colors.White;
                button.TextColor = Color.FromRgb(25, 54, 48);
                button.BorderColor = Color.FromRgb(228, 178, 179); // AccentColorPink
                button.BorderWidth = 1;
            }
        }

        private void SaveSelection()
        {
            var selectedConditions = flexLayout.Children
                .OfType<Button>()
                .Where(btn => (bool)btn.BindingContext)
                .Select(btn => btn.Text)
                .ToList();

            Preferences.Set("MedicalConditions", string.Join(";", selectedConditions));
        }
    }
}