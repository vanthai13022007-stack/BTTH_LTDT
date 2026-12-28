using System;

class Person
{
    private string hoTen;
    private int namSinh;
    private double[] diem = new double[9];
    private static string[] tenMon = { "Toan", "Ly", "Hoa", "Van", "Anh", "Su", "Dia", "Sinh", "Tin" };

    public void Nhap()
    {
        Console.Write("Nhap ho ten: ");
        hoTen = Console.ReadLine();
        Console.Write("Nhap nam sinh: ");
        namSinh = int.Parse(Console.ReadLine());
        for (int i = 0; i < 9; i++)
        {
            Console.Write($"Nhap diem mon {tenMon[i]}: ");
            diem[i] = double.Parse(Console.ReadLine());
        }
    }

    public double TinhDTB()
    {
        double tong = 0;
        for (int i = 0; i < 9; i++) tong += diem[i];
        return tong / 9;
    }

    public bool CoMonDuoi5()
    {
        for (int i = 0; i < 9; i++)
            if (diem[i] < 5) return true;
        return false;
    }

    public void InMonThiLai()
    {
        Console.Write($"  + {hoTen} thi lai cac mon: ");
        for (int i = 0; i < 9; i++)
            if (diem[i] < 5) Console.Write(tenMon[i] + " ");
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Nhap so luong hoc vien: ");
        int n = int.Parse(Console.ReadLine());
        Person[] ds = new Person[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"--- Hoc vien {i + 1} ---");
            ds[i] = new Person();
            ds[i].Nhap();
        }

        int demLuanVan = 0, demTotNghiep = 0, demThiLai = 0;

        for (int i = 0; i < n; i++)
        {
            if (ds[i].CoMonDuoi5())
                demThiLai++;
            else if (ds[i].TinhDTB() > 7)
                demLuanVan++;
            else
                demTotNghiep++;
        }

        Console.WriteLine($"\nSo hoc vien lam luan van: {demLuanVan}");
        Console.WriteLine($"So hoc vien thi tot nghiep: {demTotNghiep}");
        Console.WriteLine($"So hoc vien phai thi lai: {demThiLai}");

        if (demThiLai > 0)
        {
            Console.WriteLine("Chi tiet cac mon thi lai:");
            for (int i = 0; i < n; i++)
                if (ds[i].CoMonDuoi5()) ds[i].InMonThiLai();
        }
    }
}
