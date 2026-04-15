public class Food
{
    private Random _random =  new Random();

    public (int x, int y) Position { get; private set; }

    public Food(Board board)
    {
        Spawn(board);

    }

    public void Spawn(Board board)
    {
        (int x, int y) pos;
        do
        {
            int x = _random.Next(1, board.Width - 1);
            int y = _random.Next(1, board.Height - 1);
            pos = (x, y);
        } while (board.GetCell(pos.x, pos.y) != Cell.Empty);
        
        Position = pos;
        board.SetCell(pos.x, pos.y, Cell.Food);
    }
}