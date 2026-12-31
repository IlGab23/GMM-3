using GMM__3.Enums;
using GMM__3.Events;
using GMM__3.records;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.MVVM.Models
{
    internal class MetroBpmFinderModel
    {
        private readonly Stopwatch _stopwatch = new();
        private readonly Queue<double> _intervalsMs = new();
        private const int MAX_SAMPLES = 8; // Max 8 values in queue
        private const double RESET_TIMEOUT_MS = 10000.0; // 10 secs
        private int _tapCount = 0;
        private readonly BpmFinderStore _bpmFinderStore;
        private double _lastTapDelay;
        public MetroBpmFinderModel(BpmFinderStore bpmFinderStore)
        {
            _bpmFinderStore = bpmFinderStore;

            _bpmFinderStore.TapDelay += OnTap;
        }

        private void OnTap()
        {
            if (!_stopwatch.IsRunning)
            {
                _stopwatch.Start();
                _tapCount = 1;
                _bpmFinderStore.SendBpm(new BpmFinderRecord(null, _tapCount, MAX_SAMPLES, BpmStabilityEnum.Waiting, null, BpmRegularityEnum.InsuficientData, null));
                return;
            }

            double delayMs = _stopwatch.Elapsed.TotalMilliseconds;
            _stopwatch.Restart();

            if(delayMs > RESET_TIMEOUT_MS)
            {
                _intervalsMs.Clear();
                _tapCount = 1;
                _bpmFinderStore.SendBpm(new BpmFinderRecord(null, _tapCount, MAX_SAMPLES, BpmStabilityEnum.Waiting, null, BpmRegularityEnum.InsuficientData, null));
                return;
            }

            if (delayMs < 50.0)
            {
                _bpmFinderStore.SendBpm(BuildCurrentResult());
                return;
            }

            _tapCount++;
            _intervalsMs.Enqueue(delayMs);
            if(_intervalsMs.Count > MAX_SAMPLES)
            {
                _intervalsMs.Dequeue();
            }

            _bpmFinderStore.SendBpm(BuildCurrentResult());

        }

        private BpmFinderRecord BuildCurrentResult()
        {
            if(_intervalsMs.Count == 0)
            {
                return new BpmFinderRecord(null, _tapCount, MAX_SAMPLES, BpmStabilityEnum.Waiting, null, BpmRegularityEnum.InsuficientData, null);
            }

            double avg = _intervalsMs.Average();
            int bpm = Math.Clamp((int)Math.Round(60000.0 / avg), 40, 240);

            BpmRegularityEnum regularity;
            double? MaxDevRatio = null;
            if (_intervalsMs.Count < 2)
            {
                regularity = BpmRegularityEnum.InsuficientData;
            }
            else
            {
                MaxDevRatio = _intervalsMs.Max(d => Math.Abs(d - avg)) / avg;
                regularity = MaxDevRatio <= 0.08 ? BpmRegularityEnum.Regular
                    : MaxDevRatio <= 0.16 ? BpmRegularityEnum.SlightlyIrregular
                    : BpmRegularityEnum.Irregular;
            }

            BpmStabilityEnum stability;
            double? cv = null;
            if (_intervalsMs.Count < 3)
            {
                stability = BpmStabilityEnum.Stabilizing;
            }
            else
            {
                double variance = _intervalsMs.Average(d => Math.Pow(d - avg, 2));
                cv = Math.Sqrt(variance) / avg;

                stability = cv <= 0.05 ? BpmStabilityEnum.Stable
                  : cv <= 0.12 ? BpmStabilityEnum.Fluctuating
                  : BpmStabilityEnum.Unstable;
            }

            return new BpmFinderRecord(bpm, _tapCount, MAX_SAMPLES, stability, cv, regularity, MaxDevRatio);
        }
        public void Reset()
        {
            _stopwatch.Reset();
            _intervalsMs.Clear();
            _tapCount = 0;
            _bpmFinderStore.SendBpm(new BpmFinderRecord(null, 0, MAX_SAMPLES, BpmStabilityEnum.Waiting, null, BpmRegularityEnum.InsuficientData, null));
        }

        public void Dispose()
        {
            _bpmFinderStore.TapDelay -= OnTap;
        }

    }
}
