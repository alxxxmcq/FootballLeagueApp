using System;
using System.Linq;
using System.Windows;
using FootballLeagueApp.Data;
using FootballLeagueApp.Models;
using FootballLeagueApp.Views;
using Microsoft.EntityFrameworkCore;
using FootballLeagueApp.ViewModels;
using System.Collections.Generic;

namespace FootballLeagueApp
{
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;

        private bool IsAdmin => _currentUser.Role?.Name == "Администратор";
        private bool IsManager => _currentUser.Role?.Name == "Менеджер";
        private bool CanEdit => IsAdmin || IsManager;
        private bool CanDelete => IsAdmin;

        public MainWindow(User currentUser)
        {
            InitializeComponent();

            _currentUser = currentUser;

            Title = $"Любительская футбольная лига — {_currentUser.FullName} ({_currentUser.Role?.Name})";

            AddUserAction("Вход в систему", $"Пользователь {_currentUser.FullName} вошёл в систему");

            LoadTeams();
            LoadPlayers();
            LoadMatches();
            LoadStadiums();
            LoadReferees();
            LoadUserActions();
            LoadStatistics();
            LoadTournamentTable();
        }

        private bool CheckEditAccess()
        {
            if (!CanEdit)
            {
                MessageBox.Show("У вас нет прав на добавление или изменение данных.");
                return false;
            }

            return true;
        }

        private bool CheckDeleteAccess()
        {
            if (!CanDelete)
            {
                MessageBox.Show("Удаление доступно только администратору.");
                return false;
            }

            return true;
        }

        private void AddUserAction(string actionType, string details)
        {
            try
            {
                using FootballLeagueContext db = new FootballLeagueContext();

                UserAction action = new UserAction
                {
                    UserId = _currentUser.Id,
                    ActionType = actionType,
                    Details = details,
                    CreatedAt = DateTime.Now
                };

                db.UserActions.Add(action);
                db.SaveChanges();
            }
            catch
            {
                // Журнал не должен ломать основную работу приложения
            }
        }

        private void LoadUserActions()
        {
            try
            {
                using FootballLeagueContext db = new FootballLeagueContext();

                UserActionsDataGrid.ItemsSource = db.UserActions
                    .AsNoTracking()
                    .Include(a => a.User)
                    .OrderByDescending(a => a.CreatedAt)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке журнала действий: " + ex.Message);
            }
        }

        private void LoadTeams(string searchText = "")
        {
            using FootballLeagueContext db = new FootballLeagueContext();

            var query = db.Teams
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                query = query.Where(t =>
                    t.Name.ToLower().Contains(searchText) ||
                    t.City.ToLower().Contains(searchText));
            }

            TeamsDataGrid.ItemsSource = query
                .OrderBy(t => t.Name)
                .ToList();
        }

        private void LoadPlayers(string searchText = "")
        {
            using FootballLeagueContext db = new FootballLeagueContext();

            var query = db.Players
                .AsNoTracking()
                .Include(p => p.Team)
                .Include(p => p.Position)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                query = query.Where(p =>
                    p.FullName.ToLower().Contains(searchText) ||
                    p.Team.Name.ToLower().Contains(searchText) ||
                    p.Position.Name.ToLower().Contains(searchText));
            }

            PlayersDataGrid.ItemsSource = query
                .OrderBy(p => p.FullName)
                .ToList();
        }

        private void LoadMatches(string searchText = "")
        {
            using FootballLeagueContext db = new FootballLeagueContext();

            var query = db.Matches
                .AsNoTracking()
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.Stadium)
                .Include(m => m.Referee)
                .Include(m => m.Status)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                query = query.Where(m =>
                    m.HomeTeam.Name.ToLower().Contains(searchText) ||
                    m.AwayTeam.Name.ToLower().Contains(searchText) ||
                    m.Stadium.Name.ToLower().Contains(searchText) ||
                    m.Referee.FullName.ToLower().Contains(searchText) ||
                    m.Status.Name.ToLower().Contains(searchText));
            }

            MatchesDataGrid.ItemsSource = query
                .OrderBy(m => m.MatchDate)
                .ToList();
        }

        private void LoadStadiums(string searchText = "")
        {
            using FootballLeagueContext db = new FootballLeagueContext();

            var query = db.Stadiums
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                query = query.Where(s =>
                    s.Name.ToLower().Contains(searchText) ||
                    s.Address.ToLower().Contains(searchText));
            }

            StadiumsDataGrid.ItemsSource = query
                .OrderBy(s => s.Name)
                .ToList();
        }

        private void LoadReferees(string searchText = "")
        {
            using FootballLeagueContext db = new FootballLeagueContext();

            var query = db.Referees
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                query = query.Where(r =>
                    r.FullName.ToLower().Contains(searchText) ||
                    (r.Category != null && r.Category.ToLower().Contains(searchText)) ||
                    (r.Phone != null && r.Phone.ToLower().Contains(searchText)));
            }

            RefereesDataGrid.ItemsSource = query
                .OrderBy(r => r.FullName)
                .ToList();
        }

        private void RefreshTeamsButton_Click(object sender, RoutedEventArgs e) => LoadTeams();
        private void RefreshPlayersButton_Click(object sender, RoutedEventArgs e) => LoadPlayers();
        private void RefreshMatchesButton_Click(object sender, RoutedEventArgs e) => LoadMatches();
        private void RefreshStadiumsButton_Click(object sender, RoutedEventArgs e) => LoadStadiums();
        private void RefreshRefereesButton_Click(object sender, RoutedEventArgs e) => LoadReferees();
        private void RefreshUserActionsButton_Click(object sender, RoutedEventArgs e) => LoadUserActions();
        private void TeamSearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            LoadTeams(TeamSearchTextBox.Text);
        }
        private void PlayerSearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            LoadPlayers(PlayerSearchTextBox.Text);
        }
        private void RefereeSearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            LoadReferees(RefereeSearchTextBox.Text);
        }

        private void ResetRefereeSearchButton_Click(object sender, RoutedEventArgs e)
        {
            RefereeSearchTextBox.Text = "";
            LoadReferees();
        }

        private void ResetPlayerSearchButton_Click(object sender, RoutedEventArgs e)
        {
            PlayerSearchTextBox.Text = "";
            LoadPlayers();
        }
        private void MatchSearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            LoadMatches(MatchSearchTextBox.Text);
        }

        private void ResetMatchSearchButton_Click(object sender, RoutedEventArgs e)
        {
            MatchSearchTextBox.Text = "";
            LoadMatches();
        }

        private void ResetTeamSearchButton_Click(object sender, RoutedEventArgs e)
        {
            TeamSearchTextBox.Text = "";
            LoadTeams();
        }
        private void StadiumSearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            LoadStadiums(StadiumSearchTextBox.Text);
        }

        private void ResetStadiumSearchButton_Click(object sender, RoutedEventArgs e)
        {
            StadiumSearchTextBox.Text = "";
            LoadStadiums();
        }

        private void AddTeamButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEditAccess()) return;

            AddEditTeamWindow window = new AddEditTeamWindow { Owner = this };

            if (window.ShowDialog() == true)
            {
                using FootballLeagueContext db = new FootballLeagueContext();

                db.Teams.Add(window.Team);
                db.SaveChanges();

                AddUserAction("Добавление команды", $"Добавлена команда: {window.Team.Name}");

                LoadTeams();
                LoadPlayers();
                LoadMatches();
                LoadUserActions();
            }
        }

        private void EditTeamButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEditAccess()) return;

            Team? selectedTeam = TeamsDataGrid.SelectedItem as Team;

            if (selectedTeam == null)
            {
                MessageBox.Show("Выберите команду для изменения.");
                return;
            }

            using FootballLeagueContext db = new FootballLeagueContext();

            Team? team = db.Teams.FirstOrDefault(t => t.Id == selectedTeam.Id);

            if (team == null)
            {
                MessageBox.Show("Команда не найдена в базе данных.");
                return;
            }

            AddEditTeamWindow window = new AddEditTeamWindow(team) { Owner = this };

            if (window.ShowDialog() == true)
            {
                db.SaveChanges();

                AddUserAction("Изменение команды", $"Изменена команда: {team.Name}");

                LoadTeams();
                LoadPlayers();
                LoadMatches();
                LoadUserActions();
            }
        }

        private void DeleteTeamButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckDeleteAccess()) return;

            Team? selectedTeam = TeamsDataGrid.SelectedItem as Team;

            if (selectedTeam == null)
            {
                MessageBox.Show("Выберите команду для удаления.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Вы действительно хотите удалить команду \"{selectedTeam.Name}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            using FootballLeagueContext db = new FootballLeagueContext();

            Team? team = db.Teams.FirstOrDefault(t => t.Id == selectedTeam.Id);

            if (team == null)
            {
                MessageBox.Show("Команда не найдена в базе данных.");
                return;
            }

            bool hasPlayers = db.Players.Any(p => p.TeamId == team.Id);
            bool hasMatches = db.Matches.Any(m => m.HomeTeamId == team.Id || m.AwayTeamId == team.Id);

            if (hasPlayers || hasMatches)
            {
                MessageBox.Show("Нельзя удалить команду, так как с ней связаны игроки или матчи.");
                return;
            }

            string teamName = team.Name;

            db.Teams.Remove(team);
            db.SaveChanges();

            AddUserAction("Удаление команды", $"Удалена команда: {teamName}");

            LoadTeams();
            LoadPlayers();
            LoadMatches();
            LoadUserActions();
        }

        private void AddPlayerButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEditAccess()) return;

            using FootballLeagueContext db = new FootballLeagueContext();

            var teams = db.Teams.AsNoTracking().OrderBy(t => t.Name).ToList();
            var positions = db.Positions.AsNoTracking().OrderBy(p => p.Id).ToList();

            AddEditPlayerWindow window = new AddEditPlayerWindow(teams, positions) { Owner = this };

            if (window.ShowDialog() == true)
            {
                db.Players.Add(window.Player);
                db.SaveChanges();

                AddUserAction("Добавление игрока", $"Добавлен игрок: {window.Player.FullName}");

                LoadPlayers();
                LoadUserActions();
            }
        }

        private void EditPlayerButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEditAccess()) return;

            Player? selectedPlayer = PlayersDataGrid.SelectedItem as Player;

            if (selectedPlayer == null)
            {
                MessageBox.Show("Выберите игрока для изменения.");
                return;
            }

            using FootballLeagueContext db = new FootballLeagueContext();

            Player? player = db.Players.FirstOrDefault(p => p.Id == selectedPlayer.Id);

            if (player == null)
            {
                MessageBox.Show("Игрок не найден в базе данных.");
                return;
            }

            var teams = db.Teams.AsNoTracking().OrderBy(t => t.Name).ToList();
            var positions = db.Positions.AsNoTracking().OrderBy(p => p.Id).ToList();

            AddEditPlayerWindow window = new AddEditPlayerWindow(player, teams, positions) { Owner = this };

            if (window.ShowDialog() == true)
            {
                db.SaveChanges();

                AddUserAction("Изменение игрока", $"Изменён игрок: {player.FullName}");

                LoadPlayers();
                LoadUserActions();
            }
        }

        private void DeletePlayerButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckDeleteAccess()) return;

            Player? selectedPlayer = PlayersDataGrid.SelectedItem as Player;

            if (selectedPlayer == null)
            {
                MessageBox.Show("Выберите игрока для удаления.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Вы действительно хотите удалить игрока \"{selectedPlayer.FullName}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            using FootballLeagueContext db = new FootballLeagueContext();

            Player? player = db.Players.FirstOrDefault(p => p.Id == selectedPlayer.Id);

            if (player == null)
            {
                MessageBox.Show("Игрок не найден в базе данных.");
                return;
            }

            string playerName = player.FullName;

            db.Players.Remove(player);
            db.SaveChanges();

            AddUserAction("Удаление игрока", $"Удалён игрок: {playerName}");

            LoadPlayers();
            LoadUserActions();
        }

        private void AddMatchButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEditAccess()) return;

            using FootballLeagueContext db = new FootballLeagueContext();

            var teams = db.Teams.AsNoTracking().OrderBy(t => t.Name).ToList();
            var stadiums = db.Stadiums.AsNoTracking().OrderBy(s => s.Name).ToList();
            var referees = db.Referees.AsNoTracking().OrderBy(r => r.FullName).ToList();
            var statuses = db.MatchStatuses.AsNoTracking().OrderBy(s => s.Id).ToList();

            AddEditMatchWindow window = new AddEditMatchWindow(teams, stadiums, referees, statuses) { Owner = this };

            if (window.ShowDialog() == true)
            {
                db.Matches.Add(window.Match);
                db.SaveChanges();

                AddUserAction("Добавление матча", "Добавлен новый матч");

                LoadMatches();
                LoadUserActions();
            }
        }

        private void EditMatchButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEditAccess()) return;

            Match? selectedMatch = MatchesDataGrid.SelectedItem as Match;

            if (selectedMatch == null)
            {
                MessageBox.Show("Выберите матч для изменения.");
                return;
            }

            using FootballLeagueContext db = new FootballLeagueContext();

            Match? match = db.Matches.FirstOrDefault(m => m.Id == selectedMatch.Id);

            if (match == null)
            {
                MessageBox.Show("Матч не найден в базе данных.");
                return;
            }

            var teams = db.Teams.AsNoTracking().OrderBy(t => t.Name).ToList();
            var stadiums = db.Stadiums.AsNoTracking().OrderBy(s => s.Name).ToList();
            var referees = db.Referees.AsNoTracking().OrderBy(r => r.FullName).ToList();
            var statuses = db.MatchStatuses.AsNoTracking().OrderBy(s => s.Id).ToList();

            AddEditMatchWindow window = new AddEditMatchWindow(match, teams, stadiums, referees, statuses) { Owner = this };

            if (window.ShowDialog() == true)
            {
                db.SaveChanges();

                AddUserAction("Изменение матча", $"Изменён матч ID: {match.Id}");

                LoadMatches();
                LoadUserActions();
            }
        }

        private void DeleteMatchButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckDeleteAccess()) return;

            Match? selectedMatch = MatchesDataGrid.SelectedItem as Match;

            if (selectedMatch == null)
            {
                MessageBox.Show("Выберите матч для удаления.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите удалить выбранный матч?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            using FootballLeagueContext db = new FootballLeagueContext();

            Match? match = db.Matches.FirstOrDefault(m => m.Id == selectedMatch.Id);

            if (match == null)
            {
                MessageBox.Show("Матч не найден в базе данных.");
                return;
            }

            int matchId = match.Id;

            db.Matches.Remove(match);
            db.SaveChanges();

            AddUserAction("Удаление матча", $"Удалён матч ID: {matchId}");

            LoadMatches();
            LoadUserActions();
        }

        private void AddStadiumButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEditAccess()) return;

            AddEditStadiumWindow window = new AddEditStadiumWindow { Owner = this };

            if (window.ShowDialog() == true)
            {
                using FootballLeagueContext db = new FootballLeagueContext();

                db.Stadiums.Add(window.Stadium);
                db.SaveChanges();

                AddUserAction("Добавление стадиона", $"Добавлен стадион: {window.Stadium.Name}");

                LoadStadiums();
                LoadMatches();
                LoadUserActions();
            }
        }

        private void EditStadiumButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEditAccess()) return;

            Stadium? selectedStadium = StadiumsDataGrid.SelectedItem as Stadium;

            if (selectedStadium == null)
            {
                MessageBox.Show("Выберите стадион для изменения.");
                return;
            }

            using FootballLeagueContext db = new FootballLeagueContext();

            Stadium? stadium = db.Stadiums.FirstOrDefault(s => s.Id == selectedStadium.Id);

            if (stadium == null)
            {
                MessageBox.Show("Стадион не найден в базе данных.");
                return;
            }

            AddEditStadiumWindow window = new AddEditStadiumWindow(stadium) { Owner = this };

            if (window.ShowDialog() == true)
            {
                db.SaveChanges();

                AddUserAction("Изменение стадиона", $"Изменён стадион: {stadium.Name}");

                LoadStadiums();
                LoadMatches();
                LoadUserActions();
            }
        }

        private void DeleteStadiumButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckDeleteAccess()) return;

            Stadium? selectedStadium = StadiumsDataGrid.SelectedItem as Stadium;

            if (selectedStadium == null)
            {
                MessageBox.Show("Выберите стадион для удаления.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Вы действительно хотите удалить стадион \"{selectedStadium.Name}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            using FootballLeagueContext db = new FootballLeagueContext();

            Stadium? stadium = db.Stadiums.FirstOrDefault(s => s.Id == selectedStadium.Id);

            if (stadium == null)
            {
                MessageBox.Show("Стадион не найден в базе данных.");
                return;
            }

            bool hasMatches = db.Matches.Any(m => m.StadiumId == stadium.Id);

            if (hasMatches)
            {
                MessageBox.Show("Нельзя удалить стадион, так как с ним связаны матчи.");
                return;
            }

            string stadiumName = stadium.Name;

            db.Stadiums.Remove(stadium);
            db.SaveChanges();

            AddUserAction("Удаление стадиона", $"Удалён стадион: {stadiumName}");

            LoadStadiums();
            LoadMatches();
            LoadUserActions();
        }

        private void AddRefereeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEditAccess()) return;

            AddEditRefereeWindow window = new AddEditRefereeWindow { Owner = this };

            if (window.ShowDialog() == true)
            {
                using FootballLeagueContext db = new FootballLeagueContext();

                db.Referees.Add(window.Referee);
                db.SaveChanges();

                AddUserAction("Добавление судьи", $"Добавлен судья: {window.Referee.FullName}");

                LoadReferees();
                LoadMatches();
                LoadUserActions();
            }
        }

        private void EditRefereeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckEditAccess()) return;

            Referee? selectedReferee = RefereesDataGrid.SelectedItem as Referee;

            if (selectedReferee == null)
            {
                MessageBox.Show("Выберите судью для изменения.");
                return;
            }

            using FootballLeagueContext db = new FootballLeagueContext();

            Referee? referee = db.Referees.FirstOrDefault(r => r.Id == selectedReferee.Id);

            if (referee == null)
            {
                MessageBox.Show("Судья не найден в базе данных.");
                return;
            }

            AddEditRefereeWindow window = new AddEditRefereeWindow(referee) { Owner = this };

            if (window.ShowDialog() == true)
            {
                db.SaveChanges();

                AddUserAction("Изменение судьи", $"Изменён судья: {referee.FullName}");

                LoadReferees();
                LoadMatches();
                LoadUserActions();
            }
        }

        private void DeleteRefereeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckDeleteAccess()) return;

            Referee? selectedReferee = RefereesDataGrid.SelectedItem as Referee;

            if (selectedReferee == null)
            {
                MessageBox.Show("Выберите судью для удаления.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Вы действительно хотите удалить судью \"{selectedReferee.FullName}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            using FootballLeagueContext db = new FootballLeagueContext();

            Referee? referee = db.Referees.FirstOrDefault(r => r.Id == selectedReferee.Id);

            if (referee == null)
            {
                MessageBox.Show("Судья не найден в базе данных.");
                return;
            }

            bool hasMatches = db.Matches.Any(m => m.RefereeId == referee.Id);

            if (hasMatches)
            {
                MessageBox.Show("Нельзя удалить судью, так как с ним связаны матчи.");
                return;
            }

            string refereeName = referee.FullName;

            db.Referees.Remove(referee);
            db.SaveChanges();

            AddUserAction("Удаление судьи", $"Удалён судья: {refereeName}");

            LoadReferees();
            LoadMatches();
            LoadUserActions();
        }
        private void LoadStatistics()
        {
            using FootballLeagueContext db = new FootballLeagueContext();

            int teamsCount = db.Teams.Count();
            int playersCount = db.Players.Count();
            int matchesCount = db.Matches.Count();
            int stadiumsCount = db.Stadiums.Count();
            int refereesCount = db.Referees.Count();

            Player? bestScorer = db.Players
                .AsNoTracking()
                .OrderByDescending(p => p.Goals)
                .FirstOrDefault();

            Player? bestAssistant = db.Players
                .AsNoTracking()
                .OrderByDescending(p => p.Assists)
                .FirstOrDefault();

            int totalGoals = db.Matches
                .Where(m => m.HomeScore != null && m.AwayScore != null)
                .Sum(m => (m.HomeScore ?? 0) + (m.AwayScore ?? 0));

            TeamsCountTextBlock.Text = $"Команд: {teamsCount}";
            PlayersCountTextBlock.Text = $"Игроков: {playersCount}";
            MatchesCountTextBlock.Text = $"Матчей: {matchesCount}";
            StadiumsCountTextBlock.Text = $"Стадионов: {stadiumsCount}";
            RefereesCountTextBlock.Text = $"Судей: {refereesCount}";

            BestScorerTextBlock.Text = bestScorer != null
                ? $"Лучший бомбардир: {bestScorer.FullName} — {bestScorer.Goals} гол(ов)"
                : "Лучший бомбардир: нет данных";

            BestAssistantTextBlock.Text = bestAssistant != null
                ? $"Лучший ассистент: {bestAssistant.FullName} — {bestAssistant.Assists} передач"
                : "Лучший ассистент: нет данных";

            TotalGoalsTextBlock.Text = $"Всего голов в матчах: {totalGoals}";
        }

        private void RefreshStatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            LoadStatistics();
        }
        private void LoadTournamentTable()
        {
            using FootballLeagueContext db = new FootballLeagueContext();

            List<TournamentTableRow> table = db.Teams
                .AsNoTracking()
                .Select(t => new TournamentTableRow
                {
                    TeamName = t.Name
                })
                .ToList();

            var matches = db.Matches
                .AsNoTracking()
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.Status)
                .Where(m => m.Status.Name == "Завершён"
                            && m.HomeScore != null
                            && m.AwayScore != null)
                .ToList();

            foreach (var match in matches)
            {
                TournamentTableRow? homeTeam = table.FirstOrDefault(t => t.TeamName == match.HomeTeam.Name);
                TournamentTableRow? awayTeam = table.FirstOrDefault(t => t.TeamName == match.AwayTeam.Name);

                if (homeTeam == null || awayTeam == null)
                {
                    continue;
                }

                int homeScore = match.HomeScore ?? 0;
                int awayScore = match.AwayScore ?? 0;

                homeTeam.Games++;
                awayTeam.Games++;

                homeTeam.GoalsFor += homeScore;
                homeTeam.GoalsAgainst += awayScore;

                awayTeam.GoalsFor += awayScore;
                awayTeam.GoalsAgainst += homeScore;

                if (homeScore > awayScore)
                {
                    homeTeam.Wins++;
                    homeTeam.Points += 3;

                    awayTeam.Losses++;
                }
                else if (homeScore < awayScore)
                {
                    awayTeam.Wins++;
                    awayTeam.Points += 3;

                    homeTeam.Losses++;
                }
                else
                {
                    homeTeam.Draws++;
                    awayTeam.Draws++;

                    homeTeam.Points += 1;
                    awayTeam.Points += 1;
                }
            }

            table = table
                .OrderByDescending(t => t.Points)
                .ThenByDescending(t => t.GoalDifference)
                .ThenByDescending(t => t.GoalsFor)
                .ThenBy(t => t.TeamName)
                .ToList();

            for (int i = 0; i < table.Count; i++)
            {
                table[i].Place = i + 1;
            }

            TournamentTableDataGrid.ItemsSource = table;
        }

        private void RefreshTournamentTableButton_Click(object sender, RoutedEventArgs e)
        {
            LoadTournamentTable();
        }
    }
}