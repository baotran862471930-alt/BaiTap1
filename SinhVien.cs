namespace BaiTap1
{
    public class SinhVien
    {
        private string maSo;
        private string hoTen;
        private string chuyenNganh;
        private int namSinh;
        private float diemTB;
        private string loai;

        public string getMaSo(string maSo)
        {
            return maSo;
        }
        public void setMaSo()
        {
            this.maSo = maSo;
        }
        public string getHoTen(string hoTen)
        {
            return hoTen;
        }
        public void setHoTen()
        {
            this.hoTen = hoTen;
        }
        public string getChuyenNganh(string chuyenNganh)
        {       
            return chuyenNganh;
        }
        public void setChuyenNganh()
        {
            this.chuyenNganh = chuyenNganh;
        }
        public int getNamSinh(int namSinh)
        {
            return namSinh;
        }
        public void setNamSinh()
        {
            this.namSinh = namSinh;
        }
        public float getDiemTB(float diemTB)
        {       
            return diemTB;
        }
        public void setDiemTB()
        {
            this.diemTB = diemTB;
        }
        public string getLoai(string loai)
        {   
            return loai;
        }
        public void setLoai()
        {
            this.loai = loai;
        }
        public SinhVien()
        {
            maSo = "";
            hoTen = "";
            chuyenNganh = "";
            namSinh = 2000;
            diemTB = 0.0f;
            loai = "";   
        }

        public SinhVien(string ms, string ht, int ns,string cn, float dtb)
        {
            maSo = ms;
            hoTen = ht;
            namSinh = ns;
            chuyenNganh = cn;
            diemTB = dtb;   
            XepLoai();
        }
        public SinhVien(SinhVien sv)
        {
            maSo = sv.maSo;
            hoTen = sv.hoTen;
            namSinh = sv.namSinh;
            chuyenNganh = sv.chuyenNganh;
            diemTB = sv.diemTB;   
            loai = sv.loai;
        }
        public bool KiemTraTuoi(int namSinh)
        {
            int tuoi = DateTime.Now.Year - namSinh;
            return tuoi >= 17 && tuoi <= 70;
        }
        public bool KiemTraDiemTB(float diemTB)
        {
            return diemTB >= 0.0 && diemTB <= 10.0;
        }

        private void XepLoai()
        {
            if (diemTB >= 8.0)
                loai = "Giỏi";
            else if (diemTB >= 6.5)
                loai = "Khá";
            else if (diemTB >= 5.0)
                loai = "Trung Bình";
            else
                loai = "Yếu";
        }
        public void Nhap()
        {
            Console.Write("Nhập Mã SV: ");
            maSo = Console.ReadLine();

            Console.Write("Nhập Họ Tên: ");
            hoTen = Console.ReadLine();

            do
            {
                Console.Write("Nhập Năm Sinh: ");
                namSinh = int.Parse(Console.ReadLine());
                if (!KiemTraTuoi(namSinh))
                {
                    Console.WriteLine("Năm sinh không hợp lệ. Sinh viên phải từ 17 đến 70 tuổi.");
                }
            } while (!KiemTraTuoi(namSinh));

            Console.Write("Nhập Chuyên Ngành: ");
            chuyenNganh = Console.ReadLine();

            do
            {
                Console.Write("Nhập Điểm TB: ");
                diemTB = float.Parse(Console.ReadLine());
                if (!KiemTraDiemTB(diemTB))
                {
                    Console.WriteLine("Điểm TB không hợp lệ. Phải từ 0.0 đến 10.0.");
                }
            } while (!KiemTraDiemTB(diemTB));
            XepLoai();
            Console.WriteLine($"Loại: {loai}");
        }

        public void Xuat()
        {
            Console.WriteLine($"Mã SV: {maSo}");
            Console.WriteLine($"Họ Tên: {hoTen}");
            Console.WriteLine($"Năm Sinh: {namSinh}");
            Console.WriteLine($"Chuyên Ngành: {chuyenNganh}");
            Console.WriteLine($"Điểm TB: {diemTB}");
            Console.WriteLine($"Loại: {loai}");
        }
    }
}