using GMM__3.Core;
using System;

namespace GMM__3.Commands
{
    internal class ToggleRhythmVisibilityCommand : CommandBase
    {
        private readonly Action _toggleAction;

        public ToggleRhythmVisibilityCommand(Action toggleAction)
        {
            _toggleAction = toggleAction;
        }

        public override bool CanExecute(object? parameter)
        {
            return base.CanExecute(parameter);
        }

        public override void Execute(object? parameter)
        {
            _toggleAction();
        }
    }
}
