using GMM__3.Commands;
using GMM__3.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class PresetCountSelectorViewModelComponent : ViewModelBase
    {
        public event Action<int>? CountChanged;

        public bool CanDecrease => int.TryParse(Pos, out int p) && p > 1;
        public bool CanIncrease => int.TryParse(Pos, out int p) && p < MaxCount;

        private int _maxCount;
        public int MaxCount
        {
            get { return _maxCount; }
            set
            {
                if (_maxCount == value) return;
                _maxCount = value;
                OnPropertyChanged();
            }
        }

        private string _pos = "-";
        public string Pos
        {
            get { return _pos; }
            set
            {
                if (_pos == value) return;
                if(int.TryParse(value, out int result))
                {
                    _pos = value;
                    OnPropertyChanged();
                    CountChanged?.Invoke(result);
                }
                
            }
        }

        public ICommand? IncreaseCountCommand { get; set; }
        public ICommand? DecreaseCountCommand { get; set; }

        public PresetCountSelectorViewModelComponent(int maxCount)
        {
            MaxCount = maxCount;

            IncreaseCountCommand = new IncreaseCountCommand(this);
            DecreaseCountCommand = new DecreaseCountCommand(this);

        }

        public void CardSelected(int pos)
        {
            _pos = pos.ToString();
            OnPropertyChanged(nameof(Pos));
        }
        public void ClearSelection()
        {
            _pos = "-";
            OnPropertyChanged(nameof(Pos));
        }
    }
}
