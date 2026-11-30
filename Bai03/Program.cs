using System.Globalization;
using System.Text;
using Lab01_03;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

List<Person> danhSach = new();          // danh sách chung (kiểm tra trùng MaSo)
List<Student> danhSachSV = new();
List<Teacher> danhSachGV = new();

while (true)
{
    HienMenu();
    string chon = Console.ReadLine()?.Trim() ?? "";
    Console.WriteLine();

    switch (chon)
    {
        case "1": ThemSinhVien(); break;
        case "2": ThemGiaoVien(); break;
        case "3": XuatDanhSachSV(); break;
        case "4": XuatDanhSachGV(); break;
        case "5": SoLuongTungDanhSach(); break;
        case "6": XuatSVKhoaCNTT(); break;
        case "7": XuatGVChuyenMonLapTrinh(); break;
        case "8": XuatSVDiemCaoNhatCNTT(); break;
        case "9": ThongKeXepLoai(); break;
        case "0":
            Console.WriteLine("Tam biet!");
            return;
        default:
            Console.WriteLine("Chuc nang khong hop le, vui long chon lai.");
            break;
    }

    Console.WriteLine();
    Console.WriteLine("Nhan phim bat ky de tiep tuc...");
    Console.ReadKey(true);
    Console.WriteLine();
}

// ===================== MENU =====================
void HienMenu()
{
    Console.WriteLine("===== QUAN LY SINH VIEN VA GIANG VIEN =====");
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

// ===================== NHAP LIEU =====================
string NhapChuoiKhongRong(string nhan)
{
    while (true)
    {
        Console.Write(nhan);
        string s = (Console.ReadLine() ?? "").Trim();
        if (s.Length > 0) return s;
        Console.WriteLine("Khong duoc de trong, vui long nhap lai.");
    }
}

string NhapMaSoKhongTrung()
{
    while (true)
    {
        string ma = NhapChuoiKhongRong("Ma so: ");
        bool trung = danhSach.Any(p => string.Equals(p.MaSo, ma, StringComparison.OrdinalIgnoreCase));
        if (!trung) return ma;
        Console.WriteLine("Ma so da ton tai, vui long nhap ma khac.");
    }
}

double NhapDiemTB()
{
    while (true)
    {
        Console.Write("Diem TB (0.0 - 10.0): ");
        string s = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double diem)
            && diem >= 0.0 && diem <= 10.0)
        {
            return diem;
        }
        Console.WriteLine("Diem khong hop le (phai la so tu 0.0 den 10.0), vui long nhap lai.");
    }
}

// ===================== CHUC NANG =====================
void ThemSinhVien()
{
    Console.WriteLine("--- Them sinh vien ---");
    string maSo = NhapMaSoKhongTrung();
    string hoTen = NhapChuoiKhongRong("Ho ten: ");
    string khoa = NhapChuoiKhongRong("Khoa: ");
    double diemTB = NhapDiemTB();
    Console.Write("So dien thoai (de trong neu khong co): ");
    string sdt = (Console.ReadLine() ?? "").Trim();
    string? soDienThoai = sdt.Length == 0 ? null : sdt;

    var sv = new Student(maSo, hoTen, khoa, diemTB, soDienThoai);
    danhSachSV.Add(sv);
    danhSach.Add(sv);
    Console.WriteLine("Da them sinh vien thanh cong.");
}

void ThemGiaoVien()
{
    Console.WriteLine("--- Them giao vien ---");
    string maSo = NhapMaSoKhongTrung();
    string hoTen = NhapChuoiKhongRong("Ho ten: ");
    string khoa = NhapChuoiKhongRong("Khoa: ");
    string chuyenMon = NhapChuoiKhongRong("Chuyen mon: ");

    var gv = new Teacher(maSo, hoTen, khoa, chuyenMon);
    danhSachGV.Add(gv);
    danhSach.Add(gv);
    Console.WriteLine("Da them giao vien thanh cong.");
}

void XuatDanhSachSV()
{
    Console.WriteLine("--- Danh sach sinh vien ---");
    if (danhSachSV.Count == 0)
    {
        Console.WriteLine("Danh sach sinh vien trong.");
        return;
    }
    foreach (Student sv in danhSachSV)
        Console.WriteLine(sv);
}

void XuatDanhSachGV()
{
    Console.WriteLine("--- Danh sach giao vien ---");
    if (danhSachGV.Count == 0)
    {
        Console.WriteLine("Danh sach giao vien trong.");
        return;
    }
    foreach (Teacher gv in danhSachGV)
        Console.WriteLine(gv);
}

void SoLuongTungDanhSach()
{
    Console.WriteLine($"Tong so sinh vien: {danhSachSV.Count()}");
    Console.WriteLine($"Tong so giao vien: {danhSachGV.Count()}");
}

void XuatSVKhoaCNTT()
{
    Console.WriteLine("--- Sinh vien thuoc khoa CNTT ---");
    var ketQua = danhSachSV
        .Where(sv => string.Equals(sv.Khoa.Trim(), "CNTT", StringComparison.OrdinalIgnoreCase))
        .ToList();

    if (ketQua.Count == 0)
    {
        Console.WriteLine("Khong co sinh vien nao thuoc khoa CNTT.");
        return;
    }
    foreach (Student sv in ketQua)
        Console.WriteLine(sv);
}

void XuatGVChuyenMonLapTrinh()
{
    Console.WriteLine("--- Giao vien co chuyen mon chua \"Lap trinh\" ---");
    var ketQua = danhSachGV
        .Where(gv => gv.ChuyenMon.Contains("lap trinh", StringComparison.OrdinalIgnoreCase)
                  || gv.ChuyenMon.Contains("lập trình", StringComparison.OrdinalIgnoreCase))
        .ToList();

    if (ketQua.Count == 0)
    {
        Console.WriteLine("Khong co giao vien nao co chuyen mon chua \"Lap trinh\".");
        return;
    }
    foreach (Teacher gv in ketQua)
        Console.WriteLine(gv);
}

void XuatSVDiemCaoNhatCNTT()
{
    Console.WriteLine("--- Sinh vien khoa CNTT co diem TB cao nhat ---");
    var cntt = danhSachSV
        .Where(sv => string.Equals(sv.Khoa.Trim(), "CNTT", StringComparison.OrdinalIgnoreCase))
        .ToList();

    if (cntt.Count == 0)
    {
        Console.WriteLine("Khong co sinh vien nao thuoc khoa CNTT.");
        return;
    }

    double max = cntt.Max(sv => sv.DiemTB);
    foreach (Student sv in cntt.Where(sv => sv.DiemTB == max))
        Console.WriteLine(sv);
}

void ThongKeXepLoai()
{
    Console.WriteLine("--- Thong ke theo xep loai hoc luc ---");
    string[] cacLoai = { "Xuat sac", "Gioi", "Kha", "Trung binh", "Yeu" };
    foreach (string loai in cacLoai)
    {
        int soLuong = danhSachSV.Count(sv => sv.XepLoai() == loai);
        Console.WriteLine($"{loai,-12}: {soLuong}");
    }
}