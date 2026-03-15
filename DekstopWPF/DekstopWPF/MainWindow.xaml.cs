using System.Diagnostics;
using System.Windows;

namespace DekstopWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => {};
            ContentRendered += (s, e) => {};
        }
    }
}