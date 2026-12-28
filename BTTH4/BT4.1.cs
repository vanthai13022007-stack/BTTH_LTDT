using System;

class MaTran
{
    private static int n; // Cấp ma trận là thành phần tĩnh
    private int[,] a;

    public static int N
    {
        get { return n; }
        set { n = value; }
    }

    public MaTran()
    {
        a = new int[n, n];
    }

    public void Nhap()
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"a[{i},{j}] = ");
                a[i, j] = int.Parse(Console.ReadLine());
            }
        }
    }

    public void Hien()
    {
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(a[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }

    public MaTran Cong(MaTran mt)
    {
        MaTran kq = new MaTran();
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                kq.a[i, j] = this.a[i, j] + mt.a[i, j];
            }
        }
        return kq;
    }
}

class QuanLy
{
    private MaTran[] ds;
    private int soLuong;

    public void Nhap()
    {
        Console.Write("Nhap cap n cua cac ma tran: ");
        MaTran.N = int.Parse(Console.ReadLine());

        Console.Write("Nhap so luong ma tran: ");
        soLuong = int.Parse(Console.ReadLine());
        ds = new MaTran[soLuong];

        for (int i = 0; i < soLuong; i++)
        {
            Console.WriteLine($"--- Nhap ma tran thu {i + 1} ---");
            ds[i] = new MaTran();
            ds[i].Nhap();
        }
    }

    public void Hien()
    {
        for (int i = 0; i < soLuong; i++)
        {
            Console.WriteLine($"Ma tran thu {i + 1}:");
            ds[i].Hien();
        }
    }

    public void TinhTongDayMaTran()
    {
        MaTran tong = new MaTran(); // Mặc định các phần tử bằng 0
        for (int i = 0; i < soLuong; i++)
        {
            tong = tong.Cong(ds[i]);
        }
        Console.WriteLine("Tong day ma tran la:");
        tong.Hien();
    }
}

class Program
{
    static void Main()
    {
        QuanLy ql = new QuanLy();
        ql.Nhap();
        ql.Hien();
        ql.TinhTongDayMaTran();
    }
}
