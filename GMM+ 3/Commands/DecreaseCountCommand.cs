using GMM__3.Core;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Commands
{
    internal class DecreaseCountCommand : CommandBase
    {
        private readonly PresetCountSelectorViewModelComponent _context;
        public DecreaseCountCommand(PresetCountSelectorViewModelComponent context)
        {
            _context = context;
            _context.PropertyChanged += OnContextPropertyChanged;
        }

        private void OnContextPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if(e.PropertyName == nameof(_context.Pos))
            {
                OnCanExecuteChanged();
            }
        }

        public override bool CanExecute(object? parameter)
        {
            return _context.CanDecrease && base.CanExecute(parameter);
        }
        public override void Execute(object? parameter)
        {
            int newPos = int.Parse(_context.Pos) - 1;
            _context.Pos = newPos.ToString();
        }
    }
}
