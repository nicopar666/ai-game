using TMPro;
using UnityEngine;

namespace RpsGamble
{
    public static class RpsGambleTheme
    {
        public static readonly Color Bg = new Color(0.05f, 0.06f, 0.1f);
        public static readonly Color Panel = new Color(0.09f, 0.1f, 0.14f);
        public static readonly Color Frame = new Color(0.72f, 0.56f, 0.14f);
        public static readonly Color Card = new Color(0.12f, 0.13f, 0.18f);
        public static readonly Color Tell = new Color(0.1f, 0.12f, 0.17f);
        public static readonly Color Arena = new Color(0.07f, 0.08f, 0.12f);

        public static readonly Color White = Color.white;
        public static readonly Color Subtle = new Color(0.75f, 0.78f, 0.84f);
        public static readonly Color Muted = new Color(0.55f, 0.58f, 0.64f);
        public static readonly Color Gold = new Color(1f, 0.84f, 0.28f);
        public static readonly Color Win = new Color(0.42f, 0.95f, 0.55f);
        public static readonly Color Lose = new Color(0.96f, 0.38f, 0.4f);
        public static readonly Color Tie = new Color(0.86f, 0.88f, 0.92f);

        public static readonly Color Player = new Color(0.12f, 0.22f, 0.38f);
        public static readonly Color PlayerHi = new Color(0.16f, 0.32f, 0.52f);
        public static readonly Color PlayerWin = new Color(0.12f, 0.38f, 0.24f);
        public static readonly Color Dealer = new Color(0.32f, 0.12f, 0.14f);
        public static readonly Color DealerHi = new Color(0.46f, 0.16f, 0.18f);
        public static readonly Color DealerWin = new Color(0.5f, 0.14f, 0.16f);
        public static readonly Color TellBluff = new Color(0.38f, 0.1f, 0.12f);

        public static readonly Color Rock = new Color(0.54f, 0.2f, 0.2f);
        public static readonly Color Paper = new Color(0.16f, 0.3f, 0.55f);
        public static readonly Color Scissors = new Color(0.16f, 0.48f, 0.28f);
        public static readonly Color Bet = new Color(0.2f, 0.22f, 0.28f);
        public static readonly Color CashOut = new Color(0.66f, 0.48f, 0.08f);
        public static readonly Color AddMoney = new Color(0.12f, 0.4f, 0.24f);

        public static void StyleText(TMP_Text t, float size, FontStyles style = FontStyles.Normal, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            if (t == null) return;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = align;
            t.color = White;
            t.richText = true;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.overflowMode = TextOverflowModes.Ellipsis;
            t.outlineWidth = 0.1f;
            t.outlineColor = new Color(0f, 0f, 0f, 0.6f);
            t.raycastTarget = false;
        }

        public static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);
    }
}
