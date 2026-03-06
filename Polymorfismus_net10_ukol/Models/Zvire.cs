namespace Polymorfismus_net10_ukol.Models
{
    public abstract class Zvire //Z abstraktní třídy nemůžeme vytvářet instanci
    {
        public string Jmeno { get; set; } = "";    //Vytvoření vlastnosti Jmeno
        public abstract string VydejZvuk();   //Abstraktní metoda - potomci ji musejí přepsat
        public string VydejZvuk(int pocetOpakovani) //Přetížená metoda - využívá parametr
        {
            string zvuk = VydejZvuk(); //Získáme základní zvuk
            string vysledek = "";

            for (int i = 0; i < pocetOpakovani; i++)    //Zvuk zopakujeme tolikrát, kolik je v parametru
            {
                vysledek += zvuk + " ";
            }

            return vysledek.Trim(); //Vrátíme řetězec, .Trim() odstraní mezery na začátku a na konci textu
        }
    }
}
