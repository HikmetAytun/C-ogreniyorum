# C# Çalışma Notları

# Lecture 3.1 = Değişkenler (Variables)

```csharp
var sayi = 20;
var urun_adi = "Samsung S23";
var sayi2 = 30;
var sayi3 = 50;

var fiyat = 1000.25;
var Fiyat = 1000.25;

var satistaMi = "evet";
var ogrenciNo = "1025";

Console.WriteLine(sayi);
Console.WriteLine(urun_adi);
```

**Değişken tanımlama kuralları:**
- Değişken isimleri arasında **boşluk olmaz** (`urun adi` ❌ → `urun_adi` ✅).
- Değişkenler **sayı ile başlayamaz** (`2sayi` ❌ → `sayi2` ✅).
- **Büyük/küçük harf duyarlılığı** vardır → `fiyat` ile `Fiyat` farklı değişkenlerdir.

---

# Lecture 3.2 = Veri Tipleri (Data Types)

```csharp
/*
    C# Veri Tipleri

    Value Types (Değer Tipleri):
        Tam sayı:           byte, short, int, long
        Ondalıklı sayılar:  float, double, decimal
        Diğer Veri Tipleri: char, bool, struct

    Reference Types (Referans Tipleri):
        string, class, array, interface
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
```

**Not:** C#'ta boolean tipinin doğru anahtar kelimesi **`bool`**'dur (`boolean` değil — o Java'dadır).
**Not:** `decimal` değerlerin sonuna `m` eklenir (`1.18m`).
**Not:** `char` tek tırnak `' '`, `string` çift tırnak `" "` kullanır.

---

# Lecture 3.3 = Veri Tipi Dönüşümü Nedir?

```csharp
Console.Write("1.sayı: ");
var sayi1 = Console.ReadLine();

Console.Write("2.sayı: ");
var sayi2 = Console.ReadLine();

var toplam = sayi1 + sayi2;

Console.Write(toplam);
```

`Console.ReadLine()` değeri **string** olarak alır. Bu yüzden iki sayıyı topladığında matematiksel olarak toplamaz, yan yana yazar (örn: "10" + "20" = "1020").
Bu yüzden **veri tipi dönüşümüne** ihtiyaç duyarız.

---

# Lecture 3.4 = Veri Tipi Dönüştürücü (Data Type Converter)

```csharp
/*
    implicit casting => örtük / otomatik tür dönüşümü (küçükten büyüğe, güvenli)
    explicit casting => açık / manuel tür dönüşümü (büyükten küçüğe, (tip) ile yapılır)
*/

int a = 10;
long b = a;          // implicit: int -> long (otomatik, güvenli)

long d = 20;
int e = (int)d;      // explicit: long -> int (elle (int) yazarak)

double f = 20.5;
float g = (float)f;  // explicit: double -> float

double h = 10.5;
int i = (int)h;      // explicit: double -> int

Console.WriteLine(i);  // çıktı: 10
```

**Önemli:** `double` → `int` dönüşümünde küsurat **yuvarlanmaz, atılır (kesilir)**. Yani `10.5` ve hatta `10.9` bile `int`'e dönüşünce **10** olur, 11 değil.

```csharp
int x = 10;
string z = x.ToString();   // sayıyı string'e çevirir
```

```csharp
// Doğru toplama için string -> int dönüşümü:
Console.Write("1.sayı: ");
var sayi1 = Convert.ToInt32(Console.ReadLine()); // string to int

Console.Write("2.sayı: ");
var sayi2 = Convert.ToInt32(Console.ReadLine());

var toplam = sayi1 + sayi2;
Console.Write(toplam);   // artık matematiksel toplar
```

`Convert.ToInt32(...)` → string olarak gelen değeri tam sayıya (int) çevirir, böylece matematiksel işlem yapılabilir.

---

# Lecture 3.5 = Nullable Types (Null Olabilen Tipler)

```csharp
int? maas = null;
```

- Bir `int` her zaman bir sayı tutmak zorundadır. Değer vermesen bile otomatik `0` olur. Yani normalde "burada hiçbir değer yok" diyemezsin.
- Tipin yanına `?` koyunca, o tip artık `null` da olabilir hale gelir.
- `int?` şu demek: "Bu ya bir tamsayı tutar, ya da hiçbir şey (null) tutar." Koddaki `maas`'a `null` verebilmemizin sebebi budur.

```csharp
Console.WriteLine(maas.HasValue);
```

`HasValue` içinde değer var mı yok mu diye `true`/`false` döner. Örnekte `maas = null` olduğu için **False** yazdırır. Eğer `int? maas = 5000;` olsaydı **True** yazardı.

```csharp
Console.WriteLine(maas.GetValueOrDefault());
```

"İçinde değer varsa onu ver, yoksa o tipin varsayılan değerini ver." `int`'in varsayılanı `0` olduğu için, `maas` null olduğundan bu satır **0** yazdırır.

**Özetle:**
- **HasValue** → "Değer var mı?" diye sorar, evet/hayır (`true`/`false`) der.
- **GetValueOrDefault()** → değer varsa verir, yoksa varsayılanı (genelde `0`) verir. Program null yüzünden patlamaz. 🛡️
- **.Value** ile null bir değere erişmeye çalışırsan program hata verir (exception fırlatır). `GetValueOrDefault()` bu kazadan korur.

---

# Lecture 4.1 = String Nedir?

**Strings: Karakter dizileri**

```csharp
char cinsiyet = 'E';
```
Tek karakter yazılacağı zaman `char` kullanılır (tek tırnak).

```csharp
string cinsiyet2 = "E";
```
`string` ile de tek karakter yazılabilir (çift tırnak).

```csharp
Console.Write("adı: ");
string? ad = Console.ReadLine();
```
Okunan değerin nullable olma ihtimali var, o yüzden **`string?`** kullanılır. `Console.ReadLine()` kullanıcıdan giriş ister.

```csharp
Console.Write("adınız: ");
var ad = Console.ReadLine();
```
`Console.ReadLine()` bir **`string?`** döndürür. `string? ad` yazmak da, `var ad` yazmak da aynı kapıya çıkar — `var` zaten arka planda otomatik `string?` olur. Fark sadece tipi açık yazıp yazmamaktır.

```csharp
Console.Write("yaşınız: ");
var yas = Console.ReadLine();   // string yas = "31"; -> matematiksel işlem yoksa sayılar string yazılabilir
```

```csharp
// string concat (birleştirme)
// string mesaj = ad + " " + soyad + " isimli kişi " + yas + " yaşındadır.";

// string interpolation (daha temiz yöntem)
string mesaj = $"{ad} {soyad} isimli kişi {yas} yaşındadır.";
Console.WriteLine(mesaj);

/* Output:
adınız: Hikmet
soyadınız: Aytun
yaşınız: 31
Hikmet Aytun isimli kişi 31 yaşındadır.
*/
```

**Not:** String interpolation `$"..."` ile yapılır ve `{degisken}` şeklinde değişkenler doğrudan metne gömülür. `+` ile birleştirmeden çok daha okunaklıdır.

---

# Lecture 4.2 = String Methods (String Metotları)

```csharp
string mesaj = "Hikmet Aytun isimli kişi 31 yaşındadır.";

var sonuc = mesaj.Length;             // kaç karakter olduğunu verir (sayı)
var sonuc = mesaj.ToLower();          // tüm karakterleri küçük harf yapar
var sonuc = mesaj.ToUpper();          // tüm karakterleri BÜYÜK harf yapar
var sonuc = mesaj.Trim();             // baştaki ve sondaki boşlukları siler
                                      // TrimStart() sadece baştaki, TrimEnd() sadece sondaki boşluğu siler
var sonuc = mesaj.Split(" ")[3];      // boşluklardan bölüp dizi yapar; index 3 = "kişi"
                                      // (sayma 0'dan başlar: [0]Hikmet [1]Aytun [2]isimli [3]kişi)
var sonuc = mesaj[3];                 // index 3'teki KARAKTERİ getirir -> 'm' (char döndürür)
var sonuc = mesaj.StartsWith("A");    // "A" ile mi başlıyor? -> false (çünkü "H" ile başlıyor; büyük/küçük harf duyarlı!)
var sonuc = mesaj.EndsWith(".");      // "." ile mi bitiyor? -> true/false
var sonuc = mesaj.Contains("Hikmet"); // içinde "Hikmet" var mı? -> true/false
var sonuc = mesaj.IndexOf("kişi");    // "kişi" kaçıncı index'te başlıyor? yoksa -1 döner
var sonuc = mesaj.Substring(6, 5);    // 6. index'ten başlar, oradan 5 karakter alır
var sonuc = mesaj.Replace("31", "32");// "31"i bulup "32" ile değiştirir (tüm eşleşmeleri değiştirir)

Console.WriteLine(sonuc);
```

**Önemli notlar:**
- Index (indis) saymak **0'dan başlar**. `Split(...)[3]` 4. sıradaki kelimedir.
- `dizi[index]` tek bir **karakter (char)** döndürür; `Split(...)[index]` ise bir **kelime (string)** döndürür.
- `StartsWith` / `EndsWith` / `Contains` → **büyük/küçük harf duyarlıdır**.
- `IndexOf` aranan şey yoksa **-1** döndürür.
- `Substring(başlangıçIndex, kaçKarakter)` mantığıyla çalışır.
- `Replace` metinde geçen **tüm eşleşmeleri** değiştirir, sadece ilkini değil.
- Yukarıdaki örnekler `var sonuc` ile aynı isme atandığı için hepsi aynı anda yazılamaz (çakışır). Tek tek test et.

---

# Lecture 4.3 = String Uygulaması (String App)

```csharp
/*
    String Uygulamaları
*/

string kursAdi = ".NET 7 ile C# Programlama Dili";

// 1- Kaç karaktere sahiptir?
// 2- Hepsini küçük harf yapınız.
// 3- "." ile mi başlamaktadır?
// 4- "C#" bilgisi hangi konumda bulunmaktadır?
// 5- String "C#" bilgisini içeriyor mu?
// 6- "Dili" kelimesi yerine "Dersleri" yazınız. (replace)

var karakterSayisi = kursAdi.Length;
Console.WriteLine("karakter sayısı: " + karakterSayisi);

var kucuk = kursAdi.ToLower();
Console.WriteLine("küçük harf: " + kucuk);

var start = kursAdi.StartsWith(".");
Console.WriteLine("string . ile başlıyor: " + start);

var konum = kursAdi.IndexOf("C#");
Console.WriteLine("C# konumu: " + konum);

var varMi = kursAdi.Contains("C#");
Console.WriteLine("C# içeriyor mu: " + varMi);

var change = kursAdi.Replace("Dili", "Dersleri");   // "Dili" kelimesini bulup "Dersleri" ile değiştirir.
Console.WriteLine("değiştirilmiş: " + change);
```

**Çözümde kullanılan metotlar:** `Length`, `ToLower`, `StartsWith`, `IndexOf`, `Contains`, `Replace`.