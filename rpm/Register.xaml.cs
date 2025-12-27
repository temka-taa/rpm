using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using rpm.models;

namespace rpm
{
    /// <summary>
    /// Логика взаимодействия для Register.xaml
    /// </summary>
    public partial class Register : Window
    {
        public U NewUS { get; private set; }
        public Register()
        {
            InitializeComponent();
        }

        private void Cansle_cl(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Reg_cl(object sender, RoutedEventArgs e)
        {
            if (PasswBox.Password == PasswBox2.Password)
            {
                NewUS = new U
                {
                    Name = Name_bx.Text,
                    Surname = Surn_bx.Text,
                    Email = email_bx.Text,
                    PNumb = Num_bx.Text,
                    Passw = PasswBox.Password,
                    Priority = 1
                };
                DialogResult = true;

                MessageBox.Show("Вы успешно зарегистрировались");
                Close();
            }
            else
            {
                MessageBox.Show("Пароли не совпадают");
            }
           
        }
    }
}
