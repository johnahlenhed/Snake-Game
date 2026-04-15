//
// This is the game event logic that you can customize and cannibalize
// as needed. You should try to write your game in a modular way, avoid
// making one huge Game class.
//

class Game
{
    ScheduleTimer? _timer;

    public bool Paused { get; private set; }
    public bool GameOver { get; private set; }
    
    Board _board;
    Snake _snake;
    Food _food;
    Direction _nextDirection;

    public Game()
    {
        _board = new Board(40, 15);
        _snake = new Snake(20, 5);
        _food = new Food(_board);
        _nextDirection = Direction.Right;
        
        _board.SetCell(_snake.Head.x, _snake.Head.y, Cell.SnakeBody);
    }

    public void Start()
    {
        Console.BackgroundColor = ConsoleColor.Black;
        Console.CursorVisible = false;
        Console.Clear();
        Console.SetWindowSize(82, 24);
        Console.SetBufferSize(82, 24);
        _board.Draw();
        ScheduleNextTick();
    }

    public void Pause()
    {
        Paused = true;
        _timer!.Pause();
    }

    public void Resume()
    {
        Paused = false;
        _timer!.Resume();
    }

    public void Stop()
    {
        GameOver = true;
    }

    public void Input(ConsoleKey key)
    {
        _nextDirection = key switch
        {
            ConsoleKey.UpArrow => Direction.Up,
            ConsoleKey.DownArrow => Direction.Down,
            ConsoleKey.LeftArrow => Direction.Left,
            ConsoleKey.RightArrow => Direction.Right,
            _ => _nextDirection
        };
    }

    void Tick()
    {
        _snake.ChangeDirection(_nextDirection);

        var next = _snake.GetNextHead();
        var cell = _board.GetCell(next.x, next.y);

        if (cell == Cell.Wall || cell == Cell.SnakeBody)
        {
            GameOver = true;
            Console.SetCursorPosition(0, 22);
            return;
        }
        
        bool grow = cell == Cell.Food;
        _snake.Move(_board, grow);
        
        if (grow)
            _food.Spawn(_board);
        
        ScheduleNextTick();
    }

    void ScheduleNextTick()
    {
        // the game will automatically update itself every half a second, adjust as needed
        _timer = new ScheduleTimer(100, Tick);
    }
}
