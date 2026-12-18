using GroteOpdracht;
using Plan = System.Collections.Generic.List<GroteOpdracht.Route>[,];

// TODO: zorg dat meer wijziging mogelijk worden: verwijderen & toevoegen, wisselen van dagen op basis van frequentie, wisselen tussen voertuigen, veranderen volgorden in route, etc.
struct Wijziging
{
    private Route _vanRoute;
    private Route _naarRoute;
    private int _orderIndex;
    
    public Wijziging(Route vanRoute, Route naarRoute, int orderIndex)
    {
        _vanRoute = vanRoute;
        _naarRoute = naarRoute;
        _orderIndex = orderIndex; // TODO: order is alleen gekozen voor vanRoute en wordt altijd toegevoegd aan het einde van de naarRoute
    }
    
    /// <returns>signed verlaging negatief als de wijziging slechter is anders positief</returns>
    public double VerlagingScore(Data d)
    {
        int target = d.Locatie[_orderIndex];
        
        int vorigeVan = _orderIndex == 0 
            ? Data.Stort 
            : d.Locatie[_vanRoute[_orderIndex - 1]];
        
        int volgendeVan = _orderIndex == _vanRoute.Count - 1 
            ? Data.Stort 
            : d.Locatie[_vanRoute[_orderIndex]];

        double verlaging = d.Rijtijd(vorigeVan, target) + d.Rijtijd(target, volgendeVan) - d.Rijtijd(vorigeVan, volgendeVan);

        // Altijd toegevoegd aan het einde van de route. 
        int vorigeNaar = d.Locatie[_naarRoute.Count - 1];
        int volgendeNaar = Data.Stort;
        
        verlaging -= d.Rijtijd(vorigeNaar, target) + d.Rijtijd(target, volgendeNaar) - d.Rijtijd(vorigeNaar, volgendeNaar);
            
        return verlaging;
    }
    
    /// <summary>
    /// Accepteert en voert de wijzigingen door, waardoor de routes worden gemuteerd.
    /// </summary>
    public void Accepteer()
    {
        // TODO: Remove O(n) and can only change add orders to the end of the route.
        var removed = _vanRoute[_orderIndex];
        _vanRoute.RemoveAt(_orderIndex);
        _naarRoute.Add(removed);
    }
}


class Optimalisatie
{
    private readonly Random _random = new();

    
    // TODO: de temperatuur moet nog worden veranderd (in de Zoek methode)
    private double _temperatuur;
    
    // TODO: Sla het beste gevonden plan apart op, want het huidig plan is niet altijd de beste vanwege kans op het accepteren van een slechtere score
    private Plan _huidigPlan;
    
    public Optimalisatie(double temperatuur = 500)
    {
        _temperatuur = temperatuur;
    }

    public Plan StartPlan(Data d)
    {
        // TODO: Create a starting plan
        throw new NotImplementedException();
    }
    
    public Plan Zoek(Data d, int iteraties = 200_000)
    {
        _huidigPlan = StartPlan(d);
        
        var (huidigeScore, fouten) = Score.Volledig(d, _huidigPlan); // TODO: doet niks met fouten?
        double besteScore = huidigeScore;
        
        for (int i = 0; i < iteraties; i++)
        {
            var wijziging = KiesWijziging(d);
            
            var verlagingScore = wijziging.VerlagingScore(d);
            
            // accepteer wijziging als deze beter is of met een bepaalde kans
            if (verlagingScore >= 0 || _random.NextDouble() < Math.Exp(verlagingScore / _temperatuur))
            {
                wijziging.Accepteer();
                
                huidigeScore -= verlagingScore;
                
                if (huidigeScore < besteScore) 
                    besteScore = huidigeScore;
            }
        }

        return _huidigPlan; // TODO: should be the beste plan.
    }
    
    private Wijziging KiesWijziging(Data d)
    {
        const int wagens = 2;
        const int dagen = 5;
        
        int wagen = _random.Next(wagens);
        int dag = _random.Next(dagen);

        var routes = _huidigPlan[wagen, dag];

        var (vanRoute, naarRoute) = _random.PickTwo(routes);
        var orderIndex = _random.Next(vanRoute.Count);
        
        return new Wijziging(vanRoute, naarRoute, orderIndex);
    }
}

public static class RandomExtensions
{
    public static (T, T) PickTwo<T>(this Random random, List<T> items)
    {   
        int first = random.Next(items.Count); 
        int second = random.Next(items.Count);
        
        if (second >= first)
            second++;

        return (items[first], items[second]);
    }
}