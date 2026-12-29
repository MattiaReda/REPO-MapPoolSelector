using System;

namespace MapPoolSelector;

internal static class MenuRules
{
    internal static bool Italian(string code) =>
        string.Equals(code, "it", StringComparison.OrdinalIgnoreCase) ||
        code?.StartsWith("it-", StringComparison.OrdinalIgnoreCase) == true ||
        code?.StartsWith("it_", StringComparison.OrdinalIgnoreCase) == true;

    internal static string Title(string localized, string original, string id) =>
        !string.IsNullOrWhiteSpace(localized) ? localized :
        !string.IsNullOrWhiteSpace(original) ? original : id;

    // Centres in the common parent coordinate system, independent of resolution and pivot.
    internal static (float x, float y) Position(float leftEdge, float inviteLeft,
        float inviteRight, float bottom, float top, float width, float height, bool occupied, float? preferredX = null)
    {
        const float gap = 9;
        if (!occupied && inviteLeft - leftEdge >= width + 2 * gap)
        {
            float x = preferredX ?? (leftEdge + inviteLeft) / 2;
            return (Math.Clamp(x, leftEdge + gap + width / 2, inviteLeft - gap - width / 2),
                (bottom + top) / 2);
        }
        return (inviteRight - width / 2, top + gap + height / 2);
    }
}
