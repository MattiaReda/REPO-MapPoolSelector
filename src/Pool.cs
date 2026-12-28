using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MapPoolSelector;

internal sealed class Pool
{
    readonly HashSet<string> excluded = new(StringComparer.Ordinal);

    internal Pool(string encoded)
    {
        foreach (var token in encoded.Split(','))
        {
            if (token.Length == 0) continue;
            try { excluded.Add(Encoding.UTF8.GetString(Convert.FromBase64String(token))); }
            catch (FormatException) { /* Ignore damaged entries individually. */ }
        }
    }

    internal string Encode() => string.Join(",", excluded.OrderBy(x => x, StringComparer.Ordinal)
        .Select(x => Convert.ToBase64String(Encoding.UTF8.GetBytes(x))));

    internal bool Includes(string id) => !excluded.Contains(id);

    internal bool RestoreIfEmpty(ICollection<string> ids)
    {
        if (ids.Count == 0 || ids.Any(Includes)) return false;
        excluded.ExceptWith(ids);
        return true;
    }

    internal bool Apply(ICollection<string> live, ISet<string> shown, ISet<string> chosen)
    {
        if (!live.Any(id => shown.Contains(id) && chosen.Contains(id))) return false;
        foreach (var id in live)
        {
            if (!shown.Contains(id)) continue;
            if (chosen.Contains(id)) excluded.Remove(id);
            else excluded.Add(id);
        }
        return true;
    }
}
