//**********************************************************************************
//**                        STUDENT NAME: AHMET YİĞİT                             **
//**                        STUDENT NUMBER: B231202049                            **
//**********************************************************************************

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace b231202049
{
    public partial class Form1 : Form
    {
        private Polygon polygon; 
        private bool isPolygonDrawn; 

        public Form1()
        {
            InitializeComponent();
            SetupControls();
            polygon = new Polygon();
        }

        // Form kontrollerini varsayılan değerlerle başlatıyorum
        private void SetupControls()
        {
            centerXTextBox.Text = "0";
            centerYTextBox.Text = "0";
            lengthTextBox.Text = "4";
            numberOfEdgesTextBox.Text = "5";
            rotationAngleTextBox.Text = "30";

            // RGB slider'larını sıfırlıyorum
            redSlider.Value = 0;
            greenSlider.Value = 0;
            blueSlider.Value = 0;

            // RGB değerlerini etiketlere yazıyorum
            redValueLabel.Text = redSlider.Value.ToString();
            greenValueLabel.Text = greenSlider.Value.ToString();
            blueValueLabel.Text = blueSlider.Value.ToString();
        }

        // Poligonu çizen ana metot
        private void DrawPolygon()
        {
            if (polygon == null)
                return;

            // Bitmap oluştur
            Bitmap bitmap = new Bitmap(canvasPictureBox.Width, canvasPictureBox.Height);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);

                // Koordinat eksenlerini çiz
                DrawCoordinateAxes(graphics);

                // Poligonun orijinal noktalarını al
                Point[] points = polygon.GetDrawingPoints();

                // Maksimum boyutu hesapla
                double maxX = polygon.Vertices.Max(v => Math.Abs(v.XCoordinate));
                double maxY = polygon.Vertices.Max(v => Math.Abs(v.YCoordinate));
                double maxDimension = Math.Max(maxX, maxY);

                // Canvas boyutlarının minimumunu al 
                double availableSize = Math.Min(canvasPictureBox.Width, canvasPictureBox.Height) / 3;

                // Eğer poligonun boyutu sıfırsa, ölçekleme çarpanını 1 al
                double scaleFactor = maxDimension == 0 ? 1 : availableSize / maxDimension;

                for (int i = 0; i < points.Length; i++)
                {
                    // Poligonun her noktasını ölçekleyerek **canvasın tam ortasına göre hesapla**
                    points[i].X = (int)(canvasPictureBox.Width / 2 + polygon.Vertices[i].XCoordinate * scaleFactor);
                    points[i].Y = (int)(canvasPictureBox.Height / 2 - polygon.Vertices[i].YCoordinate * scaleFactor);
                }

                // Çokgenin dış çizgisini çiz
                graphics.DrawPolygon(new Pen(polygon.PolygonColor.ToColor(), 2), points);
            }

            // Çizimi göster
            canvasPictureBox.Image = bitmap;

            // Köşe listesini güncelle
            UpdateVertexList();

            isPolygonDrawn = true;
        }

        // Koordinat eksenlerini çizen metot
        private void DrawCoordinateAxes(Graphics graphics)
        {
            Pen axisPen = new Pen(Color.Black, 1);

            // X ekseni
            graphics.DrawLine(axisPen, 0, canvasPictureBox.Height / 2, canvasPictureBox.Width, canvasPictureBox.Height / 2);

            // Y ekseni
            graphics.DrawLine(axisPen, canvasPictureBox.Width / 2, 0, canvasPictureBox.Width / 2, canvasPictureBox.Height);

            // Küçük işaretler (tick marks) için boyut
            const int tickSize = 5;

            // X ekseni için işaretler
            for (int x = -10; x <= 10; x++)
            {
                if (x == 0) continue; // Orjini atlıyorum

                int pixelX = canvasPictureBox.Width / 2 + x * 40; // 40 piksel birim ölçeği

                if (pixelX >= 0 && pixelX < canvasPictureBox.Width)
                {
                    graphics.DrawLine(axisPen, pixelX, canvasPictureBox.Height / 2 - tickSize, pixelX, canvasPictureBox.Height / 2 + tickSize);
                }
            }

            // Y ekseni için işaretler
            for (int y = -10; y <= 10; y++)
            {
                if (y == 0) continue; // Orjini atlıyorum

                int pixelY = canvasPictureBox.Height / 2 - y * 40; // 40 piksel birim ölçeği, Y ters çevriliyor

                if (pixelY >= 0 && pixelY < canvasPictureBox.Height)
                {
                    graphics.DrawLine(axisPen, canvasPictureBox.Width / 2 - tickSize, pixelY, canvasPictureBox.Width / 2 + tickSize, pixelY);
                }
            }

            // Orjini "O" ile işaretliyorum
            Font font = new Font("Arial", 8);
            graphics.DrawString("O", font, Brushes.Black, canvasPictureBox.Width / 2 + 5, canvasPictureBox.Height / 2 + 5);
            font.Dispose();
        }

        // Poligonun köşe koordinatlarını listBox'a yazan metot
        private void UpdateVertexList()
        {
            verticesListBox.Items.Clear();

            for (int i = 0; i < polygon.Vertices.Count; i++)
            {
                Point2D vertex = polygon.Vertices[i];
                verticesListBox.Items.Add($"V{i + 1} = ({vertex.XCoordinate:F2}, {vertex.YCoordinate:F2})");
            }
        }

        // Çiz butonuna tıklanınca çalışan metot
        private void DrawButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Kullanıcı girişlerini alıyorum
                double centerX = Convert.ToDouble(centerXTextBox.Text);
                double centerY = Convert.ToDouble(centerYTextBox.Text);
                double length = Convert.ToDouble(lengthTextBox.Text);
                int red = redSlider.Value;
                int green = greenSlider.Value;
                int blue = blueSlider.Value;
                int numberOfEdges = Convert.ToInt32(numberOfEdgesTextBox.Text);

                // Girişleri doğruluyorum
                if (length <= 0 || numberOfEdges < 3)
                {
                    MessageBox.Show("Uzunluk pozitif olmalı ve kenar sayısı en az 3 olmalı!", "Geçersiz Giriş", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Poligonu büyütmek için uzunluğu 2 katına çıkarıyorum
                length *= 2;

                // Poligon nesnesini oluşturuyorum
                Point2D center = new Point2D(centerX, centerY);
                ColorRGB color = new ColorRGB(red, green, blue);
                polygon = new Polygon(center, length, color, numberOfEdges);

                // Poligonu çiziyorum
                DrawPolygon();
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen geçerli sayısal değerler girin!", "Geçersiz Giriş", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Döndür butonuna tıklanınca çalışan metot
        private void RotateButton_Click(object sender, EventArgs e)
        {
            if (!isPolygonDrawn)
            {
                // Poligon çizilmemişse önce sıfırlıyorum ve çiziyorum
                ResetButton_Click(sender, e);
                return;
            }

            try
            {
                // Dönüş açısını alıyorum
                double angle = Convert.ToDouble(rotationAngleTextBox.Text);
                bool counterClockwise = ccwCheckBox.Checked;

                // Poligonu döndürüyorum
                polygon.RotatePolygon(angle, counterClockwise);

                // Poligonu tekrar çiziyorum
                DrawPolygon();
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen geçerli bir dönüş açısı girin!", "Geçersiz Giriş", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sıfırla butonuna tıklanınca çalışan metot
        private void ResetButton_Click(object sender, EventArgs e)
        {
            Random random = new Random();

            // Rastgele merkez koordinatları (0-3 arası)
            centerXTextBox.Text = random.Next(0, 4).ToString();
            centerYTextBox.Text = random.Next(0, 4).ToString();

            // Rastgele uzunluk (3-9 arası)
            lengthTextBox.Text = random.Next(3, 10).ToString();

            // Rastgele renk değerleri (0-255 arası)
            redSlider.Value = random.Next(0, 256);
            greenSlider.Value = random.Next(0, 256);
            blueSlider.Value = random.Next(0, 256);

            // Renk etiketlerini güncelliyorum
            redValueLabel.Text = redSlider.Value.ToString();
            greenValueLabel.Text = greenSlider.Value.ToString();
            blueValueLabel.Text = blueSlider.Value.ToString();

            // Rastgele kenar sayısı (3-10 arası)
            numberOfEdgesTextBox.Text = random.Next(3, 11).ToString();

            // Dönüş açısını varsayılana sıfırlıyorum
            rotationAngleTextBox.Text = "30";

            // Köşe listesini temizliyorum
            verticesListBox.Items.Clear();

            // PictureBox'ı temizliyorum
            if (canvasPictureBox.Image != null)
            {
                canvasPictureBox.Image.Dispose();
                canvasPictureBox.Image = null;
            }

            // Yeni poligonu otomatik olarak çiz
            DrawButton_Click(sender, e);
        }

        // Kırmızı slider değiştiğinde etiketi güncelliyorum
        private void RedSlider_Scroll(object sender, EventArgs e)
        {
            redValueLabel.Text = redSlider.Value.ToString();
        }

        // Yeşil slider değiştiğinde etiketi güncelliyorum
        private void GreenSlider_Scroll(object sender, EventArgs e)
        {
            greenValueLabel.Text = greenSlider.Value.ToString();
        }

        // Mavi slider değiştiğinde etiketi güncelliyorum
        private void BlueSlider_Scroll(object sender, EventArgs e)
        {
            blueValueLabel.Text = blueSlider.Value.ToString();
        }
    }
}