namespace GameOfLife
{
    public static class Cell
    {
        public static bool WillBeAlive(bool isAlive, int livingNeighbors)
        {
            if (isAlive)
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
