using Microsoft.Maui.Controls;
using System;

namespace HealthBite.Views
{
    [QueryProperty(nameof(UserId), "userId")]
    [QueryProperty(nameof(CorrectCode), "code")]
    public class ForgotPasswordVerifyCodePage : ContentPage
    {
        public string UserId { get; set; }
        public string CorrectCode { get; set; }
        
        private Entry codeEntry;
        private Label errorLabel;

        public ForgotPasswordVerifyCodePage()
        {
            Shell.SetBackgroundColor(this, Color.FromHex("#29443F"));
            Shell.SetForegroundColor(this, Color.FromHex("#E4C2C1"));
            Title = "";
            BackgroundColor = Color.FromHex("#29443F");

            // DEĞİŞİKLİK: Giriş alanı, tutarlı stil için helper metot ile oluşturuldu.
            codeEntry = CreateStyledEntry("6 Haneli Kod", Keyboard.Numeric);
            // Orijinal özellikler korunuyor
            codeEntry.MaxLength = 6;
            codeEntry.HorizontalTextAlignment = TextAlignment.Center;
            codeEntry.FontSize = 22;
            
            var verifyButton = new Button
            {
                Text = "Kodu Doğrula",
                BackgroundColor = Color.FromHex("#E4C2C1"),
                TextColor = Color.FromHex("#29443F"),
                FontAttributes = FontAttributes.Bold,
                CornerRadius = 20,
                HeightRequest = 50,
                Margin = new Thickness(0, 10)
            };
            verifyButton.Clicked += OnVerifyClicked;

            errorLabel = new Label { TextColor = Colors.Red, IsVisible = false, HorizontalOptions = LayoutOptions.Center };

            // DÜZELTME: Layout, ScrollView içine alındı.
            Content = new ScrollView
            {
                Content = new StackLayout
                {
                    Padding = 30,
                    Spacing = 20,
                    VerticalOptions = LayoutOptions.Center,
                    Children =
                    {
                        new Label { Text = "E-postanıza gelen kodu girin.", FontSize = 18, TextColor = Colors.WhiteSmoke, HorizontalOptions = LayoutOptions.Center },
                        // DEĞİŞİKLİK: Giriş alanı etiket ve çerçeve ile sarmalandı.
                        CreateLabeledField("Doğrulama Kodu", codeEntry),
                        verifyButton,
                        errorLabel
                    }
                }
            };
        }

        private async void OnVerifyClicked(object sender, EventArgs e)
        {
            if (codeEntry.Text == CorrectCode)
            {
                errorLabel.IsVisible = false;
                await Shell.Current.GoToAsync($"{nameof(ForgotPasswordResetPasswordPage)}?userId={UserId}");
            }
            else
            {
                errorLabel.Text = "Hatalı kod girdiniz.";
                errorLabel.IsVisible = true;
            }
        }

        // YENİ METOT: Tutarlı bir görünüm için eklendi.
        private Entry CreateStyledEntry(string placeholder, Keyboard keyboard = null, bool isPassword = false)
        {
            return new Entry { Placeholder = placeholder, PlaceholderColor = Color.FromArgb("#666666"), Keyboard = keyboard ?? Keyboard.Default, IsPassword = isPassword, BackgroundColor = Colors.Transparent, TextColor = Colors.Black, HeightRequest = 45 };
        }

        // YENİ METOT: Tutarlı bir görünüm için eklendi.
        private View CreateLabeledField(string labelText, Entry entry)
        {
            return new StackLayout 
            { 
                Spacing = 6, 
                Children = 
                { 
                    new Label { Text = labelText, TextColor = Color.FromHex("#E4C2C1"), FontAttributes = FontAttributes.Bold }, 
                    new Frame { CornerRadius = 12, Padding = new Thickness(12, 8), BackgroundColor = Colors.White, Content = entry, HasShadow = true } 
                } 
            };
        }
    }
}