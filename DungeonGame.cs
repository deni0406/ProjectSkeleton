using Silk.NET.Maths;
using Silk.NET.SDL;
using TheAdventure.Models;
using TheAdventure.Services;
using System.Linq;

namespace TheAdventure;

public class DungeonGame
{
    private readonly Sdl _sdl;

    private PlayerObject _player = null!;

    private readonly List<EnemyObject> _enemies = [];

    private readonly List<Rectangle<int>> _walls = [];

    private readonly List<Rectangle<int>> _keys = [];

    private Rectangle<int> _door;

    private Rectangle<int> _healItem;

    private bool _healCollected;

    private int _keysCollected;

    private int _score;

    private int _highScore;

    private double _damageCooldown;

    public GameState State { get; private set; } =
    GameState.StartMenu;

    public int Score => _score;

    public int KeysCollected => _keysCollected;

    public int Health => _player.Health;

    public int HighScore => _highScore;

    public DungeonGame(Sdl sdl)
    {
        _sdl = sdl;
         
        _highScore =
            HighScoreService.LoadHighScore();

        ResetGame();
    }

    public void StartGame()
    {
        State = GameState.Playing;
    }

    public void ResetGame()
    {
        State = GameState.StartMenu;

        _score = 0;

        _keysCollected = 0;

        _keys.Clear();

        _damageCooldown = 0;

        _walls.Clear();

        _enemies.Clear();

        _player = new PlayerObject((100, 100));

        _keys.Add(
    new Rectangle<int>(
        650,
        120,
        30,
        30
    )
);

        _keys.Add(
            new Rectangle<int>(
                100,
                650,
                30,
                30
            )
        );

        _keys.Add(
            new Rectangle<int>(
                700,
                350,
                30,
                30
            )
        );

        _door = new Rectangle<int>(
            700,
            650,
            50,
            70
        );

        _healItem = new Rectangle<int>(
            450,
            650,
            25,
            25
        );

        _healCollected = false;

        _walls.Add(
            new Rectangle<int>(
                200,
                200,
                300,
                40
            )
        );

        _walls.Add(
            new Rectangle<int>(
                150,
                450,
                40,
                200
            )
        );

        _walls.Add(
            new Rectangle<int>(
                500,
                150,
                40,
                250
            )
        );

        _walls.Add(
            new Rectangle<int>(
                320,
                560,
                280,
                35
            )
        );

        _walls.Add(
            new Rectangle<int>(
                620,
                320,
                35,
                220
            )
        );

        _enemies.Add(
            new EnemyObject((500, 300))
        );

        _enemies.Add(
            new EnemyObject((300, 500))
        );

        _enemies.Add(
            new EnemyObject((650, 500))
        );
    }

    public void Update(
        bool up,
        bool down,
        bool left,
        bool right,
        bool restart,
        double dt
    )
    {
        if (restart)
        {
            ResetGame();
            return;
        }

        if (State != GameState.Playing)
        {
            return;
        }

        var lastPos = _player.Position;

        _player.Move(up, down, left, right, dt);

        foreach (var wall in _walls)
        {
            if (CheckCollision(
                _player.Position.X,
                _player.Position.Y,
                _player.Width,
                _player.Height,
                wall.Origin.X,
                wall.Origin.Y,
                wall.Size.X,
                wall.Size.Y
            ))
            {
                _player.Position = lastPos;
            }
        }

        if (_damageCooldown > 0)
        {
            _damageCooldown -= dt;
        }

        foreach (var enemy in _enemies)
        {
            var target = _player.Position;

            if (enemy == _enemies[1])
            {
                target = (
                    _player.Position.X + 50,
                    _player.Position.Y
                );
            }

            if (enemy == _enemies[2])
            {
                target = (
                    _player.Position.X,
                    _player.Position.Y + 50
                );
            }

            enemy.FollowPlayer(
                target,
                dt
            );

            if (
                _damageCooldown <= 0 &&
                CheckCollision(
                    _player.Position.X,
                    _player.Position.Y,
                    _player.Width,
                    _player.Height,
                    enemy.Position.X,
                    enemy.Position.Y,
                    enemy.Width,
                    enemy.Height
                )
            )
            {
                _player.TakeDamage();

                Console.WriteLine(
                    $"Health: {_player.Health}"
                );

                _damageCooldown = 1.0;
            }
        }


        // AI-generated
        for (int i = _keys.Count - 1; i >= 0; i--)
        {
            var key = _keys[i];

            if (CheckCollision(
                _player.Position.X,
                _player.Position.Y,
                _player.Width,
                _player.Height,
                key.Origin.X,
                key.Origin.Y,
                key.Size.X,
                key.Size.Y
            ))
            {
                _keys.RemoveAt(i);

                _keysCollected++;

                _score += 100;
            }
        }
        // end AI-generated


        // AI-generated
        if (!_healCollected)
        {
            if (CheckCollision(
                _player.Position.X,
                _player.Position.Y,
                _player.Width,
                _player.Height,
                _healItem.Origin.X,
                _healItem.Origin.Y,
                _healItem.Size.X,
                _healItem.Size.Y
            ))
            {
                _player.Heal();

                _healCollected = true;
            }
        }
        // end AI-generated

        if (!_keys.Any())
        {
            if (CheckCollision(
                _player.Position.X,
                _player.Position.Y,
                _player.Width,
                _player.Height,
                _door.Origin.X,
                _door.Origin.Y,
                _door.Size.X,
                _door.Size.Y
            ))
            {
                State = GameState.Won;

                HighScoreService.SaveHighScore(
                    _score
                );

                _highScore =
                    HighScoreService.LoadHighScore();
            }
        }

        if (_player.Health <= 0)
        {
            State = GameState.Lost;
        }
    }

    public void Render(IntPtr renderer)
    {
        unsafe
        {
            var r = (Renderer*)renderer;

            if (State == GameState.StartMenu)
            {
                _sdl.SetRenderDrawColor(
                    r,
                    20,
                    20,
                    20,
                    255
                );

                _sdl.RenderClear(r);

                Rectangle<int> startButton = new(
                    250,
                    300,
                    300,
                    120
                );

                var tempButton = startButton;

                _sdl.SetRenderDrawColor(
                    r,
                    0,
                    180,
                    0,
                    255
                );

                _sdl.RenderFillRect(
                    r,
                    &tempButton
                );

                return;
            }

            if (State == GameState.Won)
            {
                _sdl.SetRenderDrawColor(
                    r,
                    0,
                    180,
                    0,
                    255
                );

                _sdl.RenderClear(r);

                return;
            }

            if (State == GameState.Lost)
            {
                _sdl.SetRenderDrawColor(
                    r,
                    180,
                    0,
                    0,
                    255
                );

                _sdl.RenderClear(r);

                return;
            }

            foreach (var wall in _walls)
            {
                var tempWall = wall;

                _sdl.SetRenderDrawColor(
                    r,
                    60,
                    60,
                    60,
                    255
                );

                _sdl.RenderFillRect(
                    r,
                    &tempWall
                );
            }

            for (int i = 0; i < _player.Health; i++)
            {
                var healthRect = new Rectangle<int>(
                    10 + i * 30,
                    10,
                    20,
                    20
                );

                var tempHealthRect = healthRect;

                _sdl.SetRenderDrawColor(
                    r,
                    255,
                    0,
                    0,
                    255
                );

                _sdl.RenderFillRect(
                    r,
                    &tempHealthRect
                );
            }

            foreach (var key in _keys)
            {
                var tempKey = key;

                _sdl.SetRenderDrawColor(
                    r,
                    255,
                    215,
                    0,
                    255
                );

                _sdl.RenderFillRect(
                    r,
                    &tempKey
                );
            }

            if (!_healCollected)
            {
                var tempHeal = _healItem;

                _sdl.SetRenderDrawColor(
                    r,
                    0,
                    255,
                    255,
                    255
                );

                _sdl.RenderFillRect(
                    r,
                    &tempHeal
                );
            }

            var tempDoor = _door;

            if (_keysCollected == 3)
            {
                _sdl.SetRenderDrawColor(
                    r,
                    0,
                    180,
                    0,
                    255
                );
            }
            else
            {
                _sdl.SetRenderDrawColor(
                    r,
                    180,
                    0,
                    0,
                    255
                );
            }

            _sdl.RenderFillRect(
                r,
                &tempDoor
            );

        }

            _player.Render(renderer);

            foreach (var enemy in _enemies)
            {
                enemy.Render(renderer);
            }
        }

    private bool CheckCollision(
        int ax,
        int ay,
        int aw,
        int ah,
        int bx,
        int by,
        int bw,
        int bh
    )
    {
        return
            ax < bx + bw &&
            ax + aw > bx &&
            ay < by + bh &&
            ay + ah > by;
    }
}