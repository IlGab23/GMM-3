using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Enums
{
    public enum BpmStabilityEnum
    {
        Waiting,
        Stabilizing,
        Stable,
        Fluctuating,
        Unstable
    }

    public enum BpmRegularityEnum
    {
        InsuficientData,
        Regular,
        SlightlyIrregular,
        Irregular
    }
}
