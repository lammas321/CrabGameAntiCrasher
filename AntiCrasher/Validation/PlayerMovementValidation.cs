using CrabDevKit.Intermediary;
using HarmonyLib;
using System;
using UnityEngine;

namespace AntiCrasher.Validation;

internal static class PlayerMovementValidation
{
    // Don't allow players at invalid coordinates
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerPosition))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandlePlayerPosition(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();

        Vector3 playerPosition = param_1.ReadVector3(true);

        if (playerPosition.IsInvalid())
        {
            AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidPlayerPositionPacket);
            param_1.set_readPos(initialReadPos);
            return false;
        }

        param_1.set_readPos(initialReadPos);
        return true;
    }

    [HarmonyPatch(typeof(ClientHandle), nameof(ClientHandle.PlayerPosition))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreClientHandlePlayerPosition(Packet param_0)
    {
        int initialReadPos = param_0.get_readPos();

        ulong clientId = param_0.ReadUlong(true);
        Vector3 playerPosition = param_0.ReadVector3(true);

        if (playerPosition.IsInvalid())
        {
            AntiCrasher.Instance.Flag(clientId, FlagReason.InvalidPlayerPositionPacketFromHost, blockOffender: false);
            param_0.set_readPos(initialReadPos);
            return false;
        }

        param_0.set_readPos(initialReadPos);
        return true;
    }


    // Don't allow players with invalid rotations
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerRotation))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandlePlayerRotation(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();

        float playerRotationY = param_1.ReadFloat(true);
        float playerRotationX = param_1.ReadFloat(true);

        if (playerRotationX.IsInvalid() || playerRotationY.IsInvalid())
        {
            AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidPlayerRotationPacket);
            param_1.set_readPos(initialReadPos);
            return false;
        }

        float pitch = Math.Clamp(MathF.IEEERemainder(playerRotationX, 360f), -90f, 90f);
        param_1.OverwriteFloat(initialReadPos + sizeof(float), pitch);
        param_1.set_readPos(initialReadPos);
        return true;
    }
    
    [HarmonyPatch(typeof(ClientHandle), nameof(ClientHandle.PlayerRotation))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreClientHandlePlayerRotation(Packet param_0)
    {
        int initialReadPos = param_0.get_readPos();

        ulong clientId = param_0.ReadUlong(true);
        float playerRotationY = param_0.ReadFloat(true);
        float playerRotationX = param_0.ReadFloat(true);

        if (playerRotationX.IsInvalid() || playerRotationY.IsInvalid())
        {
            AntiCrasher.Instance.Flag(clientId, FlagReason.InvalidPlayerRotationPacketFromHost, blockOffender: false);
            param_0.set_readPos(initialReadPos);
            return false;
        }

        float pitch = Math.Clamp(MathF.IEEERemainder(playerRotationX, 360f), -90f, 90f);
        param_0.OverwriteFloat(initialReadPos + sizeof(ulong) + sizeof(float), pitch);
        param_0.set_readPos(initialReadPos);
        return true;
    }


    // Don't allow animations other than crouching, the only one vanilla clients send
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerAnimation))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandlePlayerAnimation(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();

        int playerAnimation = param_1.ReadInt(true);

        if (playerAnimation != (int)OnlinePlayerMovement_PlayerAnimation.Crouch)
        {
            AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidPlayerAnimationPacket);
            param_1.set_readPos(initialReadPos);
            return false;
        }

        param_1.set_readPos(initialReadPos);
        return true;
    }

    [HarmonyPatch(typeof(ClientHandle), nameof(ClientHandle.PlayerAnimation))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreClientHandlePlayerAnimation(Packet param_0)
    {
        int initialReadPos = param_0.get_readPos();

        ulong clientId = param_0.ReadUlong(true);
        int playerAnimation = param_0.ReadInt(true);

        if (playerAnimation != (int)OnlinePlayerMovement_PlayerAnimation.Crouch)
        {
            AntiCrasher.Instance.Flag(clientId, FlagReason.InvalidPlayerAnimationPacketFromHost, blockOffender: false);
            param_0.set_readPos(initialReadPos);
            return false;
        }

        param_0.set_readPos(initialReadPos);
        return true;
    }
}