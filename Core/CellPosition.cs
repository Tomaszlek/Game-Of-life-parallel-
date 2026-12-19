namespace GameOfLife
{
    // Struktura, nie klasa: milion pozycji to jedna ciagla tablica, a nie milion obiektow na stercie
    public readonly record struct CellPosition(int Row, int Column);
}