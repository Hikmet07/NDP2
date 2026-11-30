using System;
using System.Collections;

namespace Proje2
{
    // Non-generik Kuyruk (Queue yerine) - dairesel dizi
    public class Kuyruk : IEnumerable
    {
        private object[] dizi = new object[4];
        private int bas, elemanSayisi;

        public int ElemanSayisi { get { return elemanSayisi; } }

        public void KuyrugaGir(object eleman)
        {
            if (elemanSayisi == dizi.Length)
            {
                object[] yeni = new object[dizi.Length * 2];
                for (int i = 0; i < elemanSayisi; i++) yeni[i] = dizi[(bas + i) % dizi.Length];
                dizi = yeni; bas = 0;
            }
            dizi[(bas + elemanSayisi) % dizi.Length] = eleman;
            elemanSayisi++;
        }

        public object KuyruktanCik()
        {
            if (elemanSayisi == 0) throw new InvalidOperationException("Kuyruk bos.");
            object e = dizi[bas];
            dizi[bas] = null;
            bas = (bas + 1) % dizi.Length;
            elemanSayisi--;
            return e;
        }

        public object Bak()
        {
            if (elemanSayisi == 0) throw new InvalidOperationException("Kuyruk bos.");
            return dizi[bas];
        }

        public void Temizle()
        {
            dizi = new object[4]; bas = 0; elemanSayisi = 0;
        }

        public object[] Diziye()
        {
            object[] r = new object[elemanSayisi];
            for (int i = 0; i < elemanSayisi; i++) r[i] = dizi[(bas + i) % dizi.Length];
            return r;
        }

        public IEnumerator GetEnumerator() { return new KuyrukNumerator(this); }

        private class KuyrukNumerator : IEnumerator
        {
            private readonly Kuyruk k;
            private int konum = -1;
            public KuyrukNumerator(Kuyruk kuyruk) { k = kuyruk; }
            public object Current
            {
                get
                {
                    if (konum < 0 || konum >= k.elemanSayisi) throw new InvalidOperationException();
                    return k.dizi[(k.bas + konum) % k.dizi.Length];
                }
            }
            public bool MoveNext() { konum++; return konum < k.elemanSayisi; }
            public void Reset() { konum = -1; }
        }
    }

    class Program
    {
        static void Main()
        {
            Kuyruk k = new Kuyruk();
            for (int i = 1; i <= 6; i++) k.KuyrugaGir(i * 10);
            Console.WriteLine("ElemanSayisi: " + k.ElemanSayisi + ", Bak: " + k.Bak());
            Console.WriteLine("KuyruktanCik: " + k.KuyruktanCik());
            Console.WriteLine("KuyruktanCik: " + k.KuyruktanCik());
            k.KuyrugaGir(70);
            Console.Write("Numerator: ");
            foreach (object o in k) Console.Write(o + " ");
            Console.WriteLine();
            Console.WriteLine("Diziye: " + string.Join(",", k.Diziye()));
            k.Temizle();
            Console.WriteLine("Temizle sonrasi ElemanSayisi: " + k.ElemanSayisi);
        }
    }
}
