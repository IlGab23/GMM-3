using GMM__3.Core;
using GMM__3.MVVM.Models;

namespace GMM__3.MVVM.ViewModels
{
    class MetroFAQViewModel : ViewModelBase
    {
        private readonly JsonQuery _jsonQuery;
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
            _jsonQuery = new JsonQuery();

            DataText = _jsonQuery.MyFAQMessage;
        }



    }
}
