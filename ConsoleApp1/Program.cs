// See https://aka.ms/new-console-template for more information
using System.Numerics;

Console.WriteLine("Hello, World!");
//Ders1
Console.WriteLine("---------------Task1---------------");
#region Task1

int a = 7;
int b = 8;
int c = a+b;
Console.WriteLine($"Ededlerin cemi: {c}");
//big O1

#endregion
Console.WriteLine("---------------Task2---------------");
#region Task2

double length = 5D;
double wide = 5.5D;

double area = length * wide;
Console.WriteLine($"Duzbucaqlinin sahesi: {area}");
//Big O1

#endregion
Console.WriteLine("---------------Task3---------------");
#region Task3

//Task 3
int num = 345;
int num1 = num % 10;
int num2 = num / 10 % 10;
int num3 = num / 100;
int res = num1 + num2 + num3;
Console.WriteLine($"Ededin reqemlerinin cemi :{res}");
//Big o1

#endregion
Console.WriteLine("---------------Task4---------------");
#region Task4

Console.WriteLine("Yoxlamaq istediyiniz ededi daxil edin");
int number = int.Parse(Console.ReadLine());

if (number % 3 == 0 && number % 7 == 0)
{
    Console.WriteLine("Eded hem 3e hem 7e qaliqsiz bolunur");
}
else
{
    Console.WriteLine("Eded 3e ve ya 7e tam bolunmur");
}
//big o1

#endregion
Console.WriteLine("---------------Task5---------------");
#region Task5

Console.WriteLine("Cemini hesablamaq istediyiniz cut ededleri daxil edin.");
int n1 = int.Parse(Console.ReadLine());
int n2 = int.Parse(Console.ReadLine());
if (n1 % 2 == 0 && n2 % 2 == 0)
{
    int t = n1 + n2;
    Console.WriteLine($"Cut ededlerin cemi : {t}");
}
else
{
    Console.WriteLine("Ededlerin 2sinden biri yada he ikisi cut deyil.");
}

#endregion
Console.WriteLine("---------------Task6---------------");
#region Task6
Console.WriteLine("Serhedleri daxil edin n ve m seklinde : ");
int a1 = int.Parse(Console.ReadLine());
int a2 = int.Parse(Console.ReadLine());
int count = 0;
a1++;
while (a1 < a2)
{
    if (a1%2==1)
    {
        count++;
    }
    a1++;
}
Console.WriteLine($"a1-den a2-e qeder tek ededlerin sayi : {count}");


#endregion
Console.WriteLine("---------------Task7---------------");
#region Task7
Console.WriteLine("2ye 5e bolunmesini yoxladiginiz ededi daxil edin : ");
int q = int.Parse(Console.ReadLine());

if (q % 2 == 0 && q % 5 == 0)
{
    Console.WriteLine("Eded hem 2e hem 5e qaliqsiz bolunur");
}
else
{
    Console.WriteLine("Eded 2e ve ya 5e tam bolunmur");
}
#endregion
Console.WriteLine("---------------Task8---------------");
#region Task8
Console.WriteLine("Hasilini tapmaq istediyiniz tek ededleri daxil edin.");
int b1 = int.Parse(Console.ReadLine());
int b2 = int.Parse(Console.ReadLine());
int result = 1;
if (b1 % 2 != 0 && b2 % 2 != 0)
{
    result = b1 * b2;     
    Console.WriteLine($"Ededlerin hasili : {result}");
}
else
{
    Console.WriteLine("Hər iki ədəd tək deyil");
}

#endregion
Console.WriteLine("---------------Task9---------------");
#region Task9
Console.WriteLine("@ araliq daxil edin , arasindaki cut ededlerin cemini tapmaq ucun.");
int m1 = int.Parse(Console.ReadLine());
int m2 = int.Parse(Console.ReadLine());
int sum = 0;
m1++;
while (m1 < m2)
{
    if (m1 % 2 == 0)
    {
        sum += m1;
    }
    m1++;
}
Console.WriteLine($"m1-den m2-e qeder cut ededlerin cemi : {sum}");

#endregion
//Ders2
Console.WriteLine("---------------Task2.1---------------");
#region Task2.1
Console.WriteLine("Malin deyerini qeyd edin : ");
double price = double.Parse(Console.ReadLine());
Console.WriteLine("Odenilen meblegi daxil edin : ");
double payment = double.Parse(Console.ReadLine());

if (price>payment)
{
    Console.WriteLine($"Odenilen mebleg yetmir. {price-payment} manat catmir.");
}
else
{
    Console.WriteLine($"Qaliq mebleg : {payment-price}");
}

#endregion
Console.WriteLine("---------------Task2.2---------------");
#region Task2.2
Console.WriteLine("Yasinizi daxil edin : ");
int age = int.Parse(Console.ReadLine());
if(age > 12)
{
    Console.WriteLine("Biletin qiymeti 8 manatdir.");
}
else
{
    Console.WriteLine("Biletin qiymeti 5 manatdir.");
}
#endregion
Console.WriteLine("---------------Task2.3---------------");
#region Task 2.3
Console.WriteLine("0-100 arasi bal daxil edin: ");
int grade = int.Parse(Console.ReadLine());
while (grade<0 || grade>100)
{
    Console.WriteLine("Dogru araliqda bal daxil etmemisiniz.");
    grade = int.Parse(Console.ReadLine());
}
if (grade>=51)
{
    Console.WriteLine("Kecdi");
}
else
{
    Console.WriteLine("Kesildi");
}
#endregion
Console.WriteLine("---------------Task2.4---------------");
#region Task 2.4
Console.WriteLine("Sifarisin meblegini daxil edin : ");
double pay = double.Parse(Console.ReadLine());
while (pay <= 0)
{
    Console.WriteLine("Dogru araliqda daxil etmemisiniz.");
    pay = double.Parse(Console.ReadLine());
}
if (pay>=50)
{
    pay = pay;
}
else
{
    pay += 5;
}
Console.WriteLine($"Odenilecek yekun mebleg : {pay}");
#endregion
Console.WriteLine("---------------Task2.5---------------");
#region Task 2.5
Console.WriteLine("Bir eded daxil edin: ");
int k = int.Parse(Console.ReadLine());
if (k > 0) Console.WriteLine("Eded musbetdir.");
else if (k == 0) Console.WriteLine("Eded sifira beraberdir.");
else Console.WriteLine("Eded menfidir.");
#endregion
Console.WriteLine("---------------Task2.6---------------");
#region Task2.6
Console.WriteLine("Musbet 1 tam eded daxil edin.");
int l = int.Parse(Console.ReadLine());
while(l < 0)
{
    Console.WriteLine("Dogru araliqda eded daxil etmemisiniz.");
    l = int.Parse(Console.ReadLine());
}
for (int i = 1; i <= l; i++)
{
    Console.WriteLine(i);
}
#endregion
Console.WriteLine("---------------Task2.7---------------");
#region Task2.7
Console.WriteLine("Musbet 1 tam eded daxil edin.");
int y = int.Parse(Console.ReadLine());
int s = 0;
while (y <= 0)
{
    Console.WriteLine("Dogru araliqda eded daxil etmemisiniz.");
    y = int.Parse(Console.ReadLine());
}
for (int i = 1; i <= y; i++)
{
    s += i;
}
Console.WriteLine($"Ededlerin cemi : {s}");
#endregion
Console.WriteLine("---------------Task2.8---------------");
#region Task2.8
Console.WriteLine("Hasilini tapmaq istediyiniz ededi daxil edin : ");
int h = int.Parse(Console.ReadLine());
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{h} * {i} = {i*h}");
}
#endregion
Console.WriteLine("---------------Task2.9---------------");
#region Task2.9
Console.WriteLine("7 gun erzinde oxunan sehife saylarini daxil edin.");
int pageSum = 0;
for (int i = 1;i <= 7; i++)
{
    Console.WriteLine($"{i}-ci gun oxunan sehife sayi: ");
    int pageCount = int.Parse(Console.ReadLine());
    pageSum+= pageCount;
}
Console.WriteLine($"Umumi oxunan sehife sayi : {pageSum}");
#endregion
Console.WriteLine("---------------Task2.10---------------");
#region Task2.10
Console.WriteLine("Geri sayim ucun bir eded daxil edin : ");
int p = int.Parse(Console.ReadLine());
for(int i = p; i>0; i--)
{
    Console.WriteLine(i);
}
#endregion
Console.WriteLine("---------------Task2.11---------------");
#region Task2.11
Console.WriteLine("Telebelerin sayini daxil edin.");
int studentCount = int.Parse(Console.ReadLine());
int pass = 0;
int fail = 0;
for (int i = 0; i < studentCount; i++)
{
    Console.WriteLine($"{i+1}. telebenin balini daxil edin: ");
    int point = int.Parse(Console.ReadLine());
    while (point < 0 || point > 100)
    {
        Console.WriteLine("Dogru araliqda bal daxil etmemisiniz.");
        point = int.Parse(Console.ReadLine());
    }
    if (point >= 51)
    {
        Console.WriteLine("Kecdi");
        pass++;
    }
    else
    {
        Console.WriteLine("Kesildi");
        fail++;
    }
}
Console.WriteLine($"Kecen telebelerin sayi : {pass}");
Console.WriteLine($"Kesilen telebelerin sayi : {fail}");


#endregion
Console.WriteLine("---------------Task2.12---------------");
#region Task2.12
Console.WriteLine("nece eded daxil etmek isteyirsiniz : ");
int z = int.Parse(Console.ReadLine());
int sumOfNumbers = 0;
while (z <= 0)
{
    Console.WriteLine("dogru eded daxil etmemisiniz");
    z = int.Parse(Console.ReadLine());
}
for (int i = 0; i < z; i++)
{
    int r = int.Parse(Console.ReadLine());
    if (r%2 == 0)
    {
            sumOfNumbers += r;
    }
}
Console.WriteLine($"Cut ededlerin cemi : {sumOfNumbers}");

#endregion
//Ders 3
Console.WriteLine("---------------Task3.1---------------");
#region Task3.1
Console.WriteLine("Tersine cevirmek istediyiniz ededi daxil edin : ");
int x = int.Parse(Console.ReadLine());
int m = x;
int reverse = 0;
int digit = 0;
if (m > 0)
{
    while(m%10 == 0)
    {
        m /= 10;
    }
}
while (m > 0)
{
    digit = m % 10;
    reverse = reverse * 10 + digit;
    m /= 10;
}
Console.WriteLine($"{x} -ededinin tersi {reverse} -ededidir.");
#endregion
Console.WriteLine("---------------Task3.2---------------");
#region Task 3.2
Console.WriteLine("Fibonacci nece addim ireli getsin? ");
int f = int.Parse(Console.ReadLine());
while (f < 2)
{
    Console.WriteLine("Minimum 2 daxil et:");
    f = int.Parse(Console.ReadLine());
}
int[] arr = new int[f];
arr[0] = 0;
arr[1] = 1;
for (int i = 2; i < arr.Length; i++)
{
    arr[i] = arr[i - 1] + arr[i - 2];
}
foreach (int item in arr)
{
    Console.WriteLine(item);   
}
#endregion
//Ders 4
Console.WriteLine("---------------Task4.1---------------");
#region Task4.1
Console.WriteLine("Nece eded daxil etmek isteyirsiniz : ");
int v = int.Parse(Console.ReadLine());
if (v<=0)
{
    Console.WriteLine("Musbet eded daxil etmemisiniz.");
}
else
{
    Console.WriteLine("Arrayin elementlerini daxil edin : ");
    int[] array = new int[v];
    for (int i = 0; i < array.Length; i++)
    {
        array[i] = int.Parse(Console.ReadLine());
    }
    int max = array[0];
    foreach (int item in array)
    {
        if (item > max)
        {
            max = item;
        }
    }
Console.WriteLine($"Maksimum eded : {max}");
}
#endregion
Console.WriteLine("---------------Task4.2---------------");
#region Task4.2
int sum1 = 0;
int count1 = 0;
Console.WriteLine("Ededleri daxil edin : ");

while (sum1 < 100)
{
    int g = int.Parse(Console.ReadLine());
    if (g>0)
    {
        sum1 += g;
        count1++;
    }
}
Console.WriteLine($"Umumi cem : {sum1}");
Console.WriteLine($"Istifade olunan ededlerin sayi : {count1}");
#endregion
Console.WriteLine("---------------Task4.3---------------");
#region Task4.3
string password = "Code1234";
int count2 = 0;
while (count2<3)
{
    count2++;

    Console.WriteLine("Sifreni daxil edin:");
    string key = Console.ReadLine();

    if (key == password)
    {
        Console.WriteLine("Parol dogrudur");
        break;
    }

    if (count2 == 3)
    {
        Console.WriteLine("Hesab bloklandi.");
    }
}

Console.WriteLine($"Cehd sayi : {count2}");

#endregion
