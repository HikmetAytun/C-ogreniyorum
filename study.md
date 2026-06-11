// var kdvOrani = 1.18;
// var urunA = 5000;
// var urunB = 6000;
// var urunC = 7000;
// var urunD = 5000;

// Console.WriteLine(urunA * kdvOrani);    // urunA
// Console.WriteLine(urunB * kdvOrani);    // urunB
// Console.WriteLine(urunC * kdvOrani);    // urunC
// Console.WriteLine(urunD * kdvOrani);    // urunD


var sayi = 20;
// var urunAdi = "Samsung S23";
var urun_adi = "Samsung S23";

// DEĞİŞKENLER TANIMLARKEN İSİMLER ARASI BOŞLUK OLMAZ.
// DEĞİŞKENLER SAYI İLE BAŞLAYAMAZ.
var sayi2= 30;
var sayi3 = 50;

var fiyat = 1000.25;
var Fiyat = 1000.25;

// BÜYÜK KÜÇÜK HARF DUYARLILIĞI VARDIR.

var satistaMi = "evet";
var ogrenciNo = "1025";

Console.WriteLine(sayi);
Console.WriteLine(urun_adi);
Console.WriteLine(sayi2);
Console.WriteLine(sayi3);
Console.WriteLine(fiyat);
Console.WriteLine(Fiyat);
Console.WriteLine(satistaMi);
Console.WriteLine(ogrenciNo);

# Lecture 3.2 = App: Data Type

/*
    C# Veri Tipleri

    Value Types:
        Tam sayı:           byte, short, int, long
        Ondalıklı sayılar:  float, double, decimal
        Diğer Veri Tipleri: char, boolean, struct

    Reference Types:
        String, Class, Array, Interface

*/

var sayi = 200;
decimal kdvOrani = 1.18m;
char cinsiyet = 'K';
string cinsiyet2 = "Kadın";
string urunAdi = "Samsung S23";
var satisDurumu = false;

Console.WriteLine(sayi);
Console.WriteLine(kdvOrani);
Console.WriteLine(cinsiyet);
Console.WriteLine(cinsiyet2);
Console.WriteLine(urunAdi);
Console.WriteLine(satisDurumu);
 
# Lecture 3.3 = Veri Tipi Dönüşümü Nedir ?

/*
    Veri Tipi Dönüşümüne Neden İhtiyaç Duyarız?
*/

Console.Write("1.sayı: ");
var sayi1 = Console.ReadLine();

Console.Write("2.sayı: ");
var sayi2 = Console.ReadLine();

var toplam = sayi1 + sayi2;

Console.Write(toplam);

// Burada sonucu string olarak verir. Yani girdiğin iki sayıyı yan yana yazar sayısal olarak toplamaz.
// Bu yüzden veri tipi dönüşümüne ihtiyaç duyarız.

# Lecture  3.4 = Data Type Conventer

/*
    Veri Tipi Dönüşümüne Neden İhtiyaç Duyarız?
    // implicist casting => bilinçsiz tür dönüşümü
    // explicit casting => bilinçli tür dönüşümü
*/

int a = 10;
long b = a;

long d = 20;
int e = (int)d;

double f = 20.5;
float g = (float)f;

double h = 10.5;
int i = (int)h;

Console.WriteLine(i);

int x = 10;
string z = x.ToString();

// Console.Write("1.sayı: ");
// var sayi1 = Convert.ToInt32(Console.ReadLine()); // string to int

// Console.Write("2.sayı: ");
// var sayi2 = Convert.ToInt32(Console.ReadLine());

// var toplam = sayi1 + sayi2;

// Console.Write(toplam);

// Burada sonucu string olarak verir. Yani girdiğin iki sayıyı yan yana yazar sayısal olarak toplamaz.
// Bu yüzden veri tipi dönüşümüne ihtiyaç duyarız.

