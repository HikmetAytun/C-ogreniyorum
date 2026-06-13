/*
    String Uygulamaları
*/

string kursAdi = ".NET 7 ile C# Programlama Dili";

// 1-Kaç karaktere sahiptir ?
// 2-Hepsini küçük harf yapınız.
// 3-"." ile mi başlamaktadır ? 
// 4-C# bilgisi hangi konumda bulunmaktadır ? 
// 5-String 'C#' bilgisini içeriyor mu ?
// 6-'Dili' kelimesi yerine 'Dersleri' yazınız. (replace)

var karakterSayisi = kursAdi.Length;
Console.WriteLine("Karakter sayısı: " + karakterSayisi);

var kucuk = kursAdi.ToLower();
Console.WriteLine(kucuk);

var start = kursAdi.StartsWith(".");
Console.WriteLine("string . ile başlıyor: " + start);

var konum = kursAdi.IndexOf("C#");
Console.WriteLine("konum: " + konum);

var varMi = kursAdi.Contains("C#");
Console.WriteLine("C# içeriyor mu: " + varMi);

var change = kursAdi.Replace("Dili", "Dersleri");   // "Dili" kelimesini bulup "Dersleri" ile değiştirir.
Console.WriteLine(change);