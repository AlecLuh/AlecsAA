using System.Reflection;
using HarmonyLib;

namespace AlecsAA.AlecsAACode.Other;

// Credit to @Pikcube for this class file-
// https://github.com/pikcube/Pikcube.Common/blob/master/Code/Utility/PatchingUtilities.cs
public static class PatchingUtilities
{
    public static IEnumerable<MethodBase> TargetGetterOverrides(Type baseType, string propertyName)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public |
                                   BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        // The base type, plus every subclass (including abstract ones)
        var types = AccessTools.AllTypes()
            .Where(t => t == baseType || t.IsSubclassOf(baseType));

        foreach (var type in types)
        {
            // DeclaredOnly: only getters actually written in this class
            var getter = type.GetProperty(propertyName, flags)?.GetMethod;
            if (getter != null && !getter.IsAbstract && !getter.ContainsGenericParameters)
                yield return getter;
        }
    }
}