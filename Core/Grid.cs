namespace GameOfLife
{
    public class Grid
    {
        private const byte Alive = 1;
        private const byte Dead = 0;

        // Jeden bajt na komorke, wiersz po wierszu (1000x1000 = 1 MB zamiast ~32 MB obiektow Cell)
        private byte[] _current;
        // Tu trafia nastepny stan, zeby nie nadpisac komorek, ktore sasiedzi jeszcze czytaja
        private byte[] _next;

        private readonly int _rowCount;
        private readonly int _columnCount;

        public Grid(int rowCount, int columnCount)
        {
            _rowCount = rowCount;
            _columnCount = columnCount;

            _current = new byte[rowCount * columnCount];
            _next = new byte[rowCount * columnCount];
        }

        public bool IsAliveAt(CellPosition cellPosition) => _current[IndexOf(cellPosition)] == Alive;

        public void SetAliveAt(CellPosition cellPosition) => _current[IndexOf(cellPosition)] = Alive;

        public IEnumerable<CellPosition> AllCellPositions()
        {
            for (int row = 0; row < _rowCount; row++)
            {
                for (int column = 0; column < _columnCount; column++)
                {
                    yield return new CellPosition(row, column);
                }
            }
        }

        // Czyta tylko obecny stan i pisze tylko nastepny stan swojej komorki, wiec watki sobie nie przeszkadzaja
        public void CalculateNextStateOfCellAt(CellPosition cellPosition)
        {
            int index = IndexOf(cellPosition);
            bool willBeAlive = Cell.WillBeAlive(_current[index] == Alive, LivingNeighborsOfCellAt(cellPosition));
            _next[index] = willBeAlive ? Alive : Dead;
        }

        // Nastepny stan staje sie obecnym: zamiana tablic zamiast kopiowania
        public void SwitchToNextState()
        {
            (_current, _next) = (_next, _current);
        }

        private int LivingNeighborsOfCellAt(CellPosition cellPosition)
        {
            int minRow = Math.Max(0, cellPosition.Row - 1);
            int maxRow = Math.Min(_rowCount - 1, cellPosition.Row + 1);
            int minCol = Math.Max(0, cellPosition.Column - 1);
            int maxCol = Math.Min(_columnCount - 1, cellPosition.Column + 1);

            int count = 0;
            for (int row = minRow; row <= maxRow; row++)
            {
                for (int col = minCol; col <= maxCol; col++)
                {
                    bool currentPosition = row == cellPosition.Row && col == cellPosition.Column;
                    if (!currentPosition)
                        count += _current[row * _columnCount + col];
                }
            }
            return count;
        }

        private int IndexOf(CellPosition cellPosition) => cellPosition.Row * _columnCount + cellPosition.Column;
    }
}
