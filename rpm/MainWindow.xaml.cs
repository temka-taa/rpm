using rpm.models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using rpm.Helpers;



namespace rpm
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }

        private void AddAd_Click(object sender, RoutedEventArgs e)
        {
            if (currus.Id == 0)
            {
                MessageBox.Show("Сначала войдите в систему!");
                return;
            }

            var window = new adaddwindow();
            if (window.ShowDialog() == true)
            {
                using var db = new RpmContext();
                db.Ads.Add(window.NewAd);
                db.SaveChanges();

                ((MainViewModel)DataContext).LoadAds();
            }
        }

        // Редактирование — просто и быстро
        private void EditAd_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is Ad ad)
            {
                // Проверяем права: админ или владелец
                if (currus.Role == 2 || currus.Id == ad.IdUs)
                {
                    // СОЗДАЁМ НОВОЕ ОКНО КАЖДЫЙ РАЗ!
                    var editWindow = new EditWindow();
                    editWindow.CurrentAd = ad;  // передаём объявление

                    if (editWindow.ShowDialog() == true)
                    {
                        // Сохранили — обновляем список
                        using var db = new RpmContext();
                        db.Ads.Update(ad);
                        db.SaveChanges();

                        ((MainViewModel)DataContext).LoadAds();
                    }
                }
                else
                {
                    MessageBox.Show("Это не ваше объявление!");
                }
            }
        }

        // Удаление
        private void DeleteAd_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is Ad ad)
            {
                if (currus.Role == 2 || currus.Id == currAd.IdUs)
                {
                    if (MessageBox.Show($"Удалить объявление «{ad.Title}»?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        using var db = new RpmContext();
                        db.Ads.Remove(ad);
                        db.SaveChanges();

                        // Перезагружаем список
                        ((MainViewModel)DataContext).LoadAds();
                    }
                }
                else
                {
                    MessageBox.Show("Это не ваше объявление!");
                    return;
                }
            }
        }


        private void Exit_Cl(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Выйти из системы «{currus.Name}»?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                currus.Id = 0;
                currus.Role = 0;
                currus.Name = null;

                new login().Show();
                this.Close();
            }
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void ListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

            var vm = DataContext as MainViewModel;
            if (vm?.SelectedAd != null)
            {
                var detailWindow = new AdDetailWindow(vm.SelectedAd);
                currAd.CVives += 1;
                detailWindow.ShowDialog();
                vm.LoadAds();
            }

        }

        private void jalob_cl(object sender, RoutedEventArgs e)
        {
            if (currus.Id != currAd.IdUs || currus.Role != 0)
                MessageBox.Show("Вы пожаловались");
            else if(currus.Role == 0)
            {
                MessageBox.Show("Вы не вошли в аккаунт");
            }
            else
            {
                MessageBox.Show("Вы не можете жаловаться на свое объявление!");
            }
        }

    }
}