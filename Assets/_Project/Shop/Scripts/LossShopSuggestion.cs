using DrawRush.Boosters;
using DrawRush.Core;
using DrawRush.Localization;
using DrawRush.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DrawRush.Shop
{
    /// <summary>
    /// After two losses on the same level (Kaan, 2026-11-29; tuned after the Fable review), the lose
    /// screen offers one upgrade the player can afford, with a buy button: "Having a hard time? Get
    /// stronger". Health first, then Speed, Dash, Draw Area. If none is affordable and an ad is
    /// ready, it offers "+1 Health for this level" for a rewarded ad (and restarts with it).
    /// Not before level 5, at most once per level. Added by <see cref="ShopController"/>.
    /// </summary>
    public sealed class LossShopSuggestion : MonoBehaviour
    {
        private const string StreakKey = "LossStreak";
        private const string StreakLevelKey = "LossStreakLevel";     // level number the streak is on
        private const string OfferedLevelKey = "LossOfferLevel";      // level number last offered on
        private const int LossesBeforeOffer = 2;
        private const int FirstLevel = 5;
        private static readonly Vector2 CardPos = new(0f, -620f);   // from the lose panel's centre: under the buttons

        private HudPanels _hud;
        private UpgradeShop _shop;
        private bool _wasLosing, _wasWinning;
        private RectTransform _card;
        private Image _icon, _button, _coin;
        private TMP_Text _title, _line, _price;
        private System.Func<bool> _buy;
        private bool _adOffer;
        private DrawRush.Ads.AdManager _ads;
        private GameManager _game;
        private float _hideAt = -1f, _shownAt;

        public static int Streak => PlayerPrefs.GetInt(StreakKey, 0);

        private void Update()
        {
            if (_hud == null) _hud = FindFirstObjectByType<HudPanels>();
            if (_hud == null) return;
            bool losing = _hud.LosePanel != null && _hud.LosePanel.activeInHierarchy;
            bool winning = _hud.WinPanel != null && _hud.WinPanel.activeInHierarchy;
            if (losing && !_wasLosing) OnLose();
            if (winning && !_wasWinning) { PlayerPrefs.SetInt(StreakKey, 0); PlayerPrefs.Save(); }
            if (_adOffer && _card != null && _card.gameObject.activeSelf && (_ads == null || !_ads.IsRewardedReady))
                _card.gameObject.SetActive(false);   // the ad went away: don't offer what can't be shown
            if (!losing && _card != null && _card.gameObject.activeSelf) _card.gameObject.SetActive(false);
            _wasLosing = losing; _wasWinning = winning;

            if (_card != null && _card.gameObject.activeSelf)
            {
                float t = Time.unscaledTime - _shownAt;
                float pop = t < 0.35f ? 1f + 0.12f * Mathf.Sin(t / 0.35f * Mathf.PI) : 1f;
                _card.localScale = Vector3.one * Mathf.Min(1f, t / 0.12f) * pop;
                if (_hideAt > 0f && Time.unscaledTime >= _hideAt) { _card.gameObject.SetActive(false); _hideAt = -1f; }
            }
        }

        private void OnLose()
        {
            int level = PlayerProgress.LevelsPlayed;
            int streak = PlayerPrefs.GetInt(StreakLevelKey, -1) == level ? Streak + 1 : 1;
            PlayerPrefs.SetInt(StreakKey, streak);
            PlayerPrefs.SetInt(StreakLevelKey, level);
            PlayerPrefs.Save();
            if (streak < LossesBeforeOffer || level < FirstLevel) return;
            if (PlayerPrefs.GetInt(OfferedLevelKey, -1) == level) return;   // once per level
            if (_shop == null) _shop = FindFirstObjectByType<UpgradeShop>(FindObjectsInactive.Include);
            if (_shop == null) return;
            if (_ads == null) _ads = FindFirstObjectByType<DrawRush.Ads.AdManager>();
            if (_game == null) _game = FindFirstObjectByType<GameManager>();

            string what; Sprite icon; Color accent; int price;
            _adOffer = false;
            if (!PickOffer(out what, out icon, out accent, out price, out _buy))
            {
                // Nothing affordable: a one-level taste of Health for an ad.
                if (_ads == null || !_ads.IsRewardedReady || _game == null) return;
                _adOffer = true;
                what = Loc.T("Health") + " +1";
                icon = _shop.IconFor(PlayerStat.Health); accent = _shop.ColorFor(PlayerStat.Health);
                _buy = null;
            }
            PlayerPrefs.SetInt(OfferedLevelKey, level);
            PlayerPrefs.Save();
            if (_card == null) Build(_hud.LosePanel.transform);
            _title.text = Loc.T("Having a hard time?");
            _line.text = _adOffer ? Loc.F("{0} for this level", what) : Loc.F("Get stronger: {0}", what);
            _icon.sprite = icon; _icon.color = icon != null ? Color.white : accent;
            if (_adOffer)
            {
                _button.color = new Color(1f, 0.75f, 0.1f, 1f);
                _price.text = Loc.T("Ad");
                _price.color = new Color(0.12f, 0.16f, 0.42f, 1f);
                _coin.enabled = false;
                _price.rectTransform.offsetMin = _price.rectTransform.offsetMax = Vector2.zero;
            }
            else
            {
                _button.color = new Color(0.25f, 0.8f, 0.4f, 1f);
                _price.text = price.ToString();
                _price.color = Color.white;
                _coin.enabled = true;
                LayoutPrice();
            }
            _hideAt = -1f;
            _shownAt = Time.unscaledTime;
            _card.SetAsLastSibling();
            _card.gameObject.SetActive(true);
            DrawRush.Analytics.Telemetry.Record("loss_shop_offer", ("item", what), ("streak", streak), ("level", level), ("ad", _adOffer));
        }

        // The first upgrade the player can pay for now, in the order that helps a struggling run most.
        private bool PickOffer(out string what, out Sprite icon, out Color accent, out int price, out System.Func<bool> buy)
        {
            int coins = PlayerProgress.Coins;
            foreach (PlayerStat s in new[] { PlayerStat.Health, PlayerStat.Speed })
                if (TryStat(s, coins, out what, out icon, out accent, out price, out buy)) return true;
            int d = DashSkill.NextPrice;
            if (d >= 0 && coins >= d)
            {
                what = Loc.T("Dash"); icon = _shop.DashIcon; accent = _shop.DashColor; price = d;
                buy = _shop.BuyDashLevel;
                return true;
            }
            if (TryStat(PlayerStat.DrawArea, coins, out what, out icon, out accent, out price, out buy)) return true;
            what = null; icon = null; accent = Color.white; price = 0; buy = null;
            return false;
        }

        private bool TryStat(PlayerStat s, int coins, out string what, out Sprite icon, out Color accent, out int price, out System.Func<bool> buy)
        {
            price = StatUpgrades.NextPrice(s);
            icon = _shop.IconFor(s); accent = _shop.ColorFor(s);
            what = s switch
            {
                PlayerStat.Health => Loc.T("Health") + " +1",
                PlayerStat.Speed => Loc.T("Speed") + " +5%",
                _ => Loc.T("Draw Area") + " +10%",
            };
            buy = () => StatUpgrades.TryUpgrade(s);
            return price >= 0 && coins >= price;
        }

        private void OnBuy()
        {
            if (_adOffer)
            {
                if (_ads == null || !_ads.IsRewardedReady || _game == null) return;
                _ads.ShowRewarded("loss_trial_health", () =>
                {
                    StatUpgrades.TrialHealth = 1;   // read when the restarted level starts
                    _card.gameObject.SetActive(false);
                    _game.RestartLevel();
                });
                return;
            }
            if (_buy == null || _hideAt > 0f) return;
            if (!_buy()) return;
            Haptics.Medium();
            _buy = null;
            _title.text = Loc.T("Upgraded!");
            _line.text = Loc.T("Good luck on the next try");
            _button.color = new Color(1f, 0.78f, 0.25f, 1f);
            _price.text = "OK";
            _price.color = Color.white;
            _coin.enabled = false;
            _price.rectTransform.offsetMin = _price.rectTransform.offsetMax = Vector2.zero;
            _shownAt = Time.unscaledTime;
            _hideAt = Time.unscaledTime + 1.6f;
        }

        private void Build(Transform parent)
        {
            TMP_FontAsset font = _shop != null ? _shop.Font : null;
            _card = Rect("ShopOffer", parent, typeof(Image));
            _card.anchorMin = _card.anchorMax = new Vector2(0.5f, 0.5f);
            _card.sizeDelta = new Vector2(900f, 230f);
            _card.anchoredPosition = CardPos;
            var bg = _card.GetComponent<Image>();
            RoundedSprite.Apply(bg, new Color(0.14f, 0.15f, 0.26f, 0.97f), 1.6f);
            var outline = _card.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 0.82f, 0.2f, 1f); outline.effectDistance = new Vector2(5f, 5f);

            var icon = Rect("Icon", _card, typeof(Image));
            icon.anchorMin = icon.anchorMax = new Vector2(0f, 0.5f);
            icon.sizeDelta = new Vector2(150f, 150f);
            icon.anchoredPosition = new Vector2(110f, 0f);
            _icon = icon.GetComponent<Image>(); _icon.preserveAspect = true; _icon.raycastTarget = false;

            _title = Label(_card, font, 46f, new Color(1f, 0.85f, 0.25f));
            _title.rectTransform.anchorMin = new Vector2(0f, 0.52f); _title.rectTransform.anchorMax = new Vector2(1f, 0.95f);
            _title.rectTransform.offsetMin = new Vector2(205f, 0f); _title.rectTransform.offsetMax = new Vector2(-250f, 0f);
            _title.alignment = TextAlignmentOptions.Left;
            _line = Label(_card, font, 40f, Color.white);
            _line.rectTransform.anchorMin = new Vector2(0f, 0.08f); _line.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            _line.rectTransform.offsetMin = new Vector2(205f, 0f); _line.rectTransform.offsetMax = new Vector2(-250f, 0f);
            _line.alignment = TextAlignmentOptions.Left;
            _line.enableAutoSizing = true; _line.fontSizeMin = 26f; _line.fontSizeMax = 40f;
            _title.enableAutoSizing = true; _title.fontSizeMin = 30f; _title.fontSizeMax = 46f;

            var btn = Rect("Buy", _card, typeof(Image), typeof(Button));
            btn.anchorMin = btn.anchorMax = new Vector2(1f, 0.5f);
            btn.sizeDelta = new Vector2(210f, 120f);
            btn.anchoredPosition = new Vector2(-135f, 0f);
            _button = btn.GetComponent<Image>();
            RoundedSprite.Apply(_button, Color.white, 1.4f);
            btn.gameObject.AddComponent<ButtonJuice>();
            btn.GetComponent<Button>().onClick.AddListener(OnBuy);
            var coin = Rect("Coin", btn, typeof(Image));
            coin.anchorMin = coin.anchorMax = new Vector2(0.5f, 0.5f);
            coin.sizeDelta = new Vector2(54f, 54f);
            _coin = coin.GetComponent<Image>();
            _coin.sprite = _shop != null ? _shop.CoinIcon : null; _coin.preserveAspect = true; _coin.raycastTarget = false;
            _price = Label(btn, font, 52f, Color.white);
            _card.gameObject.SetActive(false);
        }

        private void LayoutPrice()
        {
            _price.ForceMeshUpdate();
            float tw = _price.preferredWidth, cw = 54f, gap = 8f, total = cw + gap + tw;
            ((RectTransform)_coin.transform).anchoredPosition = new Vector2(-total * 0.5f + cw * 0.5f, 0f);
            float shift = (cw + gap) * 0.5f;
            _price.rectTransform.offsetMin = new Vector2(shift, 0f);
            _price.rectTransform.offsetMax = new Vector2(shift, 0f);
        }

        private static RectTransform Rect(string name, Transform parent, params System.Type[] comps)
        {
            var types = new System.Type[comps.Length + 1];
            types[0] = typeof(RectTransform);
            comps.CopyTo(types, 1);
            var go = new GameObject(name, types);
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static TMP_Text Label(Transform parent, TMP_FontAsset font, float size, Color color)
        {
            var rt = Rect("Text", parent, typeof(TextMeshProUGUI));
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            var t = rt.GetComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.fontSize = size; t.color = color; t.alignment = TextAlignmentOptions.Center;
            t.fontStyle = FontStyles.Bold; t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }
    }
}
