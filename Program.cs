using GameOfLife;
using System.Windows;

internal class Program
{
    [STAThread]
    public static void Main()
    {
        int rowCount = 200;
        int columnCount = 200;
        // 0 = wersja sekwencyjna, bez watkow roboczych i kolejki
        int threadCount = 4;
        int batchSize = 10;
        var window = new MainWindow();
        var renderer = new Renderer(window.Board, rowCount, columnCount, 4);
        // Dwa dziala Gospera strzelajace naprzeciw siebie + dwa acorny i R-pentomino (chaos na dlugo)
        string testSeed = @"
        .
        .........................X.................................................................................................X
        .......................X.X.................................................................................................X.X
        .............XX......XX............XX...........................................................................XX............XX......XX
        ............X...X....XX............XX...........................................................................XX............XX....X...X
        .XX........X.....X...XX.......................................................................................................XX...X.....X........XX
        .XX........X...X.XX....X.X.................................................................................................X.X....XX.X...X........XX
        ...........X.....X.......X.................................................................................................X.......X.....X
        ............X...X...................................................................................................................X...X
        .............XX.......................................................................................................................XX
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        ..........................X.........................................................................................X
        ............................X.........................................................................................X
        .........................XX..XXX...................................................................................XX..XXX
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        ...........................................................................XX
        ..........................................................................XX
        ...........................................................................X
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .
        .";
        var seed = AliveCellPositionsOfSeed(testSeed);
        var game = new Game(rowCount, columnCount, seed, renderer, threadCount, batchSize);

        // Gra liczy sie w tle, a okno WPF zostaje responsywne na swoim watku
        window.Loaded += (_, _) => Task.Run(() =>
        {
            var calculationTime = game.Run(iterationCount: 1000);
            window.Dispatcher.Invoke(() =>
                window.Title = $"Game of Life - watki: {threadCount}, batch: {batchSize}, liczenie: {calculationTime.TotalMilliseconds:F0} ms");
        });
        new Application().Run(window);
    }

    private static IEnumerable<CellPosition> AliveCellPositionsOfSeed(string seedString)
    {
        const char aliveMarker = 'X';
        var lines = seedString.Split('\n');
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
