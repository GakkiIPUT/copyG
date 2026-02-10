using System.Collections.Generic;
using UnityEngine;

public static class AdventurerRegistry
{
    private static readonly List<AdventurerController> _all = new List<AdventurerController>(128);
    public static IReadOnlyList<AdventurerController> All => _all;

    public static void Register(AdventurerController c)
    {
        if (c != null && !_all.Contains(c)) _all.Add(c);
    }

    public static void Unregister(AdventurerController c)
    {
        if (c != null) _all.Remove(c);
    }
}