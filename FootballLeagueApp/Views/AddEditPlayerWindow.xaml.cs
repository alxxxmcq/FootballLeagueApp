using System;
using System.Collections.Generic;
using System.Windows;
using FootballLeagueApp.Models;

namespace FootballLeagueApp.Views
{
    public partial class AddEditPlayerWindow : Window
    {
        public Player Player { get; private set; }

        public AddEditPlayerWindow(List<Team> teams, List<Position> positions)
        {
            InitializeComponent();

            Player = new Player();

            TeamComboBox.ItemsSource = teams;
            PositionComboBox.ItemsSource = positions;

            GoalsTextBox.Text = "0";
            AssistsTextBox.Text = "0";
            YellowCardsTextBox.Text = "0";
            RedCardsTextBox.Text = "0";

            Title = "Добавление игрока";
        }

        public AddEditPlayerWindow(Player player, List<Team> teams, List<Position> positions)
        {
            InitializeComponent();

            Player = player;

            TeamComboBox.ItemsSource = teams;
            PositionComboBox.ItemsSource = positions;

            FullNameTextBox.Text = Player.FullName;
            BirthDatePicker.SelectedDate = Player.BirthDate;
            NumberTextBox.Text = Player.Number?.ToString();
            PositionComboBox.SelectedValue = Player.PositionId;
            TeamComboBox.SelectedValue = Player.TeamId;
            GoalsTextBox.Text = Player.Goals.ToString();
            AssistsTextBox.Text = Player.Assists.ToString();
            YellowCardsTextBox.Text = Player.YellowCards.ToString();
            RedCardsTextBox.Text = Player.RedCards.ToString();

            Title = "Редактирование игрока";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                MessageBox.Show("Введите ФИО игрока.");
                return;
            }

            if (PositionComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите позицию игрока.");
                return;
            }

            if (TeamComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите команду игрока.");
                return;
            }

            int? number = null;

            if (!string.IsNullOrWhiteSpace(NumberTextBox.Text))
            {
                if (!int.TryParse(NumberTextBox.Text, out int parsedNumber))
                {
                    MessageBox.Show("Номер игрока должен быть числом.");
                    return;
                }

                number = parsedNumber;
            }

            if (!int.TryParse(GoalsTextBox.Text, out int goals))
            {
                MessageBox.Show("Количество голов должно быть числом.");
                return;
            }

            if (!int.TryParse(AssistsTextBox.Text, out int assists))
            {
                MessageBox.Show("Количество передач должно быть числом.");
                return;
            }

            if (!int.TryParse(YellowCardsTextBox.Text, out int yellowCards))
            {
                MessageBox.Show("Количество жёлтых карточек должно быть числом.");
                return;
            }

            if (!int.TryParse(RedCardsTextBox.Text, out int redCards))
            {
                MessageBox.Show("Количество красных карточек должно быть числом.");
                return;
            }

            Player.FullName = FullNameTextBox.Text.Trim();
            Player.BirthDate = BirthDatePicker.SelectedDate;
            Player.Number = number;
            Player.PositionId = Convert.ToInt32(PositionComboBox.SelectedValue);
            Player.TeamId = Convert.ToInt32(TeamComboBox.SelectedValue);
            Player.Goals = goals;
            Player.Assists = assists;
            Player.YellowCards = yellowCards;
            Player.RedCards = redCards;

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