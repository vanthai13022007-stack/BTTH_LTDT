using System;
using System.Collections.Generic;
using System.Linq;

namespace BTH8_Bai4
{
    abstract class BaoHiem
    {
        public string TenNguoiMua { get; set; }
        public int ThoiHan { get; set; }
        public double SoTienPhaiDong { get; set; }
        public abstract double TinhHoaHong();
    }

    class BHNganHan : BaoHiem
    {
        public override double TinhHoaHong() => 0.05 * SoTienPhaiDong;
    }

    class BHDaiHan : BaoHiem
    {
        public double TienDongHangThang { get; set; }
        public override double TinhHoaHong() => 0.5 * TienDongHangThang;
    }

    class NhanVien
    {
        public string Ten { get; set; }
        public double HeSoLuong { get; set; }
        public List<BaoHiem> DsBaoHiem { get; set; } = new List<BaoHiem>();

        public double TongTienBan() => DsBaoHiem.Sum(bh => bh.SoTienPhaiDong);
        public double TongHoaHong() => DsBaoHiem.Sum(bh => bh.TinhHoaHong());
        public bool DuocThuong() => DsBaoHiem.Any(bh => bh.SoTienPhaiDong > 10000);
        public bool BiPhat() => TongTienBan() < 10000;

        public double TinhLuong()
        {
            double luong = 40 * HeSoLuong + 0.01 * (TongTienBan() - TongHoaHong());
            if (DuocThuong()) luong += 100;
            if (BiPhat()) luong -= 30;
            return luong;
        }

        public void Xuat()
        {
            Console.WriteLine($"NV: {Ten} | HSL: {HeSoLuong} | Tổng bán: {TongTienBan()} | Hoa hồng: {TongHoaHong()} | Lương: {TinhLuong()}");
            foreach (var bh in DsBaoHiem)
                Console.WriteLine($"   - Mua: {bh.TenNguoiMua} | Hạn: {bh.ThoiHan} tháng | Đóng: {bh.SoTienPhaiDong}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<NhanVien> dsNV = new List<NhanVien>();

            Console.Write("Nhập số nhân viên: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                NhanVien nv = new NhanVien();
                Console.Write($"Tên NV {i + 1}: "); nv.Ten = Console.ReadLine();
                Console.Write("Hệ số lương: "); nv.HeSoLuong = double.Parse(Console.ReadLine());
                Console.Write("Số bảo hiểm bán được: "); int m = int.Parse(Console.ReadLine());

                for (int j = 0; j < m; j++)
                {
                    Console.Write("Loại BH (1: Ngắn hạn, 2: Dài hạn): ");
                    string loai = Console.ReadLine();
                    Console.Write("Tên người mua: "); string mua = Console.ReadLine();
                    Console.Write("Thời hạn (tháng): "); int han = int.Parse(Console.ReadLine());
                    Console.Write("Số tiền phải đóng: "); double tien = double.Parse(Console.ReadLine());

                    if (loai == "1")
                        nv.DsBaoHiem.Add(new BHNganHan { TenNguoiMua = mua, ThoiHan = han, SoTienPhaiDong = tien });
                    else
                    {
                        Console.Write("Tiền đóng hàng tháng: "); double thang = double.Parse(Console.ReadLine());
                        nv.DsBaoHiem.Add(new BHDaiHan { TenNguoiMua = mua, ThoiHan = han, SoTienPhaiDong = tien, TienDongHangThang = thang });
                    }
                }
                dsNV.Add(nv);
            }

            Console.WriteLine("\n--- THÔNG TIN TOÀN BỘ NHÂN VIÊN ---");
            dsNV.ForEach(nv => nv.Xuat());

            Console.WriteLine("\n--- NHÂN VIÊN CÓ HOA HỒNG > 50 USD ---");
            dsNV.Where(nv => nv.TongHoaHong() > 50).ToList().ForEach(nv => Console.WriteLine(nv.Ten));

            Console.WriteLine("\n--- NHÂN VIÊN BỊ PHẠT TIỀN ---");
            dsNV.Where(nv => nv.BiPhat()).ToList().ForEach(nv => Console.WriteLine(nv.Ten));

            Console.WriteLine("\n--- NHÂN VIÊN ĐƯỢC THƯỞNG 100 USD ---");
            dsNV.Where(nv => nv.DuocThuong()).ToList().ForEach(nv => Console.WriteLine(nv.Ten));
        }
    }
}
