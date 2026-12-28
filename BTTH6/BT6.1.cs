using System;

namespace BTH6_Bai1
{
    class NhanVien
    {
        protected string hoTen, diaChi, ngaySinh;
        public virtual void Nhap()
        {
            Console.Write("Họ tên: "); hoTen = Console.ReadLine();
            Console.Write("Địa chỉ: "); diaChi = Console.ReadLine();
            Console.Write("Ngày sinh: "); ngaySinh = Console.ReadLine();
        }
        public virtual double TinhLuong() => 0;
        public virtual void Xuat() => Console.Write($"Tên: {hoTen} | ĐC: {diaChi} | NS: {ngaySinh} | Lương: {TinhLuong()}");
    }

    class NVSX : NhanVien
    {
        int soSP;
        public override void Nhap() { base.Nhap(); Console.Write("Số sản phẩm: "); soSP = int.Parse(Console.ReadLine()); }
        public override double TinhLuong() => soSP * 20000;
        public override void Xuat() { base.Xuat(); Console.WriteLine($" | SP: {soSP}"); }
    }

    class NVCN : NhanVien
    {
        int soNgayCong;
        public override void Nhap() { base.Nhap(); Console.Write("Số ngày công: "); soNgayCong = int.Parse(Console.ReadLine()); }
        public override double TinhLuong() => soNgayCong * 50000;
        public override void Xuat() { base.Xuat(); Console.WriteLine($" | Ngày công: {soNgayCong}"); }
    }

    class NVQL : NhanVien
    {
        double hsl, luongCB;
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Hệ số lương: "); hsl = double.Parse(Console.ReadLine());
            Console.Write("Lương cơ bản: "); luongCB = double.Parse(Console.ReadLine());
        }
        public override double TinhLuong() => hsl * luongCB;
        public override void Xuat() { base.Xuat(); Console.WriteLine($" | HSL: {hsl}"); }
    }

    class DSNV
    {
        int n;
        NhanVien[] ds;
        public void NhapDS()
        {
            Console.Write("Nhập số lượng NV: "); n = int.Parse(Console.ReadLine());
            ds = new NhanVien[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("Loại (1: NVSX, 2: NVCN, 3: NVQL): ");
                string loai = Console.ReadLine();
                if (loai == "1") ds[i] = new NVSX();
                else if (loai == "2") ds[i] = new NVCN();
                else ds[i] = new NVQL();
                ds[i].Nhap();
            }
        }
        public void XuatDS() { foreach (var nv in ds) nv.Xuat(); }
        public void XuatLuong() { foreach (var nv in ds) Console.WriteLine($"Lương: {nv.TinhLuong()}"); }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            DSNV ql = new DSNV();
            ql.NhapDS();
            Console.WriteLine("\n--- DANH SÁCH NHÂN VIÊN ---");
            ql.XuatDS();
        }
    }
}
