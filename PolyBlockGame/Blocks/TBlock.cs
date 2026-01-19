namespace PolyBlockGame;

public class TBlock : Block
{ 
    public TBlock() : base(true)
    {
        UpGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Purple, CellColor.Purple, CellColor.Purple, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Purple, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        DownGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Purple, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Purple, CellColor.Purple, CellColor.Purple, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        LeftGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Purple, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Purple, CellColor.Purple, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Purple, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];

        RightGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Purple, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Purple, CellColor.Purple, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Purple, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
        ];
    }

}