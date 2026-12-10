using System;
using System.Windows;
using System.Windows.Navigation;

namespace BalahninLibrary
{
    public partial class MainWindow : Window
    {
        private bool _isDirector = false;

        public MainWindow()
        {
            InitializeComponent();

            // 1. Подписываемся на навигацию ДО первого Navigate
            MainFrame.Navigated += MainFrame_Navigated;

            // 2. Устанавливаем MainFrame для Manager ДО первого Navigate
            Manager.MainFrame = MainFrame;

            // 3. Стартовая страница — логин
            MainFrame.Navigate(new LoginPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            bool onLogin = e.Content is LoginPage;

            // Информация о пользователе
            if (onLogin)
            {
                TbCurrentUser.Text = string.Empty;
            }
            else if (Manager.CurrentEmployee != null)
            {
                var emp = Manager.CurrentEmployee;
                TbCurrentUser.Text = $"Вы вошли как: {emp.Surname} {emp.FirstName} - {emp.Position}";
                _isDirector = emp.Position == "Директор" || emp.Position == "Администратор";
            }

            // Кнопки шапки
            BtnArchive.Visibility = (onLogin || e.Content is ArchivePage)
                ? Visibility.Collapsed
                : Visibility.Visible;

            BtnFunds.Visibility = (onLogin || !_isDirector || e.Content is LibraryFundPage)
                ? Visibility.Collapsed
                : Visibility.Visible;

            BtnLogout.Visibility = onLogin ? Visibility.Collapsed : Visibility.Visible;
        }

        // === ВЫХОД ===
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Вы действительно хотите выйти из системы?",
                "Подтверждение выхода",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            // 1. Сбросить пользователя
            Manager.CurrentEmployee = null;
            _isDirector = false;

            // 2. Закрыть возможные модальные окна
            CloseChildDialogs();

            // 3. Очистить историю навигации
            if (MainFrame.NavigationService != null)
            {
                while (MainFrame.NavigationService.CanGoBack)
                    MainFrame.NavigationService.RemoveBackEntry();
            }

            // 4. Перейти на страницу логина
            MainFrame.Navigate(new LoginPage());
        }

        private void CloseChildDialogs()
        {
            var windows = Application.Current.Windows;
            for (int i = windows.Count - 1; i >= 0; i--)
            {
                var w = windows[i];
                if (w != this)
                {
                    try { w.Close(); }
                    catch { /* ignore */ }
                }
            }
        }

        private void OpenFunds_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LibraryFundPage());
        }

        private void OpenArchive_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ArchivePage());
        }
    }
}