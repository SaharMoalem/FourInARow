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
    internal partial class GameSettings : Form
    {
        private string m_FirstPlayerName;
        private string m_SecondPlayerName;
        private int m_BoardHeight;
        private int m_BoardWidth;

        internal GameSettings()
        {
            InitializeComponent();
            this.ShowDialog();
        }

        internal string FirstPlayerName
        {
            get { return m_FirstPlayerName; }
        }

        internal string SecondPlayerName
        {
            get { return m_SecondPlayerName; }
        }

        internal int BoardHeight
        {
            get { return m_BoardHeight; }
        }

        internal int BoardWidth
        {
            get { return m_BoardWidth; }
        }

        internal bool ComputerOrFriend
        {
            get { return playerTwoCheck.Checked; }
        }

        private void computerCheckBox_Click(object sender, EventArgs e)
        {
            if(playerTwoCheck.Checked == true)
            {
                playerTwoTextBox.Enabled = true;
                playerTwoTextBox.Text = "";
            }
            else
            {
                playerTwoTextBox.Enabled = false;
                playerTwoTextBox.Text = "[Computer]";
            }
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            m_BoardHeight = (int)rowsUpDown.Value;
            m_BoardWidth = (int)colsUpDown.Value;
            m_FirstPlayerName = playerOneTextBox.Text;
            m_SecondPlayerName = playerTwoTextBox.Text;
            FourInARow fourInARowGame = new FourInARow(this);
            this.Visible = false; 
            fourInARowGame.Init();
            this.FormClosing -= new FormClosingEventHandler(this.buttonStart_Click);
        }
    }
}
