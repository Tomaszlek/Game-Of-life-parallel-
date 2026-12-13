using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GameOfLife
{
    public class Renderer : IRenderer
    {
        // Bgra32: 0xAARRGGBB
        private const uint AliveColor = 0xFF000000;
        private const uint DeadColor = 0xFFFFFFFF;
        private const int FrameDelayMilliseconds = 10;

        private readonly int _rowCount;
        private readonly int _columnCount;
        private readonly Image _image;
        private readonly WriteableBitmap _bitmap;
        // Klatka w przygotowaniu: jeden piksel = jedna komorka
        private readonly uint[] _frame;

        public Renderer(Image image, int rowCount, int columnCount, int cellSize)
        {
            _rowCount = rowCount;
            _columnCount = columnCount;
            _image = image;
            _frame = new uint[rowCount * columnCount];

            _bitmap = new WriteableBitmap(columnCount, rowCount, 96, 96, PixelFormats.Bgra32, null);
            image.Source = _bitmap;
            image.Width = columnCount * cellSize;
            image.Height = rowCount * cellSize;
            // Powiekszanie bez rozmywania, zeby komorki byly ostrymi kwadratami
            RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.NearestNeighbor);
        }

        public void SetCellState(CellPosition cellId, bool isVisible)
        {
            _frame[cellId.Row * _columnCount + cellId.Column] = isVisible ? AliveColor : DeadColor;
        }

        public void ShowState()
        {
            var dispatcher = _image.Dispatcher;
            if (dispatcher.HasShutdownStarted)
                return;

            // Gotowa klatka trafia do okna w calosci; Invoke czeka, az WPF ja skopiuje,
            // wiec gra nie zacznie nadpisywac _frame, zanim klatka nie zostanie pokazana.
            dispatcher.Invoke(() =>
                _bitmap.WritePixels(new Int32Rect(0, 0, _columnCount, _rowCount), _frame, _columnCount * sizeof(uint), 0));

            Thread.Sleep(FrameDelayMilliseconds);
        }
    }
}
