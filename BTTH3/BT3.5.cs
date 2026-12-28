using System;

class Vecto
{
    private int n;        // Số chiều của vecto
    private double[] a;   // Cấp phát động mảng lưu tọa độ

    // 1. Phương thức khởi tạo
    public Vecto(int soChieu)
    {
        n = soChieu;
        a = new double[n];
    }

    // 2. Phương thức sao chép
    public Vecto(Vecto v)
    {
        this.n = v.n;
        this.a = new double[n];
        for (int i = 0; i < n; i++)
        {
            this.a[i] = v.a[i];
        }
    }

    // 3. Nhập vecto
    public void Nhap()
    {
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhap phan tu thu {i + 1}: ");
            a[i] = double.Parse(Console.ReadLine());
        }
    }

    // 4. Hiện vecto
    public void Hien()
    {
        Console.Write("(");
        for (int i = 0; i < n; i++)
        {
            Console.Write(a[i] + (i < n - 1 ? ", " : ""));
        }
        Console.WriteLine(")");
    }

    // 5. Tính tổng 2 vecto (trả về 1 Vecto)
    public Vecto Tong(Vecto v)
    {
        Vecto kq = new Vecto(n);
        for (int i = 0; i < n; i++)
            kq.a[i] = this.a[i] + v.a[i];
        return kq;
    }

    // 6. Tính hiệu 2 vecto (trả về 1 Vecto)
    public Vecto Hieu(Vecto v)
    {
        Vecto kq = new Vecto(n);
        for (int i = 0; i < n; i++)
            kq.a[i] = this.a[i] - v.a[i];
        return kq;
    }

    // 7. Tính tích vô hướng 2 vecto (trả về 1 số thực)
    public double TichVoHuong(Vecto v)
    {
        double tich = 0;
        for (int i = 0; i < n; i++)
            tich += this.a[i] * v.a[i];
        return tich;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Nhap so chieu n cua vecto: ");
        int n = int.Parse(Console.ReadLine());

        Vecto v1 = new Vecto(n);
        Console.WriteLine("Nhap vecto 1:");
        v1.Nhap();

        Vecto v2 = new Vecto(n);
        Console.WriteLine("Nhap vecto 2:");
        v2.Nhap();

        Console.Write("Tong 2 vecto: ");
        v1.Tong(v2).Hien();

        Console.Write("Hieu 2 vecto: ");
        v1.Hieu(v2).Hien();

        Console.WriteLine("Tich vo huong 2 vecto: " + v1.TichVoHuong(v2));
    }
}
