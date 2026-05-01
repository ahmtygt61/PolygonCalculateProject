//**********************************************************************************
//**                        STUDENT NAME: AHMET YİĞİT                             **
//**                        STUDENT NUMBER: B231202049                            **
//**********************************************************************************



using System;
using System.Drawing;

namespace b231202049
{
    public class ColorRGB
    {
        // RGB renk değerlerini tutan değişkenler
        private int redValue;
        private int greenValue;
        private int blueValue;

        // Özellikler (Properties)
        public int RedValue
        {
            get => redValue;
            set
            {
                // 0-255 arasında sınırlandırıyorum
                if (value < 0) redValue = 0;
                else if (value > 255) redValue = 255;
                else redValue = value;
            }
        }

        public int GreenValue
        {
            get => greenValue;
            set
            {
                // 0-255 arasında sınırlandırıyorum
                if (value < 0) greenValue = 0;
                else if (value > 255) greenValue = 255;
                else greenValue = value;
            }
        }

        public int BlueValue
        {
            get => blueValue;
            set
            {
                // 0-255 arasında sınırlandırıyorum
                if (value < 0) blueValue = 0;
                else if (value > 255) blueValue = 255;
                else blueValue = value;
            }
        }

        // Varsayılan yapıcı metot - Siyah renk (0,0,0)
        public ColorRGB()
        {
            redValue = 0;
            greenValue = 0;
            blueValue = 0;
        }

        // Belirli RGB değerleriyle yapıcı metot
        public ColorRGB(int red, int green, int blue)
        {
            RedValue = red;
            GreenValue = green;
            BlueValue = blue;
        }

        // Rastgele RGB değerleriyle yapıcı metot
        public ColorRGB(bool randomize)
        {
            if (randomize)
            {
                Random random = new Random();
                RedValue = random.Next(0, 256);
                GreenValue = random.Next(0, 256);
                BlueValue = random.Next(0, 256);
            }
            else
            {
                redValue = 0;
                greenValue = 0;
                blueValue = 0;
            }
        }

        // RGB değerlerini System.Drawing.Color türüne çeviren metot
        public Color ToColor()
        {
            return Color.FromArgb(redValue, greenValue, blueValue);
        }
    }
}