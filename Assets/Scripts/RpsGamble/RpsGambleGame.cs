using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RpsGamble
{
    public sealed class RpsGambleGame : MonoBehaviour
    {
        const int AddMoneyAmount = 50;

        RpsGambleCore game;

        [SerializeField] RpsGambleUIView ui;
        RpsGambleJuice juice;
        RpsFightAnimator fight;
        bool wired;
        bool busy;

        void Awake()
        {
            game = new RpsGambleCore();
            game.PrepareNextRound();
        }

        void Start() => TryBind();

        public void Bind(RpsGambleUIView view)
        {
            ui = view;
        }

        void TryBind()
        {
            if (ui == null || !ui.IsBuilt)
                ui = FindAnyObjectByType<RpsGambleUIView>();

            if (ui == null || !ui.IsBuilt)
            {
                Debug.LogError("[Vault Rush] Run GameObject > Games > Setup Vault Rush RPS Scene (not in Play mode), save, then Play.");
                return;
            }

            juice = GetComponent<RpsGambleJuice>() ?? gameObject.AddComponent<RpsGambleJuice>();
            fight = GetComponent<RpsFightAnimator>() ?? gameObject.AddComponent<RpsFightAnimator>();

            juice.Init(ui.mainPanel, ui.canvasRoot);
            fight.Init(ui, juice);
            Wire();
            Refresh();
        }

        void Wire()
        {
            if (wired || ui == null) return;
            wired = true;

            ui.rockButton.onClick.AddListener(() => Play(RpsMove.Rock));
            ui.paperButton.onClick.AddListener(() => Play(RpsMove.Paper));
            ui.scissorsButton.onClick.AddListener(() => Play(RpsMove.Scissors));
            ui.betMinusButton.onClick.AddListener(() => Bet(-5));
            ui.betPlusButton.onClick.AddListener(() => Bet(5));
            ui.betMaxButton.onClick.AddListener(() => { game.SetBet(game.Balance); Refresh(); juice.Punch(ui.betText.transform); });
            ui.addMoneyButton.onClick.AddListener(AddMoney);
            ui.cashOutButton.onClick.AddListener(CashOut);
            ui.restartButton.onClick.AddListener(Restart);
        }

        void Bet(int delta)
        {
            if (busy) return;
            game.AdjustBet(delta);
            Refresh();
            juice.Punch(ui.betText.transform);
        }

        void AddMoney()
        {
            if (busy) return;
            var before = game.Balance;
            game.AddMoney(AddMoneyAmount);
            juice.Punch(ui.addMoneyButton.transform);
            juice.Flash(ui.flashOverlay, RpsGambleTheme.Win);
            StartCoroutine(juice.CountText(ui.walletValue, before, game.Balance));
            Refresh();
        }

        void CashOut()
        {
            if (busy || game.Vault <= 0) return;
            var before = game.Balance;
            if (!game.TryCashOutVault()) return;
            juice.Punch(ui.cashOutButton.transform);
            juice.Flash(ui.flashOverlay, RpsGambleTheme.Gold);
            StartCoroutine(juice.CountText(ui.walletValue, before, game.Balance));
            Refresh();
        }

        void Restart()
        {
            if (busy) return;
            game.ResetGame();
            fight.Idle();
            Refresh();
            juice.Punch(ui.mainPanel);
        }

        void Play(RpsMove move)
        {
            if (busy || game.IsGameOver) return;
            StartCoroutine(RoundCo(move));
        }

        IEnumerator RoundCo(RpsMove move)
        {
            busy = true;
            SetInput(false);

            var walletBefore = game.Balance;
            var vaultBefore = game.Vault;

            ui.statusText.text = "Fight!";
            ui.statusText.color = RpsGambleTheme.Gold;
            juice.Punch(GetBtn(move).transform);

            var res = game.PlayRound(move);
            yield return fight.Play(move, res.DealerMove, res.Outcome);

            switch (res.Outcome)
            {
                case RoundOutcome.Win:
                    ui.statusText.text = $"You win! +{res.VaultGain} to vault";
                    ui.statusText.color = RpsGambleTheme.Win;
                    juice.Flash(ui.flashOverlay, RpsGambleTheme.Win);
                    juice.Shake(0.6f);
                    break;
                case RoundOutcome.Lose:
                    ui.statusText.text = vaultBefore > 0 ? "Vault smashed!" : "You lose the bet";
                    ui.statusText.color = RpsGambleTheme.Lose;
                    juice.Flash(ui.flashOverlay, RpsGambleTheme.Lose);
                    juice.Shake(1.2f);
                    break;
                default:
                    ui.statusText.text = "Tie — bet returned";
                    ui.statusText.color = RpsGambleTheme.Tie;
                    break;
            }

            if (res.TellWasBluff && ui.tellBackground != null)
            {
                juice.Tint(ui.tellBackground, RpsGambleTheme.TellBluff);
                ui.statusText.text = "The house lied about the tell!";
                ui.statusText.color = RpsGambleTheme.Lose;
            }

            yield return juice.CountText(ui.walletValue, walletBefore, game.Balance);
            yield return juice.CountText(ui.vaultValue, vaultBefore, game.Vault);

            Refresh();
            SetInput(true);
            busy = false;
        }

        void Refresh()
        {
            if (ui == null) return;

            ui.walletValue.text = game.Balance.ToString();
            ui.vaultValue.text = game.Vault.ToString();
            ui.betText.text = game.CurrentBet.ToString();
            ui.streakText.text = $"Streak x{game.CurrentStreakMultiplier:0.00}  ·  {game.StreakIndex} wins";
            ui.cashOutLabel.text = $"CASH OUT  ·  {game.Vault}";

            if (!busy)
            {
                ui.statusText.text = game.LastMessage;
                ui.statusText.color = RpsGambleTheme.White;
            }

            if (game.BannedMove.HasValue)
            {
                var b = game.BannedMove.Value;
                ui.tellText.text =
                    $"<color=#{RpsGambleTheme.Hex(RpsGambleTheme.Gold)}>TELL</color>  ·  " +
                    $"House won't play <b>{RpsGambleCore.MoveLabel(b)}</b>  " +
                    $"<color=#{RpsGambleTheme.Hex(RpsGambleTheme.Muted)}>(25% bluff)</color>";
                if (!busy && ui.tellBackground != null)
                    ui.tellBackground.color = RpsGambleTheme.Tell;
            }

            var dead = game.IsGameOver;
            var canPlay = !dead && !busy && game.Balance >= RpsGambleCore.MinimumBet;

            ui.rockButton.interactable = canPlay;
            ui.paperButton.interactable = canPlay;
            ui.scissorsButton.interactable = canPlay;
            ui.betMinusButton.interactable = !busy && !dead;
            ui.betPlusButton.interactable = !busy && !dead;
            ui.betMaxButton.interactable = !busy && !dead;
            ui.addMoneyButton.interactable = !busy;
            ui.cashOutButton.interactable = !busy && game.Vault > 0 && !dead;

            if (ui.moveRowGroup != null)
            {
                ui.moveRowGroup.alpha = busy ? 0.7f : 1f;
                ui.moveRowGroup.interactable = !busy;
            }

            if (ui.gameOverGroup != null)
            {
                ui.gameOverGroup.alpha = dead ? 1f : 0f;
                ui.gameOverGroup.interactable = dead;
                ui.gameOverGroup.blocksRaycasts = dead;
            }

            if (!busy && game.LastRound == null)
                fight?.Idle();

            ResetButtonScales();
        }

        void ResetButtonScales()
        {
            if (ui == null) return;
            ResetScale(ui.rockButton);
            ResetScale(ui.paperButton);
            ResetScale(ui.scissorsButton);
            ResetScale(ui.betMinusButton);
            ResetScale(ui.betPlusButton);
            ResetScale(ui.betMaxButton);
            ResetScale(ui.addMoneyButton);
            ResetScale(ui.cashOutButton);
        }

        static void ResetScale(Button btn)
        {
            if (btn != null) btn.transform.localScale = Vector3.one;
        }

        void SetInput(bool on)
        {
            var can = on && !game.IsGameOver && game.Balance >= RpsGambleCore.MinimumBet;
            ui.rockButton.interactable = can;
            ui.paperButton.interactable = can;
            ui.scissorsButton.interactable = can;
            ui.betMinusButton.interactable = on && !game.IsGameOver;
            ui.betPlusButton.interactable = on && !game.IsGameOver;
            ui.betMaxButton.interactable = on && !game.IsGameOver;
            ui.addMoneyButton.interactable = on;
            ui.cashOutButton.interactable = on && game.Vault > 0 && !game.IsGameOver;
        }

        Button GetBtn(RpsMove m) => m switch
        {
            RpsMove.Paper => ui.paperButton,
            RpsMove.Scissors => ui.scissorsButton,
            _ => ui.rockButton
        };
    }
}
