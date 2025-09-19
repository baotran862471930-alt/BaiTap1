namespace BaiTap1;

class Program
{
    static void Main(string[] args)
    {
        // 1. Tạo đối tượng rỗng svA
        SinhVien svA = new SinhVien();
        // 2. Nhập thông tin cho svA
        Console.WriteLine("Nhập thông tin sinh viên A:");
        svA.Nhap();
        // 3. Xuất thông tin svA
        Console.WriteLine("\nThông tin sinh viên A:");
        svA.Xuat();
        // 4. Tạo đối tượng svB với thông tin cho trước
        SinhVien svB = new SinhVien("18DH001", "Lam Thanh Ngoc", 2000, "CNPM", 7.6f);
        // 5. Xuất thông tin svB
        Console.WriteLine("\nThông tin sinh viên B:");
        svB.Xuat();
        // 6. Tạo đối tượng svC được sao chép từ svB
        SinhVien svC = new SinhVien(svB);
        // 7. Nhập họ tên và điểm TB để cập nhật cho svC
        Console.WriteLine("\nCập nhật thông tin cho sinh viên C:");
        Console.Write("Nhập Họ Tên mới cho svC: ");
        svC.setHoTen();
        Console.Write("Nhập Điểm TB mới cho svC: ");
        svC.setDiemTB();
        // Cập nhật lại loại cho svC sau khi thay đổi điểm TB
        // (Nếu bạn đã sửa setDiemTB để tự động gọi XepLoai thì không cần dòng này)
        // svC.XepLoai();
        // 8. Xuất thông tin svC
        Console.WriteLine("\nThông tin sinh viên C:");
        svC.Xuat();
        // 9. Xuất lại thông tin svB để kiểm tra có bị thay đổi không
        Console.WriteLine("\nThông tin sinh viên B sau khi cập nhật svC:");
        svB.Xuat();
    }

}