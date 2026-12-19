using System.Collections.Concurrent;
using System.Diagnostics;

namespace GameOfLife
{
    public class Game
    {
        private enum Phase { CalculateNextState, SwitchToNextState }

        // Jedno zadanie dla watku: paczka komorek i co z nimi zrobic
        private record Job(CellPosition[] Batch, Phase Phase);

        private readonly Grid _grid;
        private readonly IRenderer _renderer;
        // 0 = wszystko liczy watek gry, bez kolejki (wersja sekwencyjna do porownania)
        private readonly int _threadCount;
        // Pozycje tworzone raz; obie wersje chodza po tych samych obiektach, zeby porownanie bylo uczciwe
        private readonly CellPosition[] _cellPositions;
        // Te same pozycje pociete na paczki; te same paczki ida na kolejke w kazdej fazie
        private readonly CellPosition[][] _batches;
        private readonly BlockingCollection<Job> _jobs = new();
        // Ile jobow biezacej fazy jeszcze nie skonczono
        private readonly CountdownEvent _jobsLeft = new(0);

        public Game(int rowCount, int columnCount, IEnumerable<CellPosition> seed, IRenderer renderer, int threadCount, int batchSize)
        {
            _grid = new Grid(rowCount, columnCount);
            foreach (var cellPosition in seed)
                _grid.CellAt(cellPosition).IsAlive = true;
            _renderer = renderer;
            _threadCount = threadCount;
            _cellPositions = _grid.AllCellPositions().ToArray();
            _batches = _cellPositions.Chunk(batchSize).ToArray();

            for (int i = 0; i < threadCount; i++)
                new Thread(Work) { IsBackground = true }.Start();
        }

        // Zwraca laczny czas samego liczenia generacji, bez wyswietlania
        public TimeSpan Run(int iterationCount)
        {
            var calculationTime = new Stopwatch();
            ShowState();
            for (int i = 0; i < iterationCount; i++)
            {
                calculationTime.Start();
                CalculateNextIteration();
                calculationTime.Stop();
                ShowState();
            }
            // Watki koncza petle, gdy kolejka jest zamknieta i pusta
            _jobs.CompleteAdding();
            return calculationTime.Elapsed;
        }

        private void CalculateNextIteration()
        {
            if (_threadCount == 0)
            {
                CalculateNextIterationSequentially();
                return;
            }
            // Faza 2 moze ruszyc dopiero, gdy wszystkie komorki skonczyly faze 1
            RunPhaseOnWorkers(Phase.CalculateNextState);
            RunPhaseOnWorkers(Phase.SwitchToNextState);
        }

        private void CalculateNextIterationSequentially()
        {
            foreach (var cellPosition in _cellPositions)
            {
                CalculateNextStateOfCellAt(cellPosition);
            }
            foreach (var cellPosition in _cellPositions)
            {
                _grid.CellAt(cellPosition).SwitchToNextState();
            }
        }

        private void RunPhaseOnWorkers(Phase phase)
        {
            _jobsLeft.Reset(_batches.Length);
            foreach (var batch in _batches)
                _jobs.Add(new Job(batch, phase));
            // Spi, az ostatni watek skonczy (nie tylko zabierze) swoj job
            _jobsLeft.Wait();
        }

        // Petla kazdego watku roboczego: bierze joby z kolejki, a gdy jest pusta, czeka
        private void Work()
        {
            foreach (var job in _jobs.GetConsumingEnumerable())
            {
                foreach (var cellPosition in job.Batch)
                {
                    if (job.Phase == Phase.CalculateNextState)
                        CalculateNextStateOfCellAt(cellPosition);
                    else
                        _grid.CellAt(cellPosition).SwitchToNextState();
                }
                _jobsLeft.Signal();
            }
        }

        // Czyta tylko IsAlive sasiadow i pisze tylko do swojej komorki, wiec watki sobie nie przeszkadzaja
        private void CalculateNextStateOfCellAt(CellPosition cellPosition)
        {
            int livingNeighbors = _grid.LivingNeighborsOfCellAt(cellPosition);
            _grid.CellAt(cellPosition).CalculateNextState(livingNeighbors);
        }

        private void ShowState()
        {
            foreach (var cellPosition in _grid.AllCellPositions())
            {
                _renderer.SetCellState(cellPosition, _grid.CellAt(cellPosition).IsAlive);
            }
            _renderer.ShowState();
        }
    }
}
