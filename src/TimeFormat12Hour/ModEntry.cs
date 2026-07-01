using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace TimeFormat12Hour;

public class ModEntry : IModApi
{
    private const string ModId = "12HourClock";
    private const string Version = "1.0";

    public void InitMod(Mod _modInstance)
    {
        try
        {
            var harmony = new Harmony(ModId);
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            int count = 0;
            foreach (var m in harmony.GetPatchedMethods()) count++;
            Debug.Log($"[{ModId} v{Version}] PatchAll succeeded — {count} method(s) patched");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[{ModId} v{Version}] PatchAll failed: {ex}");
        }
    }
}
