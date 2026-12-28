using System;
using System.Collections.Generic;

namespace BTH6_Bai3
{
    class CanBo
    {
        protected string hoTen, queQuan;
        protected double hsl, luongCB;
        public virtual void Nhap()
        {
            Console.Write("Họ tên: "); hoTen = Console.ReadLine();
            Console.Write("Quê quán: "); queQuan = Console.ReadLine();
            Console.Write("Hệ số lương: "); hsl = double.Parse(Console.ReadLine());
            Console.Write("Lương cơ bản: "); luongCB = double.Parse(Console.ReadLine());
        }
        public virtual double TinhLuong() => 0;
        public void Xuat() => Console.WriteLine($"{hoTen}\t{queQuan}\t{hsl}\t{luongCB}\t{TinhLuong()}");
    }

    class GiaoVien : CanBo
    {
        public override double TinhLuong() => hsl * luongCB * 1.4;
    }

    class NhanVienHanhChinh : CanBo
    {
        public override double TinhLuong() => hsl * luongCB + 300000;
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<CanBo> ds = new List<CanBo>();
            Console.Write("Nhập số cán bộ: "); int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write("Loại cán bộ (1: Giáo viên, 2: Hành chính): ");
                CanBo cb = Console.ReadLine() == "1" ? new GiaoVien() : new NhanVienHanhChinh();
                cb.Nhap();
                ds.Add(cb);
            }
            Console.WriteLine("\nHọ tên\tQuê quán\tHSL\tLương CB\tLương");
            ds.ForEach(cb => cb.Xuat());
        }
    }
}
