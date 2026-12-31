using SampleLookupPerformance.Benchmarks;
using SampleLookupPerformance.Models;
using SampleLookupPerformance.Services;

namespace SampleLookupPerformance.Tests;

public sealed class MenuBuilderTests
{
    [Fact]
    public void GenerateMenus_Creates_Every_Root_With_Its_Children()
    {
        var menus = MenuBuilder.GenerateMenus(rootCount: 3, childPerRoot: 4);

        Assert.Equal(15, menus.Count);
        Assert.Equal(15, menus.Select(x => x.Id).Distinct().Count());
        var roots = menus.Where(x => x.ParentId is null).ToList();
        Assert.Equal(3, roots.Count);
        Assert.All(roots, root =>
        {
            Assert.Equal($"Root-{root.Id}", root.Name);
            Assert.Equal(4, menus.Count(x => x.ParentId == root.Id));
        });
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(3, 0)]
    [InlineData(1, 1)]
    [InlineData(20, 10)]
    public void Both_Builders_Count_Every_Child(int rootCount, int childPerRoot)
    {
        var menus = MenuBuilder.GenerateMenus(rootCount, childPerRoot);

        Assert.Equal(rootCount * childPerRoot, MenuBuilder.BuildWithForeach(menus));
        Assert.Equal(rootCount * childPerRoot, MenuBuilder.BuildWithLookup(menus));
    }

    [Fact]
    public void Both_Builders_Ignore_Children_Without_A_Root()
    {
        List<Menu> menus =
        [
            new() { Id = 1, Name = "Root" },
            new() { Id = 2, Name = "Child", ParentId = 1 },
            new() { Id = 3, Name = "Orphan", ParentId = 99 }
        ];

        Assert.Equal(1, MenuBuilder.BuildWithForeach(menus));
        Assert.Equal(1, MenuBuilder.BuildWithLookup(menus));
    }

    /// <summary>Calls the benchmark methods once; the benchmark itself is not run.</summary>
    [Fact]
    public void Benchmark_Methods_Return_The_Same_Result()
    {
        var benchmark = new MenuBenchmark { RootCount = 10, ChildPerRoot = 5 };
        benchmark.Setup();

        Assert.Equal(50, benchmark.Foreach_Where());
        Assert.Equal(50, benchmark.ToLookup());
    }
}
