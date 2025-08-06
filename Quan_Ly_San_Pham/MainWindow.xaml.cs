// File: MainWindow.xaml.cs

using System.Windows;

namespace QuanLySanPham
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Gan DataContext cua Window nay la mot the hien cua ProductViewModel
            this.DataContext = new ProductViewModel();
        }
    }
}