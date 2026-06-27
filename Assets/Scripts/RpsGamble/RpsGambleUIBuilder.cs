using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace RpsGamble
{
    public static class RpsGambleUIBuilder
    {
        public static RpsGambleUIView Build(RpsGambleGame game)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                TMP_PackageResourceImporter.ImportResources(true, true, false);
#endif
            if (Application.isPlaying)
            {
                Debug.LogError("[Vault Rush] Build UI in the editor only.");
                return null;
            }

            EnsureEventSystem();
            var res = Resources();

            var canvasGo = new GameObject("RpsCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;

            var bg = CreateRect("Background", canvasGo.transform);
            Stretch(bg);
            AddImage(bg).color = RpsGambleTheme.Bg;

            var flashGo = CreateRect("Flash", canvasGo.transform);
            Stretch(flashGo);
            var flash = AddImage(flashGo);
            flash.color = new Color(0, 0, 0, 0);
            flash.raycastTarget = false;

            var frame = CreateRect("Frame", canvasGo.transform);
            Center(frame, 640, 710);
            AddImage(frame).color = RpsGambleTheme.Frame;

            var panel = CreateRect("Panel", frame);
            Stretch(panel);
            Inset(panel, 3);
            AddImage(panel).color = RpsGambleTheme.Panel;

            var v = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(18, 18, 16, 16);
            v.spacing = 7;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            var view = panel.gameObject.AddComponent<RpsGambleUIView>();
            view.canvasRoot = canvasGo.GetComponent<RectTransform>();
            view.mainPanel = panel;
            view.flashOverlay = flash;

            view.titleText = Label(panel, res, "VAULT RUSH", 32, FontStyles.Bold, 38);
            view.titleText.text = $"<color=#{RpsGambleTheme.Hex(RpsGambleTheme.Gold)}>VAULT</color> RUSH";
            view.subtitleText = Label(panel, res, "Win into the vault. Cash out before you lose.", 13, FontStyles.Normal, 18, RpsGambleTheme.Subtle);
            Line(panel, 2);

            BuildStats(panel, res, view);
            view.streakText = Label(panel, res, "Streak x1.00", 13, FontStyles.Bold, 18, RpsGambleTheme.Gold, TextAlignmentOptions.MidlineLeft);
            view.statusText = Label(panel, res, "Place your bet and pick a move.", 14, FontStyles.Bold, 24);
            BuildTell(panel, res, view);
            BuildBet(panel, res, view);
            BuildArena(panel, res, view);
            BuildMoves(panel, res, view);
            view.cashOutButton = Btn(panel, res, "CASH OUT · 0", RpsGambleTheme.CashOut, Lighten(RpsGambleTheme.CashOut), 48, 17);
            view.cashOutLabel = view.cashOutButton.GetComponentInChildren<TMP_Text>();
            BuildGameOverOverlay(frame, res, view);

            if (game != null)
            {
                if (game.GetComponent<RpsGambleJuice>() == null) game.gameObject.AddComponent<RpsGambleJuice>();
                game.Bind(view);
            }

#if UNITY_EDITOR
            if (game != null)
            {
                EditorUtility.SetDirty(game);
                EditorSceneManager.MarkSceneDirty(game.gameObject.scene);
            }
#endif
            return view;
        }

        public static void BindEditor(RpsGambleGame game, RpsGambleUIView view)
        {
#if UNITY_EDITOR
            if (game == null || view == null) return;
            game.Bind(view);
            EditorUtility.SetDirty(game);
#endif
        }

        static void BuildStats(Transform p, TMP_DefaultControls.Resources res, RpsGambleUIView view)
        {
            var row = CreateRect("Stats", p);
            H(row, 68);
            RowLayout(row, 8);
            StatBox(row, res, "WALLET", out view.walletValue);
            StatBox(row, res, "VAULT", out view.vaultValue);
            view.addMoneyButton = Btn(row, res, "+50", RpsGambleTheme.AddMoney, Lighten(RpsGambleTheme.AddMoney), 68, 16);
        }

        static void StatBox(Transform p, TMP_DefaultControls.Resources res, string name, out TMP_Text value)
        {
            var box = CreateRect(name, p);
            AddImage(box).color = RpsGambleTheme.Card;
            var vl = box.gameObject.AddComponent<VerticalLayoutGroup>();
            vl.padding = new RectOffset(6, 6, 4, 4);
            vl.childAlignment = TextAnchor.MiddleCenter;
            Label(box, res, name, 10, FontStyles.Bold, 12, RpsGambleTheme.Muted);
            value = Label(box, res, "0", 26, FontStyles.Bold, 30);
        }

        static void BuildTell(Transform p, TMP_DefaultControls.Resources res, RpsGambleUIView view)
        {
            var box = CreateRect("Tell", p);
            H(box, 38);
            view.tellBackground = AddImage(box);
            view.tellBackground.color = RpsGambleTheme.Tell;
            var pad = box.gameObject.AddComponent<VerticalLayoutGroup>();
            pad.padding = new RectOffset(10, 10, 6, 6);
            view.tellText = Label(box, res, "Waiting for tell...", 12, FontStyles.Normal, 24, RpsGambleTheme.White, TextAlignmentOptions.MidlineLeft);
        }

        static void BuildBet(Transform p, TMP_DefaultControls.Resources res, RpsGambleUIView view)
        {
            Label(p, res, "BET", 10, FontStyles.Bold, 14, RpsGambleTheme.Gold, TextAlignmentOptions.MidlineLeft);
            var row = CreateRect("BetRow", p);
            H(row, 40);
            RowLayout(row, 6);
            view.betMinusButton = Btn(row, res, "−5", RpsGambleTheme.Bet, Lighten(RpsGambleTheme.Bet), 40, 16);
            view.betText = Label(row, res, "5", 22, FontStyles.Bold, 40);
            LE(view.betText.gameObject, 40, 70, 0);
            view.betPlusButton = Btn(row, res, "+5", RpsGambleTheme.Bet, Lighten(RpsGambleTheme.Bet), 40, 16);
            view.betMaxButton = Btn(row, res, "MAX", RpsGambleTheme.Bet, Lighten(RpsGambleTheme.Bet), 40, 15);
        }

        static void BuildArena(Transform p, TMP_DefaultControls.Resources res, RpsGambleUIView view)
        {
            Label(p, res, "BATTLE", 10, FontStyles.Bold, 14, RpsGambleTheme.Gold, TextAlignmentOptions.MidlineLeft);
            var arena = CreateRect("Arena", p);
            H(arena, 148);
            view.arenaRoot = arena;
            AddImage(arena).color = RpsGambleTheme.Arena;

            var al = arena.gameObject.AddComponent<VerticalLayoutGroup>();
            al.padding = new RectOffset(10, 10, 8, 8);
            al.spacing = 6;

            var picks = CreateRect("Picks", arena);
            H(picks, 86);
            var pl = picks.gameObject.AddComponent<HorizontalLayoutGroup>();
            pl.spacing = 8;
            pl.childForceExpandWidth = true;
            pl.childForceExpandHeight = true;

            PickCard(pl.transform, res, "YOU", RpsGambleTheme.Player, out view.playerCard, out view.playerMoveText);
            VsBadge(pl.transform, res);
            PickCard(pl.transform, res, "HOUSE", RpsGambleTheme.Dealer, out view.dealerCard, out view.dealerMoveText);

            view.fightResultText = Label(arena, res, "Pick your move below", 13, FontStyles.Bold, 22, RpsGambleTheme.Subtle);
        }

        static void PickCard(Transform p, TMP_DefaultControls.Resources res, string title, Color bg, out Image card, out TMP_Text move)
        {
            var box = CreateRect(title, p);
            card = AddImage(box);
            card.color = bg;
            var vl = box.gameObject.AddComponent<VerticalLayoutGroup>();
            vl.padding = new RectOffset(6, 6, 6, 6);
            vl.childAlignment = TextAnchor.MiddleCenter;
            Label(box, res, title, 10, FontStyles.Bold, 12, RpsGambleTheme.Subtle);
            move = Label(box, res, "—", 28, FontStyles.Bold, 34);
        }

        static void VsBadge(Transform p, TMP_DefaultControls.Resources res)
        {
            var b = CreateRect("VS", p);
            LE(b.gameObject, 86, 48, 0);
            AddImage(b).color = RpsGambleTheme.Gold;
            Label(b, res, "VS", 14, FontStyles.Bold, 86, new Color(0.1f, 0.07f, 0.02f));
        }

        static void BuildMoves(Transform p, TMP_DefaultControls.Resources res, RpsGambleUIView view)
        {
            Label(p, res, "YOUR MOVE", 10, FontStyles.Bold, 14, RpsGambleTheme.Gold, TextAlignmentOptions.MidlineLeft);
            var row = CreateRect("Moves", p);
            H(row, 54);
            RowLayout(row, 8);
            view.moveRowGroup = row.gameObject.AddComponent<CanvasGroup>();
            view.rockButton = MoveBtn(row, res, RpsMove.Rock, RpsGambleTheme.Rock);
            view.paperButton = MoveBtn(row, res, RpsMove.Paper, RpsGambleTheme.Paper);
            view.scissorsButton = MoveBtn(row, res, RpsMove.Scissors, RpsGambleTheme.Scissors);
        }

        static Button MoveBtn(Transform p, TMP_DefaultControls.Resources res, RpsMove move, Color c)
        {
            var mul = RpsGambleCore.GetPayoutMultiplier(move);
            return Btn(p, res, $"{RpsGambleCore.MoveLabel(move)}\n{mul:0.0}x", c, Lighten(c), 54, 14);
        }

        static void BuildGameOverOverlay(RectTransform frame, TMP_DefaultControls.Resources res, RpsGambleUIView view)
        {
            var box = CreateRect("GameOver", frame);
            Stretch(box);
            AddImage(box).color = new Color(0.12f, 0.03f, 0.05f, 0.92f);
            view.gameOverGroup = box.gameObject.AddComponent<CanvasGroup>();
            view.gameOverGroup.alpha = 0f;
            view.gameOverGroup.interactable = false;
            view.gameOverGroup.blocksRaycasts = false;

            var center = CreateRect("GameOverContent", box);
            Center(center, 360, 120);
            var vl = center.gameObject.AddComponent<VerticalLayoutGroup>();
            vl.padding = new RectOffset(12, 12, 12, 12);
            vl.spacing = 10;
            vl.childAlignment = TextAnchor.MiddleCenter;
            view.gameOverText = Label(center, res, "Out of coins!", 16, FontStyles.Bold, 24);
            view.restartButton = Btn(center, res, "Restart · 100 coins", RpsGambleTheme.AddMoney, Lighten(RpsGambleTheme.AddMoney), 36, 14);
        }

        static Button Btn(Transform p, TMP_DefaultControls.Resources res, string text, Color normal, Color hover, float h, float font)
        {
            var go = TMP_DefaultControls.CreateButton(res);
            go.transform.SetParent(p, false);
            LE(go, h);
            go.GetComponent<Image>().color = normal;
            var t = go.GetComponentInChildren<TMP_Text>();
            t.text = text;
            t.lineSpacing = -4;
            RpsGambleTheme.StyleText(t, font, FontStyles.Bold);
            var j = go.AddComponent<RpsButtonJuice>();
            j.Setup(normal, hover);
            StyleButtonColors(go.GetComponent<Button>());
            return go.GetComponent<Button>();
        }

        static void StyleButtonColors(Button btn)
        {
            if (btn == null) return;
            var c = btn.colors;
            c.normalColor = Color.white;
            c.highlightedColor = new Color(1f, 1f, 1f, 1f);
            c.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            c.selectedColor = Color.white;
            c.disabledColor = new Color(0.72f, 0.72f, 0.72f, 1f);
            c.colorMultiplier = 1f;
            c.fadeDuration = 0.08f;
            btn.colors = c;
        }

        static TMP_Text Label(Transform p, TMP_DefaultControls.Resources res, string text, float size, FontStyles style, float h, Color? col = null, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var go = TMP_DefaultControls.CreateText(res);
            go.transform.SetParent(p, false);
            LE(go, h);
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = text;
            RpsGambleTheme.StyleText(t, size, style, align);
            if (col.HasValue) t.color = col.Value;
            return t;
        }

        static void Line(Transform p, float h)
        {
            var r = CreateRect("Line", p);
            H(r, h);
            AddImage(r).color = RpsGambleTheme.Frame;
        }

        static void RowLayout(RectTransform row, float spacing)
        {
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;
        }

        static Image AddImage(RectTransform rect) => rect.gameObject.AddComponent<Image>();

        static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
        }

        static void Center(RectTransform r, float w, float h)
        {
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
            r.pivot = new Vector2(0.5f, 0.5f);
            r.sizeDelta = new Vector2(w, h);
        }

        static void Inset(RectTransform r, float px)
        {
            r.offsetMin = new Vector2(px, px);
            r.offsetMax = new Vector2(-px, -px);
        }

        static void H(RectTransform r, float height) => LE(r.gameObject, height);

        static void H(GameObject go, float height) => LE(go, height);

        static void LE(GameObject go, float h, float w = -1, float flex = -1)
        {
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.preferredHeight = h;
            if (w >= 0) le.preferredWidth = w;
            if (flex >= 0) le.flexibleWidth = flex;
        }

        static Color Lighten(Color c) => Color.Lerp(c, Color.white, 0.15f);

        static void EnsureEventSystem()
        {
            var es = UnityEngine.Object.FindAnyObjectByType<EventSystem>();
            if (es == null)
            {
                var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                go.AddComponent<InputSystemUIInputModule>();
#else
                go.AddComponent<StandaloneInputModule>();
#endif
                return;
            }

#if ENABLE_INPUT_SYSTEM
            if (es.GetComponent<InputSystemUIInputModule>() != null) return;
            var legacy = es.GetComponent<StandaloneInputModule>();
            if (legacy != null) Object.DestroyImmediate(legacy);
            es.gameObject.AddComponent<InputSystemUIInputModule>();
#endif
        }

        static TMP_DefaultControls.Resources Resources()
        {
#if UNITY_EDITOR
            return new TMP_DefaultControls.Resources
            {
                standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
                background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
                inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd"),
                knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"),
                checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd"),
                dropdown = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd"),
                mask = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UIMask.psd")
            };
#else
            return new TMP_DefaultControls.Resources();
#endif
        }
    }
}
