using Microsoft.Maui.Graphics;
using System;

namespace HealthBite.Drawable
{
    public class CircularProgressDrawable : IDrawable
    {
        public Color PrimaryColor { get; set; } = Color.FromHex("#4CAF50");
        public Color SecondaryColor { get; set; } = Color.FromHex("#E0E0E0");
        public float Progress { get; set; } = 0f;

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            // Canvas'ın mevcut durumunu (renk, çizgi kalınlığı vb.) koruma altına alalım.
            canvas.SaveState();

            float strokeThickness = 15;
            float radius = (Math.Min(dirtyRect.Width, dirtyRect.Height) / 2) - (strokeThickness / 2);
            // DEĞİŞİKLİK: Halkanın saat 12 yönünden başlaması için başlangıç açısı -90 derece olarak ayarlandı.
            float startAngle = -90; 

            // --- 1. Adım: Arka Plan Halkasını (Gri) Çiz ---
            var backgroundPath = new PathF();
            // Tam bir daire çizmek için 359.99f kullanılır, bu 360'a çok yakındır ve çizim hatalarını önler.
            backgroundPath.AddArc(dirtyRect.Center.X - radius, dirtyRect.Center.Y - radius, radius * 2, radius * 2, startAngle, startAngle + 359.99f, false);

            canvas.StrokeColor = SecondaryColor;
            canvas.StrokeSize = strokeThickness;
            // Her iki halkanın da başlangıç ve bitiş uçları yuvarlak olmalı.
            canvas.StrokeLineCap = LineCap.Round; 
            canvas.DrawPath(backgroundPath);

            // --- 2. Adım: İlerleme Yayını (Renkli) Çiz ---
            if (Progress > 0)
            {
                var foregroundPath = new PathF();
                // İlerleme yüzdesine göre yayın ne kadar döneceğini hesapla.
                float sweepAngle = 360 * Math.Clamp(Progress, 0, 1f);

                // SORUNUN ÇÖZÜMÜ: Eğer ilerleme %100 (veya daha fazla) ise, tam 360 derece yerine
                // 359.99f derecelik bir yay çizilir. Bu, başlangıç ve bitiş noktalarının
                // üst üste binerek görsel bir hata (pembe nokta) oluşturmasını engeller.
                if (sweepAngle >= 360)
                {
                    sweepAngle = 359.99f;
                }

                float endAngle = startAngle + sweepAngle;
                
                foregroundPath.AddArc(dirtyRect.Center.X - radius, dirtyRect.Center.Y - radius, radius * 2, radius * 2, startAngle, endAngle, false);

                // İlerleme yolunu çizelim.
                canvas.StrokeColor = PrimaryColor;
                // StrokeSize ve StrokeLineCap zaten yukarıda ayarlandığı için tekrar ayarlamaya gerek yok.
                canvas.DrawPath(foregroundPath);
            }
            
            // Canvas'ın durumunu (kaydettiğimiz ayarları) geri yükleyelim.
            canvas.RestoreState();
        }
    }
}
