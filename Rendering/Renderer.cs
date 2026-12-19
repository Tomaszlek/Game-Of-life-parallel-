using System.Collections.Concurrent;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace GameOfLife
{
    public class Renderer : IRenderer
    {
        // Bgra32: 0xAARRGGBB
        private const uint AliveColor = 0xFFFFFFFF;
        private const uint DeadColor = 0xFF000000;
        private const int MaxFramesPerSecond = 30;
        // Limit pamieci na kolejke, bo klatka 1000x1000 to juz 4 MB
        private const int FrameQueueCapacityInBytes = 256 * 1024 * 1024;

        private readonly int _rowCount;
        private readonly int _columnCount;
        private readonly WriteableBitmap _bitmap;
        private readonly DispatcherTimer _timer;
        // Policzone klatki czekajace na wyswietlenie; gdy kolejka jest pelna, gra czeka
        private readonly BlockingCollection<uint[]> _frames;
        // Klatka w przygotowaniu: jeden piksel = jedna komorka
        private uint[] _frame;

        public Renderer(Image image, int rowCount, int columnCount, int cellSize)
        {
            _rowCount = rowCount;
            _columnCount = columnCount;
            _frame = new uint[rowCount * columnCount];
            _frames = new(Math.Max(1, FrameQueueCapacityInBytes / (rowCount * columnCount * sizeof(uint))));

            _bitmap = new WriteableBitmap(columnCount, rowCount, 96, 96, PixelFormats.Bgra32, null);
            image.Source = _bitmap;
            image.Width = columnCount * cellSize;
            image.Height = rowCount * cellSize;
            // Powiekszanie bez rozmywania, zeby komorki byly ostrymi kwadratami
            RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.NearestNeighbor);

            // Okno we wlasnym tempie zdejmuje klatki z kolejki, najwyzej MaxFramesPerSecond na sekunde
            _timer = new DispatcherTimer(TimeSpan.FromSeconds(1.0 / MaxFramesPerSecond), DispatcherPriority.Render,
                (_, _) => ShowNextFrame(), image.Dispatcher);
        }

        public void SetCellState(CellPosition cellId, bool isVisible)
        {
            _frame[cellId.Row * _columnCount + cellId.Column] = isVisible ? AliveColor : DeadColor;
        }

        public void ShowState()
        {
            // Gotowa klatka idzie na kolejke, a gra od razu wypelnia nowa tablice
            _frames.Add(_frame);
            _frame = new uint[_rowCount * _columnCount];
        }

        private void ShowNextFrame()
        {
            if (_frames.TryTake(out var frame))
                _bitmap.WritePixels(new Int32Rect(0, 0, _columnCount, _rowCount), frame, _columnCount * sizeof(uint), 0);
        }
    }
}
