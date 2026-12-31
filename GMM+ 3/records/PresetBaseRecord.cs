using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.records
{
    public abstract record PresetBaseRecord(string PresetName, int PresetCount, RhythmPatternRecord? RhythmPatternRecord);

    public record PresetClassicRecord(string PresetName, int PresetCount, RhythmPatternRecord? RhythmPatternRecord, int Bpm)
        : PresetBaseRecord(PresetName, PresetCount, RhythmPatternRecord);

    public record PresetPlusRecord(string PresetName, int PresetCount, RhythmPatternRecord? RhythmPatternRecord, int StartBpm, int StopBpm, int Minutes, int Seconds)
        : PresetBaseRecord(PresetName, PresetCount, RhythmPatternRecord);
}
