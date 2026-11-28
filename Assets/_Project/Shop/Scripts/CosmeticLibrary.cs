using System;
using DrawRush.Core;
using UnityEngine;

namespace DrawRush.Shop
{
    /// <summary>How rare a skin is. The shop groups skins by it and opens one tier at a time.</summary>
    public enum SkinRarity { Common = 0, Rare = 1, Epic = 2, Legendary = 3 }
    /// <summary>
    /// One buyable colour skin: it recolours the player (and their trail) so a coin balance finally
    /// buys something visible. Kept as plain data — the price and colour are the whole item.
    /// </summary>
    [Serializable]
    public sealed class CosmeticItem
    {
        [Tooltip("Stable id saved to PlayerPrefs. Never rename once shipped, or owners lose the item.")]
        public string id = "default";
        public string displayName = "Default";
        [Tooltip("Coin cost. 0 = owned from the start (the default skin).")]
        public int price = 0;
        [Tooltip("Shop tier. A tier opens once enough skins of the tier below are owned.")]
        public SkinRarity rarity = SkinRarity.Common;
        [Tooltip("Colour applied to the character body and the draw trail.")]
        public Color color = new Color(0f, 0.286f, 1f, 1f);
        [Tooltip("Shop preview: a render of the actual character in this colour. Optional — the " +
                 "cell falls back to a tinted silhouette if unset.")]
        public Sprite preview;
        [Tooltip("Colouring of the pencil hero for this skin (same UVs as the default pencil).")]
        public Texture2D pencilTexture;
    }

    /// <summary>
    /// The catalogue the shop reads. One asset, referenced by the shop UI and the player's skin
    /// applier, so both see the same items and the same ids. The first item is the free default.
    /// </summary>
    [CreateAssetMenu(fileName = "CosmeticLibrary", menuName = "DrawRush/Shop/Cosmetic Library", order = 0)]
    public sealed class CosmeticLibrary : ScriptableObject
    {
        [SerializeField] private CosmeticItem[] items;

        public int Count => items != null ? items.Length : 0;
        public CosmeticItem Get(int i) => items != null && i >= 0 && i < items.Length ? items[i] : null;

        /// <summary>The item with this id, or the first item (the default) if the id is unknown —
        /// so a saved id that no longer exists degrades to the default instead of leaving no skin.</summary>
        public CosmeticItem Find(string id)
        {
            if (items == null || items.Length == 0) return null;
            foreach (var it in items) if (it != null && it.id == id) return it;
            return items[0];
        }

        /// <summary>Id of the default (free) skin — the first item.</summary>
        public string DefaultId => items != null && items.Length > 0 && items[0] != null ? items[0].id : "default";
    }

    /// <summary>
    /// Shop tiers (Kaan, 2026-11-29: not strictly one by one; rare and legendary skins should feel
    /// special). Inside an open tier any skin can be bought in any order. A tier opens once the
    /// player owns <see cref="Need"/> skins of the tier below it (the free default counts).
    /// </summary>
    public static class SkinTiers
    {
        public static Color ColorOf(SkinRarity r) => r switch
        {
            SkinRarity.Rare => new Color(0.25f, 0.62f, 1f, 1f),
            SkinRarity.Epic => new Color(0.72f, 0.38f, 1f, 1f),
            SkinRarity.Legendary => new Color(1f, 0.7f, 0.12f, 1f),
            _ => new Color(0.66f, 0.71f, 0.8f, 1f),
        };

        /// <summary>English name (a localization key).</summary>
        public static string NameOf(SkinRarity r) => r switch
        {
            SkinRarity.Rare => "Rare",
            SkinRarity.Epic => "Epic",
            SkinRarity.Legendary => "Legendary",
            _ => "Common",
        };

        public static int CountIn(CosmeticLibrary lib, SkinRarity r)
        {
            int n = 0;
            for (int i = 0; i < lib.Count; i++) if (lib.Get(i) is { } it && it.rarity == r) n++;
            return n;
        }

        public static int OwnedIn(CosmeticLibrary lib, SkinRarity r)
        {
            int n = 0;
            for (int i = 0; i < lib.Count; i++)
                if (lib.Get(i) is { } it && it.rarity == r && PlayerProgress.IsCosmeticOwned(it.id, lib.DefaultId)) n++;
            return n;
        }

        /// <summary>Skins of the tier below that must be owned before <paramref name="r"/> opens.</summary>
        public static int Need(CosmeticLibrary lib, SkinRarity r) =>
            r == SkinRarity.Common ? 0 : Mathf.Min(2, CountIn(lib, r - 1));

        public static bool IsOpen(CosmeticLibrary lib, SkinRarity r)
        {
            if (r == SkinRarity.Common) return true;
            return IsOpen(lib, r - 1) && OwnedIn(lib, r - 1) >= Need(lib, r);
        }
    }
}
