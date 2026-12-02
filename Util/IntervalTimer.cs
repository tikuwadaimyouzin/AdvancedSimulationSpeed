using System;

namespace AdvancedSimulationSpeed.Util
{
    public class IntervalTimer
    {
        private float _duration;
        private float _elapsed;
        private Action _action;
        private bool _isRunning;

        public float Duration => _duration;
        public float Elapsed => _elapsed;
        public bool IsRunning => _isRunning;
        public float Progress => _duration > 0 ? Math.Min(Math.Max(_elapsed / _duration, 0f), 1f) : 0f;

        private IntervalTimer(float duration, Action action)
        {
            _duration = duration;
            _action = action;
            _isRunning = true;
        }

        public static IntervalTimer Every(float seconds, Action action) 
            => new(seconds, action);

        public static IntervalTimer EveryMilliseconds(float milliseconds, Action action) 
            => new(milliseconds / 1000f, action);

        public IntervalTimer StartPaused()
        {
            _isRunning = false;
            return this;
        }

        public void Start() => _isRunning = true;
        public void Stop() => _isRunning = false;
        public void Reset() => _elapsed = 0;
        
        public void Restart()
        {
            Reset();
            Start();
        }

        public void Trigger()
        {
            _elapsed = 0;
            _action?.Invoke();
        }

        public void Update(float deltaTime)
        {
            if (!_isRunning) return;

            _elapsed += deltaTime;

            if (_elapsed >= _duration)
            {
                Trigger();
            }
        }

        public IntervalTimer WithDuration(float seconds)
        {
            _duration = seconds;
            return this;
        }
    }
}
