using Raylib_cs;

namespace PolyBlockGame;

public enum CellColor
{
    Blank,
    Purple,
    Orange,
    Red,
    Green,
    Blue,
    DarkBlue,
    Yellow,
}

public class Grid
{
    public List<CellColor> Cells = [];
    public int Width;
    private int Height;

    public Grid(int width, int height)
    {
        Width = width;
        Height = height;
        
        
        for (var i = 0; i < width * height; i++)
        {
            Cells.Add(CellColor.Blank);
        }
    }

    public int UpdateGrid()
    {
        var rowsDestroyed = 0;
        for (var y = 0; y < Height; y++)
        {
            var cellsInRow = 0;
            for (var x = 0; x < Width; x++)
            {
                if (GetCell(x, y) != CellColor.Blank)
                {
                    cellsInRow++;
                }

                if (cellsInRow == Width)
                {
                    rowsDestroyed++;
                    ClearRow(y);
                    MoveAllDownFrom(y);
                }
            }
        }

        return rowsDestroyed;
    }

    private void ClearRow(int y)
    {
        for (var x = 0; x < Width; x++)
        {
            Cells[(y * Width) + x] = CellColor.Blank;
        }
    }

    private void MoveAllDownFrom(int row)
    {
        for (int y = row; y > 0; y--)
        {
            for (int x = 0; x < Width; x++)
            {
                Cells[(y * Width) + x] = Cells[((y - 1) * Width) + x];
            }
        }
        
        for (int x = 0; x < Width; x++)
        {
            Cells[x] = CellColor.Blank;
        }
    }
    
    public void DrawBlock(int PosX, int PosY)
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (GetCell(x, y) == CellColor.Blank)
                {
                    continue;
                }
                
                Raylib.DrawRectangle(
                    (PosX + x) * Config.CellSize,
                    (PosY + y) * Config.CellSize,
                    Config.CellSize,
                    Config.CellSize,
                    GetColor(GetCell(x, y)));
            }
        }
    }
    
    public void DrawGrid()
    {
        for (var x = 0; x < Width; x++)
        {
            for (var y = 0; y < Height; y++)
            {
                Raylib.DrawRectangleLines(
                    x * Config.CellSize,
                    y * Config.CellSize,
                    Config.CellSize,
                    Config.CellSize,
                    Color.Black);
            }
        }
    }

    private Color GetColor(CellColor color)
    {
        return color switch
        {
            CellColor.Blank => Color.Blank,
            CellColor.Purple => Color.Purple,
            CellColor.Orange => Color.Orange,
            CellColor.Red => Color.Red,
            CellColor.Green => Color.Green,
            CellColor.Blue => Color.Blue,
            CellColor.DarkBlue => Color.DarkBlue,
            CellColor.Yellow => Color.Yellow,
            _ => throw new ArgumentOutOfRangeException(nameof(color), color, null)
        };
    }

    public CellColor GetCell(int x, int y, bool ignoreBounds = false)
    {
        if (ignoreBounds)
        {
            if (x > Width - 1 || y > Height - 1 || x < 0 || y < 0) {return CellColor.Blank;}
        }
        else
        {
            if (x > Width - 1 || y > Height - 1 || x < 0 || y < 0) {return CellColor.Blue;}
        }
        
        var cell = (y * Width) + x;
        return Cells[cell];
    }
}