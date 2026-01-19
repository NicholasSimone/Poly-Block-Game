namespace PolyBlockGame;

public class SBlock : Block
{
    public SBlock() : base(true)
    {
        UpGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Green, CellColor.Green, CellColor.Blank,
            CellColor.Blank, CellColor.Green, CellColor.Green, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        DownGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Green, CellColor.Green, CellColor.Blank,
            CellColor.Blank, CellColor.Green, CellColor.Green, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        LeftGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Green, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Green, CellColor.Green, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Green, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        RightGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Green, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Green, CellColor.Green, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Green, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];
    }
}