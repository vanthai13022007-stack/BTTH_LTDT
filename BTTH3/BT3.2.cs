using System;

class Units
{
    // Hàm phụ tính giai thừa n!
    private static long GiaiThua(int n)
    {
        long gt = 1;
        for (int i = 1; i <= n; i++)
            gt *= i;
        return gt;
    }

    // 1. Tính căn bậc 3 của x
    public static double CanBacBa(double x)
    {
        if (x < 0)
            return -Math.Pow(-x, 1.0 / 3.0);
        return Math.Pow(x, 1.0 / 3.0);
    }

    // 2. Tính tổ hợp C(n, k)
    public static long ToHop(int n, int k)
    {
        return GiaiThua(n) / (GiaiThua(k) * GiaiThua(n - k));
    }

    // 3. Tính chỉnh hợp A(n, k)
    public static long ChinhHop(int n, int k)
    {
        return GiaiThua(n) / GiaiThua(n - k);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Can bac 3 cua 27 = " + Units.CanBacBa(27));
        Console.WriteLine("To hop C(5, 2) = " + Units.ToHop(5, 2));
        Console.WriteLine("Chinh hop A(5, 2) = " + Units.ChinhHop(5, 2));
    }
}
