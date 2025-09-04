using HealthBite.Data;
using HealthBite.Services;
using Microsoft.Maui.Controls;
using System;

namespace HealthBite.Views
{
    public class ChangePasswordPage : ContentPage
    {
        private Entry oldPasswordEntry, newPasswordEntry, confirmPasswordEntry;
        
        // Tema Renkleri
        private readonly Color DarkPrimaryColor = Color.FromRgb(25, 54, 48);
        private readonly Color AccentColorPink = Color.FromRgb(228, 178, 179);
        private readonly Color LightBackgroundColor = Color.FromRgb(246, 247, 249);
        
        public ChangePasswordPage()
        {
            Shell.SetBackgroundColor(this, LightBackgroundColor);
            Shell.SetForegroundColor(this, Color.FromHex("#343A40"));
            Title = "";
            BackgroundColor = LightBackgroundColor;

            oldPasswordEntry = CreateStyledEntry("Mevcut Şifreniz", isPassword: true);
            newPasswordEntry = CreateStyledEntry("Yeni Şifreniz", isPassword: true);
            confirmPasswordEntry = CreateStyledEntry("Yeni Şifreyi Onayla", isPassword: true);

            var saveButton = new Button
            {
                Text = "Kaydet",
                FontAttributes = FontAttributes.Bold,
                // DEĞİŞİKLİK: Buton arkaplan rengi pembe olarak ayarlandı.
                BackgroundColor = AccentColorPink,
                // DEĞİŞİKLİK: Buton yazı rengi okunabilirlik için koyu yeşil yapıldı.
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
                        new Label { Text = "Şifre Değişikliği", FontSize = 24, FontAttributes = FontAttributes.Bold, HorizontalOptions = LayoutOptions.Center, TextColor = DarkPrimaryColor },
                        new Label { Text = "Güvenliğiniz için lütfen mevcut şifrenizi girin.", FontSize = 14, HorizontalOptions = LayoutOptions.Center, Margin= new Thickness(0,0,0,15), TextColor = Colors.DarkSlateGray },
                        CreateLabeledField("Mevcut Şifre", oldPasswordEntry),
                        CreateLabeledField("Yeni Şifre", newPasswordEntry),
                        CreateLabeledField("Yeni Şifreyi Onayla", confirmPasswordEntry),
                        saveButton
                    }
                }
            };
        }

        private async void OnSaveButtonClicked(object sender, EventArgs e)
        {
            var oldPass = oldPasswordEntry.Text;
            var newPass = newPasswordEntry.Text;
            var confirmPass = confirmPasswordEntry.Text;

            if (string.IsNullOrWhiteSpace(oldPass) || string.IsNullOrWhiteSpace(newPass) || string.IsNullOrWhiteSpace(confirmPass))
            {
                await DisplayAlert("Hata", "Tüm alanları doldurmanız gerekmektedir.", "Tamam");
                return;
            }

            if (newPass.Length < 8)
            {
                await DisplayAlert("Hata", "Yeni şifreniz en az 8 karakter olmalıdır.", "Tamam");
                return;
            }

            if (newPass != confirmPass)
            {
                await DisplayAlert("Hata", "Yeni şifreler uyuşmuyor.", "Tamam");
                return;
            }

            var user = SessionManager.GetCurrentUser();
            var userFromDb = await Database.GetUserById(user.IDNumber);

            if (userFromDb.Password != oldPass)
            {
                await DisplayAlert("Hata", "Mevcut şifreniz yanlış.", "Tamam");
                return;
            }

            userFromDb.Password = newPass;
            await Database.UpdateUser(userFromDb);
            SessionManager.UpdateCurrentUser(userFromDb);

            await DisplayAlert("Başarılı", "Şifreniz başarıyla değiştirildi.", "Tamam");
            await Navigation.PopAsync();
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
                // DEĞİŞİKLİK: Kenarlık rengi pembe olarak ayarlandı.
                BorderColor = AccentColorPink,
                HasShadow = false,
                Content = new VerticalStackLayout
                {
                    Spacing = 0,
                    Children =
                    {
                        // DEĞİŞİKLİK: Etiket rengi pembe olarak ayarlandı.
                        new Label { Text = labelText, TextColor = AccentColorPink, FontSize = 12 },
                        entry
                    }
                }
            };
        }
    }
}