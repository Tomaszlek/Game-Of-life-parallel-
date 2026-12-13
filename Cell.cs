namespace GameOfLife
{
    public class Cell
    {
        private bool willBeAlive;
        public bool isAlive { get; private set; }

        public void CalculateNextState(int livingNeighbors)
        {
            willBeAlive = WillBeAlive(livingNeighbors);
        }

        public void SwitchToNextState()
        {
            IsAlive = willBeAlive;
        }

        private bool WillBeAlive(int livingNeighbors)
        {
            if (IsAlive)
            {
                if (livingNeighbors == 2 || livingNeighbors == 3)
                    return true;
                else
                    return false;
            }
            else
            {
                if (livingNeighbors == 3)
                    return true;
                else
                    return false;
            }
        }
    }
}