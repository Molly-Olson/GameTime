using System;

namespace GameTime
{
    class Program
    {
        static void Main(string[] args)
        {
            GameBoard board = new GameBoard();
            board.PrintBoard();

            Console.WriteLine("Clearing board...");
            board.ClearBoard();
            board.PrintBoard();
        }
    }

    public class GameBoard
    {
        private const int Rows = 100;
        private const int Columns = 100;

        private bool[,] board = new bool[Rows, Columns];

        public GameBoard()
        {
            ClearBoard();
        }

        public void ClearBoard()
        {
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    board[row, col] = false;
                }
            }
        }

        public void PrintBoard()
        {
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    Console.Write(board[row, col] ? "X " : ". ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}


//using System;
//using System.Threading;

//namespace GameTime
//{
//    public class Program
//    {
//        public class GameBoard
//        {

//            const int Rows = 10;
//            const int Columns = 10;
//            private bool[,] currentBoard = new bool[Rows, Columns];
//            private bool[,] nextBoard = new bool[Rows, Columns];

//            //Delete seed data later and implement user input somehow
//            public void SeedBoard()
//            {
//                currentBoard[1, 2] = true;
//                currentBoard[2, 3] = true;
//                currentBoard[3, 1] = true;
//                currentBoard[3, 2] = true;
//                currentBoard[3, 3] = true;
//            }
//            private void ClearBoard()
//            {
//                for (int row = 0; row < Rows; row++)
//                {
//                    for (int col = 0; col < Columns; col++)
//                    {
//                        currentBoard[row, col] = false;
//                    }
//                }
//            }

//            private void UpdateBoard() 
//            {
//                Console.WriteLine("-----------");
//                for (int row = 0; row < Rows; row++)
//                {
//                    for (int col = 0; col < Columns; col++)
//                    {
//                        nextBoard[row, col] = false;
//                    }
//                }
//                for (int row = 0; row < Rows; row++)
//                {
//                    for (int col = 0; col < Columns; col++)
//                    {
//                        int aliveNeighbors = CountAliveNeighbors(row, col);
//                        bool isAlive = currentBoard[row, col];
//                        if (isAlive && (aliveNeighbors < 2 || aliveNeighbors > 3))
//                        {
//                            nextBoard[row, col] = false;
//                        }
//                        else if (!isAlive && aliveNeighbors == 3)
//                        {
//                            nextBoard[row, col] = true;
//                        }
//                        else
//                        {
//                            nextBoard[row, col] = currentBoard[row, col];
//                        }
//                    }
//                }
//                Array.Copy(nextBoard, currentBoard, currentBoard.Length);
//            }
//        }
//    }
//}


//using System;
//using System.Threading;

//namespace GameTime
//{
//    public class Program
//    {
//        public class GameBoard
//        {
//            const int Rows = 20; // Reduced size for easier console viewing
//            const int Columns = 40;
//            private bool[,] currentBoard = new bool[Rows, Columns];
//            private bool[,] nextBoard = new bool[Rows, Columns];

//            public static void Main()
//            {
//                GameBoard game = new GameBoard();
//                game.InitializeBoard();
//                game.RunGameLoop();
//            }

//            // Method to initialize the board with some starting patterns
//            private void InitializeBoard()
//            {
//                // Example: A "Glider" pattern
//                currentBoard[1, 2] = true;
//                currentBoard[2, 3] = true;
//                currentBoard[3, 1] = true;
//                currentBoard[3, 2] = true;
//                currentBoard[3, 3] = true;
//            }

//            // Main game loop to update and display generations
//            private void RunGameLoop()
//            {
//                while (true)
//                {
//                    Console.Clear();
//                    DisplayBoard();
//                    CalculateNextGeneration();
//                    // Wait briefly before the next generation
//                    Thread.Sleep(100);
//                }
//            }

//            // Display the current state of the board
//            private void DisplayBoard()
//            {
//                for (int i = 0; i < Rows; i++)
//                {
//                    for (int j = 0; j < Columns; j++)
//                    {
//                        Console.Write(currentBoard[i, j] ? '■' : ' ');
//                    }
//                    Console.WriteLine();
//                }
//            }

//            // Calculate the state for the next generation
//            private void CalculateNextGeneration()
//            {
//                for (int i = 0; i < Rows; i++)
//                {
//                    for (int j = 0; j < Columns; j++)
//                    {
//                        int aliveNeighbors = CountAliveNeighbors(i, j);
//                        bool isAlive = currentBoard[i, j];

//                        if (isAlive && (aliveNeighbors < 2 || aliveNeighbors > 3))
//                        {
//                            // Rule 1 & 3: underpopulation/overpopulation
//                            nextBoard[i, j] = false;
//                        }
//                        else if (!isAlive && aliveNeighbors == 3)
//                        {
//                            // Rule 4: reproduction
//                            nextBoard[i, j] = true;
//                        }
//                        else
//                        {
//                            // Rule 2: survival
//                            nextBoard[i, j] = currentBoard[i, j];
//                        }
//                    }
//                }
//                // Swap the boards for the next iteration
//                Array.Copy(nextBoard, currentBoard, currentBoard.Length);
//            }

//            // Count the living neighbors around a specific cell (wrapping around edges)
//            private int CountAliveNeighbors(int row, int col)
//            {
//                int count = 0;
//                for (int i = -1; i <= 1; i++)
//                {
//                    for (int j = -1; j <= 1; j++)
//                    {
//                        if (i == 0 && j == 0) continue;

//                        // Calculate neighbor coordinates, wrapping around the edges
//                        int neighborRow = (row + i + Rows) % Rows;
//                        int neighborCol = (col + j + Columns) % Columns;

//                        if (currentBoard[neighborRow, neighborCol])
//                        {
//                            count++;
//                        }
//                    }
//                }
//                return count;
//            }
//        }
//    }
//}
