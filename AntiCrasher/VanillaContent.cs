using System;
using UnhollowerBaseLib;

namespace AntiCrasher;

internal static class VanillaContent
{
    public static readonly IntPtr[] ReusableItemClasses =
    [
        Il2CppClassPointerStore<ItemGun>.NativeClassPtr,
        Il2CppClassPointerStore<ItemMelee>.NativeClassPtr
    ];
    public static readonly IntPtr[] UsableItemClasses =
    [
        .. ReusableItemClasses,
        Il2CppClassPointerStore<ItemThrowable>.NativeClassPtr
    ];
    public static readonly IntPtr[] ItemClasses =
    [
        .. UsableItemClasses,
        Il2CppClassPointerStore<ItemOther>.NativeClassPtr,
        Il2CppClassPointerStore<ItemAmmo>.NativeClassPtr
    ];
    public static readonly IntPtr[] InputInteractableClasses =
    [
        .. ItemClasses,
        Il2CppClassPointerStore<Money>.NativeClassPtr,
        Il2CppClassPointerStore<Deobf_SnowballPile>.NativeClassPtr,
        Il2CppClassPointerStore<LobbyReadyInteract>.NativeClassPtr,
        Il2CppClassPointerStore<MoveInteract>.NativeClassPtr,
        Il2CppClassPointerStore<BustlingButtonInteract>.NativeClassPtr
    ];


    public static bool IsExactlyAnyOf(Il2CppObjectBase instance, IntPtr[] classes)
        => Array.IndexOf(classes, IL2CPP.il2cpp_object_get_class(instance.Pointer)) != -1;

    public static bool IsExactly<T>(Il2CppObjectBase instance)
        => IL2CPP.il2cpp_object_get_class(instance.Pointer) == Il2CppClassPointerStore<T>.NativeClassPtr;

    public static bool IsItemOf(int itemId, IntPtr[] classes)
    {
        ItemData item = ItemManager.GetItemById(itemId);
        if (item == null || item.itemPrefab == null)
            return false;

        ItemPrefab prefab = item.itemPrefab.GetComponent<ItemPrefab>();
        return prefab != null && IsExactlyAnyOf(prefab, classes);
    }
}