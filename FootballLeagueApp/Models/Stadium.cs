using System.Text.RegularExpressions;

namespace FootballLeagueApp.Models
{
    public class Stadium
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Address { get; set; }
        public int? Capacity { get; set; }

        public List<Match> Matches { get; set; } = new();
    }
}