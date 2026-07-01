using HarmonyLib;

namespace TimeFormat12Hour.Patches;

[HarmonyPatch(typeof(ValueDisplayFormatters), nameof(ValueDisplayFormatters.WorldTime))]
internal static class WorldTime_12HourPatch
{
    private static bool Prefix(ulong _worldTime, string _format, ref string __result)
    {
        var t = GameUtils.WorldTimeToElements(_worldTime);
        int day = t.Item1;
        int h24 = t.Item2;
        int m = t.Item3;
        int h12 = h24 % 12;
        if (h12 == 0) h12 = 12;
        string ampm = h24 < 12 ? "AM" : "PM";

        string original = string.Format(_format, day, h24, m);
        string twentyFour = $"{h24:D2}:{m:D2}";
        string twelve = $"{h12}:{m:D2} {ampm}";
        __result = original.Replace(twentyFour, twelve);
        return false;
    }
}

[HarmonyPatch(typeof(GameUtils), nameof(GameUtils.WorldTimeToString))]
internal static class WorldTimeToString_12HourPatch
{
    private static void Postfix(ulong _worldTime, ref string __result)
    {
        var t = GameUtils.WorldTimeToElements(_worldTime);
        int day = t.Item1;
        int h24 = t.Item2;
        int m = t.Item3;
        int h12 = h24 % 12;
        if (h12 == 0) h12 = 12;
        string ampm = h24 < 12 ? "AM" : "PM";

        __result = $"{day} {h12}:{m:D2} {ampm}";
    }
}

[HarmonyPatch(typeof(GameUtils), nameof(GameUtils.WorldTimeToHourMinutesString))]
internal static class WorldTimeToHourMinutesString_12HourPatch
{
    private static void Postfix(ulong _worldTime, ref string __result)
    {
        var t = GameUtils.WorldTimeToElements(_worldTime);
        int h24 = t.Item2;
        int m   = t.Item3;
        int h12 = h24 % 12;
        if (h12 == 0) h12 = 12;
        string ampm = h24 < 12 ? "AM" : "PM";

        __result = $"{h12}:{m:D2} {ampm}";
    }
}

[HarmonyPatch(typeof(XUiC_CompassWindow), nameof(XUiC_CompassWindow.GetBindingValueInternal))]
internal static class CompassTimeBinding_12HourPatch
{
    private static bool Prefix(ref string value, string bindingName, ref bool __result)
    {
        if (bindingName != "time") return true;

        if (!XUi.IsGameRunning())
        {
            value = "";
            __result = true;
            return false;
        }

        ulong worldTime = GameManager.Instance.World.worldTime;
        var t = GameUtils.WorldTimeToElements(worldTime);
        int h24 = t.Item2;
        int m = t.Item3;
        int h12 = h24 % 12;
        if (h12 == 0) h12 = 12;
        string ampm = h24 < 12 ? "AM" : "PM";

        value = $"{h12}:{m:D2} {ampm}";
        __result = true;
        return false;
    }
}
