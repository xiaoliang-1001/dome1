using dome1.ViewModel;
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

namespace dome1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // 保存 ViewModel 实例，按钮点击时要用
        private readonly MainViewModel _vm;
        public MainWindow()
        {
            InitializeComponent();

            // 创建并挂到 DataContext，XAML 才能绑定到属性
            _vm = new MainViewModel();
            DataContext = _vm;
        }

        // 点击“连接”
        private async void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await _vm.ConnectAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"连接失败：{ex.Message}");
            }
        }


        // 点击“断开”
        private async void DisconnectButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await _vm.DisconnectAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"断开失败：{ex.Message}");
            }
        }

        // 点击“发送”
        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await _vm.SendAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发送失败：{ex.Message}");
            }
        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}