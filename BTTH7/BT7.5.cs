using System;
using System.Collections.Generic;
using System.Linq;

namespace BTH7_Bai5
{
    class NhanVien
    {
        public string HoTen { get; set; }
        public string PhongBan { get; set; }
        public double LuongCB { get; set; }
        public virtual void Nhap()
        {
            Console.Write("Họ tên: "); HoTen = Console.ReadLine();
            Console.Write("Phòng ban: "); PhongBan = Console.ReadLine();
            Console.Write("Lương cơ bản: "); LuongCB = double.Parse(Console.ReadLine());
        }
        public virtual double TinhThuNhap() => LuongCB * 500;
        public virtual void Xuat() => Console.WriteLine($"Tên: {HoTen} | Phòng: {PhongBan} | Thu nhập: {TinhThuNhap()}");
    }

    class NguoiQuanLy : NhanVien
    {
        public string ChucDanh { get; set; }
        public double PhuCap { get; set; }
        public override void Nhap()
        {
            Console.Write("Họ tên: "); HoTen = Console.ReadLine();
            Console.Write("Chức danh: "); ChucDanh = Console.ReadLine();
            Console.Write("Lương cơ bản: "); LuongCB = double.Parse(Console.ReadLine());
            Console.Write("Phụ cấp trách nhiệm: "); PhuCap = double.Parse(Console.ReadLine());
        }
        public override double TinhThuNhap() => LuongCB * 500 + PhuCap;
        public override void Xuat() => Console.WriteLine($"Tên: {HoTen} | Chức danh: {ChucDanh} | Thu nhập: {TinhThuNhap()}");
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<NhanVien> ds = new List<NhanVien>();
            Console.Write("Số lượng người trong công ty: "); int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write("Chức vụ (1: Nhân viên, 2: Quản lý): ");
                NhanVien nv = Console.ReadLine() == "1" ? new NhanVien() : new NguoiQuanLy();
                nv.Nhap();
                ds.Add(nv);
            }

            Console.WriteLine("\n--- DANH SÁCH CÔNG TY ---");
            ds.ForEach(nv => nv.Xuat());
            Console.WriteLine($"\nThu nhập bình quân: {ds.Average(nv => nv.TinhThuNhap()):0.##}");
        }
    }
}
