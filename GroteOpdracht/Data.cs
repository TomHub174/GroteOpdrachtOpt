using System.Globalization;

class Data
{
    public const int Stort = 287; // id van Maarheeze
    public const double StortTijd = 1800; // 30 min in sec
    public const double MaxDag = 43200; // 12 uur in sec
    public const int MaxVolume = 100000;  // zodat je niet elke order x 0,2 hoeft te doen, ongeperst afval

    public readonly int N, L; // order, locaties
    public readonly int[] OrderId, Freq, Volume, Locatie;
    public readonly double[] Lediging; // sec per bezoek
    readonly int[] rijtijd; // sec, alle rijtijden

    public int Rijtijd(int van, int naar) => rijtijd[van*L + naar]; //zoek rijtijd op

    public Data (string map)
    {
        var inv = CultureInfo.InvariantCulture; // zorgt ervoor dat . een , wordt 
        var regels = File.ReadLines(Path.Combine (map,"OrderBestanden.txt"))
            .Skip(1).Where(r => r.Trim() != "").Select(r => r.Split(';')).ToArray(); 

        N = regels.Length;
        OrderId = new int[N]; Freq = new int[N]; Volume = new int[N]; Locatie = new int[N];
        Lediging = new double[N];


        for (int i = 0; i < N; i++)
        {
            var k = regels[i];

            OrderId[i] = int.Parse(k[0]);
            Freq[i] = k[2].Trim()[0] - '0';         // spaties, eerste getal, maakt getal
            Volume[i] = int.Parse(k[3]) * int.Parse(k[4]); // containers * liters
            Lediging[i] = double.Parse(k[5], inv) * 60;// min naar sec
            Locatie[i] = int.Parse(k[6]);
        }

        L = Locatie.Max() + 1;

        rijtijd = new int[L * L]; // voor elke rit van loc naar loc een eigen plek
        
        int gelezen = 0;

        foreach (var r in File.ReadLines(Path.Combine(map, "Afstanden.txt")).Skip(1))
        {
            var k = r.Split(';');

            if (k.Length < 4) continue;
            
            rijtijd[int.Parse(k[0]) * L + int.Parse(k[1])] = int.Parse(k[3]); // plek van rijtijd 
            gelezen++;
        }

        if (gelezen != L * L) throw new Exception($"Afstanden onvolledig: {gelezen} van {L * L}");
    }

    public int Index(int orderNummer) => Array.IndexOf(OrderId, orderNummer);


}