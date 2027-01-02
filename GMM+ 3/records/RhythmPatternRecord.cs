using GMM__3.Enums;

namespace GMM__3.records
{
    public record RhythmPatternRecord(
        BeatSoundTypeEnum[] Beats,
        BeatSoundTypeEnum[] Subdivisions
        );
}
