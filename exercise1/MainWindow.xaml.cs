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

namespace exercise1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<string> _items = new List<string>();
        private readonly object _lock = new object();

        public MainWindow()
        {
            InitializeComponent();
        }


        private void StartRaceClick(object sender, RoutedEventArgs e)
        {
            _items.Clear();
            listBox.Items.Clear();

            Task.Run(() => AddItemsWithoutLock("A", 100));
            Task.Run(() => AddItemsWithoutLock("B", 100));
        }


        private void StartSafetyClick(object sender, RoutedEventArgs e)
        {
            _items.Clear();
            listBox.Items.Clear();

            Task.Run(() => AddItemsWithLock("A", 100));
            Task.Run(() => AddItemsWithLock("B", 100));
        }


        private void CheckMonitorClick(object sender, RoutedEventArgs e)
        {
            _items.Clear();
            listBox.Items.Clear();

            Task.Run(() => AddItemsWithMonitor("A", 100));
            Task.Run(() => AddItemsWithMonitor("B", 100));
        }


        private void AddItemsWithoutLock(string prefix, int count)
        {
            for (int i = 0; i < count; i++)
            {
                _items.Add($"{prefix}-{i}");
                Dispatcher.Invoke(() => listBox.Items.Add($"{prefix}-{i}"));
                Thread.Sleep(5);
            }
        }

        private void AddItemsWithLock(string prefix, int count)
        {
            for (int i = 0; i < count; i++)
            {
                lock (_lock)
                {
                    _items.Add($"{prefix}-{i}");
                    Dispatcher.Invoke(() => listBox.Items.Add($"{prefix}-{i}"));
                }
                Thread.Sleep(5);
            }
        }


        private void AddItemsWithMonitor(string prefix, int count)
        {
            for (int i = 0; i < count; i++)
            {
                bool acquired = Monitor.TryEnter(_lock, TimeSpan.FromMilliseconds(50));
                if (acquired)
                {
                    try
                    {
                        _items.Add($"{prefix}-{i}");
                        Dispatcher.Invoke(() => listBox.Items.Add($"{prefix}-{i}"));
                    }
                    finally
                    {
                        Monitor.Exit(_lock);
                    }
                }
                else
                {
                    Dispatcher.Invoke(() => listBox.Items.Add($"{prefix}-{i} (пропущено — таймаут)"));
                }
                Thread.Sleep(5);
            }
        }
    }
}