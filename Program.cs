using GameOfLife;
using System.Diagnostics;
using System.IO;
using System.Windows;

internal class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var totalTime = Stopwatch.StartNew();
        bool showGui = !args.Contains("--no-gui");
        int threadCount = IntArgument(args, "--threads", 4);
        int batchSize = IntArgument(args, "--batch", 10000);
        int iterationCount = IntArgument(args, "--iterations", 1000);

        // Mapa z pliku: jedna linia = jeden wiersz planszy, 'X' = zywa komorka
        // random-noise-1000.txt: losowy szum, ~30% zywych komorek (do pomiarow)
        // gosper-guns-1000.txt: dwa dziala Gospera + dwa acorny i R-pentomino, powielone 5x5
        var seedLines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Seeds", "random-noise-1000.txt"));
        int rowCount = seedLines.Length;
        int columnCount = seedLines.Max(line => line.Length);
        var seed = AliveCellPositionsOfSeed(seedLines);
        // Liczenie = same generacje; calosc = od startu programu (wczytanie mapy, budowa planszy, wyswietlanie) do konca gry
        string Summary(TimeSpan calculationTime) =>
            $"watki: {threadCount}, batch: {batchSize}, generacje: {iterationCount}, " +
            $"liczenie: {calculationTime.TotalMilliseconds:F0} ms, calosc: {totalTime.Elapsed.TotalMilliseconds:F0} ms";

        if (!showGui)
        {
            var headlessGame = new Game(rowCount, columnCount, seed, new NullRenderer(), threadCount, batchSize);
            Console.WriteLine(Summary(headlessGame.Run(iterationCount)));
            return;
        }

        var window = new MainWindow();
        var renderer = new Renderer(window.Board, rowCount, columnCount, 1);
        var game = new Game(rowCount, columnCount, seed, renderer, threadCount, batchSize);

        // Gra liczy sie w tle, a okno WPF zostaje responsywne na swoim watku
        window.Loaded += (_, _) => Task.Run(() =>
        {
            string summary = Summary(game.Run(iterationCount));
            Console.WriteLine(summary);
            window.Dispatcher.Invoke(() => window.Title = $"Game of Life - {summary}");
        });
        new Application().Run(window);
    }

    private static int IntArgument(string[] args, string name, int defaultValue)
    {
        int index = Array.IndexOf(args, name);
        return index >= 0 && index + 1 < args.Length ? int.Parse(args[index + 1]) : defaultValue;
    }

    private static IEnumerable<CellPosition> AliveCellPositionsOfSeed(string[] lines)
    {
        const char aliveMarker = 'X';
        int row = 0;
        foreach (var line in lines)
        {
            int column = line.IndexOf(aliveMarker);
            while (column != -1)
            {
                yield return new CellPosition(row, column);
                column = line.IndexOf(aliveMarker, column + 1);
            }
            row++;
        }
    }
}
