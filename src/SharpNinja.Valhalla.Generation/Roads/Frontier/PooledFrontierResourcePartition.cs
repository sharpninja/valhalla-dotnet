namespace SharpNinja.Valhalla.Generation.Roads.Frontier;

/// <summary>
/// Shared budget math for the pooled road pipeline. Restriction indexes run
/// sequentially and must inherit stage scratch, not a 4x slice of the memory
/// partition (the L48 715827882-byte / ~0.67 GiB failure).
/// </summary>
internal static class PooledFrontierResourcePartition
{
    internal const int StageMemoryDivisor = 3;
    internal const int GraphScratchDivisor = 6;
    internal const int TileWriterIndexMemoryDivisor = 8;
    internal const int ComplexRestrictionMarkerScratchDivisor = 4;

    /// <summary>Legacy undersized marker: stageMemory/8 after memory/3 (L48 16 GiB → 715827882).</summary>
    internal static long LegacyMemoryDerivedIndexScratchSlice(long totalMemoryBudgetBytes) =>
        (totalMemoryBudgetBytes / StageMemoryDivisor) / TileWriterIndexMemoryDivisor;

    internal static long StageMemoryBudget(long totalMemoryBudgetBytes) =>
        totalMemoryBudgetBytes / StageMemoryDivisor;

    internal static long SemanticScratchBudget(long totalScratchBudgetBytes) =>
        totalScratchBudgetBytes / 2;

    internal static long GraphStageScratchBudget(long totalScratchBudgetBytes) =>
        totalScratchBudgetBytes / GraphScratchDivisor;

    internal static long RestrictionIndexMemoryBudget(long tileWriterMemoryBudgetBytes) =>
        Math.Max(4, tileWriterMemoryBudgetBytes / TileWriterIndexMemoryDivisor);

    /// <summary>
    /// Sequential simple/complex indexes each receive the full tile-writer scratch
    /// budget when one is supplied. Only tests that omit scratch fall back to 4x
    /// the index memory slice.
    /// </summary>
    internal static long RestrictionIndexScratchBudget(
        long tileWriterMemoryBudgetBytes,
        long tileWriterScratchBudgetBytes)
    {
        if (tileWriterScratchBudgetBytes > 0)
        {
            return tileWriterScratchBudgetBytes;
        }

        long indexMemory = RestrictionIndexMemoryBudget(tileWriterMemoryBudgetBytes);
        return indexMemory > long.MaxValue / 4
            ? long.MaxValue
            : indexMemory * 4;
    }

    internal static long ComplexRestrictionMarkerPartitionScratch(
        long indexScratchBudgetBytes) =>
        indexScratchBudgetBytes / ComplexRestrictionMarkerScratchDivisor;
}
