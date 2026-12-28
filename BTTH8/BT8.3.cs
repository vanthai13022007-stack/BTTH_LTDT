using System;
using System.Collections.Generic;
using System.Linq;

namespace BTH8_Bai3
{
    abstract class CanBo
    {
        public string HoTen { get; set; }
        public double HeSoLuong { get; set; }
        public int PhuCap { get; protected set; }

        public virtual void Nhap()
        {
            Console.Write("Họ tên: "); HoTen = Console.ReadLine();
            Console.Write("Hệ số lương: "); HeSoLuong = double.Parse(Console.ReadLine());
        }
        public abstract double TinhLuong();
        public virtual void Xuat() => Console.Write($"Tên: {HoTen} | HSL: {HeSoLuong:0.0} | Phụ cấp: {PhuCap} | Lương: {TinhLuong()}");
    }

    class GiangVien : CanBo
    {
        public string Khoa { get; set; }
        public string TrinhDo { get; set; }
        public int SoTietDay { get; set; }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Khoa: "); Khoa = Console.ReadLine();
            Console.Write("Trình độ (1: Cử nhân, 2: Thạc sĩ, 3: Tiến sĩ): ");
            string chon = Console.ReadLine();
            if (chon == "1") { TrinhDo = "Cử nhân"; PhuCap = 300; }
            else if (chon == "2") { TrinhDo = "Thạc sĩ"; PhuCap = 500; }
            else { TrinhDo = "Tiến sĩ"; PhuCap = 1000; }
            Console.Write("Số tiết dạy: "); SoTietDay = int.Parse(Console.ReadLine());
        }
        public override double TinhLuong() => HeSoLuong * 600 + PhuCap + SoTietDay * 30;
        public override void Xuat() { Console.Write("[GV] "); base.Xuat(); Console.WriteLine($" | Khoa: {Khoa} | Trình độ: {TrinhDo}"); }
    }

    class NhanVienHanhChinh : CanBo
    {
        public string PhongBan { get; set; }
        public string ChucVu { get; set; }
        public int SoNgayCong { get; set; }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Phòng ban: "); PhongBan = Console.ReadLine();
            Console.Write("Chức vụ (1: Trưởng phòng, 2: Phó phòng, 3: Nhân viên): ");
            string chon = Console.ReadLine();
            if (chon == "1") { ChucVu = "Trưởng phòng"; PhuCap = 2000; }
            else if (chon == "2") { ChucVu = "Phó phòng"; PhuCap = 1000; }
            else { ChucVu = "Nhân viên"; PhuCap = 500; }
            Console.Write("Số ngày công: "); SoNgayCong = int.Parse(Console.ReadLine());
        }
        public override double TinhLuong() => HeSoLuong * 600 + PhuCap + SoNgayCong * 50;
        public override void Xuat() { Console.Write("[NV] "); base.Xuat(); Console.WriteLine($" | Phòng: {PhongBan} | Chức vụ: {ChucVu}"); }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<CanBo> ds = new List<CanBo>();

            // 1. Nhập xuất cán bộ
            Console.Write("Nhập số cán bộ: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write("Loại (1: Giảng viên, 2: Nhân viên HC): ");
                CanBo cb = Console.ReadLine() == "1" ? new GiangVien() : new NhanVienHanhChinh();
                cb.Nhap();
                ds.Add(cb);
            }
            Console.WriteLine("\n--- DANH SÁCH CÁN BỘ ---");
            ds.ForEach(cb => cb.Xuat());

            // 2. Xuất giảng viên khoa X
            Console.Write("\nNhập tên khoa X cần tìm: ");
            string khoaX = Console.ReadLine();
            ds.OfType<GiangVien>().Where(gv => gv.Khoa.Equals(khoaX, StringComparison.OrdinalIgnoreCase)).ToList().ForEach(gv => gv.Xuat());

            // 3. Tổng lương trường phải trả
            Console.WriteLine($"\nTổng lương phải trả: {ds.Sum(cb => cb.TinhLuong())}");

            // 4. Sắp xếp theo lương tăng dần, trùng thì theo tên
            ds = ds.OrderBy(cb => cb.TinhLuong()).ThenBy(cb => cb.HoTen).ToList();
            Console.WriteLine("\n--- SAU KHI SẮP XẾP ---");
            ds.ForEach(cb => cb.Xuat());

            // 5. Tăng hệ số lương thêm 0.1
            ds.ForEach(cb => cb.HeSoLuong += 0.1);
            Console.WriteLine("\n--- SAU KHI TĂNG HỆ SỐ LƯƠNG 0.1 ---");
            ds.ForEach(cb => cb.Xuat());

            // 6. Thêm 1 cán bộ
            Console.WriteLine("\n--- THÊM 1 CÁN BỘ MỚI ---");
            CanBo moi = new GiangVien();
            moi.Nhap();
            ds.Add(moi);
        }
    }
}
