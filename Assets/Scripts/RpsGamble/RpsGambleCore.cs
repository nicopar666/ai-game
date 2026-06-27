using System;
using System.Collections.Generic;
using System.Linq;

namespace RpsGamble
{
    /// <summary>
    /// Pure game rules: house tells, asymmetric payouts, vault streaks, and dealer psychology.
    /// </summary>
    public sealed class RpsGambleCore
    {
        public const int StartingBalance = 100;
        public const int MinimumBet = 5;
        public const float BluffTellChance = 0.25f;

        static readonly float[] StreakMultipliers = { 1f, 1.25f, 1.5f, 2f, 3f };

        readonly Random random;
        readonly List<RpsMove> playerHistory = new List<RpsMove>();

        public int Balance { get; private set; } = StartingBalance;
        public int Vault { get; private set; }
        public int StreakIndex { get; private set; }
        public int CurrentBet { get; private set; } = MinimumBet;
        public RpsMove? BannedMove { get; private set; }
        public bool TellIsBluff { get; private set; }
        public RoundResolution? LastRound { get; private set; }
        public string LastMessage { get; private set; } = "Place your bet and pick a move.";
        public bool IsGameOver => Balance < MinimumBet && Vault <= 0;

        public float CurrentStreakMultiplier => StreakMultipliers[Math.Min(StreakIndex, StreakMultipliers.Length - 1)];

        public RpsGambleCore(int? seed = null)
        {
            random = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        public void ResetGame()
        {
            Balance = StartingBalance;
            Vault = 0;
            StreakIndex = 0;
            CurrentBet = MinimumBet;
            BannedMove = null;
            TellIsBluff = false;
            LastRound = null;
            playerHistory.Clear();
            LastMessage = "Fresh stack. The house is watching.";
            PrepareNextRound();
        }

        public void SetBet(int bet)
        {
            CurrentBet = Math.Clamp(bet, MinimumBet, Math.Max(MinimumBet, Balance));
        }

        public void AdjustBet(int delta)
        {
            SetBet(CurrentBet + delta);
        }

        public void AddMoney(int amount = 50)
        {
            Balance += amount;
            LastMessage = $"+{amount} coins added to wallet.";
            CurrentBet = Math.Clamp(CurrentBet, MinimumBet, Math.Max(MinimumBet, Balance));
            PrepareNextRound();
        }

        public bool TryCashOutVault()
        {
            if (Vault <= 0)
            {
                LastMessage = "The vault is empty.";
                return false;
            }

            Balance += Vault;
            LastMessage = $"Cashed out {Vault} coins from the vault.";
            Vault = 0;
            StreakIndex = 0;
            PrepareNextRound();
            return true;
        }

        public void PrepareNextRound()
        {
            if (IsGameOver)
                return;

            CurrentBet = Math.Clamp(CurrentBet, MinimumBet, Math.Max(MinimumBet, Balance));
            BannedMove = (RpsMove)random.Next(0, 3);
            TellIsBluff = random.NextDouble() < BluffTellChance;
        }

        public RoundResolution PlayRound(RpsMove playerMove)
        {
            if (IsGameOver)
                throw new InvalidOperationException("Game is over.");

            var bet = Math.Min(CurrentBet, Balance);
            Balance -= bet;

            var banned = BannedMove ?? RpsMove.Rock;
            var dealerMove = ChooseDealerMove(playerMove, banned, TellIsBluff);
            var outcome = Resolve(playerMove, dealerMove);
            var payoutMultiplier = GetPayoutMultiplier(playerMove);

            var vaultGain = 0;
            switch (outcome)
            {
                case RoundOutcome.Win:
                    vaultGain = CalculateVaultGain(bet, payoutMultiplier);
                    Vault += vaultGain;
                    StreakIndex = Math.Min(StreakIndex + 1, StreakMultipliers.Length - 1);
                    LastMessage = BuildWinMessage(vaultGain, payoutMultiplier);
                    break;

                case RoundOutcome.Lose:
                    var smashed = Vault;
                    Vault = 0;
                    StreakIndex = 0;
                    LastMessage = smashed > 0
                        ? $"You lose {bet} coins. The vault shatters — {smashed} coins gone."
                        : $"You lose {bet} coins.";
                    break;

                default:
                    Balance += bet;
                    LastMessage = "Tie. Bet returned, streak preserved.";
                    break;
            }

            playerHistory.Add(playerMove);
            if (playerHistory.Count > 8)
                playerHistory.RemoveAt(0);

            var resolution = new RoundResolution(
                playerMove,
                dealerMove,
                outcome,
                bet,
                vaultGain,
                StreakIndex,
                CurrentStreakMultiplier,
                TellIsBluff,
                banned,
                payoutMultiplier);

            LastRound = resolution;
            PrepareNextRound();
            return resolution;
        }

        int CalculateVaultGain(int bet, float payoutMultiplier)
        {
            var baseProfit = (int)Math.Round(bet * payoutMultiplier);
            return Math.Max(1, (int)Math.Round(baseProfit * CurrentStreakMultiplier));
        }

        RpsMove ChooseDealerMove(RpsMove playerMove, RpsMove bannedMove, bool tellIsBluff)
        {
            var legalMoves = Enum.GetValues(typeof(RpsMove)).Cast<RpsMove>().ToList();
            if (!tellIsBluff)
                legalMoves.Remove(bannedMove);

            if (legalMoves.Count == 0)
                legalMoves.Add(bannedMove);

            var roll = random.NextDouble();
            if (roll < 0.45d && playerHistory.Count >= 2)
            {
                var favorite = playerHistory
                    .GroupBy(move => move)
                    .OrderByDescending(group => group.Count())
                    .First()
                    .Key;

                var counter = CounterTo(favorite);
                if (legalMoves.Contains(counter))
                    return counter;
            }

            if (roll < 0.7d && tellIsBluff && legalMoves.Contains(bannedMove))
                return bannedMove;

            return legalMoves[random.Next(legalMoves.Count)];
        }

        public static RoundOutcome Resolve(RpsMove player, RpsMove dealer)
        {
            if (player == dealer)
                return RoundOutcome.Tie;

            var playerWins =
                (player == RpsMove.Rock && dealer == RpsMove.Scissors) ||
                (player == RpsMove.Paper && dealer == RpsMove.Rock) ||
                (player == RpsMove.Scissors && dealer == RpsMove.Paper);

            return playerWins ? RoundOutcome.Win : RoundOutcome.Lose;
        }

        public static float GetPayoutMultiplier(RpsMove move)
        {
            return move switch
            {
                RpsMove.Rock => 1.0f,
                RpsMove.Paper => 1.3f,
                RpsMove.Scissors => 1.6f,
                _ => 1f
            };
        }

        public static RpsMove CounterTo(RpsMove move)
        {
            return move switch
            {
                RpsMove.Rock => RpsMove.Paper,
                RpsMove.Paper => RpsMove.Scissors,
                _ => RpsMove.Rock
            };
        }

        public static string MoveLabel(RpsMove move)
        {
            return move switch
            {
                RpsMove.Rock => "Rock",
                RpsMove.Paper => "Paper",
                _ => "Scissors"
            };
        }

        public static string MoveEmoji(RpsMove move)
        {
            return move switch
            {
                RpsMove.Rock => "R",
                RpsMove.Paper => "P",
                _ => "S"
            };
        }

        string BuildWinMessage(int vaultGain, float payoutMultiplier)
        {
            return TellIsBluff
                ? $"The tell was a bluff! +{vaultGain} to vault at {payoutMultiplier:0.0}x."
                : $"Win! +{vaultGain} to vault at {payoutMultiplier:0.0}x x {CurrentStreakMultiplier:0.00} streak.";
        }
    }
}
