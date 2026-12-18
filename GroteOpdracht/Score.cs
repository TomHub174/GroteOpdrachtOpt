using GroteOpdracht;

static class Score
{
    static readonly string[] Dagen = { "ma", "di", "wo", "do", "vr" };

    public static (double score, List<string> fouten) Volledig(Data d, List<Route>[,] plan) // fouten voor dubbele orer, route meer dan zoveel liter, dag duurt langer, etc
    {
        double tijd =0, straf = 0;
        var fouten = new List<string>();
        var bezocht = new int[d.N]; // welke dagen komen wij langs


        for (int wagen = 0; wagen < 2; wagen++) 
        for (int dag = 0; dag < 5; dag++)
            {
                double dagTijd = 0;

                foreach (var route in plan[wagen, dag]) // alle routes van dag
                {
                    if (route.Count == 0) continue;

                    int vorige = Data.Stort; // starten bij de sort (287)
                    int volume = 0; // lege wagen

                    foreach (int o in route)
                    {
                        dagTijd += d.Rijtijd(vorige, d.Locatie[o]) + d.Lediging[o];
                        volume += d.Volume[o];
                        vorige = d.Locatie[o];

                        if ((bezocht[o] & (1 << dag)) != 0)
                            fouten.Add($"Order {d.OrderId[o]} staat dubbel op {Dagen[dag]}");

                        bezocht[o] |= 1 << dag;   //vink aan

                    }

                    dagTijd += d.Rijtijd(vorige, Data.Stort) + Data.StortTijd;

                    if (volume > Data.MaxVolume) // als volume te groot is
                        fouten.Add($"Wagen {wagen + 1} {Dagen[dag]}: {volume} liter in een route");
                }

                if (dagTijd > Data.MaxDag) // voeg toe aan fouten als dagtijd te groot is
                    fouten.Add($"Wagen {wagen + 1} {Dagen[dag]}: {dagTijd / 60:F1} minuten");

                tijd += dagTijd;
            }
    
        for (int o = 0; o < d.N; o++)  // alle orders
        {
            if (PatroonGoed(d.Freq[o], bezocht[o])) continue;   // goed bediend: geen straf

            straf += 3 * d.Freq[o] * d.Lediging[o];  // 3x de totale ledigingstijd

            if (bezocht[o] != 0)     // wel geweest, maar op verkeerde dagen
                fouten.Add($"Order {d.OrderId[o]}: verkeerd ophaalpatroon");
        }

        return (tijd + straf, fouten);
    }

    static bool PatroonGoed(int freq, int dagen) => freq switch
    {
        2 => dagen == 0b01001 || dagen == 0b10010,   // ma-do of di-vr
        3 => dagen == 0b10101,   // ma-wo-vr
        _ => System.Numerics.BitOperations.PopCount((uint)dagen) == freq // 1 of 4: alleen het aantal dagen telt
    };
}