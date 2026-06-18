using System;
using System.Windows;
using FootballLeagueApp.Models;

namespace FootballLeagueApp.Views
{
    public partial class AddEditTeamWindow : Window
    {
        public Team Team { get; private set; }

        public AddEditTeamWindow()
        {
            InitializeComponent();

            Team = new Team();
            Title = "Добавление команды";
        }

        public AddEditTeamWindow(Team team)
        {
            InitializeComponent();

            Team = team;
            Title = "Редактирование команды";

            NameTextBox.Text = Team.Name;
            CityTextBox.Text = Team.City;
            CoachNameTextBox.Text = Team.CoachName;
            FoundedYearTextBox.Text = Team.FoundedYear?.ToString();
            DescriptionTextBox.Text = Team.Description;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название команды.");
                return;
            }

            if (string.IsNullOrWhiteSpace(CityTextBox.Text))
            {
                MessageBox.Show("Введите город команды.");
                return;
            }

            int? foundedYear = null;

            if (!string.IsNullOrWhiteSpace(FoundedYearTextBox.Text))
            {
                if (!int.TryParse(FoundedYearTextBox.Text, out int year))
                {
                    MessageBox.Show("Год основания должен быть числом.");
                    return;
                }

                foundedYear = year;
            }

            Team.Name = NameTextBox.Text.Trim();
            Team.City = CityTextBox.Text.Trim();
            Team.CoachName = CoachNameTextBox.Text.Trim();
            Team.FoundedYear = foundedYear;
            Team.Description = DescriptionTextBox.Text.Trim();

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