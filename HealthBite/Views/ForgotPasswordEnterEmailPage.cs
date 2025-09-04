using HealthBite.Data;
using HealthBite.Services;
using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace HealthBite.Views
{
    // SINIF ADI GÜNCELLENDİ: Sayfanın amacını daha iyi yansıtması için adı değiştirildi.
    public class ForgotPasswordEnterEmailPage : ContentPage
    {
        // DEĞİŞİKLİK: idEntry, emailEntry olarak değiştirildi.
        private Entry emailEntry;
        private Button sendCodeButton;
        private Label errorLabel;

        public ForgotPasswordEnterEmailPage()
        {
            Shell.SetBackgroundColor(this, Color.FromHex("#29443F"));
            Shell.SetForegroundColor(this, Color.FromHex("#E4C2C1"));
            Title = "";
            BackgroundColor = Color.FromHex("#29443F");

            // DEĞİŞİKLİK: Giriş alanı, LoginPage ile aynı stilde olması için helper metotlarla oluşturuldu.
            emailEntry = CreateStyledEntry("E Posta", Keyboard.Email);
            
            sendCodeButton = new Button
            {
                Text = "Doğrulama Kodu Gönder",
                BackgroundColor = Color.FromHex("#E4C2C1"),
                TextColor = Color.FromHex("#29443F"),
                FontAttributes = FontAttributes.Bold,
                CornerRadius = 20,
                HeightRequest = 50,
                Margin = new Thickness(0, 10)
            };
            sendCodeButton.Clicked += OnSendCodeClicked;

            errorLabel = new Label { TextColor = Colors.Red, IsVisible = false, HorizontalOptions = LayoutOptions.Center };

            Content = new StackLayout
            {
                Padding = 30,
                Spacing = 20,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    new Label { Text = "Hesabınızı Doğrulayın", FontSize = 24, FontAttributes = FontAttributes.Bold, TextColor = Color.FromHex("#E4C2C1"), HorizontalOptions = LayoutOptions.Center },
                    // DEĞİŞİKLİK: Açıklama metni e-posta istenecek şekilde güncellendi.
                    new Label { Text = "Lütfen kayıtlı e-posta adresinizi girin. Size bir doğrulama kodu göndereceğiz.", FontSize = 14, TextColor = Colors.WhiteSmoke, HorizontalOptions = LayoutOptions.Center, HorizontalTextAlignment = TextAlignment.Center },
                    // DEĞİŞİKLİK: Giriş alanı, etiket ve çerçevesiyle birlikte ekleniyor.
                    CreateLabeledField("Email", emailEntry),
                    sendCodeButton,
                    errorLabel
                }
            };
        }

        private async void OnSendCodeClicked(object sender, EventArgs e)
        {
            // DEĞİŞİKLİK: Doğrulama, e-posta alanı için güncellendi.
            if (string.IsNullOrWhiteSpace(emailEntry.Text))
            {
                ShowError("Lütfen geçerli bir e-posta adresi girin.");
                return;
            }

            sendCodeButton.IsEnabled = false;
            sendCodeButton.Text = "Gönderiliyor...";
            
            try
            {
                // DEĞİŞİKLİK: Kullanıcı ID yerine e-posta ile aranıyor.
                var user = await Database.GetUserByEmail(emailEntry.Text.Trim());
                if (user == null)
                {
                    ShowError("Bu e-posta adresine sahip bir kullanıcı bulunamadı.");
                    return;
                }

                var verificationCode = new Random().Next(100000, 999999).ToString();
                
                await EmailService.SendPasswordResetEmailAsync(user.Email, user.Name, verificationCode);

                await DisplayAlert("Başarılı", $"{user.Email} adresinize bir doğrulama kodu gönderildi.", "Tamam");

                // Bir sonraki sayfaya (VerifyCodePage) kullanıcının benzersiz ID'sini göndermek,
                // e-posta yerine daha güvenli bir yöntemdir. Bu yüzden bu kısım korunmuştur.
                await Shell.Current.GoToAsync($"{nameof(ForgotPasswordVerifyCodePage)}?userId={user.IDNumber}&code={verificationCode}");
            }
            catch (Exception ex)
            {
                ShowError("Kod gönderilirken bir hata oluştu. Lütfen tekrar deneyin.");
                System.Diagnostics.Debug.WriteLine($"Forgot Password Error: {ex.Message}");
            }
            finally
            {
                sendCodeButton.IsEnabled = true;
                sendCodeButton.Text = "Doğrulama Kodu Gönder";
            }
        }

        private void ShowError(string message)
        {
            errorLabel.Text = message;
            errorLabel.IsVisible = true;
        }

        // YENİ METOT: LoginPage'den kopyalandı, tutarlı bir görünüm için.
        private Entry CreateStyledEntry(string placeholder, Keyboard keyboard = null, bool isPassword = false)
        {
            return new Entry { Placeholder = placeholder, PlaceholderColor = Color.FromArgb("#666666"), Keyboard = keyboard ?? Keyboard.Default, IsPassword = isPassword, BackgroundColor = Colors.Transparent, TextColor = Colors.Black, HeightRequest = 45 };
        }

        // YENİ METOT: LoginPage'den kopyalandı, tutarlı bir görünüm için.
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