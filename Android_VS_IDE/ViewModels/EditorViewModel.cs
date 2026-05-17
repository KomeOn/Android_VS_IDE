using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Android_VS_IDE.ViewModels
{
    public class EditorViewModel: INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public ICommand NewCommand { get; }
        public ICommand OpenCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand SetEditorCommand { get; }
        public ICommand GetEditorCommand { get; }

        //public string StatusText { get; set; }
        private string _statusText = "Ready";
            
        public string StatusText
        {
            get => _statusText;
            set {
                if(_statusText != value)
                {
                    _statusText = value;
                    OnPropertyChanged();
                }
            }
        }

        private string? _currentFilePath;
        public string CurrentFilePath
        {
            get => _currentFilePath ?? string.Empty;
            set
            {
                _currentFilePath = value;
                OnPropertyChanged();
            }
        }

        public EditorViewModel()
        {
            StatusText = "Ready";
            NewCommand = new Command(NewFile);
            OpenCommand = new Command(OpenFile);
            SaveCommand = new Command(SaveFile);
            SetEditorCommand = new Command(OnSetEditor);
            GetEditorCommand = new Command(OnGetEditor);
        }

        private void NewFile()
        {
            StatusText = "New file created.";
        }

        private void OpenFile()
        {
            StatusText = "File opened.";
        }

        private void SaveFile()
        {
            StatusText = "File saved.";
        }
        
        private void OnSetEditor()
        {
            StatusText = "Setting editor text...";
        }

        private void OnGetEditor()
        {
            StatusText = "Getting editor text...";
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}