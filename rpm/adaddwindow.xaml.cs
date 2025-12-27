using rpm.models;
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

namespace rpm
{
    /// <summary>
    /// Логика взаимодействия для adaddwindow.xaml
    /// </summary>
    public partial class adaddwindow : Window
    {
        public Ad NewAd { get; private set; }
        public adaddwindow()
        {
            InitializeComponent();
            NewAd = new Ad();
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            NewAd = new Ad
            {
                Title = TitleBox.Text,
                Opis = OpisBox.Text,
                Price = decimal.TryParse(PriceBox.Text, out var price) ? price : 0,
                PNumb = PhoneBox.Text,
                Email = EmailBox.Text,
                CrDate = DateTime.Now,
                IdUs = currus.Id,
                CVives = 0,
                Stat = "активное"
            };

            DialogResult = true;
            Close();
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ChoosePhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp"
            };
            if (dialog.ShowDialog() == true)
            {
                NewAd.Photo = dialog.FileName;
               
            }
        }
    }
}
