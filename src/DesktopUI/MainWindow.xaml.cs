using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
// Не забудь установить через NuGet


namespace My3DProject // Убедись, что тут имя ТВОЕГО проекта
{
    

    // 1. Класс данных теперь "доволен" - поля инициализированы
    public class FileItem
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;// Новое поле
    }
    
    public partial class MainWindow : Window
    {
        public MainWindow()
        {

            InitializeComponent();
            StartPythonServer(); // Запуск при старте

            // Подписываемся на закрытие окна
            this.Closed += (s, e) => StopPythonServer();
        }
        private Process? _pythonProcess;
        private void StartPythonServer()

        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string exePath = Path.Combine(baseDir, "scanner.exe"); // Путь к скомпилированному файлу

            if (!File.Exists(exePath))
            {
                MessageBox.Show("Критическая ошибка: Ядро (scanner.exe) не найдено!");
                return;
            }


            _pythonProcess = new Process();
            _pythonProcess.StartInfo.FileName = exePath;
            _pythonProcess.StartInfo.WorkingDirectory = Path.GetDirectoryName(exePath);
            _pythonProcess.StartInfo.CreateNoWindow = true; // Скрываем окно
            _pythonProcess.StartInfo.UseShellExecute = false;

            _pythonProcess.Start();
        }
        
        private void StopPythonServer()
        {
            if (_pythonProcess != null && !_pythonProcess.HasExited)
            {
                _pythonProcess.Kill(); // Принудительно завершаем
                _pythonProcess.Dispose();
            }
        }
        private void FileList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (FileList.SelectedItem is FileItem selectedFile)
            {
                // Открываем проводник и выделяем файл
                string argument = "/select, \"" + selectedFile.Path + "\"";
                System.Diagnostics.Process.Start("explorer.exe", argument);
            }
        }
        // 2. Метод должен быть ЗДЕСЬ, а не внутри конструктора
        private async void ScanButton_Click(object sender, RoutedEventArgs e)
        {
            string folderPath = FolderInput.Text;
            if (string.IsNullOrWhiteSpace(folderPath)) return;

            // 1. Показываем прогресс-бар, отключаем кнопку
            ScanProgress.Visibility = Visibility.Visible;
            (sender as Button).IsEnabled = false;
            FileList.ItemsSource = null; // Очищаем старый список

            string url = $"http://127.0.0.1:8000/scan?path={Uri.EscapeDataString(folderPath)}";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Здесь программа "ждет" ответа от Python, но интерфейс не зависает
                    string response = await client.GetStringAsync(url);
                    var files = JsonConvert.DeserializeObject<List<FileItem>>(response);
                    FileList.ItemsSource = files;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
                finally
                {
                    // 2. Прячем прогресс-бар, возвращаем кнопку
                    ScanProgress.Visibility = Visibility.Collapsed;
                    (sender as Button).IsEnabled = true;
                }
            }
        }

        // 1. Добавили async
        private async void FileList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Лучше использовать SelectionChanged, он срабатывает именно при выборе элемента
            if (FileList.SelectedItem is FileItem selectedFile)
            {
                string argument = selectedFile.Path;
                if (string.IsNullOrWhiteSpace(argument)) return;

                ScanProgress.Visibility = Visibility.Visible;

                // Формируем URL для Python (эндпоинт /prev)
                string url = $"http://127.0.0.1:8000/prev?path={Uri.EscapeDataString(argument)}";

                using (HttpClient client = new HttpClient())
                {
                    try
                    {
                      
                        await client.GetStringAsync(url);

                        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                        string imagePath = Path.Combine(baseDir, "fast_result.png"); 

                        if (File.Exists(imagePath))
                        {
                            
                            BitmapImage bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                            
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache; 
                            bitmap.EndInit();

                            Image_prew.Source = bitmap;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка превью: " + ex.Message);
                    }
                    finally
                    {
                        ScanProgress.Visibility = Visibility.Collapsed;
                    }
                }
            }
        }
    }
}