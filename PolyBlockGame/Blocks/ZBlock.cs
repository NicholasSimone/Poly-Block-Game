namespace PolyBlockGame;

public class ZBlock : Block
{
    public ZBlock() : base(true)
    {
        UpGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Red,   CellColor.Red,   CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Red,   CellColor.Red,   CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        DownGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Red,   CellColor.Red,   CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Red,   CellColor.Red,   CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        LeftGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Red,   CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Red,   CellColor.Red,   CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Red,   CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        RightGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Red,   CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Red,   CellColor.Red,   CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Red,   CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];
    }

}