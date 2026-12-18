using CrabDevKit.Intermediary;
using HarmonyLib;
using System;
using System.Text.RegularExpressions;
using UnhollowerBaseLib;

namespace AntiCrasher.Validation;

internal static class ChatboxValidation
{
    private const string ProfanityReplacement = "muck";


    private static bool IsControlCharacter(int character)
        => character < ' ' || character == 0x7F;

    private static int CountLeadingReplacementCharacters(string entry)
    {
        for (int length = Math.Min(entry.Length, ProfanityReplacement.Length) - 1; length > 0; length--)
            if (entry.StartsWith(ProfanityReplacement[^length..], StringComparison.OrdinalIgnoreCase))
                return length;

        return 0;
    }

    private static int CountTrailingReplacementCharacters(string entry)
    {
        for (int length = Math.Min(entry.Length, ProfanityReplacement.Length) - 1; length > 0; length--)
            if (entry.EndsWith(ProfanityReplacement[..length], StringComparison.OrdinalIgnoreCase))
                return length;

        return 0;
    }

    private static int CountTypedCharacters(string entry)
    {
        if (ProfanityReplacement.Contains(entry, StringComparison.OrdinalIgnoreCase))
            return 0;

        return entry.Length - CountLeadingReplacementCharacters(entry) - CountTrailingReplacementCharacters(entry);
    }

    private static int GetLongestSendableLength(Chatbox chatbox)
    {
        int typedLength = chatbox.get_maxMsgLength();
        int mostGrowth = 0;

        Il2CppSystem.Collections.Generic.List<string> profanity = chatbox.get_profanity();
        for (int i = 0; i < profanity.Count; i++)
        {
            string entry = profanity[i];
            if (entry.Length == 0 || Regex.Escape(entry) != entry)
                return int.MaxValue;

            int growth = ProfanityReplacement.Length - entry.Length;
            if (growth <= 0)
                continue;

            int typedCharacters = CountTypedCharacters(entry);
            if (typedCharacters <= 0)
                return int.MaxValue;

            mostGrowth = Math.Max(mostGrowth, typedLength * growth / typedCharacters);
        }

        return typedLength + mostGrowth;
    }

    private static string RemoveControlCharacters(string text)
    {
        char[] characters = text.ToCharArray();
        for (int i = 0; i < characters.Length; i++)
            if (IsControlCharacter(characters[i]))
                characters[i] = ' ';

        return new string(characters);
    }

    // Don't relay line breaks or other control characters, which can fake chat lines from other players, or more of a message than vanilla clients let players type, flagging messages longer than profanity filtering can make one
    [HarmonyPatch(typeof(ServerHandle), nameof(ServerHandle.ReceiveChatMessage))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static bool PreServerHandleReceiveChatMessage(ulong param_0, Packet param_1)
    {
        int initialReadPos = param_1.get_readPos();
        int length = param_1.ReadInt(true);
        int start = param_1.get_readPos();
        param_1.set_readPos(initialReadPos);

        if (length < 0 || length > param_1.Length() - start)
            return true;

        if (Chatbox.Instance && length > GetLongestSendableLength(Chatbox.Instance))
        {
            AntiCrasher.Instance.Flag(param_0, FlagReason.LongChatMessagePacket);
            return false;
        }

        if (Chatbox.Instance && length > Chatbox.Instance.get_maxMsgLength())
        {
            length = Chatbox.Instance.get_maxMsgLength();
            param_1.OverwriteBytes(initialReadPos, BitConverter.GetBytes(length));
        }

        Il2CppStructArray<byte> readableBuffer = param_1.field_Private_ArrayOf_Byte_0;
        for (int i = start; i < start + length; i++)
            if (IsControlCharacter(readableBuffer[i]))
                param_1.OverwriteBytes(i, [(byte)' ']);

        return true;
    }

    // Don't show line breaks or other control characters from hosts that relay them
    [HarmonyPatch(typeof(Chatbox), nameof(Chatbox.AppendMessage))]
    [HarmonyPrefix]
    [HarmonyPriority(PatchPriority.Validation)]
    internal static void PreChatboxAppendMessage(ref string param_2, ref string param_3)
    {
        param_2 = RemoveControlCharacters(param_2);
        param_3 = RemoveControlCharacters(param_3);
    }

    // Don't allow force message to make the messages string really long
    [HarmonyPatch(typeof(Chatbox), nameof(Chatbox.ForceMessage))]
    [HarmonyPostfix]
    internal static void PostChatboxForceMessage(Chatbox __instance)
    {
        if (__instance.messages.text.Length > __instance.get_maxChars())
            __instance.messages.text = __instance.messages.text[^(__instance.get_purgeAmount())..];
    }
}