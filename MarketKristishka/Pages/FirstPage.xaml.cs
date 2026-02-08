using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using MarketKristishka;
using MarketKristishka.Pages;

namespace MarketKristishka.Pages
{
    public partial class FirstPage : Page
    {
        public FirstPage()
        {
            InitializeComponent();
            List<Tovar> lst = Core.Context.Tovar.ToList();

            PizzaListBox.ItemsSource = lst;

        }

        private void B_click(object sender, RoutedEventArgs e)
        {

            NavigationService.Navigate(new SecondPage());
            MainWindow MVobj = (MainWindow)Window.GetWindow(this);
            Info.MW = MVobj;
            Info.summa();
        }

        private void PizzaListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Price.IsEnabled = true;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Tovar select_item = button.DataContext as Tovar;

            Info.cart.Add(select_item);
        }
    }
}
