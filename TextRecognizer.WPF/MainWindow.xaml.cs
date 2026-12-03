using System.Windows;

namespace TextRecognizer.WPF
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

        private void CopyResultButton_OnClick(object sender, RoutedEventArgs e)
        {
            var text = RecognizedTextOutputTextBox.Text ?? String.Empty;

            Clipboard.SetText(text);
        }
    }
}