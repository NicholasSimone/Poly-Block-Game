namespace PolyBlockGame;

public class JBlock : Block
{
    public JBlock() : base(true)
    {
        UpGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.DarkBlue, CellColor.DarkBlue, CellColor.DarkBlue, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.DarkBlue, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        RightGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.DarkBlue, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.DarkBlue, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.DarkBlue, CellColor.DarkBlue, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        DownGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.DarkBlue, CellColor.Blank, CellColor.Blank,
            CellColor.DarkBlue, CellColor.DarkBlue, CellColor.DarkBlue, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        LeftGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.DarkBlue, CellColor.DarkBlue, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.DarkBlue, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.DarkBlue, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];
    }
}