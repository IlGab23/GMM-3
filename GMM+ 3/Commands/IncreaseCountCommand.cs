using GMM__3.Core;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Commands
{
    internal class IncreaseCountCommand : CommandBase
    {
        private readonly PresetCountSelectorViewModelComponent _context;

        public IncreaseCountCommand(PresetCountSelectorViewModelComponent context)
        {
            _context = context;
            _context.PropertyChanged += OnContextPropertyChanged;
        }

        private void OnContextPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_context.Pos) || e.PropertyName == nameof(_context.MaxCount))
            {
                OnCanExecuteChanged();
            }
        }

        public override bool CanExecute(object? parameter)
        {
            return _context.CanIncrease && base.CanExecute(parameter);
        }

        public override void Execute(object? parameter)
        {
            int newPos = int.Parse(_context.Pos) + 1;
            _context.Pos = newPos.ToString();
        }
    }
}
