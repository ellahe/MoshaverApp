using MoshaverApp.ViewModels;
using System.Windows;

namespace MoshaverApp
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

    }
}
