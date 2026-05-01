//**********************************************************************************
//**                        STUDENT NAME: AHMET YİĞİT                             **
//**                        STUDENT NUMBER: B231202049                            **
//**********************************************************************************





using System;

namespace b231202049
{
    public class Point2D
    {
        // Noktanın kartezyen ve polar koordinatları
        private double xCoordinate;
        private double yCoordinate;
        private double radius; // Polar koordinatlardaki r (yarıçap)
        private double angle;  // Polar koordinatlardaki theta (radyan cinsinden)

        // Özellikler (Properties)
        public double XCoordinate
        {
            get => xCoordinate;
            set => xCoordinate = value;
        }

        public double YCoordinate
        {
            get => yCoordinate;
            set => yCoordinate = value;
        }

        public double Radius
        {
            get => radius;
            private set => radius = value;
        }

        public double Angle
        {
            get => angle;
            private set => angle = value;
        }

        // Belirli x, y değerleriyle yapıcı metot
        public Point2D(double x, double y)
        {
            xCoordinate = x;
            yCoordinate = y;
            CalculatePolarCoordinates();
        }

        // Rastgele x, y değerleriyle yapıcı metot
        public Point2D()
        {
            Random random = new Random();
            xCoordinate = random.Next(-10, 11); // -10 ile 10 arasında rastgele bir değer
            yCoordinate = random.Next(-10, 11); // -10 ile 10 arasında rastgele bir değer
            CalculatePolarCoordinates();
        }

        // Kartezyen koordinatları string olarak döndüren metot
        public string PrintCoordinates()
        {
            return $"Point({xCoordinate}, {yCoordinate})";
        }

        // Kartezyen koordinatlardan polar koordinatları hesaplayan metot
        public void CalculatePolarCoordinates()
        {
            radius = Math.Sqrt(xCoordinate * xCoordinate + yCoordinate * yCoordinate);
            angle = Math.Atan2(yCoordinate, xCoordinate);
        }

        // Polar koordinatlardan kartezyen koordinatları hesaplayan metot
        public void CalculateCartesianCoordinates()
        {
            xCoordinate = radius * Math.Cos(angle);
            yCoordinate = radius * Math.Sin(angle);
        }

        // Polar koordinatları string olarak döndüren metot
        public string PrintPolarCoordinates()
        {
            // Açı radyan cinsinden, bunu dereceye çeviriyorum
            double angleDegrees = angle * (180 / Math.PI);
            return $"Polar({radius:F2}, {angleDegrees:F2}°)";
        }
    }
}