using System;

namespace BTH6_Bai5
{
    abstract class Phong
    {
        protected int soNgay;
        public virtual void Nhap() { Console.Write("Số ngày thuê: "); soNgay = int.Parse(Console.ReadLine()); }
        public abstract double TinhTien();
    }

    class PhongA : Phong
    {
        double tienDV;
        public override void Nhap() { base.Nhap(); Console.Write("Tiền dịch vụ (USD): "); tienDV = double.Parse(Console.ReadLine()); }
        public override double TinhTien()
        {
            double tien = 80 * soNgay + tienDV;
            return soNgay >= 5 ? tien * 0.9 : tien;
        }
    }

    class PhongB : Phong
    {
        public override double TinhTien() => soNgay >= 5 ? (60 * soNgay) * 0.9 : 60 * soNgay;
    }

    class PhongC : Phong
    {
        public override double TinhTien() => 40 * soNgay;
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Chọn loại phòng (A, B, C): ");
            string loai = Console.ReadLine().ToUpper();
            Phong p = loai == "A" ? new PhongA() : (loai == "B" ? new PhongB() : new PhongC());
            p.Nhap();
            Console.WriteLine($"Số tiền phải trả: {p.TinhTien()} USD");
        }
    }
}
