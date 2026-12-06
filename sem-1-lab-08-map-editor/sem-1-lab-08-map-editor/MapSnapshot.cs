public class MapSnapshot
{
    public Cell[,] Cells;
    public Position PlayerPosition;

    public MapSnapshot(Cell[,] cells, Position playerPosition)
    {
        Cells = cells;
        PlayerPosition = playerPosition;
    }
}