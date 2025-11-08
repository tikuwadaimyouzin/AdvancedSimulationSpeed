using System;

namespace AdvancedSimulationSpeed.Util
{
    public class IntervalTimer
    {
        public float Duration { get; private set; }
        public float Elapsed { get; private set; }
        public Action Action { get; }

        public IntervalTimer(Action action) : this(1, 0, action) { }
        public IntervalTimer(float duration, Action action) : this(duration, 0, action) { }
        public IntervalTimer(float duration, float elapsed, Action action)
        {
            Duration = duration;
            Elapsed = elapsed;
            Action = action;
        }

        public static IntervalTimer BySeconds(float durationSec, Action action) => new(durationSec, action);
        public static IntervalTimer ByMilliSeconds(float durationMilliSec, Action action) => BySeconds(durationMilliSec / 1000f, action);

        public void Reset()
        {
            Elapsed = 0;
        }

        public void InvokeAction() {
            Elapsed = 0;
            Action();
        }

        public void Update(float delta)
        {
            Elapsed += delta;
            
            if (Elapsed >= Duration)
            {
                InvokeAction();
            }
        }

    }
}
