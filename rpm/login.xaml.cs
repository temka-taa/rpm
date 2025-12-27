using rpm.models;
using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace rpm
{
    /// <summary>
    /// Логика взаимодействия для login.xaml
    /// </summary>
    public partial class login : Window
    {
        public login()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = LoginTextBox.Text;
            string password = PasswordBox.Password;

            using var db = new RpmContext();
            var user = db.Us.FirstOrDefault(u => u.Email == email && u.Passw == password);

            if (user != null)
            {
                currus.Id = user.Id;
                currus.Name = user.Name ?? "Пользователь";
                currus.Role = user.Priority.GetValueOrDefault(); // 0-гость, 1-юзер, 2-админ

                new MainWindow().Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }

        private void Reg_cl(object sender, RoutedEventArgs e)
        {
            var window = new Register();
            if (window.ShowDialog() == true)
            {
                using var db = new RpmContext();
                db.Us.Add(window.NewUS);
                db.SaveChanges();

                //((MainViewModel)DataContext).LoadAds();
            }
        }

        private void Guest_cl(object sender, RoutedEventArgs e)
        {
            currus.Role = 0;
            new MainWindow().Show();
            this.Close();
        }
    }
}
