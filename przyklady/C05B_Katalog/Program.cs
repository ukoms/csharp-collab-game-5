using System.Collections.Generic;

Katalog katalog = new Katalog();
Console.WriteLine(katalog.Znajdz("atlas") == null);
Console.WriteLine(katalog.Dodaj(new Ksiazka("atlas", "Atlas swiata")));
Console.WriteLine(katalog.Dodaj(new Ksiazka("atlas", "Inna nazwa")));
Ksiazka? znaleziona = katalog.Znajdz("atlas");
if (znaleziona != null)
{
    Console.WriteLine(znaleziona.Tytul);
}
Console.WriteLine(katalog.Znajdz("brak") == null);
Console.WriteLine(katalog.Znajdz(null) == null);
Console.WriteLine(katalog.Liczba);

public class Ksiazka
{
    public string Id { get; }
    public string Tytul { get; }
    public Ksiazka(string id, string tytul)
    {
        Id = id;
        Tytul = tytul;
    }
}

public class Katalog
{
    private List<Ksiazka> _ksiazki = new List<Ksiazka>();
    public int Liczba { get { return _ksiazki.Count; } }

    public Ksiazka? Znajdz(string? id)
    {
        foreach (Ksiazka ksiazka in _ksiazki)
        {
            if (ksiazka.Id == id)
            {
                return ksiazka;
            }
        }
        return null;
    }

    public bool Dodaj(Ksiazka ksiazka)
    {
        if (string.IsNullOrWhiteSpace(ksiazka.Id) || Znajdz(ksiazka.Id) != null)
        {
            return false;
        }
        _ksiazki.Add(ksiazka);
        return true;
    }
}
