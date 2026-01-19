namespace PolyBlockGame;

public enum SelectedGrid
{
    Up,
    Down,
    Left,
    Right
}

public class Block
{
    public readonly Grid UpGrid;
    public readonly Grid DownGrid;
    public readonly Grid LeftGrid;
    public readonly Grid RightGrid;
    
    public bool IsRotatable;
    
    public SelectedGrid SelectedGrid;

    public int PosX;
    public int PosY;
    
    public Block(bool isRotatable)
    {
        UpGrid = new Grid(Config.BlockGridSize, Config.BlockGridSize);
        DownGrid = new Grid(Config.BlockGridSize, Config.BlockGridSize);
        LeftGrid = new Grid(Config.BlockGridSize, Config.BlockGridSize);
        RightGrid = new Grid(Config.BlockGridSize, Config.BlockGridSize);
        
        IsRotatable = isRotatable;
        
        SelectedGrid = SelectedGrid.Up;
        
        PosX = (Config.GridWidth / 2) - 2;
        PosY = -2;
    }

    public static Block GetRandomBlock()
    {
        var random = new Random();

        switch (random.Next(7))
        {
            case 0:
                return new TBlock();
            case 1:
                return new IBlock();
            case 2:
                return new OBlock();
            case 3:
                return new SBlock();
            case 4:
                return new ZBlock();
            case 5:
                return new JBlock();
            case 6:
                return new LBlock();
            default:
                return new TBlock();
        }
    }
    
    public bool Update(Grid grid)
    {
        PosY += 1;
        if (CheckCollision(grid))
        {
            PosY -= 1;
            for (var y = 0; y < Config.BlockGridSize - 1; y++)
            {
                for (var x = 0; x < Config.BlockGridSize - 1; x++)
                {
                    var block = GetSelectedGrid();
                    if (block.GetCell(x, y, true) != CellColor.Blank)
                    {
                        grid.Cells[((y + PosY) * grid.Width) + (x + PosX)] = block.GetCell(x, y);
                    }
                }
            }
            return true;
        }
        return false;
    }

    public void MoveLeft(Grid grid)
    {
        PosX -= 1;
        if (CheckCollision(grid))
        {
            PosX += 1;
        }
    }
    
    public void MoveRight(Grid grid)
    {
        PosX += 1;
        if (CheckCollision(grid))
        {
            PosX -= 1;
        }
    }
    
    public void RotateLeft(Grid grid)
    {
        if  (!IsRotatable) {return;}

        var startingValue = SelectedGrid;
        
        switch (SelectedGrid)
        {
            case SelectedGrid.Up:
                SelectedGrid = SelectedGrid.Left;
                break;
            case SelectedGrid.Left:
                SelectedGrid = SelectedGrid.Down;
                break;
            case SelectedGrid.Down:
                SelectedGrid = SelectedGrid.Right;
                break;
            case SelectedGrid.Right:
                SelectedGrid = SelectedGrid.Up;
                break;
        }
        
        if (CheckCollision(grid))
        {
            SelectedGrid = startingValue;
        }
    }
    
    public void RotateRight(Grid grid)
    {
        if  (!IsRotatable) {return;}
        
        var startingValue = SelectedGrid;
        
        switch (SelectedGrid)
        {
            case SelectedGrid.Up:
                SelectedGrid = SelectedGrid.Right;
                break;
            case SelectedGrid.Right:
                SelectedGrid = SelectedGrid.Down;
                break;
            case SelectedGrid.Down:
                SelectedGrid = SelectedGrid.Left;
                break;
            case SelectedGrid.Left:
                SelectedGrid = SelectedGrid.Up;
                break;
        }

        if (CheckCollision(grid))
        {
            SelectedGrid = startingValue;
        }
    }
    
    public void Draw()
    {
        switch (SelectedGrid)
        {
            case  SelectedGrid.Up:
                UpGrid.DrawBlock(PosX, PosY);
                break;
            case SelectedGrid.Down:
                DownGrid.DrawBlock(PosX, PosY);
                break;
            case SelectedGrid.Left:
                LeftGrid.DrawBlock(PosX, PosY);
                break;
            case SelectedGrid.Right:
                RightGrid.DrawBlock(PosX, PosY);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
    
    public bool CheckCollision(Grid grid)
    {
        for (var y = 0; y < Config.BlockGridSize - 1; y++)
        {
            for (var x = 0; x < Config.BlockGridSize - 1; x++)
            {
                var block = GetSelectedGrid();
                if (block.GetCell(x, y, true) != CellColor.Blank && grid.GetCell(x + PosX, y + PosY) != CellColor.Blank)
                {
                    return true;
                }
            }
        }
        return false;
    }
    
    private Grid GetSelectedGrid()
    {
        switch (SelectedGrid)
        {
            case SelectedGrid.Up:
                return UpGrid;
            case SelectedGrid.Down:
                return DownGrid;
            case SelectedGrid.Left:
                return LeftGrid;
            case SelectedGrid.Right:
                return RightGrid;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}