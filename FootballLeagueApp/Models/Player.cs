namespace FootballLeagueApp.Models
{
    public class Player
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? Number { get; set; }

        public int PositionId { get; set; }
        public Position Position { get; set; }

        public int TeamId { get; set; }
        public Team Team { get; set; }

        public int Goals { get; set; }
        public int Assists { get; set; }
        public int YellowCards { get; set; }
        public int RedCards { get; set; }
    }
}