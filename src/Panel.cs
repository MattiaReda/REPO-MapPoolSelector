using System;
using System.Collections.Generic;
using System.Linq;
using MenuLib;
using MenuLib.MonoBehaviors;
using UnityEngine;
using UnityEngine.UI;

namespace MapPoolSelector;

internal sealed class Panel
{
    readonly HashSet<string> shown = new();
    readonly HashSet<string> chosen = new();
    readonly List<Action> translate = new();
    readonly List<Action> redraw = new();
    readonly bool saves;
    REPOPopupPage page;
    REPOButton apply;

    static bool Allowed(bool saves) => saves || SemiFunc.IsMasterClientOrSingleplayer();

    internal static void Attach(Transform parent, float x, float y, bool saves = false, bool lobby = false)
    {
        if (!Allowed(saves)) return;
        var button = MenuAPI.CreateREPOButton(MenuLanguage.Maps, () =>
        {
            if (Allowed(saves)) new Panel(saves);
        }, parent, new Vector2(x, y));
        button.labelTMP.fontSize = 23;
        button.gameObject.AddComponent<MenuLanguage>().Bind(() => button.labelTMP.text = MenuLanguage.Maps);
        if (lobby)
        {
            var layout = button.gameObject.AddComponent<LobbyPlacement>();
            layout.lobby = parent.GetComponentInParent<MenuPageLobby>() ?? MenuPageLobby.instance;
            layout.button = button;
        }
    }

    static List<Level> Catalog() => RunManager.instance?.levels?
        .Where(l => l && !string.IsNullOrEmpty(l.name))
        .GroupBy(l => l.name).Select(group => group.First()).ToList() ?? new List<Level>();

    Panel(bool saves)
    {
        this.saves = saves;
        var maps = Catalog();
        Plugin.Reconcile(maps.Select(l => l.name).ToList());
        page = MenuAPI.CreateREPOPopupPage(MenuLanguage.Heading, REPOPopupPage.PresetSide.Left,
            shouldCachePage: false, pageDimmerVisibility: true, spacing: 5);
        page.pageDimmerOpacity = .96f;
        var padding = page.maskPadding;
        padding.top = 35;
        page.maskPadding = padding;
        page.scrollView.scrollSpeed = 3;
        foreach (var level in maps)
        {
            string id = level.name;
            string title = MenuLanguage.NameOf(level, id);
            translate.Add(() => title = MenuLanguage.NameOf(level, id));
            shown.Add(id);
            if (Plugin.Selection.Includes(id)) chosen.Add(id);
            page.AddElementToScrollView(parent =>
            {
                var row = MenuAPI.CreateREPOButton("", () =>
                {
                    if (!chosen.Add(id)) chosen.Remove(id);
                    Refresh();
                }, parent);
                row.labelTMP.richText = false;
                row.labelTMP.fontSize = 22;
                row.overrideButtonSize = new Vector2(231, 25);
                row.labelTMP.enableAutoSizing = true;
                row.labelTMP.fontSizeMin = 12;
                row.labelTMP.fontSizeMax = 22;
                row.labelTMP.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
                row.labelTMP.overflowMode = TMPro.TextOverflowModes.Ellipsis;
                redraw.Add(() => row.labelTMP.text = (chosen.Contains(id) ? "[X]  " : "[  ]  ") + title);
                return row.rectTransform;
            });
        }
        Control("Select All", "Seleziona tutte", () => { chosen.UnionWith(shown); Refresh(); }, 68, 273);
        Control("Deselect All", "Deseleziona tutte", () => { chosen.Clear(); Refresh(); }, 190, 273);
        Control("Cancel", "Annulla", () => page.ClosePage(false), 68, 18);
        apply = Control("Apply", "Applica", Commit, 221, 18);
        Refresh();
        page.gameObject.AddComponent<MenuLanguage>().Bind(() =>
        {
            foreach (var update in translate) update();
            Refresh();
        });
        page.OpenPage(false);
    }

    REPOButton Control(string label, string italian, Action click, int x, int y)
    {
        var button = MenuAPI.CreateREPOButton(label, click, page.transform, new Vector2(x,y));
        void SetText()
        {
            var text = button.labelTMP;
            text.text = MenuLanguage.Italian ? italian : label;
            text.fontSize = 21;
            float width = text.GetPreferredValues().x;
            if (width > 112) text.fontSize *= 112 / width;
        }
        SetText();
        translate.Add(SetText);
        return button;
    }

    void Refresh()
    {
        foreach (var draw in redraw) draw();
        page.headerTMP.text = $"{MenuLanguage.Heading}  {chosen.Count}/{shown.Count}";
        page.headerTMP.enableAutoSizing = true;
        page.headerTMP.fontSizeMin = 16;
        page.headerTMP.fontSizeMax = MenuLanguage.Italian ? 29 : 40;
        apply.GetComponent<Button>().interactable = chosen.Count > 0;
        apply.labelTMP.alpha = chosen.Count > 0 ? 1f : .35f;
    }

    void Commit()
    {
        if (!Allowed(saves) || chosen.Count == 0) return;
        if (Plugin.Selection.Apply(Catalog().Select(l => l.name).ToList(), shown, chosen))
            Plugin.Save();
        page.ClosePage(false);
    }
}


