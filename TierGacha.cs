using System;
using System.Collections.Generic;
using System.Linq;
using Oxide.Game.Rust.Cui;
using UnityEngine;

namespace Oxide.Plugins
{
    [Info("TierGacha", "Cirno", "1.4.2")]
    public class TierGacha : RustPlugin
    {
        #region Config

        class Tier
        {
            public int UnlockAfterDays;
            public bool AllowItemGacha;
            public int BpCost;
            public int ItemCost;
            public Dictionary<string, float> BpItems;
            public Dictionary<string, float> ItemItems;
        }

        class ConfigData
        {
            public int WipeUnix;
            public Dictionary<string, Tier> Tiers;

            // 弾薬BPガチャ専用
            public int AmmoUnlockAfterDays;
            public int AmmoBpCost;
            public Dictionary<string, float> AmmoBpItems;
        }

        private ConfigData cfg;

        private readonly Dictionary<string, string> nameOverridesJa = new Dictionary<string, string>
        {
            ["shotgun.waterpipe"] = "ウォーターパイプショットガン",
            ["shotgun.pump"] = "ポンプショットガン",
            ["shotgun.double"] = "ダブルバレル ショットガン",
            ["rocket.launcher"] = "ロケットランチャー",
            ["rifle.sks"] = "SKS",
            ["rifle.semiauto"] = "セミオートライフル",
            ["crossbow"] = "クロスボウ",
            ["bow.compound"] = "コンパウンドボウ",
            ["smg.thompson"] = "トンプソン",
            ["smg.mp5"] = "MP5A4",
            ["rifle.ak"] = "アサルトライフル",
            ["pistol.semiauto"] = "セミオートピストル",
            ["pistol.revolver"] = "リボルバー",
            ["pistol.python"] = "パイソン",
            ["rifle.bolt"] = "ボルトアクションライフル",
            ["hmlmg"] = "HMLMG",
            ["minicrossbow"] = "4連クロスボウ",
            ["t1_smg"] = "HMSMG",
            ["revolver.hc"] = "ハイキャリバー・リボルバー",
            ["smg.2"] = "カスタムSMG",
            ["rocket.launcher"] = "ロケットランチャー",
            ["homingmissile.launcher"] = "ホーミングミサイルランチャー",

            // 弾薬系表示名
            ["ammo.rifle"] = "5.56ライフル弾",
            ["ammo.rifle.hv"] = "5.56高速ライフル弾",
            ["ammo.rifle.incendiary"] = "5.56焼夷ライフル弾",
            ["ammo.rifle.explosive"] = "5.56ライフル炸裂弾",
            ["ammo.pistol"] = "ピストル弾",
            ["ammo.pistol.hv"] = "高速ピストル弾",
            ["ammo.pistol.fire"] = "焼夷ピストル弾",
            ["ammo.shotgun"] = "ショットガン弾",
            ["ammo.shotgun.slug"] = "スラグ弾",
            ["ammo.shotgun.fire"] = "焼夷ショットガン弾",
            ["ammo.rocket.basic"] = "ロケット",
            ["ammo.rocket.hv"] = "高速ロケット",
            ["ammo.rocket.fire"] = "焼夷ロケット",
        };

        protected override void LoadDefaultConfig()
        {
            cfg = new ConfigData
            {
                WipeUnix = Now(),
                Tiers = new Dictionary<string, Tier>
                {
                    ["Tier1"] = new Tier
                    {
                        UnlockAfterDays = 0,
                        AllowItemGacha = true,
                        BpCost = 500,
                        ItemCost = 200,
                        BpItems = new Dictionary<string, float>
                        {
                            ["bow.compound"] = 10,
                            ["minicrossbow"] = 25,
                            ["shotgun.waterpipe"] = 25,
                            ["shotgun.double"] = 20,
                            ["pistol.revolver"] = 5
                        },
                        ItemItems = new Dictionary<string, float>
                        {
                            ["crossbow"] = 50,
                            ["bow.compound"] = 10,
                            ["minicrossbow"] = 20,
                            ["shotgun.waterpipe"] = 20,
                            ["shotgun.double"] = 15,
                            ["pistol.revolver"] = 5
                        }
                    },
                    ["Tier2"] = new Tier
                    {
                        UnlockAfterDays = 0,
                        AllowItemGacha = true,
                        BpCost = 1500,
                        ItemCost = 1000,
                        BpItems = new Dictionary<string, float>
                        {
                            ["t1_smg"] = 46,
                            ["shotgun.pump"] = 30,
                            ["pistol.semiauto"] = 18,
                            ["pistol.python"] = 6,
                            ["rocket.launcher"] = 5
                        },
                        ItemItems = new Dictionary<string, float>
                        {
                            ["t1_smg"] = 50,
                            ["shotgun.pump"] = 30,
                            ["pistol.semiauto"] = 17,
                            ["pistol.python"] = 6,
                            ["rocket.launcher"] = 5
                        }
                    },
                    ["Tier3"] = new Tier
                    {
                        UnlockAfterDays = 7,
                        AllowItemGacha = true,
                        BpCost = 5000,
                        ItemCost = 3000,
                        BpItems = new Dictionary<string, float>
                        {
                            ["smg.thompson"] = 30,
                            ["smg.2"] = 50,
                            ["revolver.hc"] = 5,
                            ["rifle.semiauto"] = 5
                        },
                        ItemItems = new Dictionary<string, float>
                        {
                            ["smg.thompson"] = 20,
                            ["smg.2"] = 60,
                            ["revolver.hc"] = 5,
                            ["rifle.semiauto"] = 5
                        }
                    },
                    ["Tier4"] = new Tier
                    {
                        UnlockAfterDays = 7,
                        AllowItemGacha = true,
                        BpCost = 15000,
                        ItemCost = 10000,
                        BpItems = new Dictionary<string, float>
                        {
                            ["rifle.ak"] = 5,
                            ["rifle.bolt"] = 20,
                            ["hmlmg"] = 10,
                            ["smg.mp5"] = 50
                        },
                        ItemItems = new Dictionary<string, float>
                        {
                            ["rifle.ak"] = 5,
                            ["rifle.bolt"] = 20,
                            ["hmlmg"] = 10,
                            ["smg.mp5"] = 50
                        }
                    }
                },

                // 弾薬BPガチャ初期値
                AmmoUnlockAfterDays = 0,
                AmmoBpCost = 1000,
                AmmoBpItems = new Dictionary<string, float>
                {
                    ["ammo.rifle"] = 20,
                    ["ammo.rifle.hv"] = 12,
                    ["ammo.rifle.explosive"] = 1,
                    ["ammo.pistol"] = 20,
                    ["ammo.pistol.hv"] = 10,
                    ["ammo.pistol.fire"] = 6,
                    ["ammo.shotgun"] = 14,
                    ["ammo.shotgun.slug"] = 6,
                    ["ammo.shotgun.fire"] = 4,
                    ["ammo.rocket.basic"] = 5,
                    ["ammo.rocket.hv"] = 10,
                    ["ammo.rocket.fire"] = 8,
                }
            };

            SaveConfig();
        }

        protected override void LoadConfig()
        {
            base.LoadConfig();
            try
            {
                cfg = Config.ReadObject<ConfigData>();
            }
            catch
            {
                PrintWarning("Config読み込み失敗。デフォルト再生成します。");
                LoadDefaultConfig();
                return;
            }

            if (cfg == null) cfg = new ConfigData();
            if (cfg.Tiers == null) cfg.Tiers = new Dictionary<string, Tier>();
            if (cfg.WipeUnix <= 0) cfg.WipeUnix = Now();

            if (cfg.AmmoBpItems == null) cfg.AmmoBpItems = new Dictionary<string, float>();
            if (cfg.AmmoBpCost < 0) cfg.AmmoBpCost = 0;
            if (cfg.AmmoUnlockAfterDays < 0) cfg.AmmoUnlockAfterDays = 0;

            foreach (var key in cfg.Tiers.Keys.ToList())
            {
                var t = cfg.Tiers[key];
                if (t == null)
                {
                    cfg.Tiers.Remove(key);
                    continue;
                }

                if (t.BpItems == null) t.BpItems = new Dictionary<string, float>();
                if (t.ItemItems == null) t.ItemItems = new Dictionary<string, float>();
                if (t.UnlockAfterDays < 0) t.UnlockAfterDays = 0;
                if (t.BpCost < 0) t.BpCost = 0;
                if (t.ItemCost < 0) t.ItemCost = 0;
            }

            SaveConfig();
        }

        protected override void SaveConfig() => Config.WriteObject(cfg, true);

        #endregion

        #region Commands

        [ChatCommand("gacha")]
        private void CmdGacha(BasePlayer p, string cmd, string[] args)
        {
            if (p == null) return;
            if (cfg == null || cfg.Tiers == null)
            {
                p.ChatMessage("Configが未初期化です。");
                return;
            }

            if (args != null && args.Length >= 1 && args[0].Equals("ammo", StringComparison.OrdinalIgnoreCase))
            {
                OpenAmmoUI(p);
                return;
            }

            OpenMainUI(p);
        }

        [ConsoleCommand("gacha.close")]
        private void Close(ConsoleSystem.Arg arg)
        {
            var p = arg?.Player();
            if (p == null) return;
            CuiHelper.DestroyUi(p, "GACHA_UI");
        }

        // NEW: 戻る用
        [ConsoleCommand("gacha.back")]
        private void Back(ConsoleSystem.Arg arg)
        {
            var p = arg?.Player();
            if (p == null) return;

            if (arg.Args == null || arg.Args.Length < 1)
            {
                OpenMainUI(p);
                return;
            }

            var target = arg.Args[0];
            if (target == "main")
            {
                OpenMainUI(p);
                return;
            }

            OpenMainUI(p);
        }

        [ConsoleCommand("gacha.select")]
        private void Select(ConsoleSystem.Arg arg)
        {
            var p = arg?.Player();
            if (p == null) return;
            if (arg.Args == null || arg.Args.Length < 1) return;

            var type = arg.Args[0];
            if (type == "bp" || type == "item")
            {
                OpenTierUI(p, type);
                return;
            }

            if (type == "ammo")
            {
                OpenAmmoUI(p);
                return;
            }
        }

        [ConsoleCommand("gacha.preview")]
        private void Preview(ConsoleSystem.Arg arg)
        {
            var p = arg?.Player();
            if (p == null) return;
            if (arg.Args == null || arg.Args.Length < 2) return;

            string type = arg.Args[0];
            string tierKey = arg.Args[1];

            if (type != "bp" && type != "item")
            {
                p.ChatMessage("タイプが不正です");
                return;
            }

            if (cfg == null || cfg.Tiers == null || !cfg.Tiers.TryGetValue(tierKey, out var tier) || tier == null)
            {
                p.ChatMessage("そのTierは存在しません");
                return;
            }

            OpenTierPreviewUI(p, type, tierKey, tier);
        }

        [ConsoleCommand("gacha.roll")]
        private void Roll(ConsoleSystem.Arg arg)
        {
            var p = arg?.Player();
            if (p == null) return;
            if (arg.Args == null || arg.Args.Length < 2) return;

            string type = arg.Args[0];
            string tierKey = arg.Args[1];

            if (!cfg.Tiers.TryGetValue(tierKey, out var tier) || tier == null)
            {
                p.ChatMessage("そのTierは存在しません");
                return;
            }

            if (!UnlockedDays(tier.UnlockAfterDays))
            {
                p.ChatMessage($"まだ解放されていません（あと{RemainingDays(tier.UnlockAfterDays)}日）");
                return;
            }

            if (type == "item" && !tier.AllowItemGacha)
            {
                p.ChatMessage("このTierは現物ガチャ不可です");
                return;
            }

            bool isBpRoll = type == "bp";
            int cost = isBpRoll ? tier.BpCost : tier.ItemCost;
            var table = isBpRoll ? tier.BpItems : tier.ItemItems;

            if (!TakeScrap(p, cost))
            {
                p.ChatMessage("スクラップ不足");
                return;
            }

            Dictionary<string, float> valid;
            if (isBpRoll)
            {
                valid = table.Where(kv => kv.Value > 0f && CanBeBlueprintTarget(kv.Key))
                             .ToDictionary(kv => kv.Key, kv => kv.Value);
                if (valid.Count == 0) { p.ChatMessage("このTierにBP化可能アイテムがありません"); return; }
            }
            else
            {
                valid = table.Where(kv => kv.Value > 0f && ItemManager.FindItemDefinition(kv.Key) != null)
                             .ToDictionary(kv => kv.Key, kv => kv.Value);
                if (valid.Count == 0) { p.ChatMessage("このTierに有効な現物アイテムがありません"); return; }
            }

            var shortname = RollItem(valid);
            var def = ItemManager.FindItemDefinition(shortname);
            if (def == null) { p.ChatMessage("抽選に失敗しました"); return; }

            if (isBpRoll)
            {
                var bp = ItemManager.CreateByName("blueprintbase", 1);
                if (bp == null) { p.ChatMessage("Blueprint生成に失敗しました"); return; }
                bp.blueprintTarget = def.itemid;
                p.GiveItem(bp);
                p.ChatMessage($"{GetDisplayNameJa(shortname)} の設計図を獲得しました。");
            }
            else
            {
                var item = ItemManager.Create(def, 1);
                if (item == null) { p.ChatMessage("アイテム生成に失敗しました"); return; }
                p.GiveItem(item);
                p.ChatMessage($"{GetDisplayNameJa(shortname)} を獲得しました。");
            }

            Effect.server.Run("assets/prefabs/deployable/research table/effects/research-success.prefab", p.transform.position);
        }

        [ConsoleCommand("gacha.rollammo")]
        private void RollAmmo(ConsoleSystem.Arg arg)
        {
            var p = arg?.Player();
            if (p == null) return;

            if (!UnlockedDays(cfg.AmmoUnlockAfterDays))
            {
                p.ChatMessage($"まだ解放されていません（あと{RemainingDays(cfg.AmmoUnlockAfterDays)}日）");
                return;
            }

            if (!TakeScrap(p, cfg.AmmoBpCost))
            {
                p.ChatMessage("スクラップ不足");
                return;
            }

            var valid = cfg.AmmoBpItems
                .Where(kv => kv.Value > 0f && CanBeBlueprintTarget(kv.Key))
                .ToDictionary(kv => kv.Key, kv => kv.Value);

            if (valid.Count == 0)
            {
                p.ChatMessage("弾薬BPガチャの有効アイテムがありません（AmmoBpItems確認）");
                return;
            }

            var shortname = RollItem(valid);
            var def = ItemManager.FindItemDefinition(shortname);
            if (def == null)
            {
                p.ChatMessage("抽選に失敗しました");
                return;
            }

            var bp = ItemManager.CreateByName("blueprintbase", 1);
            if (bp == null)
            {
                p.ChatMessage("Blueprint生成に失敗しました");
                return;
            }

            bp.blueprintTarget = def.itemid;
            p.GiveItem(bp);

            p.ChatMessage($"{GetDisplayNameJa(shortname)} の設計図を獲得しました。");
            Effect.server.Run("assets/prefabs/deployable/research table/effects/research-success.prefab", p.transform.position);
        }

        #endregion

        #region UI

        private void OpenMainUI(BasePlayer p)
        {
            CuiHelper.DestroyUi(p, "GACHA_UI");
            var c = new CuiElementContainer();

            c.Add(new CuiPanel
            {
                RectTransform = { AnchorMin = "0.35 0.3", AnchorMax = "0.65 0.72" },
                Image = { Color = "0 0 0 0.85" },
                CursorEnabled = true
            }, "Overlay", "GACHA_UI");

            AddCloseX(c, "0.92 0.92", "0.98 0.99");
            AddBtn(c, "BPガチャ", "gacha.select bp", 0.60f);
            AddBtn(c, "現物ガチャ", "gacha.select item", 0.46f);
            AddBtn(c, "弾薬BPガチャ", "gacha.select ammo", 0.32f, "0.25 0.45 0.8 1");

            CuiHelper.AddUi(p, c);
        }

        private void OpenTierUI(BasePlayer p, string type)
        {
            CuiHelper.DestroyUi(p, "GACHA_UI");
            var c = new CuiElementContainer();

            c.Add(new CuiPanel
            {
                RectTransform = { AnchorMin = "0.2 0.08", AnchorMax = "0.8 0.92" },
                Image = { Color = "0 0 0 0.88" },
                CursorEnabled = true
            }, "Overlay", "GACHA_UI");

            AddCloseX(c, "0.94 0.95", "0.985 0.995");
            AddHeader(c, type == "bp" ? "BPガチャ Tier選択" : "現物ガチャ Tier選択");

            float y = 0.84f;
            foreach (var entry in cfg.Tiers.OrderBy(x => x.Key))
            {
                var key = entry.Key;
                var t = entry.Value;
                if (t == null) continue;

                int cost = type == "bp" ? t.BpCost : t.ItemCost;
                bool unlocked = UnlockedDays(t.UnlockAfterDays);
                string label = unlocked
                    ? $"{key} ({cost} Scrap)"
                    : $"{key} ({cost} Scrap) [LOCK あと{RemainingDays(t.UnlockAfterDays)}日]";

                AddBtn(c, label, $"gacha.preview {type} {key}", y, unlocked ? "0.2 0.6 0.2 1" : "0.45 0.45 0.45 1");

                y -= 0.10f;
                if (y < 0.15f) break;
            }

            // NEW: 1つ前（メイン）へ戻る
            AddBtn(c, "戻る", "gacha.back main", 0.03f, "0.25 0.45 0.8 1");

            CuiHelper.AddUi(p, c);
        }

        private void OpenTierPreviewUI(BasePlayer p, string type, string tierKey, Tier tier)
        {
            CuiHelper.DestroyUi(p, "GACHA_UI");
            var c = new CuiElementContainer();

            c.Add(new CuiPanel
            {
                RectTransform = { AnchorMin = "0.22 0.12", AnchorMax = "0.78 0.90" },
                Image = { Color = "0 0 0 0.9" },
                CursorEnabled = true
            }, "Overlay", "GACHA_UI");

            AddCloseX(c, "0.94 0.95", "0.985 0.995");
            AddHeader(c, $"{tierKey} - {(type == "bp" ? "BPガチャ" : "現物ガチャ")}");

            bool unlocked = UnlockedDays(tier.UnlockAfterDays);
            int remain = RemainingDays(tier.UnlockAfterDays);
            int cost = (type == "bp") ? tier.BpCost : tier.ItemCost;
            var table = (type == "bp") ? tier.BpItems : tier.ItemItems;

            string lockText = unlocked ? "" : $"[LOCK あと{remain}日]";
            AddLabel(c, $"価格: {cost} Scrap {lockText}", 0.5f, 0.84f);

            List<string> probs;
            if (type == "bp")
            {
                int topN = table != null ? Mathf.Max(1, table.Count) : 1;
                probs = GetTopProbLinesBlueprintOnly(table, topN);
            }
            else
            {
                int topN = table != null ? Mathf.Max(1, table.Count) : 1;
                probs = GetTopProbLinesItemOnly(table, topN);
            }

            float y = 0.76f;
            if (probs.Count == 0)
            {
                AddSmallLabel(c, "有効な候補がありません（設定を確認）", y, "1 0.7 0.7 0.95");
            }
            else
            {
                AddSmallLabel(c, "排出候補（確率）:", y, "0.8 0.9 1 1");
                y -= 0.045f;

                for (int i = 0; i < probs.Count; i += 2)
                {
                    string line = probs[i];
                    if (i + 1 < probs.Count) line += " / " + probs[i + 1];
                    AddSmallLabel(c, "  " + line, y, "1 1 1 0.92");
                    y -= 0.04f;
                    if (y < 0.22f) break;
                }
            }

            AddBtn(c,
                unlocked ? "このTierを引く" : "このTierを引く（ロック中）",
                $"gacha.roll {type} {tierKey}",
                0.10f,
                unlocked ? "0.2 0.6 0.2 1" : "0.45 0.45 0.45 1");

            AddBtn(c, "Tier一覧へ戻る", $"gacha.select {type}", 0.02f, "0.25 0.45 0.8 1");

            CuiHelper.AddUi(p, c);
        }

        private void OpenAmmoUI(BasePlayer p)
        {
            CuiHelper.DestroyUi(p, "GACHA_UI");
            var c = new CuiElementContainer();

            c.Add(new CuiPanel
            {
                RectTransform = { AnchorMin = "0.24 0.16", AnchorMax = "0.76 0.86" },
                Image = { Color = "0 0 0 0.9" },
                CursorEnabled = true
            }, "Overlay", "GACHA_UI");

            AddCloseX(c, "0.94 0.95", "0.985 0.995");
            AddHeader(c, "弾薬BPガチャ");

            bool unlocked = UnlockedDays(cfg.AmmoUnlockAfterDays);
            string lockText = unlocked ? "" : $"[LOCK あと{RemainingDays(cfg.AmmoUnlockAfterDays)}日]";
            AddLabel(c, $"価格: {cfg.AmmoBpCost} Scrap {lockText}", 0.5f, 0.82f);

            int ammoTopN = cfg.AmmoBpItems != null ? Mathf.Max(1, cfg.AmmoBpItems.Count) : 1;
            var probs = GetTopProbLinesBlueprintOnly(cfg.AmmoBpItems, ammoTopN);

            float y = 0.74f;
            if (probs.Count == 0)
            {
                AddSmallLabel(c, "有効な弾薬BP候補がありません（AmmoBpItemsを確認）", y, "1 0.7 0.7 0.95");
            }
            else
            {
                AddSmallLabel(c, "排出候補（確率）:", y, "0.8 0.9 1 1");
                y -= 0.045f;
                for (int i = 0; i < probs.Count; i += 2)
                {
                    string line = probs[i];
                    if (i + 1 < probs.Count) line += " / " + probs[i + 1];
                    AddSmallLabel(c, "  " + line, y, "1 1 1 0.92");
                    y -= 0.04f;
                    if (y < 0.24f) break;
                }
            }

            AddBtn(c, "弾薬BPを引く", "gacha.rollammo", 0.10f, unlocked ? "0.2 0.6 0.2 1" : "0.45 0.45 0.45 1");
            // NEW: 1つ前（メイン）へ戻る
            AddBtn(c, "戻る", "gacha.back main", 0.02f, "0.25 0.45 0.8 1");

            CuiHelper.AddUi(p, c);
        }

        private void AddBtn(CuiElementContainer c, string text, string cmd, float y, string color = "0.2 0.6 0.2 1")
        {
            c.Add(new CuiButton
            {
                RectTransform = { AnchorMin = $"0.06 {y}", AnchorMax = $"0.94 {y + 0.065f}" },
                Button = { Command = cmd, Color = color },
                Text = { Text = text, Align = TextAnchor.MiddleCenter, FontSize = 14 }
            }, "GACHA_UI");
        }

        private void AddCloseX(CuiElementContainer c, string min, string max)
        {
            c.Add(new CuiButton
            {
                RectTransform = { AnchorMin = min, AnchorMax = max },
                Button = { Command = "gacha.close", Color = "0.75 0.2 0.2 1" },
                Text = { Text = "×", Align = TextAnchor.MiddleCenter, FontSize = 18 }
            }, "GACHA_UI");
        }

        private void AddHeader(CuiElementContainer c, string text)
        {
            c.Add(new CuiLabel
            {
                RectTransform = { AnchorMin = "0.06 0.90", AnchorMax = "0.80 0.98" },
                Text = { Text = text, Align = TextAnchor.MiddleLeft, FontSize = 18, Color = "1 1 1 1" }
            }, "GACHA_UI");
        }

        private void AddLabel(CuiElementContainer c, string text, float cx, float cy)
        {
            c.Add(new CuiLabel
            {
                RectTransform = { AnchorMin = $"{cx - 0.42f} {cy - 0.03f}", AnchorMax = $"{cx + 0.42f} {cy + 0.03f}" },
                Text = { Text = text, Align = TextAnchor.MiddleCenter, FontSize = 14, Color = "1 1 1 0.95" }
            }, "GACHA_UI");
        }

        private void AddSmallLabel(CuiElementContainer c, string text, float y, string color = "1 1 1 0.9")
        {
            c.Add(new CuiLabel
            {
                RectTransform = { AnchorMin = $"0.08 {y}", AnchorMax = $"0.94 {y + 0.03f}" },
                Text = { Text = text, Align = TextAnchor.MiddleLeft, FontSize = 12, Color = color }
            }, "GACHA_UI");
        }

        #endregion

        #region Helpers

        private bool TakeScrap(BasePlayer p, int amount)
        {
            if (p == null) return false;
            if (amount <= 0) return true;

            var scrapDef = ItemManager.FindItemDefinition("scrap");
            if (scrapDef == null) return false;

            int scrapId = scrapDef.itemid;
            var inv = p.inventory;
            if (inv == null) return false;

            int total = 0;
            if (inv.containerMain?.itemList != null)
                total += inv.containerMain.itemList.Where(i => i?.info != null && i.info.itemid == scrapId).Sum(i => i.amount);
            if (inv.containerBelt?.itemList != null)
                total += inv.containerBelt.itemList.Where(i => i?.info != null && i.info.itemid == scrapId).Sum(i => i.amount);
            if (inv.containerWear?.itemList != null)
                total += inv.containerWear.itemList.Where(i => i?.info != null && i.info.itemid == scrapId).Sum(i => i.amount);

            if (total < amount) return false;

            int removed = inv.Take(null, scrapId, amount);
            if (removed < amount) return false;

            p.Command("note.inv", scrapId, -amount);
            return true;
        }

        private string RollItem(Dictionary<string, float> table)
        {
            if (table == null || table.Count == 0) return null;
            float sum = table.Values.Sum();
            if (sum <= 0f) return table.Keys.FirstOrDefault();

            float roll = UnityEngine.Random.Range(0f, sum);
            float cur = 0f;
            foreach (var kv in table)
            {
                cur += kv.Value;
                if (roll <= cur) return kv.Key;
            }
            return table.Keys.FirstOrDefault();
        }

        private bool CanBeBlueprintTarget(string shortname)
        {
            var def = ItemManager.FindItemDefinition(shortname);
            if (def == null) return false;
            if (def.Blueprint == null) return false;
            return def.Blueprint.userCraftable;
        }

        private bool UnlockedDays(int unlockAfterDays)
        {
            if (cfg.WipeUnix <= 0) cfg.WipeUnix = Now();
            int days = (Now() - cfg.WipeUnix) / 86400;
            return days >= unlockAfterDays;
        }

        private int RemainingDays(int unlockAfterDays)
        {
            if (cfg.WipeUnix <= 0) return Mathf.Max(0, unlockAfterDays);
            int days = (Now() - cfg.WipeUnix) / 86400;
            return Mathf.Max(0, unlockAfterDays - days);
        }

        private string GetDisplayNameJa(string shortname)
        {
            if (string.IsNullOrEmpty(shortname)) return shortname;
            if (nameOverridesJa.TryGetValue(shortname, out var v) && !string.IsNullOrEmpty(v)) return v;

            var def = ItemManager.FindItemDefinition(shortname);
            if (def == null) return shortname;
            if (!string.IsNullOrEmpty(def.displayName?.translated)) return def.displayName.translated;
            if (!string.IsNullOrEmpty(def.displayName?.english)) return def.displayName.english;
            return shortname;
        }

        private List<string> GetTopProbLinesItemOnly(Dictionary<string, float> table, int topN)
        {
            var result = new List<string>();
            if (table == null || table.Count == 0) return result;

            var valid = table.Where(kv => kv.Value > 0f && ItemManager.FindItemDefinition(kv.Key) != null)
                             .OrderByDescending(kv => kv.Value).ToList();
            if (valid.Count == 0) return result;

            float sum = valid.Sum(v => v.Value);
            foreach (var kv in valid.Take(Mathf.Max(1, topN)))
            {
                float pct = (kv.Value / sum) * 100f;
                result.Add($"{GetDisplayNameJa(kv.Key)}:{pct:0.#}%");
            }
            return result;
        }

        private List<string> GetTopProbLinesBlueprintOnly(Dictionary<string, float> table, int topN)
        {
            var result = new List<string>();
            if (table == null || table.Count == 0) return result;

            var valid = table.Where(kv => kv.Value > 0f && CanBeBlueprintTarget(kv.Key))
                             .OrderByDescending(kv => kv.Value).ToList();
            if (valid.Count == 0) return result;

            float sum = valid.Sum(v => v.Value);
            foreach (var kv in valid.Take(Mathf.Max(1, topN)))
            {
                float pct = (kv.Value / sum) * 100f;
                result.Add($"{GetDisplayNameJa(kv.Key)}:{pct:0.#}%");
            }
            return result;
        }

        private static int Now() => (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        #endregion
    }
}
