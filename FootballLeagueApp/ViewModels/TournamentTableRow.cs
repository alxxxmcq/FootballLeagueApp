namespace FootballLeagueApp.ViewModels
{
    public class TournamentTableRow
    {
        public int Place { get; set; }
        public string TeamName { get; set; }

        public int Games { get; set; }
        public int Wins { get; set; }
        public int Draws { get; set; }
        public int Losses { get; set; }

        public int GoalsFor { get; set; }
        public int GoalsAgainst { get; set; }

        public int GoalDifference => GoalsFor - GoalsAgainst;

        public int Points { get; set; }
    }
}