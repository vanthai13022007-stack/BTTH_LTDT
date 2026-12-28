using System;
using System.Collections.Generic;
using System.Linq;

namespace BTH8_Bai2
{
    abstract class BuuPham
    {
        public string DiaChi { get; set; }
        public string NguoiNhan { get; set; }
        public abstract double PhiVC();
        public virtual void Nhap()
        {
            Console.Write("Địa chỉ nhận: "); DiaChi = Console.ReadLine();
            Console.Write("Người nhận: "); NguoiNhan = Console.ReadLine();
        }
        public virtual void Xuat() => Console.Write($"Nhận: {NguoiNhan} | ĐC: {DiaChi} | Phí: {PhiVC()}");
    }

    class Thu : BuuPham
    {
        public bool Nhanh { get; set; }
        public Thu() { }
        public Thu(string dc, string nn, bool nhanh) { DiaChi = dc; NguoiNhan = nn; Nhanh = nhanh; }
        public override double PhiVC() => Nhanh ? 3000 : 500;
        public override void Nhap() { base.Nhap(); Console.Write("Thư nhanh? (1: Có, 0: Không): "); Nhanh = Console.ReadLine() == "1"; }
        public override void Xuat() { base.Xuat(); Console.WriteLine($" | {(Nhanh ? "Thư nhanh" : "Thư thường")}"); }
    }

    class HangHoa : BuuPham
    {
        public double TrongLuong { get; set; }
        public HangHoa() { }
        public HangHoa(string dc, string nn, double tl) { DiaChi = dc; NguoiNhan = nn; TrongLuong = tl; }
        public override double PhiVC() => 10000 * TrongLuong;
        public override void Nhap() { base.Nhap(); Console.Write("Trọng lượng (kg): "); TrongLuong = double.Parse(Console.ReadLine()); }
        public override void Xuat() { base.Xuat(); Console.WriteLine($" | Nặng: {TrongLuong}kg"); }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 2. Nhập tự động 2 hàng hóa, 2 thư
            List<BuuPham> ds = new List<BuuPham>
            {
                new HangHoa("Hà Nội", "An", 2.5),
                new HangHoa("Đà Nẵng", "Bình", 1.2),
                new Thu("TP.HCM", "An", true),
                new Thu("Hải Phòng", "Cường", false)
            };

            // 1. Xuất danh sách
            Console.WriteLine("--- DANH SÁCH BAN ĐẦU ---");
            ds.ForEach(x => x.Xuat());

            // 3. Đếm tổng số hàng hóa
            Console.WriteLine($"\nTổng hàng hóa: {ds.OfType<HangHoa>().Count()}");

            // 4. Xuất thư của người nhận tên X
            Console.Write("\nNhập tên người nhận X: ");
            string x = Console.ReadLine();
            Console.WriteLine($"--- THƯ CỦA {x.ToUpper()} ---");
            ds.OfType<Thu>().Where(t => t.NguoiNhan.Equals(x, StringComparison.OrdinalIgnoreCase)).ToList().ForEach(t => t.Xuat());

            // 5. Sắp xếp tăng theo tên, trùng thì theo phí VC
            ds = ds.OrderBy(bp => bp.NguoiNhan).ThenBy(bp => bp.PhiVC()).ToList();
            Console.WriteLine("\n--- SAU KHI SẮP XẾP ---");
            ds.ForEach(bp => bp.Xuat());

            // 6. Xóa thư thường
            ds.RemoveAll(bp => bp is Thu t && !t.Nhanh);
            Console.WriteLine("\n--- SAU KHI XÓA THƯ THƯỜNG ---");
            ds.ForEach(bp => bp.Xuat());

            // 7. Tính tổng phí vận chuyển
            Console.WriteLine($"\nTổng phí vận chuyển: {ds.Sum(bp => bp.PhiVC())}");
        }
    }
}
