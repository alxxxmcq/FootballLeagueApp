using System.Text.RegularExpressions;

namespace FootballLeagueApp.Models
{
    public class MatchStatus
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Match> Matches { get; set; } = new();
    }
}