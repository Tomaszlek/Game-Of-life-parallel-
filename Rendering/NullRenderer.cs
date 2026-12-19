namespace GameOfLife
{
    // Renderer, ktory nic nie wyswietla: do pomiarow bez okna
    public class NullRenderer : IRenderer
    {
        public void SetCellState(CellPosition cellId, bool isVisible) { }

        public void ShowState() { }
    }
}
