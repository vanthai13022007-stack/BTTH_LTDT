using System;
using System.Collections.Generic;
using System.Linq;

namespace BTH8_Bai1
{
    abstract class Xe
    {
        public string MaSo { get; set; }
        public bool DangBan { get; set; } // true: đang bận, false: đang rảnh

        public virtual void Nhap()
        {
            Console.Write("Mã số: "); MaSo = Console.ReadLine();
            Console.Write("Trạng thái (1: Đang bận, 0: Đang rảnh): ");
            DangBan = Console.ReadLine() == "1";
        }
        public virtual void Xuat() => Console.Write($"Mã: {MaSo} | Trạng thái: {(DangBan ? "Bận" : "Rảnh")}");
    }

    class XeTai : Xe
    {
        public double TrongTai { get; set; }
        public override void Nhap() { base.Nhap(); Console.Write("Trọng tải (tấn): "); TrongTai = double.Parse(Console.ReadLine()); }
        public override void Xuat() { Console.Write("[XE TẢI] "); base.Xuat(); Console.WriteLine($" | Trọng tải: {TrongTai} tấn"); }
    }

    class XeKhach : Xe
    {
        public int SoCho { get; set; }
        public override void Nhap() { base.Nhap(); Console.Write("Số chỗ ngồi: "); SoCho = int.Parse(Console.ReadLine()); }
        public override void Xuat() { Console.Write("[XE KHÁCH] "); base.Xuat(); Console.WriteLine($" | Số chỗ: {SoCho}"); }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<Xe> ds = new List<Xe>();
            Console.Write("Nhập số lượng xe: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write("Loại xe (1: Xe tải, 2: Xe khách): ");
                Xe x = Console.ReadLine() == "1" ? new XeTai() : new XeKhach();
                x.Nhap();
                ds.Add(x);
            }

            Console.WriteLine("\n--- DANH SÁCH XE TẢI ---");
            ds.OfType<XeTai>().ToList().ForEach(x => x.Xuat());

            Console.WriteLine("\n--- DANH SÁCH XE KHÁCH ---");
            ds.OfType<XeKhach>().ToList().ForEach(x => x.Xuat());

            int tongChoRanh = ds.OfType<XeKhach>().Where(x => !x.DangBan).Sum(x => x.SoCho);
            double tongTaiRanh = ds.OfType<XeTai>().Where(x => !x.DangBan).Sum(x => x.TrongTai);

            Console.WriteLine($"\nKhả năng chở khách hiện tại (xe rảnh): {tongChoRanh} chỗ");
            Console.WriteLine($"Khả năng chở hàng hiện tại (xe rảnh): {tongTaiRanh} tấn");
        }
    }
}
