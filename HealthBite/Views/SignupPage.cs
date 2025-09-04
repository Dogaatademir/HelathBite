using HealthBite.Data;
using HealthBite.Models;
using HealthBite.Services;
using System.Text.Json;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;
using System;
using System.Text;

namespace HealthBite.Views
{
    public class SignupPage : ContentPage
    {
        private Entry nameEntry, surnameEntry, emailEntry, passEntry, confirmPassEntry;
        private Label errorLabel;
        private Button signupBtn;

        public SignupPage()
        {
            Shell.SetBackgroundColor(this, Color.FromHex("#29443F"));
            Shell.SetForegroundColor(this, Color.FromHex("#E4C2C1"));
            BackgroundColor = Color.FromHex("#29443F");

            nameEntry = CreateEntry("İsim", Keyboard.Create(KeyboardFlags.CapitalizeWord));
            surnameEntry = CreateEntry("Soyisim", Keyboard.Create(KeyboardFlags.CapitalizeWord));
            emailEntry = CreateEntry("E-posta", Keyboard.Email);
            passEntry = CreateEntry("Şifre", isPassword: true);
            confirmPassEntry = CreateEntry("Şifreyi Onayla", isPassword: true);

            signupBtn = new Button { Text = "Üye Ol", BackgroundColor = Color.FromHex("#E4C2C1"), TextColor = Colors.White, CornerRadius = 20, HeightRequest = 50, FontAttributes = FontAttributes.Bold, Shadow = new Shadow { Brush = Brush.Black, Offset = new Point(2, 2), Radius = 4, Opacity = 0.3f } };
            signupBtn.Clicked += SignupClicked;

            errorLabel = new Label { TextColor = Colors.Red, FontAttributes = FontAttributes.Bold, IsVisible = false, HorizontalOptions = LayoutOptions.Center };

            // ====================== YENİ EKLENEN KOD ======================
            // "Giriş Yap" istemi için Label ve dokunma hareketi oluşturuluyor.
            var loginPromptLabel = new Label { HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 15, 0, 0) };
            var formattedText = new FormattedString();
            formattedText.Spans.Add(new Span { Text = "Zaten bir hesabın var mı? ", TextColor = Colors.WhiteSmoke, FontSize = 14 });
            formattedText.Spans.Add(new Span { Text = "Giriş Yap", TextColor = Color.FromHex("#E4C2C1"), TextDecorations = TextDecorations.Underline, FontSize = 14 });
            loginPromptLabel.FormattedText = formattedText;
            
            var loginTapGesture = new TapGestureRecognizer();
            // Tıklandığında bir önceki sayfaya (Giriş Sayfası) döner.
            loginTapGesture.Tapped += async (s, e) => await Shell.Current.GoToAsync(".."); 
            loginPromptLabel.GestureRecognizers.Add(loginTapGesture);
            // ====================== YENİ KOD SONU ======================

            Content = new ScrollView
            {
                Content = new StackLayout
                {
                    Padding = new Thickness(30, 60, 30, 30),
                    Spacing = 20,
                    // DEĞİŞİKLİK: loginPromptLabel, buton ve hata mesajı arasına eklendi.
                    Children = { 
                        CreateLabeledField("İsim", nameEntry), 
                        CreateLabeledField("Soyisim", surnameEntry), 
                        CreateLabeledField("E-posta", emailEntry), 
                        CreateLabeledField("Şifre", passEntry), 
                        CreateLabeledField("Şifreyi Onayla", confirmPassEntry), 
                        signupBtn, 
                        loginPromptLabel, // Buraya eklendi
                        errorLabel 
                    }
                }
            };
        }

        private async void SignupClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameEntry.Text) || string.IsNullOrWhiteSpace(surnameEntry.Text) || string.IsNullOrWhiteSpace(emailEntry.Text) || string.IsNullOrWhiteSpace(passEntry.Text) || string.IsNullOrWhiteSpace(confirmPassEntry.Text)) { ShowError("Lütfen tüm alanları doldurun."); return; }
            if (passEntry.Text != confirmPassEntry.Text) { ShowError("Şifreler eşleşmiyor."); return; }
            if (passEntry.Text.Length < 8) { ShowError("Şifre en az 8 karakter olmalıdır."); return; }
            
            signupBtn.IsEnabled = false;
            signupBtn.Text = "Gönderiliyor...";

            try
            {
                var random = new Random();
                var idBuilder = new StringBuilder();
                for (int i = 0; i < 11; i++)
                {
                    idBuilder.Append(random.Next(0, 10).ToString());
                }
                var newId = idBuilder.ToString();

                var newUser = new UserModel
                {
                    Name = nameEntry.Text.Trim(),
                    Surname = surnameEntry.Text.Trim(),
                    IDNumber = newId,
                    Email = emailEntry.Text.Trim(),
                    Password = passEntry.Text.Trim()
                };

                var verificationCode = random.Next(100000, 999999).ToString();
                
                await EmailService.SendAccountVerificationEmailAsync(newUser.Email, newUser.Name, verificationCode);

                var userJson = JsonSerializer.Serialize(newUser);
                
                await Shell.Current.GoToAsync($"{nameof(EmailCheckPage)}?userJson={Uri.EscapeDataString(userJson)}&verificationCode={verificationCode}");
            }
            catch (Exception ex)
            {
                ShowError("Doğrulama e-postası gönderilemedi.");
                System.Diagnostics.Debug.WriteLine($"Email Error: {ex.Message}");
            }
            finally
            {
                signupBtn.IsEnabled = true;
                signupBtn.Text = "Üye Ol";
            }
        }
        
        private Entry CreateEntry(string placeholder, Keyboard keyboard = null, bool isPassword = false) 
        { 
            return new Entry { Placeholder = placeholder, PlaceholderColor = Color.FromArgb("#666666"), Keyboard = keyboard ?? Keyboard.Default, IsPassword = isPassword, BackgroundColor = Colors.Transparent, TextColor = Colors.Black, HeightRequest = 45 }; 
        }

        private View CreateLabeledField(string labelText, Entry entry) 
        { 
            return new StackLayout { Spacing = 6, Children = { new Label { Text = labelText, TextColor = Color.FromHex("#E4C2C1"), FontAttributes = FontAttributes.Bold }, new Frame { CornerRadius = 12, Padding = new Thickness(12, 8), BackgroundColor = Colors.White, Content = entry, HasShadow = true } } }; 
        }
        
        private void ShowError(string message) { errorLabel.Text = message; errorLabel.IsVisible = true; }
    }
}