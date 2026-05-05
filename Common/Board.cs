namespace Common
{
    public class Board
    {
        public string? PlayerId { get; set; }
        public int Rows { get; set; }
        public int Columns { get; set; }
        public int Bombs { get; set; }
        public CellState[]? Cells { get; set; }
        public bool[]? Revealed { get; set; }
        public bool[]? Flagged { get; set; }

        public int[] CellsToPrimitive()
        {
            var array = new int[Columns * Rows];
            for (int i = 0; i < Cells.Length; ++i)
            {
                array[i] = (int)Cells[i];
            }

            return array;
        }
        
    }

    public enum CellState
    {
        Empty,
        Number1,
        Number2,
        Number3,
        Number4,
        Number5,
        Number6,
        Number7,
        Number8,
        Bomb = 100,
        Undefined = 200
    }
}
