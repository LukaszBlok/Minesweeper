using Common;
using Server.Game;

namespace ServerTests
{
    public class GameGeneratorTests
    {
        [Fact]
        public void GenerateGame_CorrectDimensions()
        {
            // Arrange
            int rows = 10;
            int columns = 10;
            int bombs = 10;

            // Act
            Board board = GameGenerator.GenerateGame(rows, columns, bombs);

            // Assert
            Assert.Equal(rows, board.Rows);
            Assert.Equal(columns, board.Columns);
            Assert.Equal(bombs, board.Bombs);
        }

        [Fact]
        public void GenerateGame_CorrectNumberOfBombs()
        {
            // Arrange
            int rows = 10;
            int columns = 10;
            int bombs = 15;

            // Act
            Board board = GameGenerator.GenerateGame(rows, columns, bombs);

            // Assert
            int actualBombs = CountBombs(board);
            Assert.Equal(bombs, actualBombs);
        }

        [Fact]
        public void GenerateGame_AllCellsInitialized()
        {
            // Arrange
            int rows = 5;
            int columns = 5;
            int bombs = 5;

            // Act
            Board board = GameGenerator.GenerateGame(rows, columns, bombs);

            // Assert
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Assert.True(Enum.IsDefined(typeof(CellState), board.Cells[i * rows + j]));
                    Assert.False(board.Revealed[i * rows + j]);
                    Assert.False(board.Flagged[i * rows + j]);
                }
            }
        }

        [Fact]
        public void GenerateGame_CorrectNumberCells()
        {
            // Arrange
            int rows = 8;
            int columns = 8;
            int bombs = 10;

            // Act
            Board board = GameGenerator.GenerateGame(rows, columns, bombs);

            // Assert
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (board.Cells[i * rows + j] != CellState.Bomb && board.Cells[i * rows + j] != CellState.Empty)
                    {
                        int expectedNumber = int.Parse(board.Cells[i * rows + j].ToString().Substring(6));
                        int actualNumber = CountNeighboringBombs(board, i, j);
                        Xunit.Assert.Equal(expectedNumber, actualNumber);
                    }
                }
            }
        }

        [Fact]
        public void GenerateGame_TooManyBombs_ThrowsException()
        {
            // Arrange
            int rows = 5;
            int columns = 5;
            int bombs = 26; // More bombs than cells

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => GameGenerator.GenerateGame(rows, columns, bombs));
        }

        private static int CountBombs(Board board)
        {
            int count = 0;
            for (int i = 0; i < board.Rows; i++)
            {
                for (int j = 0; j < board.Columns; j++)
                {
                    if (board.Cells[i * board.Rows + j] == CellState.Bomb)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        private static int CountNeighboringBombs(Board board, int row, int col)
        {
            int count = 0;
            int[] dr = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dc = { -1, 0, 1, -1, 1, -1, 0, 1 };
            for (int i = 0; i < dr.Length; i++)
            {
                int rr = row + dr[i];
                int cc = col + dc[i];
                if (rr >= 0 && rr < board.Rows && cc >= 0 && cc < board.Columns && board.Cells[rr * board.Rows + cc] == CellState.Bomb)
                {
                    count++;
                }
            }
            return count;
        }
    }
}