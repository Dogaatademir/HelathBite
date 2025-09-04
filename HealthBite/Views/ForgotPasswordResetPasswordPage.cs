using HealthBite.Data;
using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace HealthBite.Views
{
    [QueryProperty(nameof(UserId), "userId")]
    public class ForgotPasswordResetPasswordPage : ContentPage
    {
        public string UserId { get; set; }

        private Entry newPasswordEntry;
        private Entry confirmPasswordEntry;

        public ForgotPasswordResetPasswordPage()
        {
            Shell.SetBackgroundColor(this, Color.FromHex("#29443F"));
            Shell.SetForegroundColor(this, Color.FromHex("#E4C2C1"));
            Title = "";
            BackgroundColor = Color.FromHex("#29443F");

            // DEĞİŞİKLİK: Giriş alanları, tutarlı stil için helper metotlar ile oluşturuldu.
            newPasswordEntry = CreateStyledEntry("Yeni Şifre", isPassword: true);
            confirmPasswordEntry = CreateStyledEntry("Yeni Şifreyi Onayla", isPassword: true);

            var saveButton = new Button
            {
                Text = "Yeni Şifreyi Kaydet",
                BackgroundColor = Color.FromHex("#E4C2C1"),
                TextColor = Color.FromHex("#29443F"),
                FontAttributes = FontAttributes.Bold,
                CornerRadius = 20,
                HeightRequest = 50,
                Margin = new Thickness(0, 10)
            };
            saveButton.Clicked += OnSaveClicked;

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
                        new Label { Text = "Yeni Şifrenizi Belirleyin", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = Color.FromHex("#E4C2C1"), HorizontalOptions = LayoutOptions.Center },
                        // DEĞİŞİKLİK: Giriş alanları etiket ve çerçeve ile sarmalandı.
                        CreateLabeledField("Yeni Şifre", newPasswordEntry),
                        CreateLabeledField("Yeni Şifreyi Onayla", confirmPasswordEntry),
                        saveButton
                    }
                }
            };
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            var newPass = newPasswordEntry.Text;
            var confirmPass = confirmPasswordEntry.Text;

            if (string.IsNullOrWhiteSpace(newPass) || string.IsNullOrWhiteSpace(confirmPass))
            {
                await DisplayAlert("Hata", "Tüm alanlar doldurulmalıdır.", "Tamam");
                return;
            }

            if (newPass.Length < 8)
            {
                await DisplayAlert("Hata", "Yeni şifre en az 8 karakter olmalıdır.", "Tamam");
                return;
            }

            if (newPass != confirmPass)
            {
                await DisplayAlert("Hata", "Girdiğiniz şifreler eşleşmiyor.", "Tamam");
                return;
            }

            var user = await Database.GetUserById(UserId);
            if (user != null)
            {
                user.Password = newPass;
                await Database.UpdateUser(user);
                await DisplayAlert("Başarılı", "Şifreniz başarıyla güncellendi. Şimdi giriş yapabilirsiniz.", "Harika!");
                
                await Shell.Current.GoToAsync("../../../");
            }
            else
            {
                await DisplayAlert("Kritik Hata", "Kullanıcı bilgisi bulunamadı.", "Tamam");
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