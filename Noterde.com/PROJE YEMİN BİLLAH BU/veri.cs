using PROJE_YEMİN_BİLLAH_BU;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PROJE_YEMİN_BİLLAH_BU.Class1;

namespace PROJE_YEMİN_BİLLAH_BU
{


    public static class Veri
    {
        public static List<Kullanici> Kullanicilar = new List<Kullanici>();
        public static List<Ilan> Ilanlar = new List<Ilan>();
    }
   
}


public class Ilan
{
    public string Baslik { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string ResimYolu { get; set; } = string.Empty;
    public decimal Fiyat { get; set; }
    public string Marka { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Yil { get; set; }
    public Kullanici Sahip { get; set; } = new Kullanici();
}
    


