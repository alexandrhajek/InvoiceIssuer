using Avalonia.Controls;
using InvoiceIssuer.Client.ViewModels;

namespace InvoiceIssuer.Client;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
