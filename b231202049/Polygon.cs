//**********************************************************************************
//**                        STUDENT NAME: AHMET YİĞİT                             **
//**                        STUDENT NUMBER: B231202049                            **
//**********************************************************************************


using System;
using System.Collections.Generic;
using System.Drawing;

namespace b231202049
{
    public class Polygon
    {
        // Poligonun temel özellikleri
        private Point2D centerPoint;
        private double sideLength;
        private ColorRGB polygonColor;
        private int numberOfEdges;
        private List<Point2D> vertices;

        // Özellikler (Properties)
        public Point2D CenterPoint
        {
            get => centerPoint;
            set
            {
                centerPoint = value;
                if (vertices != null && vertices.Count > 0)
                    CalculateEdgeCoordinates();
            }
        }

        public double SideLength
        {
            get => sideLength;
            set
            {
                sideLength = value;
                if (vertices != null && vertices.Count > 0)
                    CalculateEdgeCoordinates();
            }
        }

        public ColorRGB PolygonColor
        {
            get => polygonColor;
            set => polygonColor = value;
        }

        public int NumberOfEdges
        {
            get => numberOfEdges;
            set
            {
                // En az 3 kenar olmalı
                numberOfEdges = value < 3 ? 3 : value;
                if (vertices != null && vertices.Count > 0)
                    CalculateEdgeCoordinates();
            }
        }

        public List<Point2D> Vertices
        {
            get => vertices;
        }

        // Varsayılan yapıcı metot
        public Polygon()
        {
            centerPoint = new Point2D(0, 0);
            sideLength = 4;
            polygonColor = new ColorRGB();
            numberOfEdges = 5;
            vertices = new List<Point2D>();
            CalculateEdgeCoordinates();
        }

        // Merkez ve uzunluk parametreleriyle yapıcı metot
        public Polygon(Point2D center, double length)
        {
            centerPoint = center;
            sideLength = length;
            polygonColor = new ColorRGB();
            numberOfEdges = 5;
            vertices = new List<Point2D>();
            CalculateEdgeCoordinates();
        }

        // Tüm parametrelerle yapıcı metot
        public Polygon(Point2D center, double length, ColorRGB color, int numberOfEdges)
        {
            centerPoint = center;
            sideLength = length;
            polygonColor = color;
            this.numberOfEdges = numberOfEdges < 3 ? 3 : numberOfEdges; // En az 3 kenar
            vertices = new List<Point2D>();
            CalculateEdgeCoordinates();
        }

        // Poligonun köşe koordinatlarını hesaplayan metot
        public void CalculateEdgeCoordinates()
        {
            vertices.Clear();

            // Poligonun merkezinden geçen çemberin yarıçapını hesaplıyorum
            double radius = sideLength / (2 * Math.Sin(Math.PI / numberOfEdges));
            // İlk kenarı X eksenine paralel başlatıyorum
            double startAngle = 0; // Rastgele açı kaldırıldı, simetrik başlıyor

            for (int i = 0; i < numberOfEdges; i++)
            {
                double angle = (2 * Math.PI * i / numberOfEdges) + startAngle;

                // Yeni ölçeklenmiş koordinatlar
                double x = centerPoint.XCoordinate + radius * Math.Cos(angle);
                double y = centerPoint.YCoordinate + radius * Math.Sin(angle);

                vertices.Add(new Point2D(x, y));
            }
        }


        // Poligonu belirtilen açı kadar döndüren metot (derece cinsinden)
        public void RotatePolygon(double angleDegrees, bool counterClockwise)
        {
            if (vertices == null || vertices.Count == 0)
                return;

            // Dereceyi radyana çeviriyorum
            double angleRadians = angleDegrees * Math.PI / 180.0;
            if (!counterClockwise)
                angleRadians = -angleRadians; // Saat yönünde dönüş için açıyı tersine çeviriyorum

            // Her bir köşeyi döndürüyorum
            for (int i = 0; i < vertices.Count; i++)
            {
                // Merkeze göre göreli koordinatlar
                double x = vertices[i].XCoordinate - centerPoint.XCoordinate;
                double y = vertices[i].YCoordinate - centerPoint.YCoordinate;

                // Dönüş formülünü uyguluyorum
                double newX = x * Math.Cos(angleRadians) - y * Math.Sin(angleRadians);
                double newY = x * Math.Sin(angleRadians) + y * Math.Cos(angleRadians);

                // Yeni koordinatları merkeze göre güncelliyorum
                vertices[i].XCoordinate = centerPoint.XCoordinate + newX;
                vertices[i].YCoordinate = centerPoint.YCoordinate + newY;
            }
        }

        // Çizim için köşe noktalarını Point dizisine çeviren metot
        public Point[] GetDrawingPoints()
        {
            Point[] points = new Point[vertices.Count];

            for (int i = 0; i < vertices.Count; i++)
            {
                points[i] = new Point((int)Math.Round(vertices[i].XCoordinate), (int)Math.Round(vertices[i].YCoordinate));
            }

            return points;
        }
    }
}