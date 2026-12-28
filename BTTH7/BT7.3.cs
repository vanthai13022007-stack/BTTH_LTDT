using System;
using System.Linq;

namespace BTH7_Bai3
{
    abstract class Xe
    {
        public abstract double TinhTien(int soGio);
    }

    class XeKhach : Xe
    {
        public override double TinhTien(int soGio) => soGio <= 0 ? 0 : 250000 + (soGio - 1) * 70000;
    }

    class XeTai : Xe
    {
        public override double TinhTien(int soGio) => soGio <= 0 ? 0 : 220000 + (soGio - 1) * 85000;
    }

    class Khach
    {
        string hoTen;
        int soGio;
        Xe loaiXe;
        public void Nhap()
        {
            Console.Write("Họ tên khách: "); hoTen = Console.ReadLine();
            Console.Write("Số giờ thuê: "); soGio = int.Parse(Console.ReadLine());
            Console.Write("Loại xe (1: Du lịch, 2: Xe tải): ");
            loaiXe = Console.ReadLine() == "1" ? new XeKhach() : new XeTai();
        }
        public double TinhTien() => loaiXe.TinhTien(soGio);
        public void Hien() => Console.WriteLine($"{hoTen}\t{soGio}\t{TinhTien()}");
    }

    class QuanLy
    {
        Khach[] ds;
        public void Nhap()
        {
            Console.Write("Số khách thuê: "); int n = int.Parse(Console.ReadLine());
            ds = new Khach[n];
            for (int i = 0; i < n; i++) { ds[i] = new Khach(); ds[i].Nhap(); }
        }
        public void Hien()
        {
            Console.WriteLine("\nHọ tên\tSố giờ\tThành tiền");
            foreach (var k in ds) k.Hien();
        }
        public double TongTien() => ds.Sum(k => k.TinhTien());
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            QuanLy ql = new QuanLy();
            ql.Nhap();
            ql.Hien();
            Console.WriteLine($"Tổng tiền thu được: {ql.TongTien()} đ");
        }
    }
}
