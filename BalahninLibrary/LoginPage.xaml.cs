using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BalahninLibrary
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            Loaded += (s, e) => TbEmail.Focus();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = TbEmail.Text.Trim();
            string password = TbPassword.Text; // если TextBox; для PasswordBox — .Password

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите email и пароль!", "Ошибка");
                return;
            }

            try
            {
                var context = LibraryBalahninEntities.GetContext();
                var employee = context.Employees
                    .FirstOrDefault(emp => emp.Email == email && emp.Password == password);

                if (employee == null)
                {
                    MessageBox.Show("Неверный email или пароль!", "Ошибка входа");
                    return;
                }

                Manager.CurrentEmployee = employee;
                Manager.MainFrame.Navigate(new LibraryItemPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при входе: " + ex.Message);
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Закрыть приложение?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
                Application.Current.Shutdown();
        }
    }
}