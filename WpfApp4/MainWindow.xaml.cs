using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace MenuWithIcons
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<string> actionHistory;

        public MainWindow()
        {
            InitializeComponent();
            actionHistory = new ObservableCollection<string>();
            ActionHistory.ItemsSource = actionHistory;
        }

        private void AddActionToHistory(string action)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            actionHistory.Insert(0, $"[{timestamp}] {action}");
            StatusText.Text = $"Выполнено: {action}";
        }

        // Обработчики для меню Файл
        private void NewMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Создан новый файл");
        }

        private void OpenMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Открыт файл");
        }

        private void SaveMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Файл сохранен");
        }

        private void PrintMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Запущена печать");
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Выход из приложения");
            Application.Current.Shutdown();
        }

        // Обработчики для меню Правка
        private void UndoMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Отмена действия");
        }

        private void RedoMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Повтор действия");
        }

        private void CutMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Вырезание текста");
        }

        private void CopyMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Копирование текста");
        }

        private void PasteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Вставка текста");
        }

        private void DeleteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Удаление текста");
        }

        // Обработчики для меню Вид
        private void ZoomInMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Увеличение масштаба");
        }

        private void ZoomOutMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Уменьшение масштаба");
        }

        private void ResetZoomMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Сброс масштаба");
        }

        private void FullScreenMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Переключение в полноэкранный режим");
        }

        // Обработчики для меню Справка
        private void HelpContentsMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Открыта справка");
            MessageBox.Show("Здесь будет раздел помощи", "Справка",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AboutMenuItem_Click(object sender, RoutedEventArgs e)
        {
            AddActionToHistory("Открыто окно 'О программе'");
            MessageBox.Show("Демонстрационное приложение\nМеню с картинками\nWPF C#",
                          "О программе",
                          MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
