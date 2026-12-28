using System;

namespace BTH7_Bai2
{
    abstract class DaySo
    {
        protected int[] a;
        public DaySo(int n) => a = new int[n];
        public void Nhap()
        {
            for (int i = 0; i < a.Length; i++) { Console.Write($"a[{i}] = "); a[i] = int.Parse(Console.ReadLine()); }
        }
        public void Hien() => Console.WriteLine(string.Join(" ", a));
        public abstract void Sort();
    }

    class BubbleSort : DaySo
    {
        public BubbleSort(int n) : base(n) { }
        public override void Sort()
        {
            for (int i = 0; i < a.Length - 1; i++)
                for (int j = a.Length - 1; j > i; j--)
                    if (a[j] < a[j - 1]) (a[j], a[j - 1]) = (a[j - 1], a[j]);
        }
    }

    class SelectionSort : DaySo
    {
        public SelectionSort(int n) : base(n) { }
        public override void Sort()
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < a.Length; j++) if (a[j] < a[min]) min = j;
                (a[i], a[min]) = (a[min], a[i]);
            }
        }
    }

    class InsertSort : DaySo
    {
        public InsertSort(int n) : base(n) { }
        public override void Sort()
        {
            for (int i = 1; i < a.Length; i++)
            {
                int x = a[i], j = i - 1;
                while (j >= 0 && a[j] > x) { a[j + 1] = a[j]; j--; }
                a[j + 1] = x;
            }
        }
    }

    class QuickSort : DaySo
    {
        public QuickSort(int n) : base(n) { }
        public override void Sort() => QSort(0, a.Length - 1);
        void QSort(int l, int r)
        {
            int i = l, j = r, x = a[(l + r) / 2];
            while (i <= j)
            {
                while (a[i] < x) i++;
                while (a[j] > x) j--;
                if (i <= j) { (a[i], a[j]) = (a[j], a[i]); i++; j--; }
            }
            if (l < j) QSort(l, j);
            if (i < r) QSort(i, r);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            DaySo ds = new QuickSort(5);
            ds.Nhap();
            ds.Sort();
            Console.Write("Dãy sau khi sắp xếp: "); ds.Hien();
        }
    }
}
