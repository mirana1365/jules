using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.IO;
using System.ComponentModel;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WinOptimizer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private long _tempSizeInBytes = 0;

        public event PropertyChangedEventHandler? PropertyChanged;

        public double TempSizeInMB
        {
            get { return Math.Round(_tempSizeInBytes / 1024.0 / 1024.0, 2); }
        }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            ScanTempFiles();
        }

        private void ScanTempFiles()
        {
            string tempPath = Path.GetTempPath();
            _tempSizeInBytes = GetDirectorySize(tempPath);
            OnPropertyChanged(nameof(TempSizeInMB));
        }

        private long GetDirectorySize(string path)
        {
            long size = 0;
            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(path);
                foreach (FileInfo file in dirInfo.GetFiles("*", SearchOption.AllDirectories))
                {
                    try
                    {
                        size += file.Length;
                    }
                    catch (FileNotFoundException)
                    {
                        // File might be deleted by another process, ignore.
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Don't have access to all folders, so we'll report what we can.
            }
            catch (DirectoryNotFoundException)
            {
                // The directory might not exist.
            }
            return size;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void CleanButton_Click(object sender, RoutedEventArgs e)
        {
            StatusLabel.Text = "Cleaning in progress...";
            CleanTempFolder();
            StatusLabel.Text = "Cleaning complete. Rescanning...";
            ScanTempFiles();
            StatusLabel.Text = "Scan complete. Ready.";
        }

        private void CleanTempFolder()
        {
            string tempPath = Path.GetTempPath();
            DirectoryInfo dirInfo = new DirectoryInfo(tempPath);

            foreach (FileInfo file in dirInfo.GetFiles())
            {
                try
                {
                    file.Delete();
                }
                catch (Exception)
                {
                    // File is likely in use, skip.
                }
            }

            foreach (DirectoryInfo dir in dirInfo.GetDirectories())
            {
                try
                {
                    dir.Delete(true);
                }
                catch (Exception)
                {
                    // Directory is likely in use, skip.
                }
            }
        }
    }
}
