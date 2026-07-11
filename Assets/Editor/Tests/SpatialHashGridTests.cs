using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SpatialHashGridTests
{
    private class StubClient : ISpatialHashGridClient
    {
        public Vector2 Position { get; set; }
        public Vector2 Size { get; set; } = Vector2.one;
        public Dictionary<int, int> ListIndexByCellIndex { get; set; }
        public int QueryID { get; set; } = -1;
    }

    private static SpatialHashGrid CreateGrid()
    {
        var bounds = new[] { new Vector2(-10, -10), new Vector2(10, 10) };
        return new SpatialHashGrid(bounds, new Vector2Int(8, 8));
    }

    [Test]
    public void InsertedClient_FoundNearItsPosition()
    {
        var grid = CreateGrid();
        var client = new StubClient { Position = new Vector2(1, 1) };
        grid.InsertClient(client);

        var found = grid.FindNearby(new Vector2(1, 1), new Vector2(2, 2));
        Assert.That(found, Does.Contain(client));
    }

    [Test]
    public void RemovedClient_NoLongerFound()
    {
        var grid = CreateGrid();
        var client = new StubClient { Position = new Vector2(0, 0) };
        grid.InsertClient(client);
        grid.RemoveClient(client);

        var found = grid.FindNearby(new Vector2(0, 0), new Vector2(4, 4));
        Assert.That(found, Has.No.Member(client));
    }

    [Test]
    public void FindClosestInRadius_ReturnsNearestClient()
    {
        var grid = CreateGrid();
        var near = new StubClient { Position = new Vector2(1, 0) };
        var far = new StubClient { Position = new Vector2(4, 0) };
        grid.InsertClient(near);
        grid.InsertClient(far);

        var closest = grid.FindClosestInRadius(Vector2.zero, 8f);
        Assert.That(closest, Is.SameAs(near));
    }

    [Test]
    public void FindNearbyInRadius_ExcludesClientsOutsideRadius()
    {
        var grid = CreateGrid();
        var inside = new StubClient { Position = new Vector2(1, 1) };
        var outside = new StubClient { Position = new Vector2(8, 8) };
        grid.InsertClient(inside);
        grid.InsertClient(outside);

        var found = grid.FindNearbyInRadius(Vector2.zero, 3f);
        Assert.That(found, Does.Contain(inside));
        Assert.That(found, Has.No.Member(outside));
    }

    [Test]
    public void UpdatedClient_FoundAtNewPosition()
    {
        var grid = CreateGrid();
        var client = new StubClient { Position = new Vector2(-8, -8) };
        grid.InsertClient(client);

        client.Position = new Vector2(8, 8);
        grid.UpdateClient(client);

        var foundAtNew = grid.FindNearby(new Vector2(8, 8), new Vector2(2, 2));
        Assert.That(foundAtNew, Does.Contain(client));
    }
}
