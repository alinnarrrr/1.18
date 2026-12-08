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
namespace _1._18
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        Random rnd = new Random();
        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            int x = rnd.Next(20, 600);
            int y = rnd.Next(60, 350);
            if (rnd.Next(2) == 0)
            {
                Button b = new Button();
                b.Content = "Кнопка";
                b.Width = 100;
                b.Height = 30;
                Canvas.SetLeft(b, x);
                Canvas.SetTop(b, y);
                b.MouseEnter += Element_MouseEnter;
                mainCanvas.Children.Add(b);
            }
            else
            {
                TextBox t = new TextBox();
                t.Text = "Поле";
                t.Width = 100;
                t.Height = 25;
                Canvas.SetLeft(t, x);
                Canvas.SetTop(t, y);
                t.MouseEnter += Element_MouseEnter;
                mainCanvas.Children.Add(t);
            }
        }
        private void Element_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Control)
            {
                mainCanvas.Children.Remove(sender as Control);
            }
        }

    }
}
