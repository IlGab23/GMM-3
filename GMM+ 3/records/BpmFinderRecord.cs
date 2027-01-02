using GMM__3.Enums;

namespace GMM__3.records
{
    public record BpmFinderRecord(double? bpm,
        int TapCount,
        int WindowSize,
        BpmStabilityEnum Stability,
        double? StabilityDecimal,
        BpmRegularityEnum Regularity,
        double? RegularityDecimal);
}
