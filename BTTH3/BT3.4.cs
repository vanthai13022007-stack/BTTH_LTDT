using System;

class HocSinh
{
    private string hoTen;
    private double toan, li, hoa;

    // Thuộc tính chỉ đọc (chỉ có get) cho 3 đầu điểm
    public double Toan { get { return toan; } }
    public double Li { get { return li; } }
    public double Hoa { get { return hoa; } }

    public void Nhap()
    {
        Console.Write("Nhap ho ten: ");
        hoTen = Console.ReadLine();
        Console.Write("Nhap diem Toan: ");
        toan = double.Parse(Console.ReadLine());
        Console.Write("Nhap diem Li: ");
        li = double.Parse(Console.ReadLine());
        Console.Write("Nhap diem Hoa: ");
        hoa = double.Parse(Console.ReadLine());
    }

    public void Hien()
    {
        Console.WriteLine($"Ho ten: {hoTen} | Toan: {toan}, Li: {li}, Hoa: {hoa}");
    }
}

class QuanLy
{
    private HocSinh[] ds;
    private int n;

    public void NhapDS()
    {
        Console.Write("Nhap so luong hoc sinh: ");
        n = int.Parse(Console.ReadLine());
        ds = new HocSinh[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"--- Nhap hoc sinh thu {i + 1} ---");
            ds[i] = new HocSinh();
            ds[i].Nhap();
        }
    }

    public void HienThiLai()
    {
        bool coNguoiThiLai = false;
        Console.WriteLine("\nDanh sach sinh vien phai thi lai (co mon < 5):");

        for (int i = 0; i < n; i++)
        {
            // Can thiệp trực tiếp qua thuộc tính chỉ đọc
            if (ds[i].Toan < 5 || ds[i].Li < 5 || ds[i].Hoa < 5)
            {
                ds[i].Hien();
                coNguoiThiLai = true;
            }
        }

        if (!coNguoiThiLai)
        {
            Console.WriteLine("Khong co hoc sinh nao phai thi lai");
        }
    }
}

class Program
{
    static void Main()
    {
        QuanLy ql = new QuanLy();
        ql.NhapDS();
        ql.HienThiLai();
    }
}
