using GMM__3.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.records
{
    public record RhythmPatternRecord(
        BeatSoundTypeEnum[] Beats,
        BeatSoundTypeEnum[] Subdivisions
        );
}
