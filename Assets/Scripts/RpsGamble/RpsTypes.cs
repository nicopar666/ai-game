namespace RpsGamble
{
    public enum RpsMove
    {
        Rock,
        Paper,
        Scissors
    }

    public enum RoundOutcome
    {
        Win,
        Lose,
        Tie
    }

    public readonly struct RoundResolution
    {
        public RoundResolution(
            RpsMove playerMove,
            RpsMove dealerMove,
            RoundOutcome outcome,
            int bet,
            int vaultGain,
            int streakIndex,
            float streakMultiplier,
            bool tellWasBluff,
            RpsMove bannedMove,
            float payoutMultiplier)
        {
            PlayerMove = playerMove;
            DealerMove = dealerMove;
            Outcome = outcome;
            Bet = bet;
            VaultGain = vaultGain;
            StreakIndex = streakIndex;
            StreakMultiplier = streakMultiplier;
            TellWasBluff = tellWasBluff;
            BannedMove = bannedMove;
            PayoutMultiplier = payoutMultiplier;
        }

        public RpsMove PlayerMove { get; }
        public RpsMove DealerMove { get; }
        public RoundOutcome Outcome { get; }
        public int Bet { get; }
        public int VaultGain { get; }
        public int StreakIndex { get; }
        public float StreakMultiplier { get; }
        public bool TellWasBluff { get; }
        public RpsMove BannedMove { get; }
        public float PayoutMultiplier { get; }
    }
}
