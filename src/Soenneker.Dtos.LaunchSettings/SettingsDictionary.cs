using System.Collections.Generic;
using System.Threading;

namespace Soenneker.Dtos.LaunchSettings;

internal static class SettingsDictionary<T>
{
    // Distinguish an untouched property from an explicit null in the input JSON.
    internal static readonly Dictionary<string, T> Uninitialized = [];

    internal static Dictionary<string, T> Get(ref Dictionary<string, T> field)
    {
        Dictionary<string, T> current = field;
        if (!ReferenceEquals(current, Uninitialized))
            return current;

        Dictionary<string, T> created = [];
        current = Interlocked.CompareExchange(ref field, created, Uninitialized);
        return ReferenceEquals(current, Uninitialized) ? created : current;
    }
}
