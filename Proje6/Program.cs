using System;
using System.Collections;
using System.Collections.Generic;

namespace Proje6
{
    // Generik Liste<T> (List<T> yerine)
    public class Liste<T> : IEnumerable<T>
    {
        private T[] dizi;
        private int elemanSayisi;

        public int ElemanSayisi { get { return elemanSayisi; } }

        public Liste() : this(4) { }

        public Liste(int kapasite)
        {
            if (kapasite < 1) kapasite = 4;
            dizi = new T[kapasite];
        }

        private void KapasiteKontrol()
        {
            if (elemanSayisi == dizi.Length)
            {
                T[] yeni = new T[dizi.Length * 2];
                for (int i = 0; i < elemanSayisi; i++) yeni[i] = dizi[i];
                dizi = yeni;
            }
        }

        // Ekle(T) -> Add yerine
        public void Ekle(T eleman)
        {
            KapasiteKontrol();
            dizi[elemanSayisi++] = eleman;
        }

        // Ekle(int, T) -> Insert yerine
        public void Ekle(int index, T eleman)
        {
            if (index < 0 || index > elemanSayisi) throw new ArgumentOutOfRangeException("index");
            KapasiteKontrol();
            for (int i = elemanSayisi; i > index; i--) dizi[i] = dizi[i - 1];
            dizi[index] = eleman;
            elemanSayisi++;
        }

        // Sil(int) -> RemoveAt yerine
        public void Sil(int index)
        {
            if (index < 0 || index >= elemanSayisi) throw new ArgumentOutOfRangeException("index");
            for (int i = index; i < elemanSayisi - 1; i++) dizi[i] = dizi[i + 1];
            dizi[--elemanSayisi] = default(T);
        }

        // Sil(T) -> Remove yerine
        public bool Sil(T eleman)
        {
            int index = Bul(eleman);
            if (index < 0) return false;
            Sil(index);
            return true;
        }

        public bool VarMi(T eleman) { return Bul(eleman) >= 0; }

        public int Bul(T eleman)
        {
            EqualityComparer<T> k = EqualityComparer<T>.Default;
            for (int i = 0; i < elemanSayisi; i++)
                if (k.Equals(dizi[i], eleman)) return i;
            return -1;
        }

        public void Temizle()
        {
            for (int i = 0; i < elemanSayisi; i++) dizi[i] = default(T);
            elemanSayisi = 0;
        }

        // Ekleme siralamasi (Insertion Sort)
        public void Sirala()
        {
            Comparer<T> k = Comparer<T>.Default;
            for (int i = 1; i < elemanSayisi; i++)
            {
                T anahtar = dizi[i];
                int j = i - 1;
                while (j >= 0 && k.Compare(dizi[j], anahtar) > 0) { dizi[j + 1] = dizi[j]; j--; }
                dizi[j + 1] = anahtar;
            }
        }

        public void TerCevir()
        {
            for (int i = 0, j = elemanSayisi - 1; i < j; i++, j--)
            {
                T t = dizi[i]; dizi[i] = dizi[j]; dizi[j] = t;
            }
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= elemanSayisi) throw new ArgumentOutOfRangeException("index");
                return dizi[index];
            }
            set
            {
                if (index < 0 || index >= elemanSayisi) throw new ArgumentOutOfRangeException("index");
                dizi[index] = value;
            }
        }

        public IEnumerator<T> GetEnumerator() { return new ListeNumerator(this); }
        IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }

        private class ListeNumerator : IEnumerator<T>
        {
            private readonly Liste<T> liste;
            private int konum = -1;
            public ListeNumerator(Liste<T> l) { liste = l; }
            public T Current
            {
                get
                {
                    if (konum < 0 || konum >= liste.elemanSayisi) throw new InvalidOperationException();
                    return liste.dizi[konum];
                }
            }
            object IEnumerator.Current { get { return Current; } }
            public bool MoveNext() { konum++; return konum < liste.elemanSayisi; }
            public void Reset() { konum = -1; }
            public void Dispose() { }
        }
    }

    class Program
    {
        static void Yazdir<T>(string baslik, Liste<T> l)
        {
            Console.WriteLine(baslik + ": " + string.Join(" ", l) + " (ElemanSayisi=" + l.ElemanSayisi + ")");
        }

        static void Main()
        {
            Liste<int> l = new Liste<int>();
            l.Ekle(5); l.Ekle(2); l.Ekle(9); l.Ekle(1);
            Yazdir("Ekle", l);
            l.Ekle(1, 7); Yazdir("Ekle(1,7)", l);
            l.Sil(0); Yazdir("Sil(index 0)", l);
            l.Sil(9); Yazdir("Sil(9)", l);   // T=int oldugundan Sil(T) secilir
            Console.WriteLine("VarMi(7): " + l.VarMi(7) + ", Bul(1): " + l.Bul(1));
            l.Sirala(); Yazdir("Sirala", l);
            l.TerCevir(); Yazdir("TerCevir", l);
            l[0] = 100; Console.WriteLine("l[0] = " + l[0]);
            l.Temizle(); Yazdir("Temizle", l);

            Liste<string> s = new Liste<string>();
            s.Ekle("c"); s.Ekle("a"); s.Ekle("b"); s.Sirala();
            Yazdir("Liste<string> Sirala", s);
        }
    }
}
