using System;
using System.Collections.Generic;

namespace BTH7_Bai1
{
    abstract class Shape
    {
        protected double x, y;
        protected string color;
        public Shape(double x, double y, string color) { this.x = x; this.y = y; this.color = color; }
        public abstract double calPerimeter();
        public abstract double calArea();
        public void changeColor(string newColor) => color = newColor;
        public void move(double dx, double dy) { x += dx; y += dy; }
        public abstract void scale(double k);
        public virtual void draw() => Console.Write($"Tâm({x},{y}), Màu: {color}, CV: {calPerimeter():0.##}, DT: {calArea():0.##}");
    }

    class Circle : Shape
    {
        double radius;
        public Circle(double x, double y, string color, double r) : base(x, y, color) => radius = r;
        public override double calPerimeter() => 2 * Math.PI * radius;
        public override double calArea() => Math.PI * radius * radius;
        public override void scale(double k) => radius *= k;
        public override void draw() { Console.Write("[Tròn] "); base.draw(); Console.WriteLine($", R: {radius}"); }
    }

    class Rectangle : Shape
    {
        double length, width;
        public Rectangle(double x, double y, string color, double l, double w) : base(x, y, color) { length = l; width = w; }
        public override double calPerimeter() => 2 * (length + width);
        public override double calArea() => length * width;
        public override void scale(double k) { length *= k; width *= k; }
        public override void draw() { Console.Write("[Chữ nhật] "); base.draw(); Console.WriteLine($", Dài: {length}, Rộng: {width}"); }
    }

    class Group
    {
        List<Shape> listOfShape = new List<Shape>();
        public int numOfShape => listOfShape.Count;
        public void addShape(Shape s) => listOfShape.Add(s);
        public void deleteShape(Shape s) => listOfShape.Remove(s);
        public void draw()
        {
            Console.WriteLine($"--- GROUP ({numOfShape} hình) ---");
            listOfShape.ForEach(s => s.draw());
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Group g = new Group();
            Shape c = new Circle(0, 0, "Đỏ", 5);
            Shape r = new Rectangle(1, 2, "Xanh", 4, 6);
            g.addShape(c); g.addShape(r);
            g.draw();
        }
    }
}
