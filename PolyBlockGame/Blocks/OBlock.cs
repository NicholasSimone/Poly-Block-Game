namespace PolyBlockGame;

public class OBlock : Block
{
    public OBlock() : base(true)
    {
        UpGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Yellow, CellColor.Yellow, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Yellow, CellColor.Yellow, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        DownGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Yellow, CellColor.Yellow, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Yellow, CellColor.Yellow, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        LeftGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Yellow, CellColor.Yellow, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Yellow, CellColor.Yellow, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        RightGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Yellow, CellColor.Yellow, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Yellow, CellColor.Yellow, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];
    }

}