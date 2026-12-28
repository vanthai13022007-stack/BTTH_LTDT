using System;

namespace BTH6_Bai2
{
    public class Person
    {
        protected string hoTen, ngaySinh, queQuan;
        public Person() { hoTen = ngaySinh = queQuan = ""; }
        public Person(string ht, string ns, string qq) { hoTen = ht; ngaySinh = ns; queQuan = qq; }
        public virtual void Nhap()
        {
            Console.Write("Họ tên: "); hoTen = Console.ReadLine();
            Console.Write("Ngày sinh: "); ngaySinh = Console.ReadLine();
            Console.Write("Quê quán: "); queQuan = Console.ReadLine();
        }
        public virtual void HienThi() => Console.Write($"{hoTen}\t{ngaySinh}\t{queQuan}");
    }

    public class SinhVien : Person
    {
        private string maSV, lop;
        public SinhVien() : base() { maSV = lop = ""; }
        public SinhVien(string ht, string ns, string qq, string maSV, string lop) : base(ht, ns, qq)
        {
            this.maSV = maSV;
            this.lop = lop;
        }
        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Mã SV: "); maSV = Console.ReadLine();
            Console.Write("Lớp: "); lop = Console.ReadLine();
        }
        public override void HienThi()
        {
            base.HienThi();
            Console.WriteLine($"\t{maSV}\t{lop}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            SinhVien sv = new SinhVien();
            sv.Nhap();
            Console.WriteLine("\n--- THÔNG TIN SINH VIÊN ---");
            sv.HienThi();
        }
    }
}
