namespace IdleRPG.Core.Math
{
    // Contract: Formats BigNumber values into human-readable compact notation (raw < 1K, K/M/B/T, then alphabetic AA/AB...AZ/BA...).
    // Edge Cases: Prevent rounding artifacts like "1000K" at tier boundaries; handle zero and negative values cleanly.
    // Constraints: Minimize GC allocation on mobile UI updates (support reusable StringBuilder output alongside standard string formatting).
    public static class BigNumberFormatter
    {
    }
}
