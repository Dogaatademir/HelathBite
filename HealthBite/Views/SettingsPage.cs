using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System;
using HealthBite.Data;
using HealthBite.Services;
using System.Collections.Generic;
using Microsoft.Maui.ApplicationModel;

namespace HealthBite.Views
{
    public class SettingsPage : ContentPage
    {
        private Entry waterGoalEntry;
        private Button saveWaterGoalButton;
        private Label versionLabel, privacyPolicyLabel, rateAppDelegate, shareAppDelegate;
        private Frame goalsSettingsFrame, accountSettingsFrame, aboutFrame;
        private List<Label> sectionTitles = new();
        private List<Label> rowLabels = new();
        private List<Button> accountButtons = new();

        // Renk Paletleri
        private readonly Color LightPageBackground = Color.FromRgb(246, 247, 249);
        private readonly Color LightCardBackground = Colors.White;
        private readonly Color LightText = Color.FromRgb(25, 54, 48);
        private readonly Color LightSubtleText = Colors.DarkSlateGray;
        private readonly Color LightAccent = Color.FromRgb(228, 178, 179);
        private readonly Color DarkPageBackground = Color.FromRgb(18, 18, 18);
        private readonly Color DarkCardBackground = Color.FromRgb(30, 30, 30);
        private readonly Color DarkText = Colors.WhiteSmoke;
        private readonly Color DarkSubtleText = Colors.LightGray;

        public SettingsPage()
        {
            Shell.SetBackgroundColor(this, LightPageBackground);
            Shell.SetForegroundColor(this, Color.FromHex("#343A40"));
            Title = "";

            waterGoalEntry = new Entry { Placeholder = "Örn: 2500", Keyboard = Keyboard.Numeric };
            saveWaterGoalButton = new Button { Text = "Kaydet", TextColor = LightText, FontAttributes = FontAttributes.Bold, CornerRadius = 10 };
            saveWaterGoalButton.Clicked += OnSaveWaterGoalClicked;

            versionLabel = new Label { HorizontalOptions = LayoutOptions.Center, Margin = new Thickness(0, 0, 0, 5) };
            privacyPolicyLabel = new Label { Text = "Gizlilik Politikası", TextDecorations = TextDecorations.Underline, HorizontalOptions = LayoutOptions.Center };
            rateAppDelegate = new Label { Text = "Uygulamayı Değerlendir", TextDecorations = TextDecorations.Underline, HorizontalOptions = LayoutOptions.Center };
            shareAppDelegate = new Label { Text = "Uygulamayı Paylaş", TextDecorations = TextDecorations.Underline, HorizontalOptions = LayoutOptions.Center };
            
            var privacyTap = new TapGestureRecognizer();
            privacyTap.Tapped += OnPrivacyPolicyTapped;
            privacyPolicyLabel.GestureRecognizers.Add(privacyTap);
            
            var rateTap = new TapGestureRecognizer();
            rateTap.Tapped += OnRateAppClicked;
            rateAppDelegate.GestureRecognizers.Add(rateTap);
            
            var shareTap = new TapGestureRecognizer();
            shareTap.Tapped += OnShareAppClicked;
            shareAppDelegate.GestureRecognizers.Add(shareTap);
            
            goalsSettingsFrame = CreateSettingsSection("Hedefler", new VerticalStackLayout
            {
                Spacing = 10,
                Children = { CreateSettingsRow("Günlük Su Hedefi (ml)", waterGoalEntry), new HorizontalStackLayout { HorizontalOptions = LayoutOptions.End, Children = { saveWaterGoalButton } } }
            });
            
            var changeEmailButton = CreateAccountButton("E-posta Adresini Değiştir", OnChangeEmailClicked);
            var changePasswordButton = CreateAccountButton("Şifreyi Değiştir", OnChangePasswordClicked);
            var deleteAccountButton = CreateAccountButton("Hesabımı Sil", OnDeleteAccountClicked);
            deleteAccountButton.BorderColor = Colors.Red;
            deleteAccountButton.TextColor = Colors.Red;
            accountButtons.Add(changeEmailButton);
            accountButtons.Add(changePasswordButton);
            accountButtons.Add(deleteAccountButton);
            
            accountSettingsFrame = CreateSettingsSection("Hesap Yönetimi", new VerticalStackLayout
            {
                Spacing = 15,
                Children = { changeEmailButton, changePasswordButton, deleteAccountButton }
            });

            aboutFrame = CreateSettingsSection("Uygulama Hakkında", new VerticalStackLayout
            {
                Spacing = 15,
                Children = { versionLabel, rateAppDelegate, shareAppDelegate, privacyPolicyLabel }
            });

            Content = new ScrollView
            {
                Content = new VerticalStackLayout
                {
                    Padding = 20,
                    Spacing = 25,
                    Children = { accountSettingsFrame, goalsSettingsFrame, aboutFrame }
                }
            };
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadSettings();
        }

        private void LoadSettings()
        {
            ApplyTheme(App.Current.RequestedTheme);
            waterGoalEntry.Text = Preferences.Get("water_goal_ml", 2000).ToString();
            versionLabel.Text = $"Versiyon: {AppInfo.Current.VersionString}";
        }

        private void ApplyTheme(AppTheme theme)
        {
            bool isDarkMode = theme == AppTheme.Dark;
            
            BackgroundColor = isDarkMode ? DarkPageBackground : LightPageBackground;
            versionLabel.TextColor = isDarkMode ? DarkSubtleText : LightSubtleText;
            privacyPolicyLabel.TextColor = isDarkMode ? LightAccent : LightText;
            rateAppDelegate.TextColor = isDarkMode ? LightAccent : LightText;
            shareAppDelegate.TextColor = isDarkMode ? LightAccent : LightText;
            
            foreach (var frame in new[] { goalsSettingsFrame, accountSettingsFrame, aboutFrame })
            {
                frame.BackgroundColor = isDarkMode ? DarkCardBackground : LightCardBackground;
                frame.BorderColor = LightAccent;
            }

            foreach (var label in sectionTitles) { label.TextColor = isDarkMode ? DarkText : LightText; }
            foreach (var label in rowLabels) { label.TextColor = isDarkMode ? DarkText : LightText; }

            waterGoalEntry.TextColor = isDarkMode ? DarkText : LightText;
            waterGoalEntry.PlaceholderColor = isDarkMode ? DarkSubtleText : LightSubtleText;

            saveWaterGoalButton.BackgroundColor = isDarkMode ? LightAccent : LightAccent;
            saveWaterGoalButton.TextColor = isDarkMode ? DarkText : LightText;
            
            foreach (var button in accountButtons)
            {
                if (button.TextColor != Colors.Red)
                {
                    button.TextColor = isDarkMode ? LightAccent : LightText;
                    button.BorderColor = isDarkMode ? LightAccent : LightText;
                }
            }
        }
        
        private void OnSaveWaterGoalClicked(object sender, EventArgs e)
        {
            if (int.TryParse(waterGoalEntry.Text, out int newGoal) && newGoal > 0)
            {
                Preferences.Set("water_goal_ml", newGoal);
                DisplayAlert("Başarılı", "Yeni su hedefiniz kaydedildi.", "Harika!");
            }
            else
            {
                DisplayAlert("Hata", "Lütfen geçerli bir sayı girin.", "Tamam");
            }
        }
        
        private async void OnChangeEmailClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(ChangeEmailPage));
        private async void OnChangePasswordClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(ChangePasswordPage));

        // *** DÜZELTME: Bu metot güncellendi ***
        private async void OnDeleteAccountClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Hesabı Sil", "Bu işlem geri alınamaz. Hesabınızı ve ilişkili tüm verileri kalıcı olarak silmek istediğinize emin misiniz?", "Evet, Hesabımı Sil", "İptal");
            if (confirm)
            {
                var user = SessionManager.GetCurrentUser();
                if (user != null)
                {
                    // Veritabanından kullanıcı verilerini sil
                    await Database.DeleteUserAndData(user.Id);
                    
                    // Lokal oturum durumunu temizle
                    SessionManager.ClearSession();

                    // *** DÜZELTME: Uygulamayı çökerten `MainPage` ataması kaldırıldı. ***
                    // Bunun yerine, Shell navigasyonunu kullanarak başlangıç sayfasına yönlendirme yapılıyor.
                    // Başına eklenen "//" ifadesi, navigasyon yığınını sıfırlar ve mutlak bir rotaya gider.
                    await Shell.Current.GoToAsync($"//{nameof(WelcomePage)}");
                }
            }
        }
        
        private async void OnRateAppClicked(object sender, EventArgs e)
        {
            try { await Launcher.OpenAsync(new Uri("market://details?id=com.dogaatademir.healthbite")); }
            catch (Exception) { await DisplayAlert("Hata", "Uygulama mağazası açılamadı.", "Tamam"); }
        }

        private async void OnShareAppClicked(object sender, EventArgs e)
        {
            await Share.RequestAsync(new ShareTextRequest
            {
                Title = "HealthBite'ı Paylaş",
                Text = "Sağlıklı yaşam yolculuğumda bana katıl! HealthBite uygulamasını indir:",
                Uri = "https://play.google.com/store/apps/details?id=com.dogaatademir.healthbite"
            });
        }
        
        private async void OnPrivacyPolicyTapped(object sender, EventArgs e)
        {
            string policyTitle = "Gizlilik Politikası";
            string policyText = @"Son Güncelleme: 15 Haziran 2025

HealthBite olarak gizliliğinize değer veriyoruz. Bu politika, uygulamamızı kullandığınızda hangi bilgileri topladığımızı ve bu bilgileri nasıl kullandığımızı açıklamaktadır.

1. Topladığımız Veriler
•⁠  Kayıt Bilgileri: Ad, soyad, e-posta adresi, şifre gibi hesap oluştururken sağladığınız bilgiler.
•⁠  Fiziksel Bilgiler: Boy, kilo, yaş ve cinsiyet gibi vücut kitle indeksi (VKİ) hesaplamak ve size özel öneriler sunmak için girdiğiniz veriler.
•⁠  Kullanım Verileri: Seçtiğiniz diyet ve antrenman programları, kilo geçmişiniz, su tüketiminiz ve tamamladığınız öğünler gibi uygulama içi aktiviteleriniz. Tüm bu veriler sadece cihazınızda yerel olarak saklanmaktadır.

2. Verilerinizi Nasıl Kullanıyoruz?
Topladığımız verileri şu amaçlarla kullanırız:
•⁠  Uygulama işlevlerini sunmak (VKİ hesaplama, ilerleme takibi).
•⁠  Deneyiminizi kişiselleştirmek (size uygun diyet ve antrenman önermek).
•⁠  Hesap güvenliğinizi sağlamak ve şifre sıfırlama gibi işlemleri gerçekleştirmek.
•⁠  Uygulamamızı iyileştirmek ve yeni özellikler geliştirmek.

3. Veri Paylaşımı
Kişisel verileriniz kesinlikle üçüncü taraf reklam veya pazarlama şirketleriyle satılmaz veya paylaşılmaz. Verileriniz, uygulamanın çalışması için gerekli olan durumlar (örneğin, şifre sıfırlama için e-posta gönderimi) dışında kimseyle paylaşılmaz.

4. Veri Güvenliği
Verilerinizin güvenliğini sağlamak için makul teknik önlemler alıyoruz. Tüm verileriniz, cihazınızın kendi güvenli depolama alanında saklanmaktadır.

5. Kullanıcı Hakları
Hesap ayarları bölümünden e-posta ve şifre gibi bilgilerinizi dilediğiniz zaman değiştirebilirsiniz.

6. Bize Ulaşın
Gizlilik politikamızla ilgili sorularınız için destek@healthbite.com adresi üzerinden bizimle iletişime geçebilirsiniz.
                ";
            await DisplayAlert(policyTitle, policyText, "Tamam");
        }

        // --- YARDIMCI METODLAR ---
        private Frame CreateSettingsSection(string title, Layout content)
        {
            var titleLabel = new Label { Text = title, FontSize = 18, FontAttributes = FontAttributes.Bold };
            sectionTitles.Add(titleLabel);
            return new Frame
            {
                Padding = 20, CornerRadius = 15, 
                HasShadow = false,
                Content = new VerticalStackLayout
                {
                    Spacing = 15,
                    Children = { titleLabel, new BoxView { HeightRequest = 1, Color = Colors.LightGray }, content }
                }
            };
        }

        private Grid CreateSettingsRow(string labelText, View control)
        {
            var label = new Label { Text = labelText, FontSize = 16, VerticalOptions = LayoutOptions.Center };
            rowLabels.Add(label);
            var grid = new Grid
            {
                ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } },
                VerticalOptions = LayoutOptions.Center
            };
            grid.Add(label, 0);
            grid.Add(control, 1);
            return grid;
        }
        
        private Button CreateAccountButton(string text, EventHandler clickHandler)
        {
            var button = new Button { Text = text, BackgroundColor = Colors.Transparent, BorderWidth = 1, CornerRadius = 10, HorizontalOptions = LayoutOptions.Fill };
            button.Clicked += clickHandler;
            return button;
        }
    }
}
