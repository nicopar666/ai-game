using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RpsGamble
{
    public sealed class RpsFightAnimator : MonoBehaviour
    {
        TMP_Text playerText;
        TMP_Text dealerText;
        TMP_Text resultText;
        Image playerCard;
        Image dealerCard;
        RpsGambleJuice juice;

        public void Init(RpsGambleUIView ui, RpsGambleJuice j)
        {
            playerText = ui.playerMoveText;
            dealerText = ui.dealerMoveText;
            resultText = ui.fightResultText;
            playerCard = ui.playerCard;
            dealerCard = ui.dealerCard;
            juice = j;
            Idle();
        }

        public void Idle()
        {
            Set(playerText, "—");
            Set(dealerText, "—");
            Set(resultText, "Pick Rock, Paper, or Scissors", RpsGambleTheme.Subtle);
            if (playerCard != null) playerCard.color = RpsGambleTheme.Player;
            if (dealerCard != null) dealerCard.color = RpsGambleTheme.Dealer;
        }

        public IEnumerator Play(RpsMove player, RpsMove dealer, RoundOutcome outcome)
        {
            var p = RpsGambleCore.MoveLabel(player);
            var d = RpsGambleCore.MoveLabel(dealer);

            Set(playerText, p);
            if (playerCard != null) playerCard.color = RpsGambleTheme.PlayerHi;
            juice?.Punch(playerText != null ? playerText.transform : null);
            Set(resultText, $"You picked {p}", RpsGambleTheme.White);
            yield return new WaitForSeconds(0.2f);

            Set(dealerText, d);
            if (dealerCard != null) dealerCard.color = RpsGambleTheme.DealerHi;
            juice?.Punch(dealerText != null ? dealerText.transform : null);
            juice?.Shake(1f);
            Set(resultText, $"{p} vs {d}", RpsGambleTheme.Gold);
            yield return new WaitForSeconds(0.25f);

            string msg;
            Color col;
            if (outcome == RoundOutcome.Tie)
            {
                msg = "Tie — bet returned";
                col = RpsGambleTheme.Tie;
            }
            else if (outcome == RoundOutcome.Win)
            {
                msg = $"{WinnerLine(player, dealer)} — You win!";
                col = RpsGambleTheme.Win;
                if (playerCard != null) playerCard.color = RpsGambleTheme.PlayerWin;
            }
            else
            {
                msg = $"{WinnerLine(dealer, player)} — You lose!";
                col = RpsGambleTheme.Lose;
                if (dealerCard != null) dealerCard.color = RpsGambleTheme.DealerWin;
            }

            Set(resultText, msg, col);
            yield return new WaitForSeconds(0.45f);
        }

        static string WinnerLine(RpsMove winner, RpsMove loser) =>
            $"{RpsGambleCore.MoveLabel(winner)} beats {RpsGambleCore.MoveLabel(loser)}";

        static void Set(TMP_Text t, string text, Color? color = null)
        {
            if (t == null) return;
            t.text = text;
            if (color.HasValue) t.color = color.Value;
        }
    }
}
