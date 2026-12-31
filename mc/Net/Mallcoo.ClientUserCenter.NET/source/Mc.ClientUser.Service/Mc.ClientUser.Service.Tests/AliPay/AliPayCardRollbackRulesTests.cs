using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.Entity;
using MongoDB.Bson.Serialization;
using Xunit;

namespace Mc.ClientUser.Service.Tests.AliPay;

public class AliPayCardRollbackRulesTests
{
    [Fact]
    public void ExplicitUnboundTargetIntentRemainsCandidateAndResidualWithoutForwardDetail()
    {
        var task = new AliPayCardUpgradeTask { ID = 8, TargetTemplateID = "project-31" };
        var card = new MallCardSNS { AliPayAppliedTemplateID = "old-30",
            AliPayMigrationTaskID = 0, AliPayRequiredTemplateID = "project-31", AliPayMigrationPending = true };
        Assert.True(AliPayCardRollbackRules.NeedsRollback(task, card, null));
        var residual = AliPayCardRollbackStore.ResidualFilter(7, 8, "project-31")
            .Render(BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry);
        Assert.Equal(new[] { 0L, 8L }, RoundIds(residual).OrderBy(x => x));

        static IEnumerable<long> RoundIds(MongoDB.Bson.BsonValue value)
        {
            if (value is MongoDB.Bson.BsonDocument document)
                foreach (var field in document)
                {
                    if (field.Name == "AliPayMigrationTaskID") yield return field.Value.ToInt64();
                    else foreach (var id in RoundIds(field.Value)) yield return id;
                }
            if (value is MongoDB.Bson.BsonArray array)
                foreach (var item in array)
                    foreach (var id in RoundIds(item)) yield return id;
        }
    }
    [Theory]
    [InlineData(21, 30, 3, 8, true)]
    [InlineData(22, 30, 3, 8, true)]
    [InlineData(90, 30, 3, 8, true)]
    [InlineData(40, 30, 3, 8, true)]
    [InlineData(41, 30, 3, 8, true)]
    [InlineData(20, 30, 3, 8, false)]
    [InlineData(30, 31, 3, 8, false)]
    [InlineData(22, 31, 3, 8, false)]
    [InlineData(22, 30, 5, 8, false)]
    [InlineData(22, 30, 3, 9, false)]
    [InlineData(42, 30, 3, 8, false)]
    public void AdmissionUsesActualVersionCurrentRoundAndSwitchStep(int status, int version, int step,
        long currentId, bool allowed)
    {
        var task = new AliPayCardUpgradeTask { ID = 8, MallID = 7, TaskModelVersion = 2, Status = status,
            CurrentStep = step, TargetTemplateID = "project-31" };
        var config = new AliPayCRMConfig { MallID = 7, CardVersion = version, UpgradeTaskID = currentId };
        var error = AliPayCardRollbackRules.Validate(task, config);
        Assert.Equal(allowed, error == null);
    }

    [Fact]
    public void PendingIntentAndUnconfirmedRemoteAttemptAreBothRollbackCandidates()
    {
        var task = new AliPayCardUpgradeTask { ID = 8, TargetTemplateID = "project-31" };
        var card = new MallCardSNS { AliPayAppliedTemplateID = "old-30" };
        Assert.False(AliPayCardRollbackRules.NeedsRollback(task, card, null));
        Assert.True(AliPayCardRollbackRules.NeedsRollback(task, card, new AliPayCardUpgradeDetail { AttemptCount = 1 }));
        card.AliPayMigrationTaskID = 8;
        card.AliPayRequiredTemplateID = "project-31";
        Assert.True(AliPayCardRollbackRules.NeedsRollback(task, card, null));
        card.AliPayMigrationTaskID = 9;
        Assert.False(AliPayCardRollbackRules.NeedsRollback(task, card, null));
        card.AliPayAppliedTemplateID = "project-31";
        Assert.True(AliPayCardRollbackRules.NeedsRollback(task, card, null));
    }

    [Fact]
    public void ResultsDoNotMutateForwardOutcomeOrReceiptsAndBusyDoesNotCountAttempt()
    {
        var serializer = BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeDetail>();
        var document = AliPayCardRollbackStore.ResultUpdate(1, "busy", "grade-30", DateTime.Now, false)
            .Render(serializer, BsonSerializer.SerializerRegistry).ToString();
        Assert.Contains("RollbackState", document);
        Assert.DoesNotContain("$inc", document);
        Assert.DoesNotContain("ProcessState", document);
        Assert.DoesNotContain("PendingStatistics", document);
        Assert.Contains("RollbackAttemptCount", AliPayCardRollbackStore.ResultUpdate(2, null, "grade-30", DateTime.Now, true)
            .Render(serializer, BsonSerializer.SerializerRegistry).ToString());
    }

    [Fact]
    public void RollbackWritesAreFencedToCurrentLeaseVersionAndStatus()
    {
        var now = DateTime.Now;
        var task = new AliPayCardUpgradeTask { ID = 8, DispatchLease = "holder", LeaseVersion = 3 };
        var matches = AliPayCardRollbackStore.LeaseFilter(task, now).Compile();
        var stored = new AliPayCardUpgradeTask { ID = 8, TaskModelVersion = 2, Status = 40,
            DispatchLease = "holder", LeaseVersion = 3, LeaseExpiresAt = now.AddMinutes(1) };
        Assert.True(matches(stored));
        stored.LeaseVersion = 4;
        Assert.False(matches(stored));
        stored.LeaseVersion = 3;
        stored.Status = 20;
        Assert.False(matches(stored));
        stored.Status = 42;
        Assert.True(matches(stored));
    }
}
