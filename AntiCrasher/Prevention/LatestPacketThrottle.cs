using CrabDevKit.Intermediary;
using System;
using System.Collections.Generic;

namespace AntiCrasher.Prevention;

internal sealed class LatestPacketThrottle(TimeSpan interval, Action<ulong, Packet> handle)
{
    private readonly RateLimiter<ulong> _limiter = new(interval, 1);
    private readonly Action<ulong, Packet> _handle = handle;
    private readonly Dictionary<ulong, (byte[] Bytes, int ReadPos)> _waiting = [];
    private bool _handlingWaiting;


    public bool TryHandleNow(ulong clientId, Packet packet)
    {
        if (_handlingWaiting)
            return true;

        if (_limiter.TryUse(clientId))
        {
            _waiting.Remove(clientId);
            return true;
        }

        _waiting[clientId] = (packet.field_Private_ArrayOf_Byte_0, packet.get_readPos());
        return false;
    }

    public void HandleWaiting()
    {
        foreach (ulong clientId in new List<ulong>(_waiting.Keys))
            if (_limiter.TryUse(clientId))
                HandleWaitingNow(clientId);
    }

    public void HandleWaitingNow(ulong clientId)
    {
        if (!_waiting.Remove(clientId, out (byte[] Bytes, int ReadPos) waiting))
            return;

        Packet packet = new();
        packet.SetBytes(waiting.Bytes);
        packet.set_readPos(waiting.ReadPos);

        _handlingWaiting = true;
        try
        {
            _handle(clientId, packet);
        }
        finally
        {
            _handlingWaiting = false;
        }
    }
}