using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppTEST
{
    
        
        public static class Admin
        {
            private static string putanja = "kandidati.txt";

            public static void SpremiKandidata(string zapis)
            {
                using (StreamWriter sw = new StreamWriter(putanja, true))
                {
                    sw.WriteLine(zapis);
                }
            }

            public static List<Candidate> UcitajSve()
            {
                List<Candidate> lista = new List<Candidate>();
                if (!File.Exists(putanja)) return lista;

                using (StreamReader sr = new StreamReader(putanja))
                {
                    string linija;
                    while ((linija = sr.ReadLine()) != null)
                    {
                        string[] p = linija.Split('|');
                        lista.Add(new Candidate
                        {
                            Ime = p[0],
                            Prezime = p[1],
                            Email = p[2],
                            DatumPrijave = p[3],
                            Pozicija = p[4],
                            Iskustvo = int.Parse(p[5]),
                            Pozvan = bool.Parse(p[6])
                        });
                    }
                }
                return lista;
            }

            public static List<string> Pretrazi(string upit)
            {
                List<string> rezultati = new List<string>();
                if (!File.Exists(putanja)) return rezultati;

                using (StreamReader sr = new StreamReader(putanja))
                {
                    string linija;
                    while ((linija = sr.ReadLine()) != null)
                    {
                        if (linija.ToLower().Contains(upit.ToLower()))
                        {
                            rezultati.Add(linija);
                        }
                    }
                }
                return rezultati;
            }

            public static List<string> DajStatistikuPoPoziciji()
            {
                List<Candidate> svi = UcitajSve();
                List<string> unikatnePozicije = new List<string>();
                List<string> statistika = new List<string>();

                foreach (var c in svi)
                {
                    if (!unikatnePozicije.Contains(c.Pozicija))
                    {
                        unikatnePozicije.Add(c.Pozicija);
                    }
                }

                foreach (string poz in unikatnePozicije)
                {
                    int brojac = 0;
                    foreach (var c in svi)
                    {
                        if (c.Pozicija == poz) brojac++;
                    }
                    statistika.Add($"{poz}: {brojac}");
                }
                return statistika;
            }

        internal static List<string> GetCountByPosition()
        {
            throw new NotImplementedException();
        }
    }
    }



