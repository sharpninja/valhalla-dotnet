using SharpNinja.Valhalla.Generation.Roads.Frontier;

using Xunit;

namespace SharpNinja.Valhalla.Generation.Tests.Roads;

public sealed class PooledFrontierResourcePartitionTests
{
    private const long L48ProbeMemoryBudgetBytes = 16L * 1024 * 1024 * 1024;
    private const long L48ProbeScratchBudgetBytes = 10000L * 1024 * 1024 * 1024;
    private const long FailedL48MarkerPartitionBytes = 715827882;

    [Fact]
    public void L48ProbeBudgets_RestrictionMarkerPartition_IsNotMemoryDerivedZeroPointSixSevenGiB()
    {
        long stageMemory = PooledFrontierResourcePartition.StageMemoryBudget(
            L48ProbeMemoryBudgetBytes);
        long graphScratch = PooledFrontierResourcePartition.GraphStageScratchBudget(
            L48ProbeScratchBudgetBytes);
        long indexScratch = PooledFrontierResourcePartition.RestrictionIndexScratchBudget(
            stageMemory,
            graphScratch);
        long partition =
            PooledFrontierResourcePartition.ComplexRestrictionMarkerPartitionScratch(
                indexScratch);

        long legacySlice =
            PooledFrontierResourcePartition.LegacyMemoryDerivedIndexScratchSlice(
                L48ProbeMemoryBudgetBytes);
        Assert.Equal(FailedL48MarkerPartitionBytes, legacySlice);
        Assert.True(
            partition > FailedL48MarkerPartitionBytes * 8,
            $"Marker partition {partition} is still the ~0.67 GiB L48 fail class ({FailedL48MarkerPartitionBytes}).");
        Assert.True(partition >= 8L * 1024 * 1024 * 1024);
        Assert.Equal(graphScratch / 4, partition);
    }

    [Fact]
    public void OmittedScratch_FallsBackToFourTimesIndexMemoryForSmallTests()
    {
        const long tileMemory = 8L * 1024 * 1024;
        long indexScratch = PooledFrontierResourcePartition.RestrictionIndexScratchBudget(
            tileMemory,
            tileWriterScratchBudgetBytes: 0);
        Assert.Equal((tileMemory / 8) * 4, indexScratch);
    }
}
