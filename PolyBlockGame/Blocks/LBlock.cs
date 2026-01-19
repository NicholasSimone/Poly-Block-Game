namespace PolyBlockGame;

public class LBlock : Block
{
    public LBlock() : base(true)
    {
        UpGrid.Cells = [
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank, CellColor.Blank,
            CellColor.Orange, CellColor.Orange, CellColor.Orange, CellColor.Blank,  CellColor.Blank,
            CellColor.Orange, CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,
            CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,
        ];

        RightGrid.Cells = [
            CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,
            CellColor.Blank,  CellColor.Orange,  CellColor.Blank, CellColor.Blank,  CellColor.Blank,
            CellColor.Blank,  CellColor.Orange,  CellColor.Blank, CellColor.Blank,  CellColor.Blank,
            CellColor.Blank,  CellColor.Orange,  CellColor.Orange, CellColor.Blank, CellColor.Blank,
            CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,
        ];

        DownGrid.Cells = [
            CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,
            CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,
            CellColor.Blank,  CellColor.Blank,  CellColor.Orange, CellColor.Blank,  CellColor.Blank,
            CellColor.Orange, CellColor.Orange, CellColor.Orange, CellColor.Blank,  CellColor.Blank,
            CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,
        ];

        LeftGrid.Cells = [
            CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,
            CellColor.Blank,  CellColor.Orange, CellColor.Orange, CellColor.Blank,  CellColor.Blank,
            CellColor.Blank,  CellColor.Orange, CellColor.Blank,  CellColor.Blank,  CellColor.Blank,
            CellColor.Blank,  CellColor.Orange, CellColor.Blank,  CellColor.Blank,  CellColor.Blank,
            CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,  CellColor.Blank,
        ];
    }   
}