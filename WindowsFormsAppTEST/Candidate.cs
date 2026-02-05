using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppTEST
{
    public class Candidate
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Email { get; set; }
        public string DatumPrijave { get; set; }
        public string Pozicija { get; set; }
        public int Iskustvo { get; set; }
        public bool Pozvan { get; set; }

        public override string ToString()
        {
            return $"{Ime}|{Prezime}|{Email}|{DatumPrijave}|{Pozicija}|{Iskustvo}|{Pozvan}";
        }
    }
}
