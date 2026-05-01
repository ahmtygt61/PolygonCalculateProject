//**********************************************************************************
//**                        STUDENT NAME: AHMET YİĞİT                             **
//**                        STUDENT NUMBER: B231202049                            **
//**********************************************************************************


using System.Windows.Forms;
using System.Drawing;
using System;


namespace b231202049
{
    public partial class Form1 : Form
    {
        // Poligon çizimi için kullanılan temel bileşenler
        private System.ComponentModel.IContainer components = null;
        private PictureBox canvasPictureBox;
        private Label centerLabel;
        private TextBox centerXTextBox;
        private TextBox centerYTextBox;
        private Label lengthLabel;
        private TextBox lengthTextBox;
        private Label redLabel;
        private TrackBar redSlider;
        private Label redValueLabel;
        private TrackBar greenSlider;
        private Label greenLabel;
        private Label greenValueLabel;
        private TrackBar blueSlider;
        private Label blueLabel;
        private Label blueValueLabel;
        private Label edgeLabel;
        private TextBox numberOfEdgesTextBox;
        private CheckBox ccwCheckBox;
        private Label angleLabel;
        private TextBox rotationAngleTextBox;
        private GroupBox edgeCoordinatesGroupBox;
        private ListBox verticesListBox;
        private Button drawButton;
        private Button rotateButton;
        private Button resetButton;

        // Kaynakları temizlemek için Dispose metodu
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Formun bileşenlerini başlatan metot
        private void InitializeComponent()
        {
            // Bileşenleri oluşturuyorum
            components = new System.ComponentModel.Container();
            canvasPictureBox = new PictureBox();
            centerLabel = new Label();
            centerXTextBox = new TextBox();
            centerYTextBox = new TextBox();
            lengthLabel = new Label();
            lengthTextBox = new TextBox();
            redLabel = new Label();
            redSlider = new TrackBar();
            redValueLabel = new Label();
            greenSlider = new TrackBar();
            greenLabel = new Label();
            greenValueLabel = new Label();
            blueSlider = new TrackBar();
            blueLabel = new Label();
            blueValueLabel = new Label();
            edgeLabel = new Label();
            numberOfEdgesTextBox = new TextBox();
            ccwCheckBox = new CheckBox();
            angleLabel = new Label();
            rotationAngleTextBox = new TextBox();
            edgeCoordinatesGroupBox = new GroupBox();
            verticesListBox = new ListBox();
            drawButton = new Button();
            rotateButton = new Button();
            resetButton = new Button();

            // PictureBox ayarları - Poligonu burada çiziyorum
            ((System.ComponentModel.ISupportInitialize)canvasPictureBox).BeginInit();
            canvasPictureBox.BorderStyle = BorderStyle.FixedSingle;
            canvasPictureBox.Location = new Point(12, 12);
            canvasPictureBox.Name = "canvasPictureBox";
            canvasPictureBox.Size = new Size(432, 432);
            canvasPictureBox.TabIndex = 0;
            canvasPictureBox.TabStop = false;

            // Merkez koordinatları için etiket
            centerLabel.AutoSize = true;
            centerLabel.Location = new Point(517, 137);
            centerLabel.Name = "centerLabel";
            centerLabel.Size = new Size(61, 13);
            centerLabel.TabIndex = 1;
            centerLabel.Text = "Center (x,y)";

            // X koordinatı giriş kutusu
            centerXTextBox.Location = new Point(592, 134);
            centerXTextBox.Name = "centerXTextBox";
            centerXTextBox.Size = new Size(40, 20);
            centerXTextBox.TabIndex = 2;
            centerXTextBox.Text = "0";

            // Y koordinatı giriş kutusu
            centerYTextBox.Location = new Point(638, 134);
            centerYTextBox.Name = "centerYTextBox";
            centerYTextBox.Size = new Size(40, 20);
            centerYTextBox.TabIndex = 3;
            centerYTextBox.Text = "0";

            // Kenar uzunluğu etiketi
            lengthLabel.AutoSize = true;
            lengthLabel.Location = new Point(517, 191);
            lengthLabel.Name = "lengthLabel";
            lengthLabel.Size = new Size(40, 13);
            lengthLabel.TabIndex = 4;
            lengthLabel.Text = "Length";

            // Kenar uzunluğu giriş kutusu
            lengthTextBox.Location = new Point(592, 188);
            lengthTextBox.Name = "lengthTextBox";
            lengthTextBox.Size = new Size(86, 20);
            lengthTextBox.TabIndex = 5;
            lengthTextBox.Text = "4";

            // Kırmızı renk etiketi
            redLabel.AutoSize = true;
            redLabel.Location = new Point(517, 229);
            redLabel.Name = "redLabel";
            redLabel.Size = new Size(27, 13);
            redLabel.TabIndex = 6;
            redLabel.Text = "Red";

            // Kırmızı renk slider'ı
            ((System.ComponentModel.ISupportInitialize)redSlider).BeginInit();
            redSlider.Location = new Point(570, 229);
            redSlider.Maximum = 255;
            redSlider.Name = "redSlider";
            redSlider.Size = new Size(104, 45);
            redSlider.TabIndex = 7;
            redSlider.TickStyle = TickStyle.None;
            redSlider.Scroll += new EventHandler(RedSlider_Scroll);

            // Kırmızı renk değeri etiketi
            redValueLabel.AutoSize = true;
            redValueLabel.Location = new Point(680, 231);
            redValueLabel.Name = "redValueLabel";
            redValueLabel.Size = new Size(13, 13);
            redValueLabel.TabIndex = 9;
            redValueLabel.Text = "0";

            // Yeşil renk etiketi
            greenLabel.AutoSize = true;
            greenLabel.Location = new Point(517, 258);
            greenLabel.Name = "greenLabel";
            greenLabel.Size = new Size(36, 13);
            greenLabel.TabIndex = 10;
            greenLabel.Text = "Green";

            // Yeşil renk slider'ı
            ((System.ComponentModel.ISupportInitialize)greenSlider).BeginInit();
            greenSlider.Location = new Point(570, 258);
            greenSlider.Maximum = 255;
            greenSlider.Name = "greenSlider";
            greenSlider.Size = new Size(104, 45);
            greenSlider.TabIndex = 11;
            greenSlider.TickStyle = TickStyle.None;
            greenSlider.Scroll += new EventHandler(GreenSlider_Scroll);

            // Yeşil renk değeri etiketi
            greenValueLabel.AutoSize = true;
            greenValueLabel.Location = new Point(680, 258);
            greenValueLabel.Name = "greenValueLabel";
            greenValueLabel.Size = new Size(13, 13);
            greenValueLabel.TabIndex = 12;
            greenValueLabel.Text = "0";

            // Mavi renk etiketi
            blueLabel.AutoSize = true;
            blueLabel.Location = new Point(517, 287);
            blueLabel.Name = "blueLabel";
            blueLabel.Size = new Size(28, 13);
            blueLabel.TabIndex = 13;
            blueLabel.Text = "Blue";

            // Mavi renk slider'ı
            ((System.ComponentModel.ISupportInitialize)blueSlider).BeginInit();
            blueSlider.Location = new Point(570, 287);
            blueSlider.Maximum = 255;
            blueSlider.Name = "blueSlider";
            blueSlider.Size = new Size(104, 45);
            blueSlider.TabIndex = 14;
            blueSlider.TickStyle = TickStyle.None;
            blueSlider.Scroll += new EventHandler(BlueSlider_Scroll);

            // Mavi renk değeri etiketi
            blueValueLabel.AutoSize = true;
            blueValueLabel.Location = new Point(680, 287);
            blueValueLabel.Name = "blueValueLabel";
            blueValueLabel.Size = new Size(13, 13);
            blueValueLabel.TabIndex = 15;
            blueValueLabel.Text = "0";

            // Kenar sayısı etiketi
            edgeLabel.AutoSize = true;
            edgeLabel.Location = new Point(517, 331);
            edgeLabel.Name = "edgeLabel";
            edgeLabel.Size = new Size(32, 13);
            edgeLabel.TabIndex = 16;
            edgeLabel.Text = "Edge";

            // Kenar sayısı giriş kutusu
            numberOfEdgesTextBox.Location = new Point(570, 328);
            numberOfEdgesTextBox.Name = "numberOfEdgesTextBox";
            numberOfEdgesTextBox.Size = new Size(40, 20);
            numberOfEdgesTextBox.TabIndex = 17;
            numberOfEdgesTextBox.Text = "5";

            // Saat yönünün tersine çizim checkbox'ı
            ccwCheckBox.AutoSize = true;
            ccwCheckBox.Checked = true;
            ccwCheckBox.CheckState = CheckState.Checked;
            ccwCheckBox.Location = new Point(624, 337);
            ccwCheckBox.Name = "ccwCheckBox";
            ccwCheckBox.Size = new Size(50, 17);
            ccwCheckBox.TabIndex = 18;
            ccwCheckBox.Text = "CCW";
            ccwCheckBox.UseVisualStyleBackColor = true;

            // Dönüş açısı etiketi
            angleLabel.AutoSize = true;
            angleLabel.Location = new Point(517, 373);
            angleLabel.Name = "angleLabel";
            angleLabel.Size = new Size(34, 13);
            angleLabel.TabIndex = 19;
            angleLabel.Text = "Angle";

            // Dönüş açısı giriş kutusu
            rotationAngleTextBox.Location = new Point(570, 370);
            rotationAngleTextBox.Name = "rotationAngleTextBox";
            rotationAngleTextBox.Size = new Size(86, 20);
            rotationAngleTextBox.TabIndex = 20;
            rotationAngleTextBox.Text = "30";

            // Köşe koordinatları için grup kutusu
            edgeCoordinatesGroupBox.Location = new Point(517, 409);
            edgeCoordinatesGroupBox.Name = "edgeCoordinatesGroupBox";
            edgeCoordinatesGroupBox.Size = new Size(159, 20);
            edgeCoordinatesGroupBox.TabIndex = 21;
            edgeCoordinatesGroupBox.TabStop = false;
            edgeCoordinatesGroupBox.Text = "Edge Coordinates";

            // Köşe koordinatlarını gösteren liste
            verticesListBox.FormattingEnabled = true;
            verticesListBox.Location = new Point(517, 435);
            verticesListBox.Name = "verticesListBox";
            verticesListBox.Size = new Size(159, 56);
            verticesListBox.TabIndex = 22;

            // Çiz butonu
            drawButton.Location = new Point(582, 530);
            drawButton.Name = "drawButton";
            drawButton.Size = new Size(86, 23);
            drawButton.TabIndex = 23;
            drawButton.Text = "Draw";
            drawButton.UseVisualStyleBackColor = true;
            drawButton.Click += new EventHandler(DrawButton_Click);

            // Döndür butonu
            rotateButton.Location = new Point(582, 570);
            rotateButton.Name = "rotateButton";
            rotateButton.Size = new Size(86, 23);
            rotateButton.TabIndex = 24;
            rotateButton.Text = "Rotate";
            rotateButton.UseVisualStyleBackColor = true;
            rotateButton.Click += new EventHandler(RotateButton_Click);

            // Sıfırla butonu
            resetButton.Location = new Point(582, 610);
            resetButton.Name = "resetButton";
            resetButton.Size = new Size(86, 23);
            resetButton.TabIndex = 25;
            resetButton.Text = "Reset";
            resetButton.UseVisualStyleBackColor = true;
            resetButton.Click += new EventHandler(ResetButton_Click);

            // Form ayarları
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(694, 651);
            Controls.Add(resetButton);
            Controls.Add(rotateButton);
            Controls.Add(drawButton);
            Controls.Add(verticesListBox);
            Controls.Add(edgeCoordinatesGroupBox);
            Controls.Add(rotationAngleTextBox);
            Controls.Add(angleLabel);
            Controls.Add(ccwCheckBox);
            Controls.Add(numberOfEdgesTextBox);
            Controls.Add(edgeLabel);
            Controls.Add(blueValueLabel);
            Controls.Add(blueSlider);
            Controls.Add(blueLabel);
            Controls.Add(greenValueLabel);
            Controls.Add(greenSlider);
            Controls.Add(greenLabel);
            Controls.Add(redValueLabel);
            Controls.Add(redSlider);
            Controls.Add(redLabel);
            Controls.Add(lengthTextBox);
            Controls.Add(lengthLabel);
            Controls.Add(centerYTextBox);
            Controls.Add(centerXTextBox);
            Controls.Add(centerLabel);
            Controls.Add(canvasPictureBox);
            Name = "Form1";
            Text = "Window Title";

            // PictureBox ve slider'lar için başlatmayı bitir
            ((System.ComponentModel.ISupportInitialize)canvasPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)redSlider).EndInit();
            ((System.ComponentModel.ISupportInitialize)greenSlider).EndInit();
            ((System.ComponentModel.ISupportInitialize)blueSlider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}