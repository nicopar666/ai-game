using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RpsGamble
{
    public sealed class RpsGambleUIView : MonoBehaviour
    {
        public TMP_Text titleText;
        public TMP_Text subtitleText;
        public TMP_Text walletValue;
        public TMP_Text vaultValue;
        public TMP_Text streakText;
        public TMP_Text statusText;
        public TMP_Text tellText;
        public Image tellBackground;

        public TMP_Text playerMoveText;
        public TMP_Text dealerMoveText;
        public TMP_Text fightResultText;
        public Image playerCard;
        public Image dealerCard;
        public RectTransform arenaRoot;

        public TMP_Text betText;
        public Button betMinusButton;
        public Button betPlusButton;
        public Button betMaxButton;
        public Button addMoneyButton;

        public Button rockButton;
        public Button paperButton;
        public Button scissorsButton;
        public CanvasGroup moveRowGroup;

        public Button cashOutButton;
        public TMP_Text cashOutLabel;
        public Button restartButton;

        public RectTransform mainPanel;
        public RectTransform canvasRoot;
        public CanvasGroup gameOverGroup;
        public TMP_Text gameOverText;
        public Image flashOverlay;

        public bool IsBuilt =>
            walletValue != null &&
            playerMoveText != null &&
            dealerMoveText != null &&
            rockButton != null &&
            cashOutButton != null &&
            mainPanel != null &&
            canvasRoot != null;
    }
}
