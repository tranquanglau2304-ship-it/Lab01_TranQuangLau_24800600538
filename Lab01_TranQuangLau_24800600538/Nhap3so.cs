// Sửa lỗi tiếng việt
using System.ComponentModel.DataAnnotations;

Console.OutputEncoding = System.Text.Encoding.UTF8;

//Nhập 3 số 
Console.WriteLine("Nhập 3 số");
    int a =0 , b = 0,  c = 0;
Console.Write("Nhập a = ");
    a = int.Parse(Console.ReadLine());
Console.Write("Nhập b = ");
    b = int.Parse(Console.ReadLine());
Console.Write("Nhập c = ");
    c = int.Parse(Console.ReadLine());

//Tính tổng và trung bình cộng của 3 số
    int tong = a + b + c;
    int TBC = tong / 3;
Console.WriteLine($"Tổng của 3 số = {tong}");
Console.WriteLine($"TBC của 3 số = {TBC}");

//Tìm số lớn nhất trong 3 số
    int max = a;
if (b > max)
    max = b;
if (c > max)
    max = c;
Console.WriteLine($"Số lớn nhất trong 3 số là: {max}");
    
