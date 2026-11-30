namespace Lab01_03;

public class Student : Person
{
    public double DiemTB { get; set; }
    public string? SoDienThoai { get; set; }

    public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
        : base(maSo, hoTen, khoa)
    {
        DiemTB = diemTB;
        SoDienThoai = soDienThoai;
    }

    public string XepLoai()
    {
        if (DiemTB >= 9.0) return "Xuat sac";
        if (DiemTB >= 8.0) return "Gioi";
        if (DiemTB >= 7.0) return "Kha";
        if (DiemTB >= 5.0) return "Trung binh";
        return "Yeu";
    }

    public override string ToString()
    {
        return $"[SV] {base.ToString()} | DiemTB: {DiemTB:0.0} | SDT: {(SoDienThoai ?? "(trong)")} | Xep loai: {XepLoai()}";
    }
}