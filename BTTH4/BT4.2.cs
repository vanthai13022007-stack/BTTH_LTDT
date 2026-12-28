using System;

class NhanVien
{
    private string hoTen;
    private string queQuan;
    private double heSoLuong;
    private static double luongCoBan = 1800000; // Thành phần tĩnh

    public string HoTen { get { return hoTen; } set { hoTen = value; } }
    public double HeSoLuong { get { return heSoLuong; } set { heSoLuong = value; } }

    public void Nhap()
    {
        Console.Write("Nhap ho ten: ");
        hoTen = Console.ReadLine();
        Console.Write("Nhap que quan: ");
        queQuan = Console.ReadLine();
        Console.Write("Nhap he so luong: ");
        heSoLuong = double.Parse(Console.ReadLine());
    }

    public double TinhLuong()
    {
        return heSoLuong * luongCoBan;
    }

    public void Hien()
    {
        Console.WriteLine($"Ho ten: {hoTen} | Que: {queQuan} | HSL: {heSoLuong} | Luong: {TinhLuong()}");
    }
}

class QuanLy
{
    private NhanVien[] ds;
    private int n;

    public void Nhap()
    {
        Console.Write("Nhap so luong nhan vien: ");
        n = int.Parse(Console.ReadLine());
        ds = new NhanVien[n];
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"--- Nhan vien {i + 1} ---");
            ds[i] = new NhanVien();
            ds[i].Nhap();
        }
    }

    public void Hien()
    {
        for (int i = 0; i < n; i++)
            ds[i].Hien();
    }

    public void LietKeHSLCaoNhat()
    {
        double max = ds[0].HeSoLuong;
        for (int i = 1; i < n; i++)
            if (ds[i].HeSoLuong > max) max = ds[i].HeSoLuong;

        Console.WriteLine("\nNhan vien co he so luong cao nhat:");
        for (int i = 0; i < n; i++)
            if (ds[i].HeSoLuong == max) ds[i].Hien();
    }

    public void SapXepTheoTen()
    {
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (string.Compare(ds[i].HoTen, ds[j].HoTen) > 0)
                {
                    NhanVien temp = ds[i];
                    ds[i] = ds[j];
                    ds[j] = temp;
                }
            }
        }
    }
}

class Program
{
    static void Main()
    {
        QuanLy ql = new QuanLy();
        ql.Nhap();
        Console.WriteLine("\nDanh sach nhan vien:");
        ql.Hien();

        ql.LietKeHSLCaoNhat();

        ql.SapXepTheoTen();
        Console.WriteLine("\nDanh sach sau khi sap xep tang dan theo Ho ten:");
        ql.Hien();
    }
}
