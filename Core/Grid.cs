namespace GameOfLife
{
    public class Grid
    {
        private readonly Cell[,] _cells;

        private readonly int _rowCount;
        private readonly int _columnCount;

        public Grid(int rowCount, int columnCount)
        {
            _rowCount = rowCount;
            _columnCount = columnCount;

            _cells = new Cell[rowCount, columnCount];
            foreach (var cellPosition in AllCellPositions())
            {
                _cells[cellPosition.Row, cellPosition.Column] = new Cell();
            }
        }

        public Cell CellAt(CellPosition cellPosition) => _cells[cellPosition.Row, cellPosition.Column];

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

        // Liczy od razu, bez tworzenia listy, zeby nie produkowac smieci dla GC
        public int LivingNeighborsOfCellAt(CellPosition cellPosition)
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
                    if (!currentPosition && _cells[row, col].IsAlive)
                        count++;
                }
            }
            return count;
        }
    }
}
