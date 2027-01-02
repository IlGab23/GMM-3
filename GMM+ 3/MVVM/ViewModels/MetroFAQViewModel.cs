using GMM__3.Core;

namespace GMM__3.MVVM.ViewModels
{
    class MetroFAQViewModel : ViewModelBase
    {
        private string _dataText = string.Empty;

        public string DataText
        {
            get { return _dataText; }
            set
            {
                _dataText = value;
                OnPropertyChanged();
            }
        }

        public MetroFAQViewModel()
        {
            DataText = Loc.Get("Faq_Message");
        }
    }
}
