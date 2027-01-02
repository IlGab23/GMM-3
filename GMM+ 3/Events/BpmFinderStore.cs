using GMM__3.records;

namespace GMM__3.Events
{
    internal class BpmFinderStore
    {
        public event Action? TapDelay;
        public event Action<BpmFinderRecord>? NewBpm;

        public void NewTap()
        {
            TapDelay?.Invoke();
        }

        public void SendBpm(BpmFinderRecord bpm)
        {
            NewBpm?.Invoke(bpm);
        }
    }
}
