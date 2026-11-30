using System;
using System.Collections;

namespace Proje1
{
    // Non-generik DiziListe (ArrayList yerine)
    public class DiziListe : IEnumerable
    {
        private object[] dizi;
        private int elemanSayisi;

        public int ElemanSayisi { get { return elemanSayisi; } }

        public DiziListe() : this(4) { }

        public DiziListe(int kapasite)
        {
            if (kapasite < 1) kapasite = 4;
            dizi = new object[kapasite];
        }

        private void KapasiteKontrol()
        {
            if (elemanSayisi == dizi.Length)
            {
                object[] yeni = new object[dizi.Length * 2];
                for (int i = 0; i < elemanSayisi; i++) yeni[i] = dizi[i];
                dizi = yeni;
            }
        }

        public void SonaEkle(object eleman)
        {
            KapasiteKontrol();
            dizi[elemanSayisi++] = eleman;
        }

        public void ArayaEkle(int index, object eleman)
        {
            if (index < 0 || index > elemanSayisi) throw new ArgumentOutOfRangeException("index");
            KapasiteKontrol();
            for (int i = elemanSayisi; i > index; i--) dizi[i] = dizi[i - 1];
            dizi[index] = eleman;
            elemanSayisi++;
        }

        // Sil(int index) -> RemoveAt yerine
        public void Sil(int index)
        {
            if (index < 0 || index >= elemanSayisi) throw new ArgumentOutOfRangeException("index");
            for (int i = index; i < elemanSayisi - 1; i++) dizi[i] = dizi[i + 1];
            dizi[--elemanSayisi] = null;
        }

        // Sil(object eleman) -> Remove yerine
        public bool Sil(object eleman)
        {
            int index = Bul(eleman);
            if (index < 0) return false;
            Sil(index);
            return true;
        }

        public bool VarMi(object eleman) { return Bul(eleman) >= 0; }

        public int Bul(object eleman)
        {
            for (int i = 0; i < elemanSayisi; i++)
                if (Equals(dizi[i], eleman)) return i;
            return -1;
        }

        public void Temizle()
        {
            for (int i = 0; i < elemanSayisi; i++) dizi[i] = null;
            elemanSayisi = 0;
        }

        // Kabarcik (Bubble) siralama; elemanlar IComparable olmalidir
        public void Sirala()
        {
            for (int i = 0; i < elemanSayisi - 1; i++)
                for (int j = 0; j < elemanSayisi - 1 - i; j++)
                    if (((IComparable)dizi[j]).CompareTo(dizi[j + 1]) > 0)
                    {
                        object t = dizi[j]; dizi[j] = dizi[j + 1]; dizi[j + 1] = t;
                    }
        }

        public void TerCevir()
        {
            for (int i = 0, j = elemanSayisi - 1; i < j; i++, j--)
            {
                object t = dizi[i]; dizi[i] = dizi[j]; dizi[j] = t;
            }
        }

        // Endeksleyici
        public object this[int index]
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

        // Numerator
        public IEnumerator GetEnumerator() { return new DiziListeNumerator(this); }

        private class DiziListeNumerator : IEnumerator
        {
            private readonly DiziListe liste;
            private int konum = -1;
            public DiziListeNumerator(DiziListe l) { liste = l; }
            public object Current
            {
                get
                {
                    if (konum < 0 || konum >= liste.elemanSayisi) throw new InvalidOperationException();
                    return liste.dizi[konum];
                }
            }
            public bool MoveNext() { konum++; return konum < liste.elemanSayisi; }
            public void Reset() { konum = -1; }
        }
    }

    class Program
    {
        static void Yazdir(string baslik, DiziListe l)
        {
            Console.Write(baslik + ": ");
            foreach (object o in l) Console.Write(o + " ");
            Console.WriteLine("(ElemanSayisi=" + l.ElemanSayisi + ")");
        }

        static void Main()
        {
            DiziListe l = new DiziListe();
            l.SonaEkle(5); l.SonaEkle(2); l.SonaEkle(9); l.SonaEkle(1);
            Yazdir("SonaEkle", l);
            l.ArayaEkle(1, 7); Yazdir("ArayaEkle(1,7)", l);
            l.Sil(0); Yazdir("Sil(index 0)", l);
            l.Sil((object)9); Yazdir("Sil(9)", l);
            Console.WriteLine("VarMi(7): " + l.VarMi(7) + ", Bul(1): " + l.Bul(1));
            l.SonaEkle(3); l.Sirala(); Yazdir("Sirala", l);
            l.TerCevir(); Yazdir("TerCevir", l);
            l[0] = 100; Console.WriteLine("l[0] = " + l[0]);
            l.Temizle(); Yazdir("Temizle", l);
        }
    }
}
