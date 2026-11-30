Console.WriteLine("Nhap 3 so nguyen");
int a=0, b=0, c=0;
Console.Write("Nhap so a:");
a=int.Parse(Console.ReadLine());
Console.Write("Nhap so b:");
b=int.Parse(Console.ReadLine());
Console.Write("Nhap so c:");
c = int.Parse(Console.ReadLine());


int tong = a + b + c;
int tbc = tong / 3;
Console.WriteLine($"Tong 3 so: {tong}");
Console.WriteLine($"Tinh TBC: {tbc}");

int max = a;
if (b > max)
    max = b;
if (c > max)
    max = c;
Console.WriteLine($"Gia tri lon nhat: {max}");

