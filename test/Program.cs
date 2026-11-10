using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test
{
    class Gatve
    {
        private string pav;
        private int ilgis;
        private int juostos;
        private int saligatviai;

        public Gatve()
        {

        }

        public Gatve(string pav, int ilgis, int juostos, int saligatviai)
        {
            this.pav = pav;
            this.ilgis = ilgis;
            this.juostos = juostos;
            this.saligatviai = saligatviai;
        }

        public string ImtiPav()
        {
            return pav;
        }

        public int ImtiIlgi()
        {
            return ilgis;
        }

        public int ImtiJuostas()
        {
            return juostos;
        }

        public int ImtiSaligatvius()
        {
            return saligatviai;
        }
    }
    internal class Program
    {
        const int Cn = 100;
        const string Failas = "Kaunas.txt";
        static void Main(string[] args)
        {
            Gatve[] G = new Gatve[Cn];
            int kiek = 0;
            int ilgiausiaGatve;

            Ivesti(Failas, G, out kiek);
            Spausdinti(G, kiek, "Gatvių sąrašas");

            ilgiausiaGatve = IlgiausiaGatve(G, kiek);
            Console.WriteLine("Ilgiausia gatve: {0} ir jos ilgis {1}", G[ilgiausiaGatve].ImtiPav(), G[ilgiausiaGatve].ImtiIlgi());

            int ss;
            Console.WriteLine("Iveskite šaligatvių skaičių (0-2): ");
            ss = int.Parse(Console.ReadLine());

            Gatve[] S = new Gatve[Cn];
            int kiekA;
            Formuoti(G, kiek, ss, S, out kiekA);
            Spausdinti(S, kiekA, "Atrinktų gatvių sąrašas");

            int juostSk;
            Console.WriteLine("Iveskite norima juostu skaičiu:");
            juostSk = int.Parse(Console.ReadLine());
            double vidIlgis = GatviuVidutinisIlgis(G, kiek, juostSk);
            Console.WriteLine("Išrinktų pagal nurodytų juostų, vidutinis gatvių ilgis: {0}", vidIlgis);


        }

        static void Ivesti(string fv, Gatve[] Gatves, out int kiek)
        {
            kiek = 0;
            string pav;
            int ilgis;
            int juostos;
            int saligatviai;

            using (StreamReader reader = new StreamReader(fv))
            {
                string line;
                line = reader.ReadLine();
                kiek = int.Parse(line);
                string[] parts;
                for(int i = 0; i<kiek; i++)
                {
                    line = reader.ReadLine();
                    parts = line.Split(';');
                    pav = parts[0];
                    ilgis = int.Parse(parts[1]);
                    juostos = int.Parse(parts[2]);
                    saligatviai = int.Parse(parts[3]);

                    Gatves[i] = new Gatve(pav, ilgis, juostos, saligatviai);
                }
            }
        }

        static void Spausdinti(Gatve[] Gatves, int kiek, string koment)
        {
            Console.WriteLine(koment);
            Console.WriteLine(new string('-', 59));
            Console.WriteLine("|  Pavadinimas  |  Ilgis (m)  |  Juostos  |  Šaligatviai  |");
            Console.WriteLine(new string('-', 59));
            for (int i = 0; i<kiek; i++)
            {
                Console.WriteLine("| {0, -13} | {1,11:d} | {2,9:d} | {3,13:d} |", Gatves[i].ImtiPav(), Gatves[i].ImtiIlgi(), Gatves[i].ImtiJuostas(), Gatves[i].ImtiSaligatvius());
            }
            Console.WriteLine(new string('-', 59));
        }

        static int IlgiausiaGatve(Gatve[] Gatves, int kiek)
        {
            int ilgiausia = Gatves[0].ImtiIlgi();
            int indeksas = 0;
            for (int i = 0; i<kiek; i++)
            {
                if (ilgiausia < Gatves[i].ImtiIlgi())
                {
                    indeksas = i-1;
                }
            }
            return indeksas;
        }

        static void Formuoti(Gatve[] Gatves, int kiek, int ss, Gatve[] GatvesA, out int kiekA)
        {

            kiekA = 0;
            for (int i = 0; i < kiek; i++)
            {
                if (ss == Gatves[i].ImtiSaligatvius())
                {
                    GatvesA[kiekA++] = Gatves[i];
                }
            }
        }

        static double GatviuVidutinisIlgis(Gatve[] Gatves, int kiek, int juostSk)
        {
            double vidIlgis=0;
            int vidKiek = 0;
            for (int i = 0; i < kiek; i++)
            {
                if (juostSk == Gatves[i].ImtiJuostas())
                {
                    vidIlgis = vidIlgis + Gatves[i].ImtiIlgi();
                    vidKiek++;
                }
            }
            vidIlgis = vidIlgis / vidKiek;
            if (vidIlgis == double.NaN)
                return vidIlgis = 0;
            else
            return vidIlgis;
        }

    }
}
