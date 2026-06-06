using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private User currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();
            currentUser = user;

            this.MinWidth = 800;
            this.MinHeight = 600;

            if (currentUser == null)
            {
                MainFrame.Navigate(new Pages.GuestPage());
                UserNameText.Text = "Гость";
            }
            else
            {
                UserNameText.Text = $"{currentUser.UserSurname} {currentUser.UserName} {currentUser.UserPatronymic}";

                switch (currentUser.Role.RoleName)
                {
                    case "Client":
                        MainFrame.Navigate(new Pages.ClientPage());
                        break;
                    case "Manager":
                        MainFrame.Navigate(new Pages.ManagerPage());
                        break;
                    case "Administrator":
                        MainFrame.Navigate(new Pages.AdminPage());
                        break;
                    default:
                        MainFrame.Navigate(new Pages.GuestPage());
                        break;
                }
            }
        }

        public void SetPageTitle(string title)
        {
            this.Title = title;
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow(currentUser);
            mainWindow.Show();
            this.Close();
        }
    }
}
