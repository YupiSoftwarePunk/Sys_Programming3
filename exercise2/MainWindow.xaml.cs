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

namespace exercise2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Queue<string> _queue = new Queue<string>();
        private readonly object _lock = new object();
        private bool _running = false;

        public MainWindow()
        {
            InitializeComponent();
        }


        private void StartClick(object sender, RoutedEventArgs e)
        {
            if (_running) return;
            _running = true;
            listBox.Items.Clear();

            Task.Run(Producer);
            Task.Run(Consumer);
        }

        private void Producer()
        {
            int count = 0;
            while (_running)
            {
                lock (_lock)
                {
                    string item = $"Элемент {++count}";
                    _queue.Enqueue(item);
                    Dispatcher.Invoke(() => listBox.Items.Add($"Производитель: Добавлено: {item}"));

                    Monitor.Pulse(_lock); 
                }
                Thread.Sleep(500);
            }
        }


        private void Consumer()
        {
            while (_running)
            {
                string item = null;
                lock (_lock)
                {
                    while (_queue.Count == 0)
                    {
                        Monitor.Wait(_lock); 
                    }

                    item = _queue.Dequeue();
                }

                Dispatcher.Invoke(() => listBox.Items.Add($"Потребитель: Обработано: {item}"));
                Thread.Sleep(1000);
            }
        }
    }
}