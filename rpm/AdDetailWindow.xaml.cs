using rpm.models;
using System.Windows;
using rpm.Helpers;

namespace rpm
{
    public partial class AdDetailWindow : Window
    {
        public Ad CurrentAd { get; set; }

        public AdDetailWindow(Ad ad)
        {
            InitializeComponent();
            CurrentAd = ad;
            DataContext = ad;

            CurrentAd.CVives += 1;
            using var db = new RpmContext();
            db.Ads.Update(CurrentAd);
            db.SaveChanges();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (currus.Role == 2 || currus.Id == currAd.IdUs)
            {
                // Здесь можно открыть окно редактирования или использовать Prompt
                string newTitle = Prompt.ShowDialog("Новый заголовок:", "Редактирование", CurrentAd.Title);
                if (!string.IsNullOrEmpty(newTitle) && newTitle != CurrentAd.Title)
                {
                    CurrentAd.Title = newTitle;
                    SaveChanges();
                }
            }
            else
            {
                MessageBox.Show("Это не ваше объявление!");
                return;
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (currus.Role == 2 || currus.Id == currAd.IdUs)
            {
                if (MessageBox.Show("Удалить объявление?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using var db = new RpmContext();
                    db.Ads.Remove(CurrentAd);
                    db.SaveChanges();
                    Close();
                }
            }
            else
            {
                MessageBox.Show("Это не ваше объявление!");
                return;
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void SaveChanges()
        {
            if (currus.Role == 2 || currus.Id == currAd.IdUs)
            {
                using var db = new RpmContext();
                db.Ads.Update(CurrentAd);
                db.SaveChanges();
            }
            else
            {
                MessageBox.Show("Это не ваше объявление!");
                return;
            }
        }
    }
}