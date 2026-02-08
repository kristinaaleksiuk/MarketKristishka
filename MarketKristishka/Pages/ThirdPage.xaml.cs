using System.Windows;
using System.Windows.Controls;

namespace MarketKristishka.Pages
{

    public partial class ThirdPage : Page
    {

        public ThirdPage()
        {
            InitializeComponent();
            Zakaz.Text = Info.text_info();

        }

        private void FButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Благодарим за заказ");
            Info.write_data(TB_fio.Text, TB_adres.Text, TB_pochta.Text);
            Application.Current.Shutdown();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TB_adres.Text.Length > 10 && TB_pochta.Text.Length > 10 && TB_fio.Text.Length > 10)
            {
                Final.IsEnabled = true;
            }
            else
            {
                Final.IsEnabled = false;
            }
        }
    }
}
