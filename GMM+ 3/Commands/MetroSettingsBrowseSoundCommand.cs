using GMM__3.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Commands
{
    internal class MetroSettingsBrowseSoundCommand : CommandBase
    {

        public override bool CanExecute(object? parameter)
        {
            bool isWIP = true;
            return isWIP && base.CanExecute(parameter);
        }
        public override void Execute(object? parameter)
        {
            throw new NotImplementedException();
        }
    }
}
