using System.Text.RegularExpressions;

namespace FootballLeagueApp.Models
{
    public class Referee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string? Category { get; set; }
        public string? Phone { get; set; }

        public List<Match> Matches { get; set; } = new();
    }
}