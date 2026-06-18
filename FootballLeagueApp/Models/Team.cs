using System.Numerics;

namespace FootballLeagueApp.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string? CoachName { get; set; }
        public int? FoundedYear { get; set; }
        public string? Description { get; set; }

        public List<Player> Players { get; set; } = new();
    }
}