using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input; // A popular library for MVVM commands

namespace WinDoctor.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        public ObservableCollection<string> Results { get; }

        public ICommand ScanCommand { get; }

        public MainWindowViewModel()
        {
            Results = new ObservableCollection<string>();
            ScanCommand = new RelayCommand(PerformScan);
        }

        private void PerformScan()
        {
            Results.Clear();
            var scanner = new SystemScanner();
            var scanResults = scanner.CheckWindowsServices();
            foreach (var result in scanResults)
            {
                Results.Add(result);
            }
        }
    }
}
