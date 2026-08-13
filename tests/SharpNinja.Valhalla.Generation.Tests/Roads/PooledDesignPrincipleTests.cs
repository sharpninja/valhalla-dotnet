using System.Reflection;
using System.Buffers;

using SharpNinja.Valhalla.Baldr;
using SharpNinja.Valhalla.Generation.Pbf;
using SharpNinja.Valhalla.Generation.Roads.Frontier;
using SharpNinja.Valhalla.Generation.Storage;
using SharpNinja.Valhalla.Generation.Tests.Pbf;
using SharpNinja.Valhalla.Mjolnir;

using Xunit;

namespace SharpNinja.Valhalla.Generation.Tests.Roads;

/// <summary>
/// AC coverage for FR-VALHALLA-021 / TR-VALHALLA-POOL-* (pooled design principles).
/// </summary>
public sealed class PooledDesignPrincipleTests
{
    // AC-POOL-001 / TEST-VALHALLA-021
    [Fact]
    public void StoredOsmPbfEntitySource_HasNoExtractScopedStringInternFields()
    {
        FieldInfo[] fields = typeof(StoredOsmPbfEntitySource).GetFields(
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        Assert.DoesNotContain(
            fields,
            field => field.Name.Contains("internedString", StringComparison.OrdinalIgnoreCase) ||
                     field.Name.Contains("stringIntern", StringComparison.OrdinalIgnoreCase));
        Assert.Null(
            typeof(StoredOsmPbfEntitySource).GetMethod(
                "InternString",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public));
    }

    // AC-POOL-002 / TEST-VALHALLA-021
    [Fact]
    public async Task StoredOsmPbfEntitySource_Replay_ReusesTransientTagDictionaryWithoutStringIntern()
    {
        string root = CreateRoot("pool-src-reuse");
        string pbfPath = Path.Combine(root, "fixture.osm.pbf");
        await File.WriteAllBytesAsync(
            pbfPath,
            TestOsmPbfFixtureBuilder.Create(
                OsmPbfCompressionKind.Raw,
                dataBlockCount: 2),
            TestContext.Current.CancellationToken);

        try
        {
            using var source = await StoredOsmPbfEntitySource.CreateAsync(
                [pbfPath],
                Path.Combine(root, "intermediate"),
                IntermediateStorageMode.Memory,
                memoryBudgetBytes: 8 * 1024 * 1024,
                scratchDiskBudgetBytes: 32 * 1024 * 1024,
                TestContext.Current.CancellationToken);
            var visitor = new TagReuseVisitor();
            source.VisitFile(
                0,
                OsmPbfEntityPass.Ways,
                visitor,
                TestContext.Current.CancellationToken);

            Assert.Equal(2, visitor.WayCount);
            Assert.True(visitor.ReusedTransientTags);
            Assert.True(visitor.TagsContentMatched);
            Assert.False(visitor.ReusedInternedStringInstances);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    // AC-POOL-003 / TEST-VALHALLA-022
#if !BYRD_RED_RUNTIME
    [Fact]
    public async Task CompactOsmSemanticStore_ReadTags_ReusesCallerDestinationDictionary()
    {
        string root = CreateRoot("pool-tags-reuse");
        try
        {
            var source = new SemanticFixtureSource();
            using CompactOsmSemanticStore store =
                await CompactOsmSemanticStore.BuildAsync(
                    source,
                    new CompactOsmSemanticStoreOptions(
                        root,
                        IntermediateStorageMode.Memory,
                        MemoryBudgetBytes: 8 * 1024 * 1024,
                        ScratchDiskBudgetBytes: 32 * 1024 * 1024,
                        SegmentSizeBytes: 64 * 1024),
                    TestContext.Current.CancellationToken);

            var scratch = new OsmPbfTransientTagDictionary();
            GenerationWayRecord way = store.ReadWay(0);
            IReadOnlyDictionary<string, string> first =
                store.ReadTags(way.TagReference, scratch);
            IReadOnlyDictionary<string, string> second =
                store.ReadTags(way.TagReference, scratch);

            Assert.Same(scratch, first);
            Assert.Same(scratch, second);
            Assert.Same(first, second);
            Assert.Equal("residential", scratch["highway"]);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
#endif

    // AC-POOL-004 / TEST-VALHALLA-023
    [Fact]
    public void PooledNodeArena_DefaultPools_AreStageOwnedRetainingAndRecycleSlabs()
    {
        using var arena = new PooledNodeArena(
            slabCapacity: 4,
            memoryBudgetBytes: 4096);

        Assert.True(arena.UsesStageOwnedPools);

        FieldInfo? itemPoolField = typeof(PooledNodeArena).GetField(
            "itemPool",
            BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(itemPoolField);
        object? pool = itemPoolField!.GetValue(arena);
        Assert.NotNull(pool);
        string poolTypeName = pool!.GetType().Name;
        Assert.DoesNotContain("NonRetaining", poolTypeName, StringComparison.Ordinal);
        Assert.StartsWith(
            "RetainingArrayPool",
            poolTypeName,
            StringComparison.Ordinal);

        NodeHandle first = arena.Rent(CompletedNode(1));
        arena.Release(first);
        NodeHandle second = arena.Rent(CompletedNode(2));
        arena.Release(second);

        Assert.Equal(1, arena.Metrics.TotalSlabsRented);
        Assert.True(arena.Metrics.SlotReuseCount >= 1);
    }

    // AC-POOL-005 / TEST-VALHALLA-024
#if !BYRD_RED_RUNTIME
    [Fact]
    public async Task DurableFrontierEdgeSink_ReadShape_ReturnShape_ReusesExactLengthArray()
    {
        string root = CreateRoot("pool-shape-reuse");
        try
        {
            using var sink = new DurableFrontierEdgeSink(
                new DurableFrontierEdgeSinkOptions(
                    root,
                    IntermediateStorageMode.Memory,
                    MemoryBudgetBytes: 64 * 1024,
                    ScratchDiskBudgetBytes: 64 * 1024 * 1024,
                    ShapeBufferSizeBytes: 4096,
                    SegmentSizeBytes: 16 * 1024));

            EdgeShapeReference shapeRef = WriteTwoPointEdge(sink, wayId: 1, edgeRecordId: 0);
            await sink.CompleteAsync(TestContext.Current.CancellationToken);

            GenerationNodeRecord[] first = sink.ReadShape(shapeRef);
            Assert.Equal(2, first.Length);
            sink.ReturnShape(first);

            GenerationNodeRecord[] second = sink.ReadShape(shapeRef);
            Assert.Equal(2, second.Length);
            Assert.Same(first, second);
            sink.ReturnShape(second);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
#endif

    // AC-POOL-006 / TEST-VALHALLA-025
    [Fact]
    public async Task StoredOsmPbfEntitySource_NonSpanVisitor_ReceivesWayNodeRefsWithoutOwningToArray()
    {
        string root = CreateRoot("pool-way-nonspan");
        string pbfPath = Path.Combine(root, "fixture.osm.pbf");
        await File.WriteAllBytesAsync(
            pbfPath,
            TestOsmPbfFixtureBuilder.Create(OsmPbfCompressionKind.Zlib),
            TestContext.Current.CancellationToken);

        try
        {
            using var source = await StoredOsmPbfEntitySource.CreateAsync(
                [pbfPath],
                Path.Combine(root, "intermediate"),
                IntermediateStorageMode.Memory,
                memoryBudgetBytes: 8 * 1024 * 1024,
                scratchDiskBudgetBytes: 32 * 1024 * 1024,
                TestContext.Current.CancellationToken);

            var visitor = new NonSpanWayVisitor();
            source.VisitFile(
                0,
                OsmPbfEntityPass.Ways,
                visitor,
                TestContext.Current.CancellationToken);

            Assert.True(visitor.SawWay);
            Assert.Equal(2, visitor.NodeRefCount);
            // ArraySegment over a rented buffer is not a raw ulong[] owned by the visitor.
            Assert.IsType<ArraySegment<ulong>>(visitor.NodeRefs);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static EdgeShapeReference WriteTwoPointEdge(
        DurableFrontierEdgeSink sink,
        long wayId,
        long edgeRecordId)
    {
        using IFrontierShapeWriter writer = sink.BeginShape(wayId);
        writer.Append(
            new GenerationNodeRecord(
                1,
                360000000,
                -860000000,
                NodeSemanticFlags.None,
                TagReference: 0));
        writer.Append(
            new GenerationNodeRecord(
                2,
                360000100,
                -860000100,
                NodeSemanticFlags.None,
                TagReference: 0));
        EdgeShapeReference shape = writer.Complete();
        sink.PersistEdge(
            new GenerationEdgeRecord(
                edgeRecordId,
                SourceNode: new GraphId(7, 0, 0),
                TargetNode: new GraphId(7, 0, 1),
                WayId: wayId,
                Shape: shape,
                Flags: EdgeSemanticFlags.None,
                ForwardAccess: 1,
                ReverseAccess: 1,
                AttributeReference: 0,
                Importance: 0,
                HasNames: false,
                CanonicalOrdinal: 0));
        return shape;
    }

    private static string CreateRoot(string label)
    {
        string root = Path.Combine(
            Path.GetTempPath(),
            $"valhalla-pool-principle-{label}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        return root;
    }

    private static NodeWorkItem CompletedNode(long osmNodeId) => new()
    {
        OsmNodeId = osmNodeId,
        StableGraphId = GraphId.Invalid,
        LifecycleFlags = NodeLifecycleFlags.AllDurableStateWritten,
    };

    private sealed class TagReuseVisitor : IOsmPbfSpanVisitor
    {
        private IReadOnlyDictionary<string, string>? firstTags;
        private string? firstKey;
        private string? firstValue;

        public int WayCount { get; private set; }

        public bool ReusedTransientTags { get; private set; } = true;

        public bool ReusedInternedStringInstances { get; private set; } = true;

        public bool TagsContentMatched { get; private set; } = true;

        public void Header(
            double? minLat,
            double? minLon,
            double? maxLat,
            double? maxLon,
            IReadOnlyList<string> requiredFeatures)
        {
        }

        public void Node(
            ulong id,
            double lat,
            double lon,
            IReadOnlyDictionary<string, string> tags)
        {
        }

        public void Way(
            ulong id,
            IReadOnlyList<ulong> nodeRefs,
            IReadOnlyDictionary<string, string> tags) =>
            Observe(tags);

        public void Way(
            ulong id,
            ReadOnlySpan<ulong> nodeRefs,
            IReadOnlyDictionary<string, string> tags) =>
            Observe(tags);

        public void Relation(
            ulong id,
            IReadOnlyList<OsmRelationMember> members,
            IReadOnlyDictionary<string, string> tags)
        {
        }

        private void Observe(IReadOnlyDictionary<string, string> tags)
        {
            Assert.IsType<OsmPbfTransientTagDictionary>(tags);
            KeyValuePair<string, string> tag = Assert.Single(tags);
            if (firstTags is null)
            {
                firstTags = tags;
                firstKey = tag.Key;
                firstValue = tag.Value;
            }
            else
            {
                ReusedTransientTags &= ReferenceEquals(firstTags, tags);
                TagsContentMatched &=
                    string.Equals(firstKey, tag.Key, StringComparison.Ordinal) &&
                    string.Equals(firstValue, tag.Value, StringComparison.Ordinal);
                ReusedInternedStringInstances &=
                    ReferenceEquals(firstKey, tag.Key) &&
                    ReferenceEquals(firstValue, tag.Value);
            }

            WayCount++;
        }
    }

    private sealed class NonSpanWayVisitor : IOsmPbfVisitor
    {
        public bool SawWay { get; private set; }

        public int NodeRefCount { get; private set; }

        public IReadOnlyList<ulong>? NodeRefs { get; private set; }

        public void Header(
            double? minLat,
            double? minLon,
            double? maxLat,
            double? maxLon,
            IReadOnlyList<string> requiredFeatures)
        {
        }

        public void Node(
            ulong id,
            double lat,
            double lon,
            IReadOnlyDictionary<string, string> tags)
        {
        }

        public void Way(
            ulong id,
            IReadOnlyList<ulong> nodeRefs,
            IReadOnlyDictionary<string, string> tags)
        {
            SawWay = true;
            NodeRefs = nodeRefs;
            NodeRefCount = nodeRefs.Count;
        }

        public void Relation(
            ulong id,
            IReadOnlyList<OsmRelationMember> members,
            IReadOnlyDictionary<string, string> tags)
        {
        }
    }

    /// <summary>Minimal OSM visitor used by CompactOsmSemanticStore fixture path.</summary>
    private sealed class SemanticFixtureSource : IOsmPbfEntitySource
    {
        public int FileCount => 1;

        public void VisitFile(
            int fileOrdinal,
            OsmPbfEntityPass pass,
            IOsmPbfVisitor visitor,
            CancellationToken cancellationToken)
        {
            Assert.Equal(0, fileOrdinal);
            cancellationToken.ThrowIfCancellationRequested();
            switch (pass)
            {
                case OsmPbfEntityPass.Ways:
                    visitor.Way(
                        10,
                        [1UL, 2UL, 3UL],
                        new Dictionary<string, string>(StringComparer.Ordinal)
                        {
                            ["highway"] = "residential",
                        });
                    break;
                case OsmPbfEntityPass.Relations:
                    visitor.Relation(
                        20,
                        [
                            new OsmRelationMember(10, OsmMemberType.Way, "from"),
                            new OsmRelationMember(2, OsmMemberType.Node, "via"),
                            new OsmRelationMember(12, OsmMemberType.Way, "to"),
                        ],
                        new Dictionary<string, string>(StringComparer.Ordinal)
                        {
                            ["type"] = "restriction",
                            ["restriction"] = "no_left_turn",
                        });
                    break;
                case OsmPbfEntityPass.Nodes:
                    visitor.Node(
                        1,
                        36.10,
                        -86.70,
                        new Dictionary<string, string>(StringComparer.Ordinal));
                    visitor.Node(
                        2,
                        36.11,
                        -86.71,
                        new Dictionary<string, string>(StringComparer.Ordinal)
                        {
                            ["highway"] = "traffic_signals",
                        });
                    visitor.Node(
                        3,
                        36.12,
                        -86.72,
                        new Dictionary<string, string>(StringComparer.Ordinal)
                        {
                            ["barrier"] = "gate",
                        });
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(pass), pass, null);
            }
        }
    }
}
