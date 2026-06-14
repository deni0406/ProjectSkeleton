using Silk.NET.SDL;
using System.Diagnostics;
using TheAdventure.Models;

namespace TheAdventure;

public static class Program
{
    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());

        UInt64 frames = 0;

        var timer = new Stopwatch();

        ReadOnlySpan<byte> keyboard;

        unsafe
        {
            keyboard = new(
                sdl.GetKeyboardState(null),
                (int)KeyCode.Count
            );
        }

        Span<byte> mouse =
            stackalloc byte[(int)MouseButton.Count];

        var ev = new Event();

        var init = sdl.Init(
            Sdl.InitVideo |
            Sdl.InitAudio |
            Sdl.InitEvents |
            Sdl.InitTimer
        );

        if (init < 0)
        {
            throw new Exception(
                "SDL init failed"
            );
        }

        IntPtr window;

        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Dungeon Escape",
                100,
                100,
                800,
                800,
                0
            );
        }

        if (window == IntPtr.Zero)
        {
            throw new Exception(
                "Window creation failed"
            );
        }

        unsafe
        {
            sdl.SetWindowBordered(
                (Window*)window,
                SdlBool.True
            );
        }

        IntPtr renderer;

        unsafe
        {
            renderer = (IntPtr)sdl.CreateRenderer(
                (Window*)window,
                -1,
                (uint)RendererFlags.Accelerated
            );

            sdl.RenderSetVSync(
                (Renderer*)renderer,
                1
            );
        }

        if (renderer == IntPtr.Zero)
        {
            throw new Exception(
                "Renderer creation failed"
            );
        }

        var game = new DungeonGame(sdl);

        timer.Start();

        bool quit = false;

        while (!quit)
        {
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type ==
                    (uint)EventType.Quit)
                {
                    quit = true;
                }

                switch (ev.Type)
                {
                    case (uint)EventType.Mousebuttondown:
                        {
                            mouse[
                                ev.Button.Button
                            ] = 1;

                            break;
                        }

                    case (uint)EventType.Mousebuttonup:
                        {
                            mouse[
                                ev.Button.Button
                            ] = 0;

                            break;
                        }

                    case (uint)EventType.Keydown:
                        {
                            Console.WriteLine(
                                $"Key: {(KeyCode)ev.Key.Keysym.Scancode}"
                            );

                            break;
                        }
                }
            }

            var dt =
                timer.Elapsed.TotalSeconds;

            timer.Restart();

            bool up =
                keyboard[(int)KeyCode.W] > 0 ||
                keyboard[(int)KeyCode.Up] > 0;

            bool down =
                keyboard[(int)KeyCode.S] > 0 ||
                keyboard[(int)KeyCode.Down] > 0;

            bool left =
                keyboard[(int)KeyCode.A] > 0 ||
                keyboard[(int)KeyCode.Left] > 0;

            bool right =
                keyboard[(int)KeyCode.D] > 0 ||
                keyboard[(int)KeyCode.Right] > 0;

            bool restart =
                keyboard[(int)KeyCode.R] > 0;

            bool start =
                keyboard[(int)KeyCode.Return] > 0;

            if (
                game.State == GameState.StartMenu &&
                start
            )
            {
                            game.StartGame();
            }


            game.Update(
                up,
                down,
                left,
                right,
                restart,
                dt
            );

            unsafe
            {
                if (game.State == GameState.StartMenu)
                {
                    sdl.SetWindowTitle(
                        (Window*)window,
                        "Dungeon Escape | Press ENTER to Start | Press R to Restart"
                    );
                }
                else
                {
                    sdl.SetWindowTitle(
                        (Window*)window,
                        $"Dungeon Escape | Health: {game.Health} | Keys: {game.KeysCollected}/3 | Score: {game.Score} | High Score: {game.HighScore}"
                    );
                }
            }

            unsafe
            {
                var r = (Renderer*)renderer;

                sdl.SetRenderDrawColor(
                    r,
                    240,
                    240,
                    240,
                    255
                );

                sdl.RenderClear(r);

                game.Render(renderer);

                sdl.RenderPresent(r);
            }

            frames++;
        }

        unsafe
        {
            sdl.DestroyRenderer(
                (Renderer*)renderer
            );

            sdl.DestroyWindow(
                (Window*)window
            );
        }

        sdl.Quit();
    }
}