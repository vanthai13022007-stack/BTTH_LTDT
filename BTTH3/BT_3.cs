using System;

class Phanso
{
    private int ts, ms;

    // 1. Khởi tạo không tham số
    public Phanso()
    {
        ts = 0;
        ms = 1;
    }

    // 2. Khởi tạo hai tham số
    public Phanso(int tu, int mau)
    {
        ts = tu;
        ms = (mau == 0) ? 1 : mau; // Tránh mẫu bằng 0
    }

    // 3. Nhập phân số
    public void Nhap()
    {
        Console.Write("Nhap tu so: ");
        ts = int.Parse(Console.ReadLine());
        do
        {
            Console.Write("Nhap mau so (khac 0): ");
            ms = int.Parse(Console.ReadLine());
        } while (ms == 0);
    }

    // 4. Nạp chồng phương thức Cộng
    public Phanso Cong(Phanso ps) // Cộng 2 phân số
    {
        Phanso kq = new Phanso();
        kq.ts = this.ts * ps.ms + ps.ts * this.ms;
        kq.ms = this.ms * ps.ms;
        return kq;
    }

    public Phanso Cong(int so) // Cộng phân số với 1 số
    {
        Phanso kq = new Phanso();
        kq.ts = this.ts + so * this.ms;
        kq.ms = this.ms;
        return kq;
    }

    // 5. Nạp chồng phương thức Trừ
    public Phanso Tru(Phanso ps) // Trừ 2 phân số
    {
        Phanso kq = new Phanso();
        kq.ts = this.ts * ps.ms - ps.ts * this.ms;
        kq.ms = this.ms * ps.ms;
        return kq;
    }

    public Phanso Tru(int so) // Trừ phân số cho 1 số
    {
        Phanso kq = new Phanso();
        kq.ts = this.ts - so * this.ms;
        kq.ms = this.ms;
        return kq;
    }

    // 6. In kết quả
    public void In()
    {
        Console.WriteLine($"{ts}/{ms}");
    }
}

class Program
{
    static void Main()
    {
        Phanso ps1 = new Phanso();
        Console.WriteLine("Nhap phan so 1:");
        ps1.Nhap();

        Phanso ps2 = new Phanso(3, 4);

        Console.Write("Tong 2 phan so: ");
        ps1.Cong(ps2).In();

        Console.Write("Phan so 1 cong voi 2: ");
        ps1.Cong(2).In();

        Console.Write("Hieu 2 phan so: ");
        ps1.Tru(ps2).In();

        Console.Write("Phan so 1 tru di 1: ");
        ps1.Tru(1).In();
    }
}
