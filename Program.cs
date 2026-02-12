using System.Text;
using ACBligaCLI;

internal class Program
{
    private static void Main(string[] args)
    {
        const string SrcPath = "C:..\\..\\..\\Source\\eredmenyek.csv";

        List<kosar> meccsek = [];

        using StreamReader sr = new(SrcPath, Encoding.UTF8);
        _ = sr.ReadLine();
        while (!sr.EndOfStream)
        {
            string[] r = sr.ReadLine()!.Split(';');
            meccsek.Add(new(
                hazai: r[0],
                idegen: r[1],
                hazaiPont: r[2],
                idegenPont: r[3],
                helyszin: r[4],
                idopont: DateTime.Parse(r[5])));
        }

        //Adatkiírás
        //foreach (kosar o in meccsek) Console.WriteLine(o);

        //3.feladat
        var f31 = meccsek.Count(m => m.hazai == "Real Madrid"); //hazai
        var f32 = meccsek.Count(m => m.idegen == "Real Madrid"); //idegen
        Console.WriteLine($"3.feladat: Real Madrid: Hazai: {f31}, Idegen: {f32}");

        //4.feladat
        var f4 = meccsek.Where(m => m.hazaiPont == m.idegenPont).Count();
        Console.WriteLine($"4.feladat: Volt döntetlen? { (f4 == 0 ? "nem" : "igen")} ");

        //5.feladat
        var f5 = meccsek.Where(m => 
        m.hazai.Contains("Barcelona"))
        .Select(m => m.hazai)
        .FirstOrDefault();
        Console.WriteLine($"5.feladat: barcelonai csapat neve: {f5}");

        //6.feladat
        Console.WriteLine("6.feladat:");

        DateTime date = new(2004, 11, 21);

        var f6 = meccsek.Where(m => m.idopont == date);
        foreach (var m in f6)
        {
            Console.WriteLine(m.ToString());
        }

        //7.feladat - stadiont keresünk 20-nál több megjelenéssel
        Console.WriteLine("7.feladat:");
        var f7 = meccsek
            .GroupBy(m => m.helyszin)
            .Where(g => g.Count() > 20);

        foreach (var s in f7)
        {
            Console.WriteLine($"\t {s.Key} : {s.Count()}");
        }
        









    }
}