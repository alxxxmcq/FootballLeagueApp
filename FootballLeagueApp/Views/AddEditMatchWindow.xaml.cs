using System;
using System.Collections.Generic;
using System.Windows;
using FootballLeagueApp.Models;

namespace FootballLeagueApp.Views
{
    public partial class AddEditMatchWindow : Window
    {
        public Match Match { get; private set; }

        public AddEditMatchWindow(
            List<Team> teams,
            List<Stadium> stadiums,
            List<Referee> referees,
            List<MatchStatus> statuses)
        {
            InitializeComponent();

            Match = new Match();

            HomeTeamComboBox.ItemsSource = teams;
            AwayTeamComboBox.ItemsSource = teams;
            StadiumComboBox.ItemsSource = stadiums;
            RefereeComboBox.ItemsSource = referees;
            StatusComboBox.ItemsSource = statuses;

            MatchDatePicker.SelectedDate = DateTime.Today;
            MatchTimeTextBox.Text = "18:00";

            Title = "Добавление матча";
        }

        public AddEditMatchWindow(
            Match match,
            List<Team> teams,
            List<Stadium> stadiums,
            List<Referee> referees,
            List<MatchStatus> statuses)
        {
            InitializeComponent();

            Match = match;

            HomeTeamComboBox.ItemsSource = teams;
            AwayTeamComboBox.ItemsSource = teams;
            StadiumComboBox.ItemsSource = stadiums;
            RefereeComboBox.ItemsSource = referees;
            StatusComboBox.ItemsSource = statuses;

            MatchDatePicker.SelectedDate = Match.MatchDate.Date;
            MatchTimeTextBox.Text = Match.MatchDate.ToString("HH:mm");

            HomeTeamComboBox.SelectedValue = Match.HomeTeamId;
            AwayTeamComboBox.SelectedValue = Match.AwayTeamId;
            StadiumComboBox.SelectedValue = Match.StadiumId;
            RefereeComboBox.SelectedValue = Match.RefereeId;
            StatusComboBox.SelectedValue = Match.StatusId;

            HomeScoreTextBox.Text = Match.HomeScore?.ToString();
            AwayScoreTextBox.Text = Match.AwayScore?.ToString();

            Title = "Редактирование матча";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (MatchDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату матча.");
                return;
            }

            if (!TimeSpan.TryParse(MatchTimeTextBox.Text, out TimeSpan matchTime))
            {
                MessageBox.Show("Введите корректное время матча. Пример: 18:30");
                return;
            }

            if (HomeTeamComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите домашнюю команду.");
                return;
            }

            if (AwayTeamComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите гостевую команду.");
                return;
            }

            int homeTeamId = Convert.ToInt32(HomeTeamComboBox.SelectedValue);
            int awayTeamId = Convert.ToInt32(AwayTeamComboBox.SelectedValue);

            if (homeTeamId == awayTeamId)
            {
                MessageBox.Show("Домашняя и гостевая команда не могут совпадать.");
                return;
            }

            if (StatusComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус матча.");
                return;
            }

            int? homeScore = null;
            int? awayScore = null;

            if (!string.IsNullOrWhiteSpace(HomeScoreTextBox.Text))
            {
                if (!int.TryParse(HomeScoreTextBox.Text, out int parsedHomeScore))
                {
                    MessageBox.Show("Счёт домашней команды должен быть числом.");
                    return;
                }

                homeScore = parsedHomeScore;
            }

            if (!string.IsNullOrWhiteSpace(AwayScoreTextBox.Text))
            {
                if (!int.TryParse(AwayScoreTextBox.Text, out int parsedAwayScore))
                {
                    MessageBox.Show("Счёт гостевой команды должен быть числом.");
                    return;
                }

                awayScore = parsedAwayScore;
            }

            DateTime matchDate = MatchDatePicker.SelectedDate.Value.Date.Add(matchTime);

            Match.MatchDate = matchDate;
            Match.HomeTeamId = homeTeamId;
            Match.AwayTeamId = awayTeamId;
            Match.StadiumId = StadiumComboBox.SelectedValue == null ? null : Convert.ToInt32(StadiumComboBox.SelectedValue);
            Match.RefereeId = RefereeComboBox.SelectedValue == null ? null : Convert.ToInt32(RefereeComboBox.SelectedValue);
            Match.StatusId = Convert.ToInt32(StatusComboBox.SelectedValue);
            Match.HomeScore = homeScore;
            Match.AwayScore = awayScore;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}