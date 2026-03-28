using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace PROGRESSBAR.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private double _progressValue;

        public double ProgressValue
        {
            get => _progressValue;
            set
            {
                if (_progressValue != value)
                {
                    _progressValue = value;
                    OnPropertyChanged();
                    (IncreaseCommand as Command)?.ChangeCanExecute();
                }
            }
        }

        public ICommand IncreaseCommand { get; }
        public ICommand ResetCommand { get; }

        public MainViewModel()
        {
            ProgressValue = 0.0;
            IncreaseCommand = new Command(Increase, CanIncrease);
            ResetCommand = new Command(Reset);
        }

        private void Increase()
        {
            if (ProgressValue < 1.0)
                ProgressValue = Math.Min(ProgressValue + 0.1, 1.0);
        }

        private bool CanIncrease() => ProgressValue < 1.0;

        private void Reset()
        {
            ProgressValue = 0.0;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}