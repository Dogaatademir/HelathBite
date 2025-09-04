using HealthBite.Data;
using HealthBite.Services;
using Microsoft.Maui.Controls;
using System; // Random sınıfı için eklendi

namespace HealthBite.Views
{
    public class ChangeEmailPage : ContentPage
    {
        private Label currentEmailLabel;
        private Entry newEmailEntry;
        private Button saveButton; // Butonu sınıf seviyesinde tanımla

        // Tema Renkleri
        private readonly Color DarkPrimaryColor = Color.FromRgb(25, 54, 48);
        private readonly Color AccentColorPink = Color.FromRgb(228, 178, 179);
        private readonly Color LightBackgroundColor = Color.FromRgb(246, 247, 249);
        
        public ChangeEmailPage()
        {
            Shell.SetBackgroundColor(this, LightBackgroundColor);
            Shell.SetForegroundColor(this, Color.FromHex("#343A40"));
            Title = "";
            BackgroundColor = LightBackgroundColor;

            currentEmailLabel = new Label
            {
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.DarkSlateGray,
                HorizontalTextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 15)
            };
            
            newEmailEntry = CreateStyledEntry("Yeni e-posta adresiniz", Keyboard.Email);

            saveButton = new Button
            {
                Text = "Doğrulama Kodu Gönder",
                FontAttributes = FontAttributes.Bold,
                BackgroundColor = AccentColorPink,
                TextColor = DarkPrimaryColor,
                Margin = new Thickness(0, 20, 0, 0),
                CornerRadius = 20,
                HeightRequest = 50
            };
            saveButton.Clicked += OnSaveButtonClicked;

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Padding = 30,
                    Spacing = 15,
                    VerticalOptions = LayoutOptions.Center,
                    Children =
                    {
                        new Label { Text = "E-posta Değişikliği", FontSize = 24, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0,0,0,15), TextColor = DarkPrimaryColor },
                        new Label { Text = "Mevcut E-posta Adresiniz:", FontSize = 14, TextColor = DarkPrimaryColor, HorizontalOptions = LayoutOptions.Center },
                        currentEmailLabel,
                        CreateLabeledField("Yeni E-posta Adresi", newEmailEntry),
                        saveButton
                    }
                }
            };
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            var user = SessionManager.GetCurrentUser();
            if (user != null)
            {
                currentEmailLabel.Text = user.Email;
            }
        }

        private async void OnSaveButtonClicked(object sender, System.EventArgs e)
        {
            var newEmail = newEmailEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(newEmail) || !newEmail.Contains("@"))
            {
                await DisplayAlert("Hata", "Lütfen geçerli bir e-posta adresi girin.", "Tamam");
                return;
            }

            var user = SessionManager.GetCurrentUser();
            if (user == null)
            {
                await DisplayAlert("Hata", "Kullanıcı oturumu bulunamadı.", "Tamam");
                return;
            }

            if (user.Email.Equals(newEmail, StringComparison.OrdinalIgnoreCase))
            {
                await DisplayAlert("Bilgi", "Girdiğiniz e-posta adresi zaten mevcut adresinizle aynı.", "Tamam");
                return;
            }

            if (await Database.EmailExists(newEmail))
            {
                await DisplayAlert("Hata", "Bu e-posta adresi zaten başka bir hesap tarafından kullanılıyor.", "Tamam");
                return;
            }

            saveButton.IsEnabled = false;
            saveButton.Text = "Gönderiliyor...";

            try
            {
                var verificationCode = new Random().Next(100000, 999999).ToString();
                
                await EmailService.SendChangeEmailVerificationEmailAsync(newEmail, user.Name, verificationCode);

                await DisplayAlert("Kod Gönderildi", $"Yeni e-posta adresiniz olan '{newEmail}' adresine bir doğrulama kodu gönderdik.", "Tamam");

                await Shell.Current.GoToAsync($"{nameof(ChangeEmailVerifyCodePage)}?userId={user.IDNumber}&newEmail={Uri.EscapeDataString(newEmail)}&code={verificationCode}");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", "Doğrulama kodu gönderilirken bir sorun oluştu.", "Tamam");
                System.Diagnostics.Debug.WriteLine($"Email Change Error: {ex.Message}");
            }
            finally
            {
                saveButton.IsEnabled = true;
                saveButton.Text = "Doğrulama Kodu Gönder";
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
                CornerRadius = 12,
                Padding = new Thickness(12, 2, 12, 2),
                BackgroundColor = Colors.White,
                BorderColor = AccentColorPink,
                HasShadow = false,
                Content = new VerticalStackLayout
                {
                    Spacing = 0,
                    Children =
                    {
                        new Label { Text = labelText, TextColor = AccentColorPink, FontSize = 12 },
                        entry
                    }
                }
            };
        }
    }
}