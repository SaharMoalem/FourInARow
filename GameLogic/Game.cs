using System;
using System.Windows.Forms;

namespace FourInARowLogic
{
    internal class Game
    {
        private Button[,] m_ButtonsBoard;
        private Button[] m_NumberOfCols;
        private Player m_FirstPlayer;
        private Player m_SecondPlayer;
        protected readonly int r_BoardHeight;
        protected readonly int r_BoardWidth;
        private bool m_GameOver = false;
        private const int k_PlayerOneMove = 1;
        private int m_Turn = k_PlayerOneMove;
        private Random m_RandomComputerMove;

        internal Game(Player i_FirstPlayer, Player i_SecondPlayer, Button[,] i_ButtonsBoard, Button[] i_NumberOfCols, int i_BoardHeight, int i_BoardWidth)
        {
            this.m_FirstPlayer = i_FirstPlayer;
            this.m_SecondPlayer = i_SecondPlayer;
            this.m_ButtonsBoard = i_ButtonsBoard;
            this.m_NumberOfCols = i_NumberOfCols;
            this.r_BoardHeight = i_BoardHeight;
            this.r_BoardWidth = i_BoardWidth;
            m_RandomComputerMove = new Random();
        }

        internal int Turn
        {
            get { return this.m_Turn; }
        }

        internal Player PlayerOne
        {
            get { return this.m_FirstPlayer; }
        }

        internal Player PlayerTwo
        {
            get { return this.m_SecondPlayer; }
        }

        internal void SwitchTurn()
        {
            m_Turn *= -1;
        }

        internal bool MakeMove(int i_ColToInsert)
        {
            if (m_Turn == k_PlayerOneMove)
            {
                if (playerMoveResult(m_FirstPlayer, i_ColToInsert))
                {
                    m_GameOver = true;
                    updatePoint(m_FirstPlayer);
                }
            }
            else
            {
                if (playerMoveResult(m_SecondPlayer, i_ColToInsert))
                {
                    m_GameOver = true;
                    updatePoint(m_SecondPlayer);
                }
            }

            return m_GameOver;
        }

        private bool playerMoveResult(Player i_Player, int i_ColToInsert)
        {
            bool victory = false;

            int rowToInsert = findRowToInsert(i_ColToInsert);
            insertToBoard(rowToInsert, i_ColToInsert, i_Player.Symbol);
            checkFullColumn(i_ColToInsert);
            if (checkIfVictory(rowToInsert, i_ColToInsert, i_Player.Symbol))
            {
                victory = true;
            }

            return victory;
        }

        internal bool ComputerMove()
        {
            int bestCol = -1;
            
            for (int col = 0; col < r_BoardWidth; col++)
            {
                if (m_NumberOfCols[col].Enabled)
                {
                    if (wouldThisMoveWin(col, m_SecondPlayer.Symbol))
                    {
                        bestCol = col;
                        break;
                    }
                }
            }
            
            if (bestCol == -1)
            {
                for (int col = 0; col < r_BoardWidth; col++)
                {
                    if (m_NumberOfCols[col].Enabled)
                    {
                        if (wouldThisMoveWin(col, m_FirstPlayer.Symbol))
                        {
                            bestCol = col;
                            break;
                        }
                    }
                }
            }
            
            if (bestCol == -1)
            {
                bestCol = findBestStrategicColumn();
            }

            bool checkComputerWin = MakeMove(bestCol);
            checkFullColumn(bestCol);
            return checkComputerWin;
        }

        private bool wouldThisMoveWin(int i_Column, char i_Symbol)
        {
            int rowToInsert = findRowToInsert(i_Column);
            insertToBoard(rowToInsert, i_Column, i_Symbol);
            bool wouldWin = checkIfVictory(rowToInsert, i_Column, i_Symbol);
            m_ButtonsBoard[rowToInsert, i_Column].Text = "";
            
            return wouldWin;
        }

        private int findBestStrategicColumn()
        {
            int center = r_BoardWidth / 2;
            
            if (m_NumberOfCols[center].Enabled)
            {
                return center;
            }
            
            for (int offset = 1; offset <= center; offset++)
            {
                if (center - offset >= 0 && m_NumberOfCols[center - offset].Enabled)
                {
                    return center - offset;
                }

                if (center + offset < r_BoardWidth && m_NumberOfCols[center + offset].Enabled)
                {
                    return center + offset;
                }
            }
            
            for (int col = 0; col < r_BoardWidth; col++)
            {
                if (m_NumberOfCols[col].Enabled)
                {
                    return col;
                }
            }
            
            return 0;
        }

        private int findRowToInsert(int i_Column)
        {
            int rowFound = 0;

            for (int i = r_BoardHeight - 1; i >= 0; i--)
            {
                if (m_ButtonsBoard[i, i_Column].Text == "")
                {
                    rowFound = i;
                    break;
                }
            }

            return rowFound;
        }

        private void insertToBoard(int i_Row, int i_Column, char i_PlayerSymbol)
        {
            m_ButtonsBoard[i_Row, i_Column].Text = i_PlayerSymbol.ToString();
        }

        private void checkFullColumn(int i_Column)
        {
            if (m_ButtonsBoard[0, i_Column].Text != "")
            {
                m_NumberOfCols[i_Column].Enabled = false;
            }
        }

        internal bool IsBoardFull()
        {
            bool fullBoard = true;
            for (int i = 0; i < r_BoardWidth; i++)
            {
                if (m_ButtonsBoard[0, i].Text == "")
                {
                    fullBoard = false;
                    break;
                }
            }

            return fullBoard;
        }

        private bool checkIfVictory(int i_Row, int i_Column, char i_PlayerSymbol)
        {
            return checkRow(i_Row, i_PlayerSymbol) || checkColumn(i_Column, i_PlayerSymbol) || checkFirstDiagon(i_Row, i_Column, i_PlayerSymbol) || checkSecondDiagon(i_Row, i_Column, i_PlayerSymbol);
        }

        private bool checkRow(int i_Row, char i_PlayerSymbol)
        {
            bool checkVictory = false;
            int countFourInARow = 0;

            for (int i = 0; i < r_BoardWidth; i++)
            {
                if (m_ButtonsBoard[i_Row, i].Text == i_PlayerSymbol.ToString())
                {
                    countFourInARow++;
                    if (countFourInARow == 4)
                    {
                        checkVictory = true;
                        break;
                    }
                }
                else
                {
                    countFourInARow = 0;
                }
            }

            return checkVictory;
        }

        private bool checkColumn(int i_Column, char i_PlayerSymbol)
        {
            bool checkVictory = false;
            int countFourInARow = 0;

            for (int i = 0; i < r_BoardHeight; i++)
            {
                if (m_ButtonsBoard[i, i_Column].Text == i_PlayerSymbol.ToString())
                {
                    countFourInARow++;
                    if (countFourInARow == 4)
                    {
                        checkVictory = true;
                        break;
                    }
                }
                else
                {
                    countFourInARow = 0;
                }
            }

            return checkVictory;
        }

        private bool checkFirstDiagon(int i_Row, int i_Column, char i_PlayerSymbol)
        {
            bool checkVictory = false;
            int countFourInARow = 0;

            while (i_Row > 0 && i_Column > 0)
            {
                i_Row--;
                i_Column--;
            }

            while (i_Row < r_BoardHeight && i_Column < r_BoardWidth)
            {
                if (m_ButtonsBoard[i_Row, i_Column].Text == i_PlayerSymbol.ToString())
                {
                    countFourInARow++;
                    if (countFourInARow == 4)
                    {
                        checkVictory = true;
                        break;
                    }
                }
                else
                {
                    countFourInARow = 0;
                }

                i_Row++;
                i_Column++;
            }

            return checkVictory;
        }

        private bool checkSecondDiagon(int i_Row, int i_Column, char i_PlayerSymbol)
        {
            bool checkVictory = false;
            int countFourInARow = 0;

            while (i_Row < r_BoardHeight - 1 && i_Column > 0)
            {
                i_Row++;
                i_Column--;
            }

            while (i_Row >= 0 && i_Column < r_BoardWidth)
            {
                if (m_ButtonsBoard[i_Row, i_Column].Text == i_PlayerSymbol.ToString())
                {
                    countFourInARow++;
                    if (countFourInARow == 4)
                    {
                        checkVictory = true;
                        break;
                    }
                }
                else
                {
                    countFourInARow = 0;
                }

                i_Row--;
                i_Column++;
            }

            return checkVictory;
        }

        private void updatePoint(Player i_Player)
        {
            i_Player.Score = i_Player.Score + 1;
        }

        internal void ResetGame()
        {
            boardReset();
            resetColsButtons();
            m_Turn = k_PlayerOneMove;
            m_GameOver = false;
        }

        private void boardReset()
        {
            for (int i = 0; i < r_BoardHeight; i++)
            {
                for (int j = 0; j < r_BoardWidth; j++)
                {
                    m_ButtonsBoard[i, j].Text = "";
                }
            }
        }

        private void resetColsButtons()
        {
            for (int i = 0; i < r_BoardWidth; i++)
            {
                m_NumberOfCols[i].Enabled = true;
            }
        }
    }
}
