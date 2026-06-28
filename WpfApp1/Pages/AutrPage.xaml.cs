using System;
using System.Collections.Generic;
using System.Linq;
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
using WpfApp1.AppData;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Логика взаимодействия для AutrPage.xaml
    /// </summary>
    public partial class AutrPage : Page
    {
        public AutrPage()
        {
            InitializeComponent();
        }

        private void AutrButton_Click(object sender, RoutedEventArgs e)
        {
            try 
            {
                var userobj = AppData.Appconnect.shopDB.users.FirstOrDefault(x => x.login == LoginText.Text && x.password == PasswordBox.Password);
                if (userobj == null)
                {
                    MessageBox.Show("Данного пользователя нету","Ошибка авторизации",MessageBoxButton.OK, MessageBoxImage.Error);
                    PasswordBox.Clear();
                }
                else 
                {
                    AppData.CurrentUser.User = userobj;
                    MessageBox.Show("Добро пожаловать пользователь " + userobj.full_name, "Успешная авторизации", MessageBoxButton.OK, MessageBoxImage.Information);
                    AppFrame.framemain.Navigate(new Pages.TaskPage());
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Критическая ошибка" + ex.Message.ToString(), "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
