using System;
using System.Diagnostics;
using System.Windows.Threading;

namespace GMM__3.MVVM.Models
{
    internal class CronModel : IDisposable
    {
        public event Action<TimeSpan>? TimeUpdated;

        private readonly Stopwatch _stopwatch = new();
        private readonly DispatcherTimer _timer;

        public CronModel()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(31)
            };
            _timer.Tick += OnTimerTick;
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            TimeUpdated?.Invoke(_stopwatch.Elapsed);
        }

        public void Start()
        {
            if (!_stopwatch.IsRunning)
            {
                _stopwatch.Start();
                _timer.Start();
            }
        }

        public void Stop()
        {
            if (_stopwatch.IsRunning)
            {
                _stopwatch.Stop();
                _timer.Stop();
                TimeUpdated?.Invoke(_stopwatch.Elapsed);
            }
        }

        public void Reset()
        {
            _stopwatch.Reset();
            _timer.Stop();
            TimeUpdated?.Invoke(_stopwatch.Elapsed);
        }

        public void Dispose()
        {
            Stop();
            _timer.Tick -= OnTimerTick;
        }
    }
}
