using System;
using System.Collections;

namespace Proje3
{
    // Non-generik Yigin (Stack yerine)
    public class Yigin : IEnumerable
    {
        private object[] dizi = new object[4];
        private int elemanSayisi;

        public int ElemanSayisi { get { return elemanSayisi; } }

        public void Doldur(object eleman)
        {
            if (elemanSayisi == dizi.Length)
            {
                object[] yeni = new object[dizi.Length * 2];
                for (int i = 0; i < elemanSayisi; i++) yeni[i] = dizi[i];
                dizi = yeni;
            }
            dizi[elemanSayisi++] = eleman;
        }

        public object Cek()
        {
            if (elemanSayisi == 0) throw new InvalidOperationException("Yigin bos.");
            object e = dizi[--elemanSayisi];
            dizi[elemanSayisi] = null;
            return e;
        }

        public object Bak()
        {
            if (elemanSayisi == 0) throw new InvalidOperationException("Yigin bos.");
            return dizi[elemanSayisi - 1];
        }

        public void Temizle()
        {
            dizi = new object[4]; elemanSayisi = 0;
        }

        // Tepeden tabana (Stack.ToArray ile ayni sira)
        public object[] Diziye()
        {
            object[] r = new object[elemanSayisi];
            for (int i = 0; i < elemanSayisi; i++) r[i] = dizi[elemanSayisi - 1 - i];
            return r;
        }

        public IEnumerator GetEnumerator() { return new YiginNumerator(this); }

        private class YiginNumerator : IEnumerator
        {
            private readonly Yigin y;
            private int konum = -1;
            public YiginNumerator(Yigin yigin) { y = yigin; }
            public object Current
            {
                get
                {
                    if (konum < 0 || konum >= y.elemanSayisi) throw new InvalidOperationException();
                    return y.dizi[y.elemanSayisi - 1 - konum];
                }
            }
            public bool MoveNext() { konum++; return konum < y.elemanSayisi; }
            public void Reset() { konum = -1; }
        }
    }

    class Program
    {
        static void Main()
        {
            Yigin y = new Yigin();
            for (int i = 1; i <= 5; i++) y.Doldur(i);
            Console.WriteLine("ElemanSayisi: " + y.ElemanSayisi + ", Bak: " + y.Bak());
            Console.WriteLine("Cek: " + y.Cek());
            Console.WriteLine("Cek: " + y.Cek());
            Console.Write("Numerator: ");
            foreach (object o in y) Console.Write(o + " ");
            Console.WriteLine();
            Console.WriteLine("Diziye: " + string.Join(",", y.Diziye()));
            y.Temizle();
            Console.WriteLine("Temizle sonrasi ElemanSayisi: " + y.ElemanSayisi);
        }
    }
}
