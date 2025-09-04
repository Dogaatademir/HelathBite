// YENİ DOSYA: Views/ChangeEmailVerifyCodePage.cs

using HealthBite.Data;
using HealthBite.Services;
using Microsoft.Maui.Controls;
using System;

namespace HealthBite.Views
{
    [QueryProperty(nameof(UserId), "userId")]
    [QueryProperty(nameof(NewEmail), "newEmail")]
    [QueryProperty(nameof(CorrectCode), "code")]
    public class ChangeEmailVerifyCodePage : ContentPage
    {
        public string UserId { get; set; }
        public string NewEmail { get; set; }
        public string CorrectCode { get; set; }
        
        private Entry codeEntry;
        private Label errorLabel;
        
        // Renkler
        private readonly Color DarkPrimaryColor = Color.FromRgb(25, 54, 48);
        private readonly Color AccentColorPink = Color.FromRgb(228, 178, 179);
        private readonly Color LightBackgroundColor = Color.FromRgb(246, 247, 249);

        public ChangeEmailVerifyCodePage()
        {
            Shell.SetBackgroundColor(this, LightBackgroundColor);
            Shell.SetForegroundColor(this, Color.FromHex("#343A40"));
            Title = "";
            BackgroundColor = LightBackgroundColor;

            codeEntry = new Entry { Placeholder = "6 Haneli Kod", Keyboard = Keyboard.Numeric, MaxLength = 6, HorizontalTextAlignment = TextAlignment.Center, FontSize = 22 };
            
            var verifyButton = new Button { Text = "E-postayı Güncelle", BackgroundColor = AccentColorPink, TextColor = DarkPrimaryColor, FontAttributes = FontAttributes.Bold, CornerRadius = 20, HeightRequest = 50 };
            verifyButton.Clicked += OnVerifyClicked;

            errorLabel = new Label { TextColor = Colors.Red, IsVisible = false, HorizontalOptions = LayoutOptions.Center };

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Padding = 30,
                    Spacing = 15,
                    VerticalOptions = LayoutOptions.Center,
                    Children =
                    {
                        new Label { Text = "E-posta Doğrulama", FontSize = 24, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, TextColor = DarkPrimaryColor },
                        new Label { Text = $"Yeni e-posta adresinize gönderdiğimiz 6 haneli kodu girin.", FontSize = 14, HorizontalOptions = LayoutOptions.Center, HorizontalTextAlignment = TextAlignment.Center, TextColor = Colors.DarkSlateGray, Margin = new Thickness(0, 0, 0, 15) },
                        CreateLabeledField("Doğrulama Kodu", codeEntry),
                        verifyButton,
                        errorLabel
                    }
                }
            };
        }
        
        // ====================== YENİ EKLENEN METOT ======================
        protected override bool OnBackButtonPressed()
        {
            // Shell'in varsayılan geri gitme işleminin çökmesine neden olduğunu varsayarak,
            // navigasyonu manuel olarak biz tetikliyoruz.
            // ".." ifadesi, navigasyon yığınında bir önceki sayfaya git anlamına gelir.
            MainThread.BeginInvokeOnMainThread(async () => await Shell.Current.GoToAsync(".."));

            // Olayın tarafımızca işlendiğini ve sistemin varsayılan geri gitme eylemini
            // (ve dolayısıyla çökmeyi) tetiklememesi gerektiğini belirtmek için 'true' döndürüyoruz.
            return true;
        }
        // ================================================================

        private async void OnVerifyClicked(object sender, EventArgs e)
        {
            if (codeEntry.Text == CorrectCode)
            {
                var userToUpdate = await Database.GetUserById(UserId);
                if (userToUpdate != null)
                {
                    userToUpdate.Email = NewEmail;
                    await Database.UpdateUser(userToUpdate);
                    SessionManager.UpdateCurrentUser(userToUpdate);

                    await DisplayAlert("Başarılı", "E-posta adresiniz başarıyla güncellendi.", "Harika!");
                    
                    await Shell.Current.GoToAsync($"//{nameof(SettingsPage)}");
                }
                else
                {
                    await DisplayAlert("Kritik Hata", "Kullanıcı bilgisi bulunamadı. Lütfen tekrar deneyin.", "Tamam");
                }
            }
            else
            {
                errorLabel.Text = "Hatalı kod girdiniz.";
                errorLabel.IsVisible = true;
            }
        }
        
        private Entry CreateStyledEntry(string placeholder, Keyboard keyboard = null, bool isPassword = false)
        {
            return new Entry { Placeholder = placeholder, PlaceholderColor = Color.FromArgb("#999999"), Keyboard = keyboard ?? Keyboard.Default, IsPassword = isPassword, BackgroundColor = Colors.Transparent, TextColor = DarkPrimaryColor, HeightRequest = 45 };
        }

        private View CreateLabeledField(string labelText, Entry entry)
        {
            return new Frame
            {
                CornerRadius = 12, Padding = new Thickness(12, 2, 12, 2), BackgroundColor = Colors.White,
                BorderColor = AccentColorPink, HasShadow = false,
                Content = new VerticalStackLayout
                {
                    Spacing = 0,
                    Children = { new Label { Text = labelText, TextColor = AccentColorPink, FontSize = 12 }, entry }
                }
            };
        }
    }
}