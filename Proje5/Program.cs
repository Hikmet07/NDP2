using System;
using System.Collections;

namespace Proje5
{
    // Non-generik SiraliListe (SortedList yerine): anahtarlar siralidir, ikili arama kullanilir
    public class SiraliListe : IEnumerable
    {
        private object[] anahtarlar = new object[4];
        private object[] degerler = new object[4];
        private int elemanSayisi;

        public int ElemanSayisi { get { return elemanSayisi; } }

        public object[] Anahtarlar
        {
            get
            {
                object[] r = new object[elemanSayisi];
                for (int i = 0; i < elemanSayisi; i++) r[i] = anahtarlar[i];
                return r;
            }
        }

        public object[] Degerler
        {
            get
            {
                object[] r = new object[elemanSayisi];
                for (int i = 0; i < elemanSayisi; i++) r[i] = degerler[i];
                return r;
            }
        }

        // Anahtarin hash kodu (HashUret)
        public int HashUret(object anahtar)
        {
            if (anahtar == null) throw new ArgumentNullException("anahtar");
            return anahtar.GetHashCode() & 0x7FFFFFFF;
        }

        // Bulunursa index, bulunamazsa eklenmesi gereken yerin tumleyeni (~index)
        private int IkiliAra(object anahtar)
        {
            if (anahtar == null) throw new ArgumentNullException("anahtar");
            int alt = 0, ust = elemanSayisi - 1;
            while (alt <= ust)
            {
                int orta = (alt + ust) / 2;
                int c = ((IComparable)anahtarlar[orta]).CompareTo(anahtar);
                if (c == 0) return orta;
                if (c < 0) alt = orta + 1; else ust = orta - 1;
            }
            return ~alt;
        }

        public void Ekle(object anahtar, object deger)
        {
            int i = IkiliAra(anahtar);
            if (i >= 0) throw new ArgumentException("Anahtar zaten mevcut.");
            i = ~i;
            if (elemanSayisi == anahtarlar.Length)
            {
                object[] ya = new object[elemanSayisi * 2], yd = new object[elemanSayisi * 2];
                for (int j = 0; j < elemanSayisi; j++) { ya[j] = anahtarlar[j]; yd[j] = degerler[j]; }
                anahtarlar = ya; degerler = yd;
            }
            for (int j = elemanSayisi; j > i; j--) { anahtarlar[j] = anahtarlar[j - 1]; degerler[j] = degerler[j - 1]; }
            anahtarlar[i] = anahtar; degerler[i] = deger;
            elemanSayisi++;
        }

        // Sil(object anahtar) -> Remove yerine
        public bool Sil(object anahtar)
        {
            int i = IkiliAra(anahtar);
            if (i < 0) return false;
            Sil(i);
            return true;
        }

        // Sil(int index) -> RemoveAt yerine
        public void Sil(int index)
        {
            if (index < 0 || index >= elemanSayisi) throw new ArgumentOutOfRangeException("index");
            for (int j = index; j < elemanSayisi - 1; j++) { anahtarlar[j] = anahtarlar[j + 1]; degerler[j] = degerler[j + 1]; }
            elemanSayisi--;
            anahtarlar[elemanSayisi] = null; degerler[elemanSayisi] = null;
        }

        public object this[object anahtar]
        {
            get { int i = IkiliAra(anahtar); return i >= 0 ? degerler[i] : null; }
            set
            {
                int i = IkiliAra(anahtar);
                if (i >= 0) degerler[i] = value; else Ekle(anahtar, value);
            }
        }

        public void Temizle()
        {
            anahtarlar = new object[4]; degerler = new object[4]; elemanSayisi = 0;
        }

        public IEnumerator GetEnumerator() { return new SiraliListeNumerator(this); }

        private class SiraliListeNumerator : IEnumerator
        {
            private readonly SiraliListe s;
            private int konum = -1;
            public SiraliListeNumerator(SiraliListe liste) { s = liste; }
            public object Current
            {
                get
                {
                    if (konum < 0 || konum >= s.elemanSayisi) throw new InvalidOperationException();
                    return new DictionaryEntry(s.anahtarlar[konum], s.degerler[konum]);
                }
            }
            public bool MoveNext() { konum++; return konum < s.elemanSayisi; }
            public void Reset() { konum = -1; }
        }
    }

    class Program
    {
        static void Main()
        {
            SiraliListe s = new SiraliListe();
            s.Ekle(30, "otuz"); s.Ekle(10, "on"); s.Ekle(20, "yirmi"); s.Ekle(5, "bes");
            Console.WriteLine("ElemanSayisi: " + s.ElemanSayisi);
            Console.WriteLine("Anahtarlar: " + string.Join(",", s.Anahtarlar));
            Console.WriteLine("Degerler: " + string.Join(",", s.Degerler));
            Console.WriteLine("HashUret(20): " + s.HashUret(20));
            Console.WriteLine("s[10] = " + s[10]);
            s.Sil(10); s.Sil(0);
            foreach (DictionaryEntry e in s) Console.Write(e.Key + "=" + e.Value + " ");
            Console.WriteLine();
            s.Temizle();
            Console.WriteLine("Temizle sonrasi ElemanSayisi: " + s.ElemanSayisi);
        }
    }
}
