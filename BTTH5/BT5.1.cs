using System;

class TienDien
{
    protected string hoTen;
    protected string diaChi;
    protected int soTruoc;
    protected int soNay;

    // Khởi tạo không tham số
    public TienDien()
    {
        hoTen = ""; diaChi = ""; soTruoc = 0; soNay = 0;
    }

    // Khởi tạo 4 tham số
    public TienDien(string hoTen, string diaChi, int soTruoc, int soNay)
    {
        this.hoTen = hoTen;
        this.diaChi = diaChi;
        this.soTruoc = soTruoc;
        this.soNay = soNay;
    }

    // Thuộc tính tính số điện đã dùng
    public int SoDienDaDung
    {
        get { return soNay - soTruoc; }
    }

    public virtual void Nhap()
    {
        Console.Write("Nhap ho ten chu ho: ");
        hoTen = Console.ReadLine();
        Console.Write("Nhap dia chi: ");
        diaChi = Console.ReadLine();
        Console.Write("Nhap so cong to thang truoc: ");
        soTruoc = int.Parse(Console.ReadLine());
        do
        {
            Console.Write("Nhap so cong to thang nay (>= thang truoc): ");
            soNay = int.Parse(Console.ReadLine());
        } while (soNay < soTruoc);
    }

    public virtual void Hien()
    {
        Console.WriteLine($"Chu ho: {hoTen} | Dia chi: {diaChi} | Da dung: {SoDienDaDung} kWh | Tien dien: {TinhTien()} VND");
    }

    public virtual double TinhTien()
    {
        return SoDienDaDung * 500;
    }
}

class TienDienMoi : TienDien
{
    private int dinhMuc;

    public TienDienMoi() : base()
    {
        dinhMuc = 100;
    }

    public TienDienMoi(string hoTen, string diaChi, int soTruoc, int soNay, int dinhMuc)
        : base(hoTen, diaChi, soTruoc, soNay)
    {
        this.dinhMuc = dinhMuc;
    }

    public override void Nhap()
    {
        base.Nhap();
        Console.Write("Nhap dinh muc dien: ");
        dinhMuc = int.Parse(Console.ReadLine());
    }

    public override void Hien()
    {
        Console.WriteLine($"Chu ho: {hoTen} | Dia chi: {diaChi} | Dinh muc: {dinhMuc} | Da dung: {SoDienDaDung} kWh | Tien dien: {TinhTien()} VND");
    }

    public override double TinhTien()
    {
        int soDung = SoDienDaDung;
        if (soDung <= dinhMuc)
            return soDung * 500;
        else
            return dinhMuc * 500 + (soDung - dinhMuc) * 600;
    }
}

class Program
{
    static void Main()
    {
        TienDienMoi td = new TienDienMoi();
        td.Nhap();
        td.Hien();
    }
}

