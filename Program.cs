using System;
class Samochod
{
    public string Marka;
    public string Model;
    public double Cena;
    public Samochod(string marka, string model, double cena)
    {
        Marka = marka;
        Model = model;
        Cena = cena;
    }
    public void Wypisz()
    {
        Console.WriteLine(Marka + " " + Model + " - " + Cena + " zł");
    }
}
class Salon
{
    public List<Samochod> Samochody = new List<Samochod>();
    public void Dodaj(Samochod s)
    {
        Samochody.Add(s);
    }
    public void Pokaz()
    {
        if (Samochody.Count == 0)
        {
            Console.WriteLine("Brak samochodow.");
            return;
        }
        for (int i = 0; i < Samochody.Count; i++)
        {
            Console.Write((i + 1) + ". ");
            Samochody[i].Wypisz();
        }
    }
    public void Sprzedaj(int numer)
    {
        if (numer >= 1 && numer <= Samochody.Count)
        {
            Samochody.RemoveAt(numer - 1);
        }
    }
}