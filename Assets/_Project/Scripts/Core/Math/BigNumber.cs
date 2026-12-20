namespace IdleRPG.Core.Math
{
    // Contract: Immutable large-number value type for Idle RPG economy and combat stats (supports 1e300+ without overflow).
    // Normalization: Keeps normalized mantissa in [1, 10) with base-10 exponent; zero always normalizes to (0, 0).
    // Constraints: Value semantics with zero Heap allocation / zero Boxing on hot-path arithmetic and comparisons; guard NaN/Infinity and extreme exponent gaps.
    public struct BigNumber
    {
    }
}
