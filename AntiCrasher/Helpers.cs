using System;
using UnhollowerBaseLib;
using UnityEngine;

namespace AntiCrasher;

internal static class InvalidHelpers
{
    internal static bool IsInvalid(this float value)
        => float.IsNaN(value) || float.IsInfinity(value) || value == float.MaxValue || value == float.MinValue;

    internal static bool IsInvalid(this Vector3 value)
        => value.x.IsInvalid() || value.y.IsInvalid() || value.z.IsInvalid();
}

internal static class PacketOverwriteHelpers
{
    public static void OverwriteBytes(this Packet packet, int position, byte[] bytes)
    {
        Il2CppStructArray<byte> readableBuffer = packet.field_Private_ArrayOf_Byte_0;
        Il2CppSystem.Collections.Generic.List<byte> buffer = packet.field_Private_List_1_Byte_0;
        for (int i = 0; i < bytes.Length; i++)
        {
            readableBuffer[position + i] = bytes[i];
            buffer[position + i] = bytes[i];
        }
    }

    public static void OverwriteFloat(this Packet packet, int position, float value)
        => packet.OverwriteBytes(position, BitConverter.GetBytes(value));

    public static void OverwriteVector3(this Packet packet, int position, Vector3 value)
    {
        packet.OverwriteFloat(position, value.x);
        packet.OverwriteFloat(position + sizeof(float), value.y);
        packet.OverwriteFloat(position + sizeof(float) * 2, value.z);
    }
}