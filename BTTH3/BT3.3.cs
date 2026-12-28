using System;

class Time
{
    private int gio, phut, giay;

    // Thuộc tính thiết lập và truy xuất
    public int Gio { get { return gio; } set { gio = value; } }
    public int Phut { get { return phut; } set { phut = value; } }
    public int Giay { get { return giay; } set { giay = value; } }

    // Khởi tạo không tham số
    public Time()
    {
        gio = 0; phut = 0; giay = 0;
    }

    // Khởi tạo 3 tham số
    public Time(int h, int m, int s)
    {
        gio = h; phut = m; giay = s;
        normalize();
    }

    // Chuẩn hóa giờ, phút, giây
    public void normalize()
    {
        phut += giay / 60;
        giay = giay % 60;

        gio += phut / 60;
        phut = phut % 60;

        gio = gio % 24;
    }

    // Tăng thời gian hiện hành
    public void advance(int h, int m, int s)
    {
        gio += h;
        phut += m;
        giay += s;
        normalize();
    }

    // Chỉnh lại thời gian hiện hành
    public void reset(int h, int m, int s)
    {
        gio = h;
        phut = m;
        giay = s;
        normalize();
    }

    // Hiển thị
    public void print()
    {
        Console.WriteLine($"{gio:D2}:{phut:D2}:{giay:D2}");
    }
}

class Program
{
    static void Main()
    {
        // Lấy giờ hệ thống theo thời gian thực
        DateTime now = DateTime.Now;
        Time t = new Time(now.Hour, now.Minute, now.Second);

        Console.Write("Gio he thong hien tai: ");
        t.print();

        t.advance(1, 30, 45);
        Console.Write("Sau khi tang them 1h 30p 45s: ");
        t.print();
    }
}
