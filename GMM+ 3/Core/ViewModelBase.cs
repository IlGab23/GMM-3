using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GMM__3.Core
{
    public class ViewModelBase : INotifyPropertyChanged
    {

        public virtual void Dispose()
        {

        }

        public virtual void StartCommandFlag()
        {

        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
