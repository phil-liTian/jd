using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Repository.AliPay;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayCardRollbackStoreFilterTests
{
    private static readonly DateTime Now = new(2026, 11, 2, 16, 0, 0, DateTimeKind.Utc);

    private static AliPayCardUpgradeTask Task() => new()
    {
        ID = 8, TaskModelVersion = 2, MallID = 10276, Status = 40,
        DispatchLease = "holder", LeaseVersion = 3, LeaseExpiresAt = Now.AddMinutes(1)
    };

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FirstPageCanReserveAnOldTaskWithoutRollbackFields(bool explicitNullBatch)
    {
        var task = Task();
        var stored = task.ToBsonDocument();
        stored.Remove("RollbackCursor");
        stored.Remove("RollbackSourceBatch");
        if (explicitNullBatch) stored["RollbackSourceBatch"] = BsonNull.Value;
        Assert.True(Matches(stored, Render(AliPayCardRollbackStore.ReservePageFilter(task, Now))));
        var read = BsonSerializer.Deserialize<AliPayCardUpgradeTask>(stored);
        Assert.Equal(0, read.RollbackCursor);
    }

    [Fact]
    public void ReservingPageCannotOverwriteAnExistingReservationOrUseAStaleLease()
    {
        var task = Task();
        var filter = Render(AliPayCardRollbackStore.ReservePageFilter(task, Now));
        var stored = task.ToBsonDocument();
        Assert.True(Matches(stored, filter));
        stored["RollbackSourceBatch"] = new BsonArray { new BsonDocument("_id", 9L) };
        Assert.False(Matches(stored, filter));
        stored["RollbackSourceBatch"] = new BsonArray();
        stored["RollbackCursor"] = 9L;
        Assert.False(Matches(stored, filter));
        stored["RollbackCursor"] = 0L;
        stored["LeaseVersion"] = 4L;
        Assert.False(Matches(stored, filter));
        stored["LeaseVersion"] = 3L;
        stored["DispatchLease"] = "another-holder";
        Assert.False(Matches(stored, filter));
        stored["DispatchLease"] = "holder";
        stored["LeaseExpiresAt"] = new BsonDateTime(Now);
        Assert.False(Matches(stored, filter));
    }

    [Fact]
    public void NonzeroCursorDoesNotMatchAnAbsentStoredCursor()
    {
        var task = Task();
        task.RollbackCursor = 9;
        var stored = task.ToBsonDocument();
        stored.Remove("RollbackCursor");
        Assert.False(Matches(stored, Render(AliPayCardRollbackStore.ReservePageFilter(task, Now))));
    }

    [Fact]
    public void OldUpgradeDetailWithoutRollbackStateCanBePrepared()
    {
        var stored = new BsonDocument { { "_id", 11L }, { "TaskID", 8L }, { "AttemptCount", 3L } };
        var detail = BsonSerializer.Deserialize<AliPayCardUpgradeDetail>(stored);
        Assert.True(Matches(stored, Render(AliPayCardRollbackStore.PrepareDetailFilter(detail))));
        stored["RollbackState"] = 2;
        Assert.False(Matches(stored, Render(AliPayCardRollbackStore.PrepareDetailFilter(detail))));
    }

    [Fact]
    public void PreparedOldDetailWithoutRollbackLeaseCanBeClaimedButNewerLeaseCannot()
    {
        var task = Task();
        var stored = new BsonDocument { { "_id", 11L }, { "TaskID", 8L }, { "RollbackState", 1 } };
        var detail = BsonSerializer.Deserialize<AliPayCardUpgradeDetail>(stored);
        var filter = Render(AliPayCardRollbackStore.ClaimDetailFilter(task, detail));
        Assert.True(Matches(stored, filter));
        stored["RollbackLeaseVersion"] = 4L;
        Assert.False(Matches(stored, filter));
        stored["RollbackLeaseVersion"] = 3L;
        Assert.True(Matches(stored, filter));
        stored["TaskID"] = 9L;
        Assert.False(Matches(stored, filter));
    }

    [Fact]
    public void ResultForClaimedOldDetailCanConfirmMissingZeroAttemptCount()
    {
        var task = Task();
        var stored = new BsonDocument { { "_id", 11L }, { "TaskID", 8L },
            { "RollbackState", 1 }, { "RollbackLeaseVersion", 3L } };
        var detail = BsonSerializer.Deserialize<AliPayCardUpgradeDetail>(stored);
        var filter = Render(AliPayCardRollbackStore.SaveResultFilter(task, detail));
        Assert.True(Matches(stored, filter));
        stored["RollbackAttemptCount"] = 1L;
        Assert.False(Matches(stored, filter));
        stored["RollbackAttemptCount"] = 0L;
        stored["RollbackLeaseVersion"] = 2L;
        Assert.False(Matches(stored, filter));
    }

    private static BsonDocument Render<T>(FilterDefinition<T> filter)
        => filter.Render(BsonSerializer.SerializerRegistry.GetSerializer<T>(), BsonSerializer.SerializerRegistry);

    // Evaluates only the rendered predicates used here; this is not a MongoDB server test.
    private static bool Matches(BsonDocument document, BsonDocument filter)
    {
        foreach (var element in filter)
        {
            if (element.Name == "$and")
            {
                if (!element.Value.AsBsonArray.All(f => Matches(document, f.AsBsonDocument))) return false;
                continue;
            }
            if (element.Name == "$or")
            {
                if (!element.Value.AsBsonArray.Any(f => Matches(document, f.AsBsonDocument))) return false;
                continue;
            }
            var exists = document.TryGetValue(element.Name, out var actual);
            var expected = element.Value;
            if (!expected.IsBsonDocument)
            {
                if (expected.IsBsonNull ? exists && !actual.IsBsonNull : !exists || Compare(actual, expected) != 0)
                    return false;
                continue;
            }
            foreach (var op in expected.AsBsonDocument)
            {
                var matches = op.Name switch
                {
                    "$exists" => exists == op.Value.AsBoolean,
                    "$size" => exists && actual.IsBsonArray && actual.AsBsonArray.Count == op.Value.ToInt32(),
                    "$lte" => exists && Compare(actual, op.Value) <= 0,
                    "$gt" => exists && Compare(actual, op.Value) > 0,
                    _ => throw new NotSupportedException(op.Name)
                };
                if (!matches) return false;
            }
        }
        return true;
    }

    private static int Compare(BsonValue left, BsonValue right)
        => left.IsNumeric && right.IsNumeric ? left.ToDecimal().CompareTo(right.ToDecimal()) : left.CompareTo(right);
}
