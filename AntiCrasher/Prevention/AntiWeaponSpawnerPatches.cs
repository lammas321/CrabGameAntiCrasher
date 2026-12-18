using HarmonyLib;

namespace AntiCrasher.Prevention;

internal static class AntiWeaponSpawnerPatches
{
    [HarmonyPatch(typeof(ItemManager), nameof(ItemManager.Awake))]
    [HarmonyPostfix]
    [HarmonyPriority(PatchPriority.DataFix)]
    internal static void PostItemManagerAwake()
    {
        foreach (ItemData item in ItemManager.idToItem.Values)
            item.itemPrefab.GetComponent<SharedObject>().id = -1;
    }
}