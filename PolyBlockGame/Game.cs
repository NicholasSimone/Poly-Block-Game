using Raylib_cs;
using static PolyBlockGame.Config;

namespace PolyBlockGame;

public class Game
{
    private Grid _grid;
    private TBlock _TBlock;
    
    private Block CurrentBlock;
    
    private float TickTimer = StartingTickTimer;
    private float Accumulator = 0.0f;

    public int Score;
    public int Level;
    public int LinesDestroyed;

    public Game()
    {
        _grid = new Grid(GridWidth, GridHeight);
        Score = 0;
        Level = 0;
        LinesDestroyed = 0;
        
        CurrentBlock = Block.GetRandomBlock();
    }

    public bool Update()
    {
        Accumulator += Raylib.GetFrameTime();
        if (Accumulator >= TickTimer)
        {
            if (CurrentBlock.Update(_grid))
            {
                CurrentBlock = Block.GetRandomBlock();
                if (CurrentBlock.CheckCollision(_grid))
                {
                    return true;
                }
            }
            UpdatePoints();
            Accumulator = 0f;
        }
        
        if (Raylib.IsKeyPressed(KeyboardKey.Q))
        {
            CurrentBlock.RotateLeft(_grid);
        }
        if (Raylib.IsKeyPressed(KeyboardKey.E))
        {
            CurrentBlock.RotateRight(_grid);
        }

        if (Raylib.IsKeyPressed(KeyboardKey.A))
        {
            CurrentBlock.MoveLeft(_grid);
        }

        if (Raylib.IsKeyPressed(KeyboardKey.D))
        {
            CurrentBlock.MoveRight(_grid);
        }

        if (Raylib.IsKeyPressed(KeyboardKey.S))
        {
            CurrentBlock.Update(_grid);
            Accumulator = 0f;
            if (CurrentBlock.CheckCollision(_grid))
            {
                CurrentBlock = Block.GetRandomBlock();
            }
            UpdatePoints();
        }

        return false;
    }

    public void Draw()
    {
        CurrentBlock.Draw();
        _grid.DrawBlock(0,0);
        
        _grid.DrawGrid();
        DrawUI();
    }

    private void DrawUI()
    {
        Raylib.DrawText($"Score: {Score}", Config.GridWidth * Config.CellSize + 20, 20, 32, Color.Red );
        Raylib.DrawText($"Level: {Level}", Config.GridWidth * Config.CellSize + 20, 60, 32, Color.Red );
        Raylib.DrawText($"Lines: {LinesDestroyed}", Config.GridWidth * Config.CellSize + 20, 100, 32, Color.Red );
        Raylib.DrawText($"Speed: {TickTimer}", Config.GridWidth * Config.CellSize + 20, 140, 32, Color.Red );
    }

    private void UpdatePoints()
    {
        var lines = _grid.UpdateGrid();
        LinesDestroyed += lines;
        switch (lines)
        {
            case 1: 
                Score += Config.OneLinePoints * (Level + 1);
                break;
            case 2: 
                Score += Config.TwoLinePoints * (Level + 1);
                break;
            case 3: 
                Score += Config.ThreeLinePoints * (Level + 1);
                break;
            case 4: 
                Score += Config.FourLinePoints * (Level + 1);
                break;
        }

        if (LinesDestroyed > (10 * (Level + 1)))
        {
            Level++;
            TickTimer = MathF.Pow((0.8f - ((Level - 1f) * 0.007f)), Level-1f);
        }
    }
}