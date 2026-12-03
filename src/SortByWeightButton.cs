using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SortByWeightButton
{
    // Companion for "Quick Stack Store Sort Trash Restock": adds a small W button under its S button that
    // sorts the player inventory by weight, whatever the S button's own sort criteria is set to.
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("goldenrevolver.quick_stack_store", BepInDependency.DependencyFlags.HardDependency)]
    public class SortByWeightButtonPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "scooby_drew902.valheim.sortbyweightbutton";
        public const string PluginName = "Sort By Weight Button";
        public const string PluginVersion = "1.0.0";

        private static ConfigEntry<bool> _enabled;
        private static ConfigEntry<bool> _heaviestFirst;
        private static ConfigEntry<bool> _wholeStack;
        private static ConfigEntry<string> _label;
        private static ConfigEntry<string> _tooltip;
        private static ConfigEntry<float> _offsetY;
        private static ConfigEntry<bool> _tipsOnOthers;
        private static ConfigEntry<string> _tipSort;
        private static ConfigEntry<string> _tipRestock;
        private static ConfigEntry<string> _tipQuickStack;
        private static ConfigEntry<string> _tipFavorite;
        private static FieldInfo _restockField;
        private static FieldInfo _quickStackField;
        private static FieldInfo _favoriteField;
        private static ConfigEntryBase _qssSortCriteria;

        private static bool _sortingByWeight;
        private static FieldInfo _sortButtonField;
        private static MethodInfo _sortPlayerInv;
        private static MethodInfo _getPlayerConfig;
        private static bool _ready;

        private Button _button;

        private void Awake()
        {
            _enabled = Config.Bind("General", "Enabled", true, "Show the W button.");
            _heaviestFirst = Config.Bind("General", "Heaviest first", true, "Put the heaviest items first. Turn off for lightest first.");
            _wholeStack = Config.Bind("General", "Whole stack weight", true,
                "Sort by the weight of the whole stack (30 copper = 30 x its weight). Turn off to sort by the weight of a single item.");
            _label = Config.Bind("Button", "Label", "W", "Text on the button.");
            _tooltip = Config.Bind("Button", "Hover text", "Sort by weight", "Text shown when you hover over the button.");
            _offsetY = Config.Bind("Button", "Vertical offset", -40f, "How far below the S button the W button sits (negative = down).");

            _tipsOnOthers = Config.Bind("General", "Add hover text", true, "Show hover text on the W button and on Quick Stack Store's own small buttons (S, R, Q and the favorite toggle). Turn off to have no hover text at all.");
            _tipSort = Config.Bind("Other buttons", "S hover text", "Sort inventory (by {criteria})", "Hover text for the S button. {criteria} is replaced by what the S button currently sorts by (type, weight, value...), taken from Quick Stack Store's SortCriteria setting.");
            _tipRestock = Config.Bind("Other buttons", "R hover text", "Restock from nearby containers", "Hover text for the R button.");
            _tipQuickStack = Config.Bind("Other buttons", "Q hover text", "Quick stack into nearby containers", "Hover text for the Q button.");
            _tipFavorite = Config.Bind("Other buttons", "Favorite toggle hover text", "Favorite mode: click items to favorite them", "Hover text for the star button.");

            try
            {
                Type renderer = AccessTools.TypeByName("QuickStackStore.ButtonRenderer");
                Type sortModule = AccessTools.TypeByName("QuickStackStore.SortModule");
                Type userConfig = AccessTools.TypeByName("QuickStackStore.UserConfig");
                if (renderer == null || sortModule == null || userConfig == null)
                    throw new Exception("QuickStackStore types not found");

                _sortButtonField = AccessTools.Field(renderer, "sortInventoryButton");
                _restockField = AccessTools.Field(renderer, "restockAreaButton");
                _quickStackField = AccessTools.Field(renderer, "quickStackAreaButton");
                _favoriteField = AccessTools.Field(renderer, "favoritingTogglingButton");
                Type sortCfg = AccessTools.TypeByName("QuickStackStore.QSSConfig+SortConfig");
                _qssSortCriteria = sortCfg == null ? null : AccessTools.Field(sortCfg, "SortCriteria")?.GetValue(null) as ConfigEntryBase;
                _sortPlayerInv = AccessTools.Method(sortModule, "SortPlayerInv");
                _getPlayerConfig = AccessTools.Method(userConfig, "GetPlayerConfig");
                MethodInfo compare = AccessTools.Method(sortModule, "SortCompare");
                if (_sortButtonField == null || _sortPlayerInv == null || _getPlayerConfig == null || compare == null)
                    throw new Exception("QuickStackStore members not found");

                var harmony = new Harmony(PluginGuid);
                harmony.Patch(compare, prefix: new HarmonyMethod(typeof(SortByWeightButtonPlugin).GetMethod(nameof(ComparePrefix), BindingFlags.Static | BindingFlags.NonPublic)));
                _ready = true;
                Logger.LogInfo(PluginName + " " + PluginVersion + " loaded.");
            }
            catch (Exception e)
            {
                Logger.LogWarning("Sort By Weight Button disabled, QuickStackStore changed: " + e.Message);
            }
        }

        private static bool ComparePrefix(ItemDrop.ItemData a, ItemDrop.ItemData b, ref int __result)
        {
            if (!_sortingByWeight) return true;
            float wa = _wholeStack.Value ? a.GetWeight() : a.m_shared.m_weight;
            float wb = _wholeStack.Value ? b.GetWeight() : b.m_shared.m_weight;
            int r = wa.CompareTo(wb);
            if (_heaviestFirst.Value) r = -r;
            if (r == 0) r = string.CompareOrdinal(a.m_shared.m_name, b.m_shared.m_name);
            if (r == 0) r = -a.m_quality.CompareTo(b.m_quality);
            if (r == 0) r = -a.m_stack.CompareTo(b.m_stack);
            __result = r;
            return false;
        }

        private void Update()
        {
            if (!_ready) return;
            Button s = _sortButtonField.GetValue(null) as Button;
            {
                EnsureTip(s, _tipSort.Value.Replace("{criteria}", CriteriaName()));
                EnsureTip(_restockField?.GetValue(null) as Button, _tipRestock.Value);
                EnsureTip(_quickStackField?.GetValue(null) as Button, _tipQuickStack.Value);
                EnsureTip(_favoriteField?.GetValue(null) as Button, _tipFavorite.Value);
            }
            if (!_enabled.Value || s == null)
            {
                if (_button != null) _button.gameObject.SetActive(false);
                return;
            }
            if (_button == null) _button = CreateButton(s);
            if (_button == null) return;

            // follow the S button: same visibility, same spot (QuickStackStore repositions it after a frame)
            if (_button.gameObject.activeSelf != s.gameObject.activeSelf) _button.gameObject.SetActive(s.gameObject.activeSelf);
            _button.transform.localPosition = s.transform.localPosition + new Vector3(0f, _offsetY.Value, 0f);

            TextMeshProUGUI text = _button.GetComponentInChildren<TextMeshProUGUI>(true);
            if (text != null && text.text != _label.Value) text.text = _label.Value;
            EnsureTip(_button, _tooltip.Value);
        }

        private static string CriteriaName()
        {
            string v = _qssSortCriteria?.BoxedValue?.ToString();
            switch (v)
            {
                case "InternalName": return "internal name";
                case "TranslatedName": return "name";
                case "Value": return "value";
                case "Weight": return "weight";
                case "Type": return "type";
                default: return v ?? "type";
            }
        }

        // Adds (or refreshes) hover text on a button. Cheap enough to run every frame.
        private static void EnsureTip(Button b, string text)
        {
            if (b == null) return;
            UITooltip tip = b.GetComponent<UITooltip>();
            if (!_tipsOnOthers.Value)
            {
                if (tip != null && tip.enabled) tip.enabled = false;
                return;
            }
            if (tip != null && !tip.enabled) tip.enabled = true;
            if (tip == null) tip = b.gameObject.AddComponent<UITooltip>();
            if (tip.m_tooltipPrefab == null)
            {
                foreach (UITooltip other in Resources.FindObjectsOfTypeAll<UITooltip>())
                {
                    if (other != null && other != tip && other.m_tooltipPrefab != null)
                    {
                        tip.m_tooltipPrefab = other.m_tooltipPrefab;
                        break;
                    }
                }
                if (tip.m_tooltipPrefab == null) return;
            }
            tip.m_topic = "";
            if (tip.m_text != text) tip.m_text = text;
        }

        private Button CreateButton(Button s)
        {
            Button b = Instantiate(s, s.transform.parent);
            b.name = "SortByWeightButton";
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(DoSort);

            // drop the cloned controller hint, this button has none
            UIGamePad pad = b.GetComponent<UIGamePad>();
            if (pad != null)
            {
                if (pad.m_hint != null && pad.m_hint.transform.IsChildOf(b.transform)) Destroy(pad.m_hint);
                Destroy(pad);
            }

            EnsureTip(b, _tooltip.Value);
            return b;
        }

        private static void DoSort()
        {
            Player p = Player.m_localPlayer;
            if (p == null) return;
            _sortingByWeight = true;
            try
            {
                object cfg = _getPlayerConfig.Invoke(null, new object[] { p.GetPlayerID() });
                _sortPlayerInv.Invoke(null, new object[] { p.GetInventory(), cfg });
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Sort By Weight Button] sort failed: " + e);
            }
            finally
            {
                _sortingByWeight = false;
            }
        }
    }
}
