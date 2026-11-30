NDP2 - Nesneye Dayali Programlama 2 Odevi
GitHub Linki: https://github.com/Hikmet07/NDP2

Aciklamalar
Tum projeler C# (.NET 10 konsol uygulamasi) ile yazilmistir. Hazir koleksiyon siniflari kullanilmamis, tum yapilar dizi uzerinden sifirdan yazilmistir.
Her klasorde bir Program.cs (sinif + Main icinde ornek kullanim) ve .csproj vardir. Calistirma: dotnet run --project Proje1

Proje1 - DiziListe (non-generik, ArrayList yerine): ElemanSayisi; SonaEkle, ArayaEkle, Sil(int)/Sil(object), VarMi, Bul, Temizle, Sirala (kabarcik), TerCevir, endeksleyici, IEnumerator numeratoru.
Proje2 - Kuyruk (Queue yerine): dairesel dizi; ElemanSayisi; KuyrugaGir, KuyruktanCik, Bak, Temizle, Diziye, numerator.
Proje3 - Yigin (Stack yerine): ElemanSayisi; Doldur, Cek, Bak, Temizle, Diziye, numerator (tepeden tabana).
Proje4 - HashTablo (Hashtable yerine): zincirleme (separate chaining), otomatik buyume; ElemanSayisi, Anahtarlar, Degerler; Ekle, Sil, HashUret, Temizle, numerator (DictionaryEntry).
Proje5 - SiraliListe (SortedList yerine): anahtarlar sirali dizide tutulur, ikili arama; ElemanSayisi, Anahtarlar, Degerler; Ekle, Sil(anahtar)/Sil(index), HashUret, Temizle, numerator.
Proje6 - Liste<T> (generik, List<T> yerine): ElemanSayisi; Ekle(T)/Ekle(index,T), Sil(index)/Sil(T), VarMi, Bul, Temizle, Sirala (eklemeli siralama), TerCevir, endeksleyici, IEnumerator<T> numeratoru.
