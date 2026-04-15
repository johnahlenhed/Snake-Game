

public enum Direction { Up, Right, Down, Left }

public class Snake
{
    private LinkedList<(int x, int y)> _body;
    public Direction CurrentDirection { get; private set; }
    
    public (int x, int y) Head => _body.First!.Value;

    public Snake(int startX, int startY)
    {
        _body = new LinkedList<(int x, int y)>();
        _body.AddFirst((startX, startY));
        CurrentDirection = Direction.Right;
    }

    public void ChangeDirection(Direction newDirection)
    {
        // Prevent reversing
        bool isOpposite =
            (CurrentDirection == Direction.Up && newDirection == Direction.Down) ||
            (CurrentDirection == Direction.Down && newDirection == Direction.Up) ||
            (CurrentDirection == Direction.Left && newDirection == Direction.Right) ||
            (CurrentDirection == Direction.Right && newDirection == Direction.Left);

        if (!isOpposite)
            CurrentDirection = newDirection;
    }

    public (int x, int y) GetNextHead()
    {
        var (x, y) = Head;
        return CurrentDirection switch
        {
            Direction.Up    => (x, y - 1),
            Direction.Down  => (x, y + 1),
            Direction.Left  => (x - 1, y),
            Direction.Right => (x + 1, y),
            _               => (x, y) // Makes a happy switch-case
        };
    }

    public void Move(Board board, bool grow)
    {
        var next = GetNextHead();
        _body.AddFirst(next);
        board.SetCell(next.x, next.y, Cell.SnakeBody);

        if (!grow)
        {
            var tail = _body.Last!.Value;
            _body.RemoveLast();
            board.SetCell(tail.x, tail.y, Cell.Empty);
        }
    }

    public bool IsOnBody(int x, int y)
    {
        return _body.Any(segment => segment.x == x && segment.y == y);
    }
}