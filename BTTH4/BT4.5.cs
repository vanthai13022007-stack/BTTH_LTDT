using System;

class NGUOI
{
    private string hoTen;
    private int namSinh;
    private double chieuCao;
    private double trongLuong;

    // 1. Các hàm khởi tạo
    public NGUOI()
    {
        hoTen = "Chua ro";
        namSinh = 2000;
        chieuCao = 1.65;
        trongLuong = 55;
    }

    public NGUOI(NGUOI ng)
    {
        this.hoTen = ng.hoTen;
        this.namSinh = ng.namSinh;
        this.chieuCao = ng.chieuCao;
        this.trongLuong = ng.trongLuong;
    }

    public NGUOI(string hoTen, int namSinh, double chieuCao, double trongLuong)
    {
        this.hoTen = hoTen;
        this.namSinh = namSinh;
        this.ChieuCao = chieuCao;     // Gán qua thuộc tính để kiểm tra điều kiện
        this.TrongLuong = trongLuong; // Gán qua thuộc tính để kiểm tra điều kiện
    }

    // 2. Các thuộc tính
    public double ChieuCao
    {
        get { return chieuCao; }
        set
        {
            if (value >= 1.2 && value <= 1.8) chieuCao = value;
            else chieuCao = 1.6; // Giá trị mặc định nếu nhập sai miền
        }
    }

    public double TrongLuong
    {
        get { return trongLuong; }
        set
        {
            if (value >= 35 && value <= 150) trongLuong = value;
            else trongLuong = 50;
        }
    }

    public string HoTen { get { return hoTen; } }

    public string Ho
    {
        get
        {
            string[] parts = hoTen.Trim().Split(' ');
            return parts[0];
        }
    }

    public string Ten
    {
        get
        {
            string[] parts = hoTen.Trim().Split(' ');
            return parts[parts.Length - 1];
        }
    }

    // 3. Phương thức kiểm tra tình trạng sức khỏe
    public int TinhTrangSucKhoe()
    {
        double k = trongLuong / (chieuCao * chieuCao);
        if (k < 19) return -1;      // Gầy ốm
        if (k > 25) return 1;       // Béo phì
        return 0;                   // Sức khỏe tốt (19 <= K <= 25)
    }

    // 4. Ghi đè ToString()
    public override string ToString()
    {
        int tt = TinhTrangSucKhoe();
        string trangThai = (tt == 0) ? "Suc khoe tot" : (tt == -1 ? "Gay om" : "Beo phi");
        return $"Ho ten: {hoTen} | Nam sinh: {namSinh} | Cao: {chieuCao}m | Nang: {trongLuong}kg | Tinh trang: {trangThai}";
    }

    // 5. Nạp chồng phép toán cộng
    public static double operator +(NGUOI a, NGUOI b)
    {
        return a.trongLuong + b.trongLuong;
    }

    public static double operator +(NGUOI a, double f)
    {
        return a.trongLuong + f;
    }
}

class Program
{
    static void Main()
    {
        // Khai báo mảng 5 người với dữ liệu tùy ý
        NGUOI[] ds = new NGUOI[5];
        ds[0] = new NGUOI("Nguyen Van An", 2002, 1.75, 75);
        ds[1] = new NGUOI("Tran Thi Binh", 2003, 1.60, 45);
        ds[2] = new NGUOI("Le Hoang Cuong", 2001, 1.72, 80);
        ds[3] = new NGUOI("Pham Minh Duc", 2004, 1.68, 50);
        ds[4] = new NGUOI("Hoang Thi Em", 2002, 1.55, 48);

        // 1. In thông tin từng người
        Console.WriteLine("--- DANH SACH 5 NGUOI ---");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(ds[i].ToString());
        }

        // 2. In người có chiều cao >= 1.7m và trọng lượng >= 70kg
        Console.WriteLine("\n--- NGUOI CO CHIEU CAO >= 1.7M VA TRONG LUONG >= 70KG ---");
        for (int i = 0; i < 5; i++)
        {
            if (ds[i].ChieuCao >= 1.7 && ds[i].TrongLuong >= 70)
                Console.WriteLine(ds[i].ToString());
        }

        // 3. Tính số kg cần tăng cho người gầy ốm để đạt chỉ số tối thiểu K = 19
        // Công thức: K = W / H^2 => W_chuan = 19 * H^2
        Console.WriteLine("\n--- SO KG CAN TANG CHO NGUOI GAY OM ---");
        for (int i = 0; i < 5; i++)
        {
            if (ds[i].TinhTrangSucKhoe() == -1)
            {
                double canNangChuan = 19 * ds[i].ChieuCao * ds[i].ChieuCao;
                double canTang = canNangChuan - ds[i].TrongLuong;
                Console.WriteLine($"{ds[i].HoTen} can tang them {canTang:F2} kg");
            }
        }

        // 4. Tính tổng trọng lượng 5 người (dùng phép toán + đã nạp chồng) và kiểm tra xe
        double tongTrongLuong = 0;
        for (int i = 0; i < 5; i++)
        {
            tongTrongLuong = ds[i] + tongTrongLuong; // Gọi operator +(NGUOI, double)
        }

        Console.WriteLine($"\nTong trong luong 5 nguoi la: {tongTrongLuong} kg");
        Console.Write("Cac loai xe co the cho duoc 5 nguoi: ");
        int[] cacLoaiXe = { 250, 450, 500, 1000 };
        for (int i = 0; i < cacLoaiXe.Length; i++)
        {
            if (cacLoaiXe[i] >= tongTrongLuong)
                Console.Write(cacLoaiXe[i] + "kg ");
        }
        Console.WriteLine();
    }
}
