using System.Windows;

namespace Marychev_laba15
{
    public partial class MainWindow : Window
    {
        private int _counter = 0;
        public MainWindow()
        {
            InitializeComponent();
            UpdateCounterText();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _counter++;
            UpdateCounterText();
        }        
        private void Button_Reset(object sender, RoutedEventArgs e)
        {
            _counter = 0;
            UpdateCounterText();
        }
        private void UpdateCounterText()
        {
            CounterText.Text = $"Счетчик: {_counter}";
        }

    }
}