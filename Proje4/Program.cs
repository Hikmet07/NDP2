using System;
using System.Collections;

namespace Proje4
{
    // Non-generik HashTablo (Hashtable yerine) - zincirleme (separate chaining)
    public class HashTablo : IEnumerable
    {
        private class Dugum
        {
            public object Anahtar, Deger;
            public Dugum Sonraki;
        }

        private Dugum[] kovalar = new Dugum[8];
        private int elemanSayisi;

        public int ElemanSayisi { get { return elemanSayisi; } }

        public object[] Anahtarlar
        {
            get
            {
                object[] r = new object[elemanSayisi]; int n = 0;
                foreach (DictionaryEntry e in this) r[n++] = e.Key;
                return r;
            }
        }

        public object[] Degerler
        {
            get
            {
                object[] r = new object[elemanSayisi]; int n = 0;
                foreach (DictionaryEntry e in this) r[n++] = e.Value;
                return r;
            }
        }

        public int HashUret(object anahtar)
        {
            if (anahtar == null) throw new ArgumentNullException("anahtar");
            return (anahtar.GetHashCode() & 0x7FFFFFFF) % kovalar.Length;
        }

        private void Buyut()
        {
            Dugum[] eski = kovalar;
            kovalar = new Dugum[eski.Length * 2];
            foreach (Dugum d0 in eski)
                for (Dugum d = d0; d != null;)
                {
                    Dugum sonraki = d.Sonraki;
                    int i = HashUret(d.Anahtar);
                    d.Sonraki = kovalar[i];
                    kovalar[i] = d;
                    d = sonraki;
                }
        }

        public void Ekle(object anahtar, object deger)
        {
            int i = HashUret(anahtar);
            for (Dugum d = kovalar[i]; d != null; d = d.Sonraki)
                if (d.Anahtar.Equals(anahtar)) throw new ArgumentException("Anahtar zaten mevcut.");
            if (elemanSayisi >= kovalar.Length * 3 / 4) { Buyut(); i = HashUret(anahtar); }
            kovalar[i] = new Dugum { Anahtar = anahtar, Deger = deger, Sonraki = kovalar[i] };
            elemanSayisi++;
        }

        public bool Sil(object anahtar)
        {
            int i = HashUret(anahtar);
            Dugum onceki = null;
            for (Dugum d = kovalar[i]; d != null; onceki = d, d = d.Sonraki)
                if (d.Anahtar.Equals(anahtar))
                {
                    if (onceki == null) kovalar[i] = d.Sonraki; else onceki.Sonraki = d.Sonraki;
                    elemanSayisi--;
                    return true;
                }
            return false;
        }

        public bool AnahtarVarMi(object anahtar)
        {
            int i = HashUret(anahtar);
            for (Dugum d = kovalar[i]; d != null; d = d.Sonraki)
                if (d.Anahtar.Equals(anahtar)) return true;
            return false;
        }

        public object this[object anahtar]
        {
            get
            {
                int i = HashUret(anahtar);
                for (Dugum d = kovalar[i]; d != null; d = d.Sonraki)
                    if (d.Anahtar.Equals(anahtar)) return d.Deger;
                return null;
            }
            set
            {
                int i = HashUret(anahtar);
                for (Dugum d = kovalar[i]; d != null; d = d.Sonraki)
                    if (d.Anahtar.Equals(anahtar)) { d.Deger = value; return; }
                Ekle(anahtar, value);
            }
        }

        public void Temizle()
        {
            kovalar = new Dugum[8]; elemanSayisi = 0;
        }

        public IEnumerator GetEnumerator() { return new HashTabloNumerator(this); }

        private class HashTabloNumerator : IEnumerator
        {
            private readonly HashTablo h;
            private int kova = -1;
            private Dugum simdiki;
            public HashTabloNumerator(HashTablo tablo) { h = tablo; }
            public object Current
            {
                get
                {
                    if (simdiki == null) throw new InvalidOperationException();
                    return new DictionaryEntry(simdiki.Anahtar, simdiki.Deger);
                }
            }
            public bool MoveNext()
            {
                if (simdiki != null) simdiki = simdiki.Sonraki;
                while (simdiki == null)
                {
                    kova++;
                    if (kova >= h.kovalar.Length) return false;
                    simdiki = h.kovalar[kova];
                }
                return true;
            }
            public void Reset() { kova = -1; simdiki = null; }
        }
    }

    class Program
    {
        static void Main()
        {
            HashTablo h = new HashTablo();
            for (int i = 1; i <= 10; i++) h.Ekle("anahtar" + i, i * i);
            Console.WriteLine("ElemanSayisi: " + h.ElemanSayisi);
            Console.WriteLine("HashUret(\"anahtar1\"): " + h.HashUret("anahtar1"));
            Console.WriteLine("h[\"anahtar3\"] = " + h["anahtar3"]);
            Console.WriteLine("Sil(anahtar3): " + h.Sil("anahtar3") + ", ElemanSayisi: " + h.ElemanSayisi);
            Console.WriteLine("Anahtarlar: " + string.Join(",", h.Anahtarlar));
            Console.WriteLine("Degerler: " + string.Join(",", h.Degerler));
            foreach (DictionaryEntry e in h) Console.Write(e.Key + "=" + e.Value + " ");
            Console.WriteLine();
            h.Temizle();
            Console.WriteLine("Temizle sonrasi ElemanSayisi: " + h.ElemanSayisi);
        }
    }
}
