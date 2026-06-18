using System.Windows;
using FootballLeagueApp.Models;

namespace FootballLeagueApp.Views
{
    public partial class AddEditStadiumWindow : Window
    {
        public Stadium Stadium { get; private set; }

        public AddEditStadiumWindow()
        {
            InitializeComponent();

            Stadium = new Stadium();
            Title = "Добавление стадиона";
        }

        public AddEditStadiumWindow(Stadium stadium)
        {
            InitializeComponent();

            Stadium = stadium;
            Title = "Редактирование стадиона";

            NameTextBox.Text = Stadium.Name;
            AddressTextBox.Text = Stadium.Address;
            CapacityTextBox.Text = Stadium.Capacity?.ToString();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название стадиона.");
                return;
            }

            int? capacity = null;

            if (!string.IsNullOrWhiteSpace(CapacityTextBox.Text))
            {
                if (!int.TryParse(CapacityTextBox.Text, out int parsedCapacity))
                {
                    MessageBox.Show("Вместимость должна быть числом.");
                    return;
                }

                capacity = parsedCapacity;
            }

            Stadium.Name = NameTextBox.Text.Trim();
            Stadium.Address = AddressTextBox.Text.Trim();
            Stadium.Capacity = capacity;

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