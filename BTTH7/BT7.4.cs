using System;
using System.Collections.Generic;
using System.Linq;

namespace BTH7_Bai4
{
    abstract class ThietBi
    {
        public string NhaSX { get; set; }
        public string Model { get; set; }
        public double Gia { get; set; }
        public virtual void Nhap()
        {
            Console.Write("Nhà SX: "); NhaSX = Console.ReadLine();
            Console.Write("Model: "); Model = Console.ReadLine();
            Console.Write("Giá thành: "); Gia = double.Parse(Console.ReadLine());
        }
        public virtual void Xuat() => Console.Write($"NSX: {NhaSX} | Model: {Model} | Giá: {Gia}");
    }

    class MayLanh : ThietBi
    {
        public double MaLuc { get; set; }
        public override void Nhap() { base.Nhap(); Console.Write("Mã lực: "); MaLuc = double.Parse(Console.ReadLine()); }
        public override void Xuat() { Console.Write("[Máy lạnh] "); base.Xuat(); Console.WriteLine($" | Mã lực: {MaLuc}"); }
    }

    class MayGiat : ThietBi
    {
        public double TrongLuongGiat { get; set; }
        public override void Nhap() { base.Nhap(); Console.Write("Trọng lượng giặt (kg): "); TrongLuongGiat = double.Parse(Console.ReadLine()); }
        public override void Xuat() { Console.Write("[Máy giặt] "); base.Xuat(); Console.WriteLine($" | Giặt tối đa: {TrongLuongGiat}kg"); }
    }

    class Tivi : ThietBi
    {
        public double KichCo { get; set; }
        public override void Nhap() { base.Nhap(); Console.Write("Kích cỡ màn hình (inch): "); KichCo = double.Parse(Console.ReadLine()); }
        public override void Xuat() { Console.Write("[Tivi] "); base.Xuat(); Console.WriteLine($" | Màn hình: {KichCo} inch"); }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<ThietBi> ds = new List<ThietBi>();
            Console.Write("Nhập số lượng thiết bị: "); int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write("Loại (1: Máy lạnh, 2: Máy giặt, 3: Tivi): ");
                string loai = Console.ReadLine();
                ThietBi tb = loai == "1" ? new MayLanh() : (loai == "2" ? new MayGiat() : new Tivi());
                tb.Nhap();
                ds.Add(tb);
            }

            Console.WriteLine("\n--- TOÀN BỘ THIẾT BỊ ---");
            ds.ForEach(tb => tb.Xuat());

            Console.WriteLine("\n--- DANH SÁCH TIVI ---");
            ds.OfType<Tivi>().ToList().ForEach(tb => tb.Xuat());

            Console.Write("\nNhập tên Nhà SX cần lọc: ");
            string nsx = Console.ReadLine();
            ds.Where(tb => tb.NhaSX.Equals(nsx, StringComparison.OrdinalIgnoreCase)).ToList().ForEach(tb => tb.Xuat());
        }
    }
}
