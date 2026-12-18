using CrabDevKit.Intermediary;
using HarmonyLib;
using UnityEngine;

namespace AntiCrasher.Validation;

internal static class DamageValidation
{
    // Don't allow invalid direction vector3
    // Don't allow damage with invalid object
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerDamage))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandlePlayerDamage(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();

        param_1.ReadUlong(true); // otherClientId, discard
        param_1.ReadInt(true); // damage, discard
        Vector3 direction = param_1.ReadVector3(true);

        if (direction.IsInvalid() || (direction != Vector3.zero && (direction.magnitude > 1.0001f || direction.magnitude < 0.9999f)))
        {
            AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidPlayerDamagePacket);
            param_1.set_readPos(initialReadPos);
            return false;
        }

        int itemId = param_1.ReadInt(true);
        if (itemId < 0)
        {
            if (itemId < -2)
            {
                AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidPlayerDamagePacket);
                param_1.set_readPos(initialReadPos);
                return false;
            }

            param_1.set_readPos(initialReadPos);
            return true;
        }

        ItemData item = ItemManager.GetItemById(itemId);
        if (item == null)
        {
            AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidPlayerDamagePacket);
            param_1.set_readPos(initialReadPos);
            return false;
        }

        if (item.itemName != "Snowball")
        {
            param_1.set_readPos(initialReadPos);
            return true;
        }

        int uniqueId = param_1.ReadInt(true);

        if (
            SharedObjectManager.Instance.Contains(uniqueId) &&
            SharedObjectManager.Instance.GetSharedObject(uniqueId).GetComponent<Deobf_ThrownSnowball>() == null
        )
        {
            AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidPlayerDamagePacket);
            param_1.set_readPos(initialReadPos);
            return false;
        }

        param_1.set_readPos(initialReadPos);
        return true;
    }

    // Don't allow invalid direction vector3
    [HarmonyPatch(typeof(ClientHandle), nameof(ClientHandle.PlayerDamage))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreClientHandlePlayerDamage(Packet param_0)
    {
        int initialReadPos = param_0.get_readPos();

        ulong attackerClientId = param_0.ReadUlong(true);
        param_0.ReadUlong(true); // hurtClientId, discard
        param_0.ReadInt(true); // damage, discard
        Vector3 direction = param_0.ReadVector3(true);

        if (direction.IsInvalid())
        {
            AntiCrasher.Instance.Flag(attackerClientId, FlagReason.InvalidPlayerDamagePacketFromHost, blockOffender: false);
            param_0.set_readPos(initialReadPos);
            return false;
        }

        if (direction != Vector3.zero && (direction.magnitude > 1.0001f || direction.magnitude < 0.9999f))
        {
            AntiCrasher.Instance.Flag(attackerClientId, FlagReason.InvalidPlayerDamagePacketFromHost, blockOffender: false);
            param_0.OverwriteVector3(initialReadPos + sizeof(ulong) + sizeof(ulong) + sizeof(int), direction.normalized);
        }

        param_0.set_readPos(initialReadPos);
        return true;
    }


    // Don't allow deaths with an invalid direction
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PlayerDied))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandlePlayerDied(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();

        param_1.ReadUlong(true); // killerClientId, discard
        Vector3 direction = param_1.ReadVector3(true);

        param_1.set_readPos(initialReadPos);

        if (direction.IsInvalid())
        {
            AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidPlayerDiedPacket);
            return false;
        }
        
        return true;
    }

    // Don't allow an invalid direction for deaths
    [HarmonyPatch(typeof(ClientHandle), nameof(ClientHandle.PlayerDied))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static void PreClientHandlePlayerDied(Packet param_0)
    {
        int initialReadPos = param_0.get_readPos();

        param_0.ReadUlong(true); // deadClientId, discard
        param_0.ReadUlong(true); // killerClientId, discard
        
        int directionPos = param_0.get_readPos();
        Vector3 direction = param_0.ReadVector3(true);

        if (direction.IsInvalid())
            param_0.OverwriteVector3(directionPos, Vector3.zero);

        param_0.set_readPos(initialReadPos);
    }


    // Don't allow punches in an invalid direction, which vanilla hosts can pass on as a push of NaN
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.PunchPlayer))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandlePunchPlayer(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();

        param_1.ReadUlong(true); // punchedClientId, discard
        Vector3 direction = param_1.ReadVector3(true);

        param_1.set_readPos(initialReadPos);

        if (!direction.IsInvalid())
            return true;

        AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidPunchPlayerPacket);
        return false;
    }

    // Don't allow being pushed in an invalid direction
    [HarmonyPatch(typeof(ClientHandle), nameof(ClientHandle.PunchPlayer))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static void PreClientHandlePunchPlayer(Packet param_0)
    {
        int initialReadPos = param_0.get_readPos();

        ulong punchingClientId = param_0.ReadUlong(true);
        param_0.ReadUlong(true); // punchedClientId, discard

        int directionPos = param_0.get_readPos();
        Vector3 direction = param_0.ReadVector3(true);

        if (direction.IsInvalid())
        {
            AntiCrasher.Instance.Flag(punchingClientId, FlagReason.InvalidPunchPlayerPacketFromHost, blockOffender: false);
            param_0.OverwriteVector3(directionPos, Vector3.zero);
        }

        param_0.set_readPos(initialReadPos);
    }


    // Don't allow damaging Tantan illegally
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.CrabDamage))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandleCrabDamage(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();

        int itemId = param_1.ReadInt(true);
        int uniqueId = param_1.ReadInt(true);

        ItemData item = ItemManager.GetItemById(itemId);
        if (item == null || item.itemName != "Snowball")
        {
            AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidCrabDamagePacket);
            param_1.set_readPos(initialReadPos);
            return false;
        }

        if (!SharedObjectManager.Instance.Contains(uniqueId))
        {
            param_1.set_readPos(initialReadPos);
            return false;
        }

        SharedObject shared = SharedObjectManager.Instance.GetSharedObject(uniqueId);
        if (shared != null)
        {
            Deobf_ThrownSnowball snowball = shared.GetComponent<Deobf_ThrownSnowball>();
            if (snowball == null)
            {
                AntiCrasher.Instance.Flag(param_0, FlagReason.InvalidCrabDamagePacket);
                param_1.set_readPos(initialReadPos);
                return false;
            }
        }

        param_1.set_readPos(initialReadPos);
        return true;
    }
}