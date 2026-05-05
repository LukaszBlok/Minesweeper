using Common;

namespace Server.Game
{
    public static class GameGenerator
    {
        public static Board GenerateGame(int rows, int columns, int bombs, int? seed = null)
        {
            if (rows*columns <= bombs)
                throw new InvalidOperationException("Too many bombs");
            Board board = new Board
            {
                Rows = rows,
                Columns = columns,
                Bombs = bombs,
                Cells = new CellState[rows * columns],
                Revealed = new bool[rows * columns],
                Flagged = new bool[rows * columns]
            };

            // Initialize board with empty cells
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    board.Cells[i * rows + j] = CellState.Empty;
                    board.Revealed[i * rows + j] = false;
                    board.Flagged[i * rows + j] = false;
                }
            }

            // Randomly place bombs
            Random random = seed is null ? Random.Shared : new Random(seed.Value);
            int bombsPlaced = 0;

            while (bombsPlaced < bombs)
            {
                int r = random.Next(rows);
                int c = random.Next(columns);

                // Check if the cell is already a bomb
                if (board.Cells[r * rows + c] != CellState.Bomb)
                {
                    board.Cells[r * rows + c] = CellState.Bomb;
                    bombsPlaced++;
                }
            }



            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    if (board.Cells[r * rows + c] != CellState.Bomb)
                    {
                        int neighboringBombs = CountNeighboringBombs(board, r, c);
                        if (neighboringBombs > 0)
                        {
                            board.Cells[r * rows + c] = (CellState)Enum.Parse(typeof(CellState), $"Number{neighboringBombs}");
                        }
                    }
                }
            }



            return board;
        }


        // fukcja liczy ile bomb jest w otoczeniu danego puktu, ktory nie jest bombą
        private static int CountNeighboringBombs(Board board, int row, int col)
        {
            int count = 0;
            int rows = board.Rows;
            int columns = board.Columns;

            
            int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };

            for (int i = 0; i < dr.Length; i++)
            {
                int rr = row + dr[i];
                int cc = col + dc[i];

                if (rr >= 0 && rr < rows && cc >= 0 && cc < columns && board.Cells[rr * board.Rows + cc] == CellState.Bomb)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
