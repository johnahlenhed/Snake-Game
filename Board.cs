

public enum Cell
{
    Empty,
    Wall,
    SnakeBody,
    Food
}

public class Board
{
    public int Width { get; }
    public int Height { get; }

    private Cell[,] _grid;

    public Board(int width, int height)
    {
        Width = width;
        Height = height;
        _grid = new Cell[height, width];
        InitializeWalls();
    }

    private void InitializeWalls()
    {
        for (int y = 0; y < Height; y++)
        for (int x = 0; x < Width; x++)
            if (x == 0 || x == Width - 1 || y == 0 || y == Height - 1)
                _grid[y, x] = Cell.Wall;
    }

    public Cell GetCell(int x, int y) => _grid[y, x];

    public void SetCell(int x, int y, Cell value)
    {
        _grid[y, x] = value;
        DrawCell(x, y, value);
    }

    private void DrawCell(int x, int y, Cell cell)
    {
        Console.SetCursorPosition(x * 2, y);
        switch (cell)
        {
            case Cell.Wall:
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("██");
                break;
            case Cell.SnakeBody:
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("■ ");
                break;
            case Cell.Food:
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("* ");
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write("  ");
                break;
        }
        Console.ResetColor();
    }

    public void Draw()
    {
        for (int y = 0; y < Height; y++)
        for (int x = 0; x < Width; x++)
            DrawCell(x, y, _grid[y, x]);
    }
}