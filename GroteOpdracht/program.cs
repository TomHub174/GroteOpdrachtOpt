using GroteOpdracht;

var d = new Data(Path.Combine(AppContext.BaseDirectory, "../../../../Data"));


Test("1. Leeg", LeegPlan());

var plan = LeegPlan();
plan[0, 0].Add(R(122, 317, 325));
Test("2. Papieren test", plan);

plan = LeegPlan();
plan[0, 0].Add(R(18));
Test("3. Moet fout: patroon", plan);

plan = LeegPlan();
plan[0, 0].Add(R(122, 317));
plan[0, 0].Add(R(325));
Test("4. Twee routes op een dag", plan);

static List<Route>[,] LeegPlan()       // maak een lijst van 2 wagens x 5 dagen, met overal een lege lijst routes
{
    var p = new List<Route>[2, 5];
    for (int w = 0; w < 2; w++)
    for (int dag = 0; dag < 5; dag++)
        p[w, dag] = [];
    return p;
}

void Test(string naam, List<Route>[,] p) // berekent score voor resultaat
{
    var (score, fouten) = Score.Volledig(d, p); // pak beide resulatetn uit
    Console.WriteLine($"{naam}: {score / 60:F2} min, {(fouten.Count == 0 ? "geldig" : "ONGELDIG")}");
    foreach (var f in fouten) Console.WriteLine("   " + f);
}

Route R(params int[] nummers)
{
    var indexen = new List<int>();
    foreach (int nummer in nummers)
        indexen.Add(d.Index(nummer));   // ordernummer → index
    return new Route(indexen);
}