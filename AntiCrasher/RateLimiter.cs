using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace AntiCrasher;

internal sealed class RateLimiter<TKey>(TimeSpan interval, int burst)
{
    private static readonly Stopwatch _clock = Stopwatch.StartNew();

    private readonly TimeSpan _interval = interval;
    private readonly TimeSpan _burstAllowance = TimeSpan.FromTicks(interval.Ticks * (burst - 1));
    private readonly Dictionary<TKey, TimeSpan> _nextTimes = [];


    public bool TryUse(TKey key)
    {
        TimeSpan time = _clock.Elapsed;
        _nextTimes.TryGetValue(key, out TimeSpan nextTime);
        if (time < nextTime - _burstAllowance)
            return false;

        _nextTimes[key] = (time > nextTime ? time : nextTime) + _interval;
        return true;
    }
}