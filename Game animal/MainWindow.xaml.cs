using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace Game_animal
{
    public partial class MainWindow : Window
    {
        private const int TotalPairs = 10;

        private readonly List<string> _originalEmojis = new List<string>()
        {
                "😺","😺",
                "🙈","🙈",
                "🦁","🦁",
                "🐴","🐴",
                "🐭","🐭",
                "🐹","🐹",
                "🐺","🐺",
                "🐶","🐶",
                "🦒","🦒",
                "🦍","🦍",
        };
        private void AssignRandomEmojis()
        {
            var emojis = new List<string>(_originalEmojis);

            foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                if (textBlock.Name != "timeTextBlock")
                {
                    textBlock.Visibility = Visibility.Visible;
                    int index = _random.Next(emojis.Count);
                    textBlock.Text = emojis[index];
                    emojis.RemoveAt(index);
                }
            }
        }
        DispatcherTimer timer = new DispatcherTimer();
        int _tenthsOfSecondsElapsed;
        int _matchesFound;
        private Random _random = new Random();
        TextBlock _lastTextBlockClicked;
        bool _findingMatch = false;
        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            SetUpGame();
        }
        private void InitializeTimer()
        {
            timer.Interval = TimeSpan.FromSeconds(.1);
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _tenthsOfSecondsElapsed++;
            timeTextBlock.Text = $"{_tenthsOfSecondsElapsed / 10F:0.0s}";
            if (_matchesFound == TotalPairs)
            {
                timer.Stop();
                timeTextBlock.Text += " - Play again?";
            }
        }

        private void SetUpGame()
        {
            AssignRandomEmojis();
            timer.Start(); 
            _tenthsOfSecondsElapsed = 0;
            _matchesFound = 0;
        }

        private void mainGrid_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!(sender is TextBlock clickedTextBlock && clickedTextBlock.Visibility == Visibility.Visible))
                return;

            if (!_findingMatch)
            {
                clickedTextBlock.Visibility = Visibility.Hidden;
                _lastTextBlockClicked = clickedTextBlock;
                _findingMatch = true;
                return;
            }
            if (clickedTextBlock == _lastTextBlockClicked)
                return;
            if (clickedTextBlock.Text == _lastTextBlockClicked.Text)
            {
                clickedTextBlock.Visibility = Visibility.Hidden;
                _matchesFound++;
            } else
            {
                _lastTextBlockClicked.Visibility = Visibility.Visible;
            }
            _findingMatch = false;
        }
        private void TimeTextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_matchesFound == TotalPairs)
            {
                SetUpGame();
            }

        }
    }
}