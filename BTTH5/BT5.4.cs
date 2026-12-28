using System;

class PTBH
{
    protected double a, b, c;

    public PTBH()
    {
        a = 1; b = 0; c = 0;
    }

    public PTBH(double a, double b, double c)
    {
        this.a = a; this.b = b; this.c = c;
    }

    public void Nhap()
    {
        do
        {
            Console.Write("Nhap he so a (a != 0): ");
            a = double.Parse(Console.ReadLine());
        } while (a == 0);
        Console.Write("Nhap he so b: ");
        b = double.Parse(Console.ReadLine());
        Console.Write("Nhap he so c: ");
        c = double.Parse(Console.ReadLine());
    }

    public virtual void Giai()
    {
        double delta = b * b - 4 * a * c;
        if (delta < 0)
            Console.WriteLine("Phuong trinh vo nghiem.");
        else if (delta == 0)
            Console.WriteLine($"Phuong trinh co nghiem kep x = {-b / (2 * a)}");
        else
        {
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
            Console.WriteLine($"Phuong trinh co 2 nghiem phan biet: x1 = {x1}, x2 = {x2}");
        }
    }
}

class PTTP : PTBH
{
    public PTTP() : base() { }
    public PTTP(double a, double b, double c) : base(a, b, c) { }

    // Đặt t = x^2 (t >= 0) => a*t^2 + b*t + c = 0
    public override void Giai()
    {
        double delta = b * b - 4 * a * c;
        if (delta < 0)
        {
            Console.WriteLine("Phuong trinh trung phuong vo nghiem.");
            return;
        }

        double t1 = (-b + Math.Sqrt(delta)) / (2 * a);
        double t2 = (-b - Math.Sqrt(delta)) / (2 * a);
        bool coNghiem = false;

        if (t1 >= 0)
        {
            coNghiem = true;
            if (t1 == 0) Console.WriteLine("Nghiem x = 0");
            else Console.WriteLine($"Nghiem x = {Math.Sqrt(t1)} va x = {-Math.Sqrt(t1)}");
        }

        if (t2 >= 0 && t2 != t1)
        {
            coNghiem = true;
            if (t2 == 0) Console.WriteLine("Nghiem x = 0");
            else Console.WriteLine($"Nghiem x = {Math.Sqrt(t2)} va x = {-Math.Sqrt(t2)}");
        }

        if (!coNghiem)
            Console.WriteLine("Phuong trinh trung phuong vo nghiem.");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("--- GIAI PHUONG TRINH BAC HAI ---");
        PTBH pt2 = new PTBH();
        pt2.Nhap();
        pt2.Giai();

        Console.WriteLine("\n--- GIAI PHUONG TRINH TRUNG PHUONG ---");
        PTTP pt4 = new PTTP();
        pt4.Nhap();
        pt4.Giai();
    }
}

