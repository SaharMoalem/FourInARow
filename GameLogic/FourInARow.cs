using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FourInARowLogic
{
    internal partial class FourInARow : Form
    {
        private Player m_PlayerOne;
        private Player m_PlayerTwo;
        private Label m_PlayerOneLabel;
        private Label m_PlayerTwoLabel;
        private bool m_IsComputer;
        private GameSettings m_GameSettings;
        private Game m_Game;
        private Button[] m_NumberOfCols;
        private Button[,] m_BoardButtons;
        private const string k_WinBoxName = "A Win!";
        private const string k_TieBoxName = "A Tie!";

        internal FourInARow(GameSettings i_GameSettings)
        {
            InitializeComponent();
            this.m_GameSettings = i_GameSettings;
            this.m_IsComputer = !m_GameSettings.ComputerOrFriend;
            this.m_NumberOfCols = new Button[m_GameSettings.BoardWidth];
            this.m_BoardButtons = new Button[m_GameSettings.BoardHeight, m_GameSettings.BoardWidth];
            m_PlayerOneLabel = new Label();
            m_PlayerTwoLabel = new Label();
        }

        internal void Init()
        {
            setPlayers();
            m_Game = new Game(m_PlayerOne, m_PlayerTwo, m_BoardButtons, m_NumberOfCols, m_GameSettings.BoardHeight, m_GameSettings.BoardWidth);
            createBoard();
            this.ShowDialog();
        }

        private void setPlayers()
        {
            m_PlayerOne = new Player(m_GameSettings.FirstPlayerName, 0, 'O');
            m_PlayerTwo = new Player(m_GameSettings.SecondPlayerName, 0, 'X');
        }

        private void createBoard()
        {
            int prevRight = 0;
            int prevTop = 0;

            for (int i = -1; i < m_GameSettings.BoardHeight; i++)
            {
                for (int j = 0; j < m_GameSettings.BoardWidth; j++)
                {
                    if (i == -1)
                    {
                        createColNumber(j, out m_NumberOfCols[j]);
                        m_NumberOfCols[j].Top = prevTop + 8;
                        m_NumberOfCols[j].Left = prevRight + 8;
                        m_NumberOfCols[j].Click += new EventHandler(colButton_Click);
                        Controls.Add(this.m_NumberOfCols[j]);
                        prevRight = m_NumberOfCols[j].Right;
                        if (j == m_GameSettings.BoardWidth - 1)
                        {
                            prevTop = m_NumberOfCols[j].Bottom;
                        }         
                    }
                    else
                    {
                        createBoardIndex(i, j, out m_BoardButtons[i, j]);
                        m_BoardButtons[i, j].Top = prevTop + 8;
                        m_BoardButtons[i, j].Left = prevRight + 8;
                        Controls.Add(this.m_BoardButtons[i, j]);
                        prevRight = m_BoardButtons[i, j].Right;
                        if (j == m_GameSettings.BoardWidth - 1)
                        {
                            prevTop = m_BoardButtons[i, j].Bottom;
                        }
                    }
                }

                prevRight = 0;
            }

            Button boardBottom = m_BoardButtons[m_GameSettings.BoardHeight - 1, 0];
            this.ClientSize = new Size(boardBottom.Right + 16, boardBottom.Bottom + 50);
            setNamesAndUpdateScoresLabels();
            displayPlayersLabels(boardBottom.Bottom);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void createColNumber(int i_Column, out Button io_CurrentButton)
        {
            io_CurrentButton = new Button();
            io_CurrentButton.Size = new Size(30, 20);
            io_CurrentButton.Text = string.Format("{0}", i_Column + 1);
            return;
        }

        private void createBoardIndex(int i_Row, int i_Column, out Button io_CurrentButton)
        {
            io_CurrentButton = new Button();
            io_CurrentButton.Size = new Size(30, 30);
            return;
        }

        private void displayPlayersLabels(int i_TopLabel)
        {
            m_PlayerOneLabel.AutoSize = true;
            m_PlayerTwoLabel.AutoSize = true;
            m_PlayerTwoLabel.Left = (int)(this.Width / 2) - 10;
            m_PlayerTwoLabel.Top = i_TopLabel + 16;
            m_PlayerOneLabel.Left = m_PlayerTwoLabel.Left - (int)(m_PlayerOneLabel.Width / 1.5);
            m_PlayerOneLabel.Top = i_TopLabel + 16;
            this.Controls.Add(m_PlayerOneLabel);
            this.Controls.Add(m_PlayerTwoLabel);
        }

        private void colButton_Click(object sender, EventArgs e)
        {
            bool isGameOver = false;

            string numberString = (sender as Button).Text;
            int numberofCol = numberString[0] - '0' - 1;
            isGameOver = m_Game.MakeMove(numberofCol);
            if (isGameOver)
            {
                winnerMessage();
                return;
            }

            if (m_Game.IsBoardFull())
            {
                tieMessage();
                return;
            }

            m_Game.SwitchTurn();
            // $G$ DSN-999 (-5) the ui should not know what is AI - the game manger in the logic section should use ai in computer turns.
            if (m_IsComputer)
            {
                isGameOver = m_Game.ComputerMove();
                if (isGameOver)
                {
                    winnerMessage();
                    return;
                }

                if (m_Game.IsBoardFull())
                {
                    tieMessage();
                    return;
                }

                m_Game.SwitchTurn();
            }
        }

        private void setNamesAndUpdateScoresLabels()
        {
            m_PlayerOneLabel.Text = string.Format("{0}: {1}", m_Game.PlayerOne.PlayerName, m_Game.PlayerOne.Score);
            m_PlayerTwoLabel.Text = string.Format("{0}: {1}", m_Game.PlayerTwo.PlayerName, m_Game.PlayerTwo.Score);
        }

        private void winnerMessage()
        {
            Player winner;

            if (m_Game.Turn == 1)
            {
                winner = m_PlayerOne;
            }
            else
            {
                winner = m_PlayerTwo;
            }

            setNamesAndUpdateScoresLabels();
            string winnerText = string.Format("{0} Won!!{1}Another Round?", winner.PlayerName, Environment.NewLine);
            showMessageBox(winnerText, k_WinBoxName);
        }

        private void tieMessage()
        {
            string tieText = string.Format("Tie!!{0}Another Round?", Environment.NewLine);
            showMessageBox(tieText, k_TieBoxName);
        }

        private void showMessageBox(string i_Message, string i_BoxName)
        {
            var result = MessageBox.Show(i_Message, i_BoxName, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                this.Close();
            }
            else
            {
                m_Game.ResetGame();
            }
        }
    }
}
