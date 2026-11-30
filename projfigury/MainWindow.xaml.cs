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

namespace projfigury
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void ButtonClick_ObliczPoleKwadrat(object sender, RoutedEventArgs e)
        {
            int bok;
            
            

            if (int.TryParse(BokKwadratu.Text, out bok))
            {
                PoleKwadratu.Text = Math.Pow(bok, 2).ToString();
            }
            else
            {
                MessageBox.Show("Długość boku musi być liczbą!");
            }
        }
        private void ButtonClick_ObliczObwodKwadrat(object sender, RoutedEventArgs e)
        {
            int bok;
            if (int.TryParse(BokKwadratu.Text, out bok))
            {
                ObwodKwadratu.Text = (4 * bok).ToString();
            }
            else
            {
                MessageBox.Show("Długość boku musi być liczbą!");
            }
         
            
        }
        private void ButtonClick_ObliczObwodProstokat(object sender, RoutedEventArgs e)
        {
   
            if (int.TryParse(BokProstokata1.Text, out int bok1) && int.TryParse(BokProstokata2.Text, out int bok2))
            {
                ObwodProstokata.Text = ((bok2 * 2) * (bok1 * 2)).ToString();
            }
            else
            {
                MessageBox.Show("Długości boków musi być liczbą!");
            }
        }
        private void ButtonClick_ObliczPoleProstokat(object sender, RoutedEventArgs e)
        {
            int bok1;
            int bok2;
            if (int.TryParse(BokProstokata1.Text, out bok1) && (int.TryParse(BokProstokata2.Text, out bok2)
            {
                PoleProstokata.Text = (bok2 * bok1).ToString();
            }
            else
            {
                MessageBox.Show("Długości boków musi być liczbą!");
            }


        }
    }
}