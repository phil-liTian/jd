using System.Reflection;
using Mc.ClientUser.Repository.AliPay;
using MongoDB.Driver;
using Xunit;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayProjectTemplateEditStoreTests
{
    [Fact]
    public void ParentCasRejectsLostLeaseLockedTargetOrStateChangeAndAcceptsCompletedStepFive()
    {
        var now = DateTime.Now;
        var snapshot = new AliPayCardUpgradeTask { ID = 7, MallID = 100, TaskModelVersion = 2, Status = 12,
            IsActive = true, CurrentStep = 1, DispatchLease = "editing", LeaseVersion = 3, LeaseExpiresAt = now.AddMinutes(10) };
        var filter = Render(AliPayProjectTemplateEditStore.ParentFilter(snapshot, "editing", now));
        var stored = snapshot.ToBsonDocument();
        Assert.True(Matches(stored, filter));
        foreach (var mutation in new Action<BsonDocument>[]
        {
            d => d["DispatchLease"] = "checking", d => d["LeaseVersion"] = 4L,
            d => d["LeaseExpiresAt"] = new BsonDateTime(now), d => d["TargetTemplateID"] = "T31",
            d => d["Status"] = 20, d => d["CurrentStep"] = 5, d => d["IsActive"] = false,
            d => d["MallID"] = 200L
        })
        {
            var changed = stored.DeepClone().AsBsonDocument; mutation(changed);
            Assert.False(Matches(changed, filter));
        }
        snapshot.Status = 30; snapshot.IsActive = false; snapshot.CurrentStep = 5;
        snapshot.DispatchLease = null; snapshot.LeaseExpiresAt = null;
        filter = Render(AliPayProjectTemplateEditStore.ParentFilter(snapshot, null, now));
        stored = snapshot.ToBsonDocument();
        Assert.True(Matches(stored, filter));
        stored["DispatchLease"] = "compensating"; stored["LeaseExpiresAt"] = new BsonDateTime(now.AddMinutes(10));
        Assert.False(Matches(stored, filter));
    }

    [Fact]
    public void LegacyConfigSnapshotMatchesMissingUpgradeFieldsButRejectsNewerVersionStateOrTimestamp()
    {
        var stored = new AliPayCRMConfig { ID = 1, MallID = 100, CardVersion = 30 }.ToBsonDocument();
        foreach (var field in new[] { "CardVersion", "UpgradeStatus", "UpgradeTaskID", "UpgradeLeaseVersion" }) stored.Remove(field);
        var snapshot = BsonSerializer.Deserialize<AliPayCRMConfig>(stored);
        var filter = Render(AliPayProjectTemplateEditStore.ConfigFilter(snapshot));
        Assert.True(Matches(stored, filter));
        foreach (var mutation in new Action<BsonDocument>[]
        {
            d => d["CardVersion"] = 31, d => d["UpgradeStatus"] = 10,
            d => d["UpgradeTaskID"] = 7L, d => d["UpgradeLeaseVersion"] = 1L,
            d => d["UpdateTime"] = new BsonDateTime(snapshot.UpdateTime.AddMilliseconds(1))
        })
        {
            var changed = stored.DeepClone().AsBsonDocument; mutation(changed);
            Assert.False(Matches(changed, filter));
        }
    }

    private static BsonDocument Render<T>(FilterDefinition<T> filter) => filter.Render(
        BsonSerializer.SerializerRegistry.GetSerializer<T>(), BsonSerializer.SerializerRegistry);

    private static bool Matches(BsonDocument document, BsonDocument filter)
    {
        foreach (var element in filter)
        {
            if (element.Name == "$and" || element.Name == "$or")
            {
                var parts = element.Value.AsBsonArray.Select(x => Matches(document, x.AsBsonDocument));
                if (!(element.Name == "$and" ? parts.All(x => x) : parts.Any(x => x))) return false;
                continue;
            }
            var exists = document.TryGetValue(element.Name, out var actual);
            var expected = element.Value;
            bool Equal(BsonValue value) => value.IsBsonNull ? !exists || actual.IsBsonNull : exists && actual.CompareTo(value) == 0;
            if (!expected.IsBsonDocument) { if (!Equal(expected)) return false; continue; }
            foreach (var op in expected.AsBsonDocument)
            {
                var matches = op.Name switch
                {
                    "$exists" => exists == op.Value.AsBoolean,
                    "$ne" => !Equal(op.Value),
                    "$in" => op.Value.AsBsonArray.Any(Equal),
                    "$lte" => exists && actual.CompareTo(op.Value) <= 0,
                    "$gt" => exists && actual.CompareTo(op.Value) > 0,
                    _ => throw new NotSupportedException(op.Name)
                };
                if (!matches) return false;
            }
        }
        return true;
    }

    [Fact]
    public void ReplacementInvalidatesConfiguredPreparationButNeverSwitchesVersion()
    {
        var config = new AliPayCRMConfig { ID = 1, MallID = 100, CardVersion = 30, UpgradeStatus = 12, UpgradeTaskID = 7 };
        var task = new AliPayCardUpgradeTask { ID = 7, MallID = 100, LeaseVersion = 3 };
        var update = Render(AliPayProjectTemplateEditStore.ConfigUpdate(config, task, true, config.UpdateTime));
        Assert.Equal(11, update["$set"]["UpgradeStatus"].AsInt32);
        Assert.Equal(3, update["$set"]["UpgradeLeaseVersion"].AsInt64);
        Assert.False(update["$set"].AsBsonDocument.Contains("CardVersion"));
        Assert.NotEqual(new BsonDateTime(config.UpdateTime), update["$set"]["UpdateTime"]);
        update = Render(AliPayProjectTemplateEditStore.ConfigUpdate(config, task, false, DateTime.Now));
        Assert.False(update["$set"].AsBsonDocument.Contains("UpgradeStatus"));
        config.CardVersion = 31; config.UpgradeStatus = 30;
        update = Render(AliPayProjectTemplateEditStore.ConfigUpdate(config, task, true, DateTime.Now));
        Assert.Single(update["$set"].AsBsonDocument);
    }

    [Fact]
    public void ConfigCasUsesIdentityRawVersionStateTaskFenceAndTimestampWithLegacyDefaults()
    {
        var config = new AliPayCRMConfig { ID = 1, MallID = 100, CardVersion = 30 };
        var rendered = AliPayProjectTemplateEditStore.ConfigFilter(config).Render(
            BsonSerializer.SerializerRegistry.GetSerializer<AliPayCRMConfig>(), BsonSerializer.SerializerRegistry).ToJson();
        foreach (var field in new[] { "_id", "MallID", "CardVersion", "UpgradeStatus", "UpgradeTaskID", "UpgradeLeaseVersion", "UpdateTime" })
            Assert.Contains(field, rendered);
        Assert.Contains("$exists", rendered);
        config.CardVersion = 31;
        rendered = AliPayProjectTemplateEditStore.ConfigFilter(config).Render(
            BsonSerializer.SerializerRegistry.GetSerializer<AliPayCRMConfig>(), BsonSerializer.SerializerRegistry).ToJson();
        Assert.Contains("\"CardVersion\" : 31", rendered);
    }

    [Fact]
    public void ProjectDimensionIsMallAli31ZeroNotDeletedAndHasNoGlobalTemplateUniqueness()
    {
        var filter = AliPayProjectTemplateEditStore.ProjectFilter(100).Render(
            BsonSerializer.SerializerRegistry.GetSerializer<MemberCardConfigSNS>(), BsonSerializer.SerializerRegistry).AsBsonDocument;
        Assert.Equal(100, filter["MallID"].AsInt64);
        Assert.Equal(31, filter["CardVersion"].AsInt32);
        Assert.Equal(0, filter["MemberCardConfigID"].AsInt64);
        Assert.False(filter["IsDeleted"].AsBoolean);
        Assert.Equal((int)Mc.Mall.Enum.SNSType.AliPay, filter["SNSType"].AsInt32);
        Assert.False(filter.Contains("RefID"));
    }

    private static BsonDocument Render(UpdateDefinition<AliPayCRMConfig> update) => update.Render(
        BsonSerializer.SerializerRegistry.GetSerializer<AliPayCRMConfig>(), BsonSerializer.SerializerRegistry).AsBsonDocument;

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task AnyCasOrAuditFailureAbortsAllWrites(int failedStage)
    {
        var transaction = DispatchProxy.Create<IClientSessionHandle, AliPayCardUpgradeManualSkipStoreTests.TransactionProxy>();
        var proxy = (AliPayCardUpgradeManualSkipStoreTests.TransactionProxy)(object)transaction;
        var calls = 0;
        Task<bool> Write(IClientSessionHandle session, CancellationToken cancellation)
        {
            Assert.Same(transaction, session);
            return Task.FromResult(calls++ != failedStage);
        }
        Assert.False(await AliPayProjectTemplateEditStore.CommitAsync(transaction, Write, Write, Write, Write));
        Assert.Equal(failedStage + 1, calls);
        Assert.False(proxy.Committed);
    }

    [Fact]
    public async Task ParentConfigTemplateAndAuditShareSnapshotPrimaryMajoritySession()
    {
        var transaction = DispatchProxy.Create<IClientSessionHandle, AliPayCardUpgradeManualSkipStoreTests.TransactionProxy>();
        var proxy = (AliPayCardUpgradeManualSkipStoreTests.TransactionProxy)(object)transaction;
        var calls = 0;
        Task<bool> Write(IClientSessionHandle session, CancellationToken cancellation)
        {
            Assert.Same(transaction, session); calls++;
            return Task.FromResult(true);
        }
        Assert.True(await AliPayProjectTemplateEditStore.CommitAsync(transaction, Write, Write, Write, Write));
        Assert.Equal(4, calls);
        Assert.True(proxy.Committed);
        Assert.Equal(ReadConcern.Snapshot, proxy.Options.ReadConcern);
        Assert.Equal(ReadPreference.Primary, proxy.Options.ReadPreference);
        Assert.Equal(WriteConcern.WMajority, proxy.Options.WriteConcern);
    }

    [Fact]
    public async Task StorageErrorPropagatesWithoutFallingBackToNonTransactionalWrites()
    {
        var transaction = DispatchProxy.Create<IClientSessionHandle, AliPayCardUpgradeManualSkipStoreTests.TransactionProxy>();
        await Assert.ThrowsAsync<IOException>(() => AliPayProjectTemplateEditStore.CommitAsync(transaction,
            (_, _) => Task.FromResult(true), (_, _) => throw new IOException("database unavailable"),
            (_, _) => throw new Exception("must not write"), (_, _) => throw new Exception("must not log")));
    }
}
