using System;
using MenuLib.MonoBehaviors;
using UnityEngine;
using UnityEngine.Localization;

namespace MapPoolSelector;

internal sealed class MenuLanguage : MonoBehaviour
{
    internal static Locale Current => LocalizationManager.instance?.ActiveLocale?.LocaleReference;
    internal static bool Italian => MenuRules.Italian(Current?.Identifier.Code);
    internal static string Maps => Italian ? "Mappe" : "Maps";
    internal static string Heading => Italian ? "Selezione mappe" : "Map Pool";

    internal static string NameOf(Level level, string id)
    {
        if (!level) return id;
        var asset = level.NarrativeNameLocalized;
        string translated = null;
        try
        {
            if (Current && asset != null && asset.IsValid() && asset.ExistsForLocale(Current))
                translated = asset.GetLocalizedString(Current);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Translation unavailable for {id}: {ex.Message}");
        }
        return MenuRules.Title(translated, level.NarrativeName, id);
    }

    // Follow locale changes even when returning to a cached page, without static event handlers.
    Locale last;
    Action refresh;
    internal void Bind(Action action)
    {
        last = Current;
        refresh = action;
    }
    void LateUpdate()
    {
        var current = Current;
        if (last == current) return;
        last = current;
        refresh?.Invoke();
    }
}

internal sealed class LobbyPlacement : MonoBehaviour
{
    internal REPOButton button;
    internal MenuPageLobby lobby;
    readonly Vector3[] corners = new Vector3[4];
    REPOButton[] peers;
    MenuButton[] nativeButtons;

    // Settings has no field on MenuPageLobby. Find the middle button by row, independent of language.
    float ColumnCenter(Rect customize, Rect invite)
    {
        if (!lobby.leaveButton || !lobby.startButton)
            return (customize.center.x + invite.center.x) / 2;
        var leave = Bounds((RectTransform)lobby.leaveButton.transform);
        var start = Bounds((RectTransform)lobby.startButton.transform);
        float center = (leave.center.x + start.center.x) / 2;
        float nearest = float.PositiveInfinity;
        float result = center;
        nativeButtons ??= Array.FindAll(lobby.GetComponentsInChildren<MenuButton>(true),
            item => !item.GetComponent<REPOButton>());
        foreach (var item in nativeButtons)
        {
            if (!item || !item.isActiveAndEnabled || item == lobby.leaveButton || item == lobby.startButton)
                continue;
            var rect = Bounds((RectTransform)item.transform);
            if (rect.center.x <= leave.center.x || rect.center.x >= start.center.x ||
                Mathf.Abs(rect.center.y - leave.center.y) > leave.height / 2) continue;
            float distance = Mathf.Abs(rect.center.x - center);
            if (distance >= nearest) continue;
            nearest = distance;
            result = rect.center.x;
        }
        return result;
    }

    Rect Bounds(RectTransform rect)
    {
        rect.GetWorldCorners(corners);
        var parent = transform.parent;
        Vector2 min = parent.InverseTransformPoint(corners[0]), max = min;
        for (int i = 1; i < 4; ++i)
        {
            Vector2 point = parent.InverseTransformPoint(corners[i]);
            min = Vector2.Min(min, point);
            max = Vector2.Max(max, point);
        }
        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    void LateUpdate()
    {
        if (!button || !lobby || !lobby.customizeButton || !lobby.inviteButton) return;
        var left = Bounds((RectTransform)lobby.customizeButton.transform);
        var invite = Bounds((RectTransform)lobby.inviteButton.transform);
        var own = Bounds(button.rectTransform);
        if (own.width <= 0 || invite.width <= 0) return;
        // Reserve room for the badge next to Customize.
        var pos = MenuRules.Position(left.xMax + 18, invite.xMin, invite.xMax,
            invite.yMin, invite.yMax, own.width, own.height, false, ColumnCenter(left, invite));
        peers ??= lobby.GetComponentsInChildren<REPOButton>(true);
        var proposed = new Rect(pos.x-own.width/2-5, pos.y-own.height/2-3, own.width+10, own.height+6);
        foreach (var other in peers)
        {
            if (!other || other == button || !other.isActiveAndEnabled) continue;
            if (!proposed.Overlaps(Bounds(other.rectTransform))) continue;
            pos = MenuRules.Position(left.xMax + 18, invite.xMin, invite.xMax,
                invite.yMin, invite.yMax, own.width, own.height, true);
            break;
        }
        var delta = new Vector2(pos.x, pos.y) - own.center;
        if (delta.sqrMagnitude > .001f) transform.localPosition += (Vector3)delta;
    }
}

