using System.Windows;
using ADBConnect.ViewModels;

namespace ADBConnect.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}

