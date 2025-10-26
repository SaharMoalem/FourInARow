namespace FourInARowLogic
{
    class Player
    {
        private readonly string m_PlayerName;
        private int m_PlayerScore;
        private readonly char m_PlayerSymbol;

        internal Player(string i_PlayerName, int i_Score, char i_PlayerSymbol)
        {
            this.m_PlayerName = i_PlayerName;
            this.m_PlayerScore = i_Score;
            this.m_PlayerSymbol = i_PlayerSymbol;
        }

        internal string PlayerName
        {
            get { return this.m_PlayerName; }
        }

        internal int Score
        {
            get { return this.m_PlayerScore; }

            set { this.m_PlayerScore = value; }
        }

        internal char Symbol
        {
            get { return this.m_PlayerSymbol; }
        }
    }
}
