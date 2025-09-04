using HealthBite.Data;
using HealthBite.Models;
using HealthBite.Services;
using Microsoft.Maui.Controls;
using System.Linq;

namespace HealthBite.Views
{
    public class LoginPage : ContentPage
    {
        private Entry emailEntry, passwordEntry;
        private Label errorLabel;

        public LoginPage()
        {
            Shell.SetBackgroundColor(this, Color.FromHex("#29443F"));
            Shell.SetForegroundColor(this, Color.FromHex("#E4C2C1"));
            Title = "";
            BackgroundColor = Color.FromHex("#29443F");

            var title = new Label { Text = "HealthBite", FontSize = 32, FontAttributes = FontAttributes.Bold, TextColor = Color.FromHex("#E4C2C1"), HorizontalOptions = LayoutOptions.Center };
            var slogan = new Label { Text = "Fuel Your Body, Nourish Your Life.", FontSize = 14, TextColor = Color.FromHex("#E4C2C1"), HorizontalOptions = LayoutOptions.Center };

            // DEĞİŞİKLİK: Placeholder metinleri Türkçeleştirildi.
            emailEntry = CreateStyledEntry("E-posta", Keyboard.Email);
            passwordEntry = CreateStyledEntry("Şifre", isPassword: true);

            var forgotPasswordLabel = new Label
            {
                Text = "Şifreni mi unuttun?",
                TextColor = Color.FromHex("#E4C2C1"),
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(0, 0, 0, 15),
                TextDecorations = TextDecorations.Underline
            };
            var forgotPasswordTap = new TapGestureRecognizer();
            forgotPasswordTap.Tapped += async (s, e) => await Shell.Current.GoToAsync("ForgotPasswordEnterEmailPage");
            forgotPasswordLabel.GestureRecognizers.Add(forgotPasswordTap);

            // DEĞİŞİKLİK: Buton metni Türkçeleştirildi.
            var loginBtn = new Button { Text = "GİRİŞ YAP", BackgroundColor = Color.FromHex("#E4C2C1"), TextColor = Colors.White, FontAttributes = FontAttributes.Bold, HeightRequest = 50, CornerRadius = 20, Shadow = new Shadow { Brush = Brush.Black, Offset = new Point(2, 2), Radius = 4, Opacity = 0.3f } };
            loginBtn.Clicked += OnLoginClicked;

            var signUpPromptLabel = new Label { HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 15, 0, 0) };
            var formattedText = new FormattedString();
            formattedText.Spans.Add(new Span { Text = "Hesabın yok mu? ", TextColor = Colors.WhiteSmoke, FontSize = 14 });
            formattedText.Spans.Add(new Span { Text = "Kayıt Ol", TextColor = Color.FromHex("#E4C2C1"), TextDecorations = TextDecorations.Underline, FontSize = 14 });
            signUpPromptLabel.FormattedText = formattedText;
            var signUpTapGesture = new TapGestureRecognizer();
            signUpTapGesture.Tapped += async (s, e) => await Shell.Current.GoToAsync("SignupPage");
            signUpPromptLabel.GestureRecognizers.Add(signUpTapGesture);

            errorLabel = new Label { TextColor = Colors.Red, FontSize = 12, IsVisible = false, HorizontalOptions = LayoutOptions.Center };

            Content = new ScrollView
            {
                Content = new StackLayout
                {
                    Padding = new Thickness(30, 60, 30, 30),
                    Spacing = 20,
                    // DEĞİŞİKLİK: Alan etiketleri Türkçeleştirildi.
                    Children = { title, slogan, CreateLabeledField("E-posta", emailEntry), CreateLabeledField("Şifre", passwordEntry), forgotPasswordLabel, loginBtn, signUpPromptLabel, errorLabel }
                }
            };
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string email = emailEntry.Text?.Trim();
            string password = passwordEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) { ShowError("Lütfen e-posta ve şifre girin."); return; }
            
            var user = await Database.GetUserByEmail(email);

            if (user == null || user.Password != password) { ShowError("Geçersiz e-posta veya şifre."); return; }

            SessionManager.SetCurrentUser(user);

            if (user.SelectedDietId.HasValue)
            {
                var diet = Database.GetAllDiets().FirstOrDefault(d => d.Id == user.SelectedDietId.Value);
                if (diet != null) SessionManager.SetCurrentDiet(diet);
            }
            if (user.SelectedTrainingId.HasValue)
            {
                var training = TrainingData.GetPredefinedTrainingPrograms().FirstOrDefault(p => p.Id == user.SelectedTrainingId.Value);
                if (training != null) SessionManager.SetCurrentTrainingProgram(training);
            }

            Application.Current.MainPage = new AppShell();
            await Shell.Current.GoToAsync("//DashboardPage");
        }

        private Entry CreateStyledEntry(string placeholder, Keyboard keyboard = null, bool isPassword = false)
        {
            return new Entry { Placeholder = placeholder, PlaceholderColor = Color.FromArgb("#666666"), Keyboard = keyboard ?? Keyboard.Default, IsPassword = isPassword, BackgroundColor = Colors.Transparent, TextColor = Colors.Black, HeightRequest = 45 };
        }

        private View CreateLabeledField(string labelText, Entry entry)
        {
            return new StackLayout { Spacing = 6, Children = { new Label { Text = labelText, TextColor = Color.FromHex("#E4C2C1"), FontAttributes = FontAttributes.Bold }, new Frame { CornerRadius = 12, Padding = new Thickness(12, 8), BackgroundColor = Colors.White, Content = entry, HasShadow = true } } };
        }

        private void ShowError(string message)
        {
            errorLabel.Text = message;
            errorLabel.IsVisible = true;
        }
    }
}