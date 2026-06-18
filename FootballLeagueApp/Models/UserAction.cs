namespace FootballLeagueApp.Models
{
    public class UserAction
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public string ActionType { get; set; }
        public string? Details { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}