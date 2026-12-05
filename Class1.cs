using System;
class Program
{
    static void Main()
    {
        Salon salon = new Salon();
        while (true)
        {
            Console.WriteLine("\n1 - Dodaj samochod");
            Console.WriteLine("2 - Pokaz samochody");
            Console.WriteLine("3 - Sprzedaj samochod");
            Console.WriteLine("0 - Wyjscie");
            Console.Write("Wybor: ");
            string wybor = Console.ReadLine();
            if (wybor == "0")
            {
                Environment.Exit(0);
            }
            else if (wybor == "1")
            {
                try
                {
                    Console.Write("Marka: ");
                    string marka = Console.ReadLine();

                    Console.Write("Model: ");
                    string model = Console.ReadLine();
                    Console.Write("Cena: ");
                    double cena = double.Parse(Console.ReadLine());

                    Samochod s = new Samochod(marka, model, cena);
                    salon.Dodaj(s);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Nie wpisano liczby spróbuj ponownie");
                }
            }
            else if (wybor == "2")
            {
                salon.Pokaz();
            }
            else if (wybor == "3")
            {
                salon.Pokaz();
                Console.Write("Ktory samochód sprzedac (podaj numer): ");
                int nr = int.Parse(Console.ReadLine());
                salon.Sprzedaj(nr);
            }
        }
    }
}