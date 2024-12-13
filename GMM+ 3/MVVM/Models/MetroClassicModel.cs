using GMM__3.Events;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Media;
using System.Net;
using System.Text;
using System.Threading;
using System.Windows;

namespace GMM__3.MVVM.Models
{
    class MetroClassicModel
    {
        private int _bpm;
        private int _delay;
        private readonly BpmStore _bpmStore;
        private readonly MetroStopFlag _metroStopFlag;
        //private readonly int _maxTicks = 2000;
        private int _ticks;
        private Timer _timer;
        SoundPlayer BIP;

        public MetroClassicModel(BpmStore bpmStore, MetroStopFlag metroStopFlag)
        {
            _metroStopFlag = metroStopFlag;
            BIP = new SoundPlayer("Sounds/bep.wav");
            BIP.Load();

            _bpmStore = bpmStore;


            _bpmStore.StartBPMChanged += OnStartBpmChanged;
            _metroStopFlag.stopFlag += OnStopCommandExecuted;
        }

        private void OnStartBpmChanged(int obj)
        {
            _bpm = obj;
            _delay = 60000 / _bpm;
            _timer = new Timer(Tick, null, 0, _delay);
            _ticks = 0;
        }

        private void OnStopCommandExecuted()
        {
            if (_timer != null)
            {
                _timer.Dispose();
            }
        }

        private void Tick(object state)
        {
            BIP.Play();
            _ticks++;
            Debug.WriteLine($"Timer Tick: {_ticks}");
            //if (_ticks == _maxTicks)
            //{
            //    _timer.Dispose();
            //}
        }
    }
}
