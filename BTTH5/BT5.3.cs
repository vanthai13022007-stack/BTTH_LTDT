using System;

class MaTran
{
    protected int hang, cot;
    protected double[,] a;

    public MaTran(int hang, int cot)
    {
        this.hang = hang;
        this.cot = cot;
        a = new double[hang, cot];
    }

    public void Nhap()
    {
        for (int i = 0; i < hang; i++)
            for (int j = 0; j < cot; j++)
            {
                Console.Write($"a[{i},{j}] = ");
                a[i, j] = double.Parse(Console.ReadLine());
            }
    }

    public void Hien()
    {
        for (int i = 0; i < hang; i++)
        {
            for (int j = 0; j < cot; j++)
                Console.Write(a[i, j] + "\t");
            Console.WriteLine();
        }
    }
}

class MaTranVuong : MaTran
{
    private int n; // Cấp ma trận vuông

    public MaTranVuong(int n) : base(n, n)
    {
        this.n = n;
    }

    // 1. Tổng đường chéo chính (i == j)
    public double duongCheoChinh()
    {
        double tong = 0;
        for (int i = 0; i < n; i++)
            tong += a[i, i];
        return tong;
    }

    // 2. Tổng đường chéo phụ (i + j == n - 1)
    public double duongCheoPhu()
    {
        double tong = 0;
        for (int i = 0; i < n; i++)
            tong += a[i, n - 1 - i];
        return tong;
    }

    // 3. Tổng đường chéo chính thứ k (j - i == k)
    public double duongCheoChinhK(int k)
    {
        double tong = 0;
        for (int i = 0; i < n; i++)
        {
            int j = i + k;
            if (j >= 0 && j < n) tong += a[i, j];
        }
        return tong;
    }

    // 4. Tổng đường chéo phụ thứ k (i + j == n - 1 + k)
    public double duongCheoPhuK(int k)
    {
        double tong = 0;
        for (int i = 0; i < n; i++)
        {
            int j = (n - 1 + k) - i;
            if (j >= 0 && j < n) tong += a[i, j];
        }
        return tong;
    }

    // 5. Tính định thức ma trận vuông cấp n (dùng khử Gauss cơ bản)
    public double getDeterminant()
    {
        double[,] temp = (double[,])a.Clone();
        double det = 1;

        for (int i = 0; i < n; i++)
        {
            if (temp[i, i] == 0)
            {
                bool doiDong = false;
                for (int r = i + 1; r < n; r++)
                {
                    if (temp[r, i] != 0)
                    {
                        for (int c = 0; c < n; c++)
                        {
                            double t = temp[i, c];
                            temp[i, c] = temp[r, c];
                            temp[r, c] = t;
                        }
                        det = -det;
                        doiDong = true;
                        break;
                    }
                }
                if (!doiDong) return 0;
            }

            det *= temp[i, i];
            for (int r = i + 1; r < n; r++)
            {
                double heSo = temp[r, i] / temp[i, i];
                for (int c = i; c < n; c++)
                    temp[r, c] -= heSo * temp[i, c];
            }
        }
        return det;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Nhap cap n cua ma tran vuong: ");
        int n = int.Parse(Console.ReadLine());
        MaTranVuong mt = new MaTranVuong(n);
        mt.Nhap();

        Console.WriteLine("Ma tran vua nhap:");
        mt.Hien();

        Console.WriteLine("Dinh thuc (Determinant): " + mt.getDeterminant());
        Console.WriteLine("Tong duong cheo chinh: " + mt.duongCheoChinh());
        Console.WriteLine("Tong duong cheo phu: " + mt.duongCheoPhu());
        Console.WriteLine("Tong duong cheo chinh thu k = 1: " + mt.duongCheoChinhK(1));
        Console.WriteLine("Tong duong cheo phu thu k = -1: " + mt.duongCheoPhuK(-1));
    }
}

