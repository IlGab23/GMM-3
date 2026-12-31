using GMM__3.Core;
using GMM__3.MVVM.Models;
using System;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class CronViewModelComponent : ViewModelBase
    {
        private readonly CronModel _cronModel;

        private string _cronMinutes = "00";
        public string CronMinutes
        {
            get { return _cronMinutes; }
            set
            {
                if (_cronMinutes == value) return;
                _cronMinutes = value;
                OnPropertyChanged();
            }
        }

        private string _cronSeconds = "00";
        public string CronSeconds
        {
            get { return _cronSeconds; }
            set
            {
                if (_cronSeconds == value) return;
                _cronSeconds = value;
                OnPropertyChanged();
            }
        }

        private string _cronMilliseconds = "000";
        public string CronMilliseconds
        {
            get { return _cronMilliseconds; }
            set
            {
                if (_cronMilliseconds == value) return;
                _cronMilliseconds = value;
                OnPropertyChanged();
            }
        }

        public CronViewModelComponent()
        {
            _cronModel = new CronModel();
            _cronModel.TimeUpdated += OnTimeUpdated;
        }

        private void OnTimeUpdated(TimeSpan elapsed)
        {
            CronMilliseconds = elapsed.Milliseconds.ToString("D3");
            CronSeconds = elapsed.Seconds.ToString("D2");
            CronMinutes = ((int)elapsed.TotalMinutes).ToString("D2");
        }

        public void Start()
        {
            _cronModel.Start();
        }

        public void Stop()
        {
            _cronModel.Stop();
        }

        public void Reset()
        {
            _cronModel.Stop();
            _cronModel.Reset();
        }

        public override void Dispose()
        {
            _cronModel.TimeUpdated -= OnTimeUpdated;
            _cronModel.Dispose();
            base.Dispose();
        }
    }
}
