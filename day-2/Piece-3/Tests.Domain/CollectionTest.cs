using System.Diagnostics;
using FluentAssertions;
using Tests.Domain.Domain.Collections;

namespace Tests.Domain;

public class CollectionTests
{
    [Fact]
    public void EmptyName_ShouldThrow()
    {
        var action = () => new Collection("", 1);

        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void NameLongerThan80Characters_ShouldThrow()
    {
        var action = () => new Collection(new string('A', 81), 1);

        //FluentAssertions working->If no exception is thrown → test fails
        //If a different exception type is thrown → test fails

        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Adding51stItem_ShouldThrow()
    {
        var collection = new Collection("Favorites", 1);
        for (int i = 1; i <= 50; i++) collection.AddItem(i);

        var action = () => collection.AddItem(51);

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AddingDuplicateQuoteId_ShouldThrow()
    {
        var collection = new Collection("Favorites", 1);
        collection.AddItem(1);

        var action = () => collection.AddItem(1);

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void RemovingNonExistentItem_ShouldThrow()
    {
        var collection = new Collection("Favorites", 1);

        var action = () => collection.RemoveItem(99);

        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AddingThenRemovingItem_ShouldLeaveZeroItems()
    {
        var collection = new Collection("Favorites", 1);
        collection.AddItem(1);

        collection.RemoveItem(1);

        collection.Items.Should().BeEmpty();
    }
    [Fact]
    public void DomainOperations_ShouldExecuteUnder50ms()
    {
        // Getting Started
        var warmup = new Collection("Getting_Started", 1);
        warmup.AddItem(1);
        warmup.RemoveItem(1); // ops to avoid initial startup time

        // Measure domain operations
        var stopwatch = Stopwatch.StartNew();

        var collection = new Collection("My Quotes", 1);

        for (int i = 1; i <= 50; i++)
            collection.AddItem(i);

        collection.RemoveItem(50);

        stopwatch.Stop();

        collection.Items.Should().HaveCount(49);

        var executionTime = stopwatch.Elapsed.TotalMilliseconds;

        Console.WriteLine(
            $"Domain execution time: {executionTime:F3} ms");

        executionTime.Should().BeLessThan(50);
    }
}