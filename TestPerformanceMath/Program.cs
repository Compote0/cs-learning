using System.Diagnostics;

Console.WriteLine("Calcul de performance.");
for (int run = 1; run <= 10; run++)
{
    Stopwatch sw = Stopwatch.StartNew();

    // On execute 50 millions de calculs.
    double sum = 1;
    // for (int i = 1; i < 50_000_000; i++)
    
    Parallel.For(
        fromInclusive: 1,
        toExclusive: 50_000_000,
        localInit: () => 0.0,
        body: (i, state, localSum) =>
        
        {
            // Sinus + cosinus
            sum += Math.Sin(i) + Math.Cos(i);
            // Racine carree
            sum += Math.Sqrt(i);
            // Exp + Log
            sum += Math.Exp(i % 10) + Math.Log(i+1);
            // Puissance
            sum += Math.Pow(i % 100, 3);
            // Multiplication
            sum *= 1.0000001;
        }

    sw.Stop();

    Console.WriteLine($"Run {run}/10 - Resultat final : {sum}");
    Console.WriteLine($"Run {run}/10 - Temps de calcul : {sw.ElapsedMilliseconds} ms");
}
