namespace PolyBlockGame;

public class IBlock : Block
{
    public IBlock() : base(true)
{
    UpGrid.Cells = [
        CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        CellColor.Blue,  CellColor.Blue,  CellColor.Blue,  CellColor.Blue,  CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
    ];

    DownGrid.Cells = [
        CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        CellColor.Blue,  CellColor.Blue,  CellColor.Blue,  CellColor.Blue,  CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
    ];

    LeftGrid.Cells = [
        CellColor.Blank, CellColor.Blank, CellColor.Blue,  CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blue,  CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blue,  CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blue,  CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
    ];

    RightGrid.Cells = [
        CellColor.Blank, CellColor.Blank, CellColor.Blue,  CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blue,  CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blue,  CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blue,  CellColor.Blank, CellColor.Blank,
        CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
    ];
}
}