using System.Collections.Generic;
using UnityEngine;

public static class MonsterRegistry
{
    private static readonly List<MonsterController> _all = new List<MonsterController>(128);
    public static IReadOnlyList<MonsterController> All => _all;

    public static void Register(MonsterController c)
    {
        if (c != null && !_all.Contains(c)) _all.Add(c);
    }

    public static void Unregister(MonsterController c)
    {
        if (c != null) _all.Remove(c);
    }
}