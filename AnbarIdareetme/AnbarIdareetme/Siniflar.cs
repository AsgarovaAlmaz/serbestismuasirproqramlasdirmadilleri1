using System;
using System.ComponentModel;

namespace AnbarIdareetme
{
    public class Mehsul
    {
        [DisplayName("Kod")]
        public string Kod { get; set; }
        [DisplayName("Məhsul")]
        public string Ad { get; set; }
        [DisplayName("Kateqoriya")]
        public string Kateqoriya { get; set; }
        [DisplayName("Miqdar")]
        public int Miqdar { get; set; }
        [DisplayName("Vahid")]
        public string Vahid { get; set; }
        [DisplayName("Alış (AZN)")]
        public decimal AlisQiymeti { get; set; }
        [DisplayName("Satış (AZN)")]
        public decimal SatisQiymeti { get; set; }
        [DisplayName("Dəyər (AZN)")]
        public decimal Deyer
        {
            get { return Miqdar * AlisQiymeti; }
        }
        [DisplayName("Vəziyyət")]
        public string Veziyyet
        {
            get
            {
                if (Miqdar <= 0) return "Bitib";
                if (Miqdar <= Minimum) return "Az qalıb";
                return "Normal";
            }
        }
        [DisplayName("Rəf")]
        public string Yer { get; set; }
        [Browsable(false)]
        public int Minimum { get; set; }
        [Browsable(false)]
        public string Techizatci { get; set; }
        [Browsable(false)]
        public string Qeyd { get; set; }
        [Browsable(false)]
        public string Gorunus
        {
            get { return Ad + " (" + Kod + ")"; }
        }
    }

    public class Hereket
    {
        [DisplayName("Tarix")]
        public DateTime Tarix { get; set; }
        [DisplayName("Məhsul")]
        public string MehsulAd { get; set; }
        [DisplayName("Növ")]
        public string Novu { get; set; }
        [DisplayName("Miqdar")]
        public int Miqdar { get; set; }
        [DisplayName("Qiymət (AZN)")]
        public decimal Qiymet { get; set; }
        [DisplayName("Məbləğ (AZN)")]
        public decimal Mebleg { get; set; }
        [DisplayName("Qalıq")]
        public int Qaliq { get; set; }
        [DisplayName("Qeyd")]
        public string Qeyd { get; set; }
    }
}
