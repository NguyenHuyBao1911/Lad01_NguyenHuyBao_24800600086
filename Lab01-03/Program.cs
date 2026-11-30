using System.Text;

namespace Lab01_03
{
    // ===================== Program.cs =====================
    internal class Program
    {
        static List<Person> danhSach = new List<Person>();
        static List<Student> danhSachSV = new List<Student>();
        static List<Teacher> danhSachGV = new List<Teacher>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string chon;
            do
            {
                HienMenu();
                chon = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                switch (chon)
                {
                    case "1": ThemSinhVien(); break;
                    case "2": ThemGiaoVien(); break;
                    case "3": XuatDanhSachSV(); break;
                    case "4": XuatDanhSachGV(); break;
                    case "5": ThongKeSoLuong(); break;
                    case "6": XuatSVKhoaCNTT(); break;
                    case "7": XuatGVLapTrinh(); break;
                    case "8": XuatSVCaoNhatCNTT(); break;
                    case "9": ThongKeXepLoai(); break;
                    case "0": Console.WriteLine("Tam biet!"); break;
                    default: Console.WriteLine("Lua chon khong hop le!"); break;
                }

                if (chon != "0")
                {
                    Console.WriteLine("\nNhan Enter de tiep tuc...");
                    Console.ReadLine();
                }
            } while (chon != "0");
        }

        static void HienMenu()
        {
            Console.Clear();
            Console.WriteLine("===== QUAN LY SINH VIEN VA GIAO VIEN =====");
            Console.WriteLine("1. Them sinh vien");
            Console.WriteLine("2. Them giao vien");
            Console.WriteLine("3. Xuat danh sach sinh vien");
            Console.WriteLine("4. Xuat danh sach giao vien");
            Console.WriteLine("5. So luong tung danh sach (tong so sinh vien, tong so giao vien)");
            Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
            Console.WriteLine("7. Xuat danh sach giao vien co chuyen mon chua \"Lap trinh\"");
            Console.WriteLine("8. Xuat sinh vien co diem trung binh cao nhat va thuoc khoa \"CNTT\"");
            Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon chuc nang: ");
        }

        
        static string NhapMaSoKhongTrung()
        {
            while (true)
            {
                Console.Write("Nhap Ma so: ");
                string maSo = (Console.ReadLine() ?? "").Trim();

                if (maSo == "")
                {
                    Console.WriteLine("Ma so khong duoc de trong. Nhap lai!");
                    continue;
                }
                if (danhSach.Any(p => p.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Ma so da ton tai (sinh vien hoac giao vien). Nhap lai!");
                    continue;
                }
                return maSo;
            }
        }

        static string NhapChuoiBatBuoc(string nhan)
        {
            while (true)
            {
                Console.Write($"Nhap {nhan}: ");
                string s = (Console.ReadLine() ?? "").Trim();
                if (s != "") return s;
                Console.WriteLine($"{nhan} khong duoc de trong. Nhap lai!");
            }
        }

        static double NhapDiemTB()
        {
            while (true)
            {
                Console.Write("Nhap Diem TB (0 - 10): ");
                string s = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                if (double.TryParse(s, System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture, out double diem)
                    && diem >= 0.0 && diem <= 10.0)
                {
                    return diem;
                }
                Console.WriteLine("Diem khong hop le! Phai la so tu 0.0 den 10.0. Nhap lai!");
            }
        }

        static string? NhapSoDienThoai()
        {
            Console.Write("Nhap So dien thoai (de trong neu khong co): ");
            string s = (Console.ReadLine() ?? "").Trim();
            return s == "" ? null : s;
        }

       
        static void ThemSinhVien()
        {
            Console.WriteLine("--- THEM SINH VIEN ---");
            string maSo = NhapMaSoKhongTrung();
            string hoTen = NhapChuoiBatBuoc("Ho ten");
            string khoa = NhapChuoiBatBuoc("Khoa");
            double diemTB = NhapDiemTB();
            string? sdt = NhapSoDienThoai();

            var sv = new Student(maSo, hoTen, khoa, diemTB, sdt);
            danhSachSV.Add(sv);
            danhSach.Add(sv);
            Console.WriteLine("Them sinh vien thanh cong!");
        }

        static void ThemGiaoVien()
        {
            Console.WriteLine("--- THEM GIAO VIEN ---");
            string maSo = NhapMaSoKhongTrung();
            string hoTen = NhapChuoiBatBuoc("Ho ten");
            string khoa = NhapChuoiBatBuoc("Khoa");
            string chuyenMon = NhapChuoiBatBuoc("Chuyen mon");

            var gv = new Teacher(maSo, hoTen, khoa, chuyenMon);
            danhSachGV.Add(gv);
            danhSach.Add(gv);
            Console.WriteLine("Them giao vien thanh cong!");
        }

        static void XuatDanhSachSV()
        {
            Console.WriteLine("--- DANH SACH SINH VIEN ---");
            if (danhSachSV.Count == 0) { Console.WriteLine("(Danh sach trong)"); return; }
            foreach (var sv in danhSachSV) Console.WriteLine(sv);   // dung ToString() da override
        }

        static void XuatDanhSachGV()
        {
            Console.WriteLine("--- DANH SACH GIAO VIEN ---");
            if (danhSachGV.Count == 0) { Console.WriteLine("(Danh sach trong)"); return; }
            foreach (var gv in danhSachGV) Console.WriteLine(gv);
        }

        static void ThongKeSoLuong()
        {
            Console.WriteLine($"Tong so sinh vien: {danhSachSV.Count}");
            Console.WriteLine($"Tong so giao vien: {danhSachGV.Count}");
        }

        static void XuatSVKhoaCNTT()
        {
            Console.WriteLine("--- SINH VIEN KHOA CNTT ---");
            var ds = danhSachSV
                .Where(sv => sv.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (ds.Count == 0) { Console.WriteLine("(Khong co sinh vien nao)"); return; }
            foreach (var sv in ds) Console.WriteLine(sv);
        }

        static void XuatGVLapTrinh()
        {
            Console.WriteLine("--- GIAO VIEN CHUYEN MON \"Lap trinh\" ---");
            var ds = danhSachGV
                .Where(gv => gv.ChuyenMon.Contains("Lap trinh", StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (ds.Count == 0) { Console.WriteLine("(Khong co giao vien nao)"); return; }
            foreach (var gv in ds) Console.WriteLine(gv);
        }

        static void XuatSVCaoNhatCNTT()
        {
            Console.WriteLine("--- SINH VIEN CNTT CO DIEM TB CAO NHAT ---");
            var cntt = danhSachSV
                .Where(sv => sv.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (cntt.Count == 0) { Console.WriteLine("(Khong co sinh vien khoa CNTT)"); return; }

            double max = cntt.Max(sv => sv.DiemTB);
            foreach (var sv in cntt.Where(s => s.DiemTB == max))   // co the nhieu nguoi bang diem
                Console.WriteLine(sv);
        }

        static void ThongKeXepLoai()
        {
            Console.WriteLine("--- THONG KE THEO XEP LOAI ---");
            string[] thuTu = { "Xuat sac", "Gioi", "Kha", "Trung binh", "Yeu" };
            foreach (string loai in thuTu)
            {
                int dem = danhSachSV.Count(sv => sv.XepLoai() == loai);
                Console.WriteLine($"{loai,-12}: {dem}");
            }
        }
    }
}
