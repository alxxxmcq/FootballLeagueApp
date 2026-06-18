using System.Windows;
using FootballLeagueApp.Models;

namespace FootballLeagueApp.Views
{
    public partial class AddEditRefereeWindow : Window
    {
        public Referee Referee { get; private set; }

        public AddEditRefereeWindow()
        {
            InitializeComponent();

            Referee = new Referee();
            Title = "Добавление судьи";
        }

        public AddEditRefereeWindow(Referee referee)
        {
            InitializeComponent();

            Referee = referee;
            Title = "Редактирование судьи";

            FullNameTextBox.Text = Referee.FullName;
            CategoryTextBox.Text = Referee.Category;
            PhoneTextBox.Text = Referee.Phone;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                MessageBox.Show("Введите ФИО судьи.");
                return;
            }

            Referee.FullName = FullNameTextBox.Text.Trim();
            Referee.Category = CategoryTextBox.Text.Trim();
            Referee.Phone = PhoneTextBox.Text.Trim();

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