using System;

class TamGiac
{
    protected double a, b, c;

    public TamGiac()
    {
        a = b = c = 0;
    }

    public TamGiac(double a, double b, double c)
    {
        this.a = a; this.b = b; this.c = c;
    }

    public virtual void Nhap()
    {
        Console.Write("Nhap canh a: "); a = double.Parse(Console.ReadLine());
        Console.Write("Nhap canh b: "); b = double.Parse(Console.ReadLine());
        Console.Write("Nhap canh c: "); c = double.Parse(Console.ReadLine());
    }

    public virtual void Hien()
    {
        Console.WriteLine($"3 canh tam giac: {a}, {b}, {c} | Dien tich: {TinhDienTich():F2}");
    }

    // Tính diện tích theo công thức Heron
    public double TinhDienTich()
    {
        double p = (a + b + c) / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }
}

class TuDien : TamGiac
{
    private double h;

    public TuDien() : base()
    {
        h = 0;
    }

    public TuDien(double a, double b, double c, double h) : base(a, b, c)
    {
        this.h = h;
    }

    public override void Nhap()
    {
        Console.WriteLine("Nhap 3 canh day tam giac:");
        base.Nhap();
        Console.Write("Nhap chieu cao h cua tu dien: ");
        h = double.Parse(Console.ReadLine());
    }

    public override void Hien()
    {
        Console.WriteLine($"Day ({a}, {b}, {c}), Chieu cao h = {h} | The tich tu dien: {TinhTheTich():F2}");
    }

    public double TinhTheTich()
    {
        return (1.0 / 3.0) * h * TinhDienTich();
    }
}

class Program
{
    static void Main()
    {
        TuDien td = new TuDien();
        td.Nhap();
        td.Hien();
    }
}

