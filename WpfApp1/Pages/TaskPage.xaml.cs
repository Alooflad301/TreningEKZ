using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    /// Логика взаимодействия для TaskPage.xaml
    /// </summary>
    public partial class TaskPage : Page
    {
        public TaskPage()
        {
            InitializeComponent();
            ListProduct.ItemsSource = Appconnect.shopDB.catalog.ToList();
            Fill();
        }

        public void Fill() 
        {
            SortBox.Items.Add("Сортировка");
            SortBox.Items.Add("По возрастанию");
            SortBox.Items.Add("По убыванию");
            SortBox.SelectedIndex = 0;
            FillBox.SelectedIndex = 0;
            var categiry = Appconnect.shopDB.categories;
            foreach (var cat in categiry)
            {
                FillBox.Items.Add(cat.category_name);
            }
        }
        catalog[] catalogList() 
        {
            try
            {
                List<catalog> catalogs = Appconnect.shopDB.catalog.ToList();
                if (StrText != null)
                {
                    catalogs = catalogs.Where(x => x.item_name.ToLower().Contains(StrText.Text.ToLower())).ToList();
                }
                if (SortBox.SelectedIndex > 0)
                {
                    switch (SortBox.SelectedIndex)
                    {
                        case 1:
                            catalogs = catalogs.Where(x => x.category_id == 1).ToList(); break;
                        case 2:
                            catalogs = catalogs.Where(x => x.category_id == 2).ToList(); break;
                        case 3:
                            catalogs = catalogs.Where(x => x.category_id == 3).ToList(); break;
                        case 4:
                            catalogs = catalogs.Where(x => x.category_id == 4).ToList(); break;
                        case 5:
                            catalogs = catalogs.Where(x => x.category_id == 5).ToList(); break;
                        case 6:
                            catalogs = catalogs.Where(x => x.category_id == 6).ToList(); break;
                        case 7:
                            catalogs = catalogs.Where(x => x.category_id == 7).ToList(); break;
                        case 8:
                            catalogs = catalogs.Where(x => x.category_id == 8).ToList(); break;
                        case 9:
                            catalogs = catalogs.Where(x => x.category_id == 9).ToList(); break;
                        case 10:
                            catalogs = catalogs.Where(x => x.category_id == 10).ToList(); break;
                    }
                }
                if (FillBox.SelectedIndex > 0) 
                {
                    switch (FillBox.SelectedIndex)
                    {
                        case 1:
                            catalogs = catalogs.OrderBy(x => x.price).ToList(); break;
                        case 2:
                            catalogs = catalogs.OrderByDescending(x => x.price).ToList(); break;
                    }
            }
                if (catalogs.Count > 0) 
                {
                    QNText.Text = "Найдено " + catalogs.Count + " товаров";
                }
                else 
                {
                    QNText.Text = "Найдено 0 товаров";
                }
                return catalogs.ToArray();
            }
            catch
            {
                MessageBox.Show("Ошибка");
                return null;
            }
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListProduct.ItemsSource = catalogList();
        }

        private void FillBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListProduct.ItemsSource = catalogList();
        }

        private void StrText_TextChanged(object sender, TextChangedEventArgs e)
        {
            ListProduct.ItemsSource = catalogList();
        }

        private void AddButton_Loaded(object sender, RoutedEventArgs e)
        {
           if(!AppData.CurrentUser.IsAdmin)
            {
                AddButton.Visibility = Visibility.Hidden;
                AddButton.IsEnabled = false;
            }
        }

        private void DeleteButton_Loaded(object sender, RoutedEventArgs e)
        {
            if (!AppData.CurrentUser.IsAdmin)
            {
                DeleteButton.Visibility = Visibility.Hidden;
                DeleteButton.IsEnabled = false;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.framemain.Navigate(new Pages.AddPage());
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedItem = ListProduct.SelectedItem as catalog;

                if (selectedItem == null)
                {
                    MessageBox.Show("Выберите товар для удаления");
                    return;
                }

                var result = MessageBox.Show(
                    "Вы уверены, что хотите удалить этот товар?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                var itemInDb = Appconnect.shopDB.catalog
                    .FirstOrDefault(x => x.item_id == selectedItem.item_id);

                if (itemInDb == null)
                {
                    MessageBox.Show("Товар не найден");
                    return;
                }

                Appconnect.shopDB.catalog.Remove(itemInDb);
                Appconnect.shopDB.SaveChanges();

                ListProduct.ItemsSource = catalogList();
                MessageBox.Show("Товар удалён");
            }
            catch
            {
                MessageBox.Show("Ошибка удаления");
            }
        }

        private void ListProduct_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListProduct.SelectedItem is catalog selectedProduct)
            {
                NavigationService.Navigate(new Pages.AddPage());
                ListProduct.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Выделите рецепт!");
            }
        }
    }
}
