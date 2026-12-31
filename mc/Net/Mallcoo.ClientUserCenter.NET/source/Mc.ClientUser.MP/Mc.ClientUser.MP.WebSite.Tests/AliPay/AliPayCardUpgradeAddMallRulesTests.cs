using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.MP.Business.AliPay;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository.AliPay;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayCardUpgradeAddMallRulesTests
{
    [Fact]
    public void Validate_rejects_missing_config()
    {
        AliPayCardUpgradeAddMallRules.Validate(
            hasConfig: false, cardVersion: 30, upgradeStatus: 0, hasActiveTask: false)
            .ShouldBe("商场不存在支付宝会员卡配置");
    }

    [Fact]
    public void Validate_rejects_v31()
    {
        AliPayCardUpgradeAddMallRules.Validate(true, 31, 0, false)
            .ShouldBe("商场已是3.1版本");
    }

    [Fact]
    public void Validate_rejects_active_task()
    {
        AliPayCardUpgradeAddMallRules.Validate(true, 30, 20, true)
            .ShouldBe("商场存在进行中的升级任务");
    }

    [Theory]
    [InlineData(15)]
    [InlineData(23)]
    [InlineData(30)]
    public void Validate_rejects_illegal_status(int status)
    {
        AliPayCardUpgradeAddMallRules.Validate(true, 30, status, false)
            .ShouldNotBeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(90)]
    public void Validate_allows_none_or_canceled(int status)
    {
        AliPayCardUpgradeAddMallRules.Validate(true, 30, status, false).ShouldBeNull();
    }

    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    public void Validate_allows_reclaiming_config_when_task_was_deleted(int status)
    {
        AliPayCardUpgradeAddMallRules.Validate(true, 30, status, false).ShouldBeNull();
    }

    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    public async Task Deleted_linked_task_allows_reclaiming_its_config(int status)
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = status, UpgradeTaskID = 81, UpgradeLeaseVersion = 5 };
        var reads = new List<long>();

        var error = await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, id =>
        {
            reads.Add(id);
            return Task.FromResult<AliPayCardUpgradeTask>(null);
        });

        error.ShouldBeNull();
        reads.ShouldBe(new long[] { 81 });
        Matches(config.ToBsonDocument(), RenderClaim(config)).ShouldBeTrue();
    }

    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    public async Task Unassociated_claim_is_not_recovered_while_insert_may_be_running(int status)
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = status, UpgradeTaskID = 0 };
        var reads = 0;

        var error = await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ =>
        {
            reads++;
            return Task.FromResult<AliPayCardUpgradeTask>(null);
        });

        error.ShouldContain("占位");
        reads.ShouldBe(0);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(20)]
    [InlineData(30)]
    [InlineData(90)]
    public async Task Existing_linked_task_is_not_overwritten_even_with_inconsistent_status(int linkedStatus)
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = 20, UpgradeTaskID = 81 };
        var error = await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false,
            id => Task.FromResult(new AliPayCardUpgradeTask { ID = id, MallID = 10008, Status = linkedStatus }));

        error.ShouldContain("仍存在");
    }

    [Theory]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    [InlineData(90)]
    public async Task Canceled_round_can_be_readded_even_if_config_cancel_sync_failed(int configStatus)
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = configStatus, UpgradeTaskID = 81, UpgradeLeaseVersion = 5 };
        var canceled = new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2, Status = 90, IsActive = false };
        var reads = 0;

        var error = await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ =>
        {
            reads++;
            return Task.FromResult(canceled);
        });

        error.ShouldBeNull();
        reads.ShouldBe(1);
        canceled.Status.ShouldBe(90);
        canceled.IsActive.ShouldBeFalse();
        Matches(config.ToBsonDocument(), RenderClaim(config)).ShouldBeTrue();
        var newer = config.ToBsonDocument();
        newer["UpgradeTaskID"] = 82L;
        Matches(newer, RenderClaim(config)).ShouldBeFalse();
    }

    [Theory]
    [InlineData(20)]
    [InlineData(90)]
    public async Task Canceled_config_does_not_overwrite_another_round_or_an_unsafe_canceled_task(int configStatus)
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = configStatus, UpgradeTaskID = 81 };
        var unsafeTasks = new[]
        {
            new AliPayCardUpgradeTask { ID = 82, MallID = 10008, TaskModelVersion = 2, Status = 90 },
            new AliPayCardUpgradeTask { ID = 81, MallID = 10009, TaskModelVersion = 2, Status = 90 },
            new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 1, Status = 90 },
            new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2, Status = 90, IsActive = true },
            new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2, Status = 90, CurrentStep = 5 },
            new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2, Status = 30 },
            new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2, Status = 20, IsActive = true }
        };

        foreach (var linked in unsafeTasks)
            (await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult(linked)))
                .ShouldNotBeNull();
    }

    [Theory]
    [InlineData(20)]
    [InlineData(90)]
    public async Task Cancel_sync_with_live_lease_must_finish_before_readding(int configStatus)
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = configStatus, UpgradeTaskID = 81 };
        var canceled = new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2,
            Status = 90, DispatchLease = "cancel", LeaseExpiresAt = DateTime.Now.AddMinutes(10) };

        (await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult(canceled)))
            .ShouldNotBeNull();
    }

    [Fact]
    public async Task Canceled_round_with_a_lease_without_expiry_is_not_readded()
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = 90, UpgradeTaskID = 81 };
        var canceled = new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2,
            Status = 90, DispatchLease = "cancel", LeaseExpiresAt = null };

        (await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult(canceled)))
            .ShouldContain("正在同步");
    }

    [Fact]
    public async Task Canceled_round_with_expired_lease_can_be_readded()
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = 90, UpgradeTaskID = 81 };
        var canceled = new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2,
            Status = 90, DispatchLease = "cancel", LeaseExpiresAt = DateTime.Now.AddMinutes(-10) };

        (await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult(canceled)))
            .ShouldBeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(81)]
    public async Task Canceled_config_with_missing_old_round_can_be_readded(long linkedId)
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = 90, UpgradeTaskID = linkedId };

        (await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false, _ => Task.FromResult<AliPayCardUpgradeTask>(null)))
            .ShouldBeNull();
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(123L)]
    public async Task Adding_captures_current_count_without_freezing_the_source(long count)
    {
        var queried = new List<long>();
        var task = await AliPayCardUpgradeAddMallRules.CreateTaskAsync(10008, 9571, "operator", mallId =>
        {
            queried.Add(mallId);
            return Task.FromResult(count);
        });

        queried.ShouldBe(new long[] { 10008 });
        task.MallID.ShouldBe(10008);
        task.InitialTotalCount.ShouldBe(count);
        task.InitialTotalCountCaptured.ShouldBeTrue();
        task.Initialized.ShouldBeFalse();
        task.SourceBoundaryCaptured.ShouldBeFalse();
        task.SourceUpperID.ShouldBe(0);
        task.ScanCursor.ShouldBe(0);
        task.PushCursor.ShouldBe(0);
        task.GeneratedCount.ShouldBe(0);
        task.ProcessedCount.ShouldBe(0);
        task.ScanCompleted.ShouldBeFalse();
        task.TargetTemplateID.ShouldBeNull();
        task.ID.ShouldBe(0);
        task.TaskModelVersion.ShouldBe(2);
        task.IsActive.ShouldBeTrue();
        task.Status.ShouldBe(10);
        task.CurrentStep.ShouldBe(4);
        task.CreatorID.ShouldBe(9571);
        task.Creator.ShouldBe("operator");
    }

    [Fact]
    public async Task Adding_does_not_return_a_task_when_counting_fails()
    {
        var error = await Should.ThrowAsync<InvalidOperationException>(() =>
            AliPayCardUpgradeAddMallRules.CreateTaskAsync(10008, 9571, "operator", _ => throw new InvalidOperationException("count failed")));

        error.Message.ShouldBe("count failed");
    }

    [Theory]
    [InlineData(10008L, 6, 1, true)]
    [InlineData(10009L, 6, 1, false)]
    [InlineData(10008L, 1, 1, false)]
    [InlineData(10008L, 6, 0, false)]
    public void Current_count_filter_includes_only_the_malls_normal_alipay_cards(long mallId, int snsType, int status, bool matches)
    {
        var filter = AliPayCardUpgradeSourceRepo.BaseFilter(10008).Render(
            BsonSerializer.LookupSerializer<MallCardSNS>(), BsonSerializer.SerializerRegistry);
        var document = new BsonDocument { { "MallID", mallId }, { "SNSType", snsType }, { "Status", status } };

        Matches(document, filter).ShouldBe(matches);
    }

    [Fact]
    public void Legacy_task_without_count_marker_remains_uninitialized()
    {
        var document = new AliPayCardUpgradeTask { ID = 81, MallID = 10008, TaskModelVersion = 2 }.ToBsonDocument();
        document.Remove("InitialTotalCountCaptured");

        var task = BsonSerializer.Deserialize<AliPayCardUpgradeTask>(document);

        task.InitialTotalCountCaptured.ShouldBeFalse();
        task.Initialized.ShouldBeFalse();
    }

    [Fact]
    public async Task Captured_zero_count_survives_task_serialization()
    {
        var task = await AliPayCardUpgradeAddMallRules.CreateTaskAsync(10008, 9571, "operator", _ => Task.FromResult(0L));

        var stored = BsonSerializer.Deserialize<AliPayCardUpgradeTask>(task.ToBsonDocument());

        stored.InitialTotalCountCaptured.ShouldBeTrue();
        stored.InitialTotalCount.ShouldBe(0);
        stored.Initialized.ShouldBeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    [InlineData(20)]
    [InlineData(90)]
    public async Task Active_mall_task_prevents_reclaiming_and_skips_linked_lookup(int status)
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = status, UpgradeTaskID = 81 };
        var error = await AliPayCardUpgradeAddMallRules.ValidateAsync(config, true,
            _ => throw new InvalidOperationException("不应查询关联任务"));

        error.ShouldBe("商场存在进行中的升级任务");
    }

    [Fact]
    public async Task Missing_config_does_not_attempt_recovery()
    {
        (await AliPayCardUpgradeAddMallRules.ValidateAsync(null, false,
            _ => throw new InvalidOperationException("不应查询关联任务")))
            .ShouldBe("商场不存在支付宝会员卡配置");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Legacy_config_without_upgrade_fields_can_be_claimed(bool storedZeroVersion)
    {
        var document = new BsonDocument { { "_id", 7L }, { "MallID", 10008L } };
        if (storedZeroVersion) document["CardVersion"] = 0;
        var config = BsonSerializer.Deserialize<AliPayCRMConfig>(document);

        Matches(document, RenderClaim(config)).ShouldBeTrue();
    }

    [Theory]
    [InlineData("CardVersion")]
    [InlineData("UpgradeTaskID")]
    [InlineData("UpgradeStatus")]
    [InlineData("UpgradeLeaseVersion")]
    public void Legacy_config_with_one_missing_field_can_be_claimed(string field)
    {
        var document = new AliPayCRMConfig { ID = 7, MallID = 10008 }.ToBsonDocument();
        document.Remove(field);
        var config = BsonSerializer.Deserialize<AliPayCRMConfig>(document);

        Matches(document, RenderClaim(config)).ShouldBeTrue();
    }

    [Theory]
    [InlineData("UpgradeTaskID")]
    [InlineData("UpgradeStatus")]
    [InlineData("UpgradeLeaseVersion")]
    public void Deleted_nonzero_round_field_does_not_match_the_old_snapshot(string field)
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = 20, UpgradeTaskID = 81, UpgradeLeaseVersion = 5 };
        var document = config.ToBsonDocument();
        document.Remove(field);

        Matches(document, RenderClaim(config)).ShouldBeFalse();
    }

    [Theory]
    [InlineData("UpgradeTaskID", 81)]
    [InlineData("UpgradeStatus", 10)]
    [InlineData("UpgradeLeaseVersion", 5)]
    public void Nonzero_value_written_after_reading_a_missing_field_prevents_claim(string field, long next)
    {
        var document = new AliPayCRMConfig { ID = 7, MallID = 10008 }.ToBsonDocument();
        document.Remove(field);
        var config = BsonSerializer.Deserialize<AliPayCRMConfig>(document);
        document[field] = field == "UpgradeStatus" ? (BsonValue)(int)next : next;

        Matches(document, RenderClaim(config)).ShouldBeFalse();
    }

    [Fact]
    public async Task V31_config_is_not_recovered_even_if_linked_task_was_deleted()
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, CardVersion = 31, UpgradeStatus = 20, UpgradeTaskID = 81 };
        (await AliPayCardUpgradeAddMallRules.ValidateAsync(config, false,
            _ => throw new InvalidOperationException("不应查询关联任务")))
            .ShouldBe("商场已是3.1版本");
    }

    [Theory]
    [InlineData("_id", 8)]
    [InlineData("MallID", 10009)]
    [InlineData("CardVersion", 31)]
    [InlineData("UpgradeTaskID", 82)]
    [InlineData("UpgradeStatus", 21)]
    [InlineData("UpgradeLeaseVersion", 6)]
    public void Reclaim_rejects_changed_identity_version_round_status_or_fence(string field, long next)
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = 20, UpgradeTaskID = 81, UpgradeLeaseVersion = 5 };
        var filter = RenderClaim(config);
        var document = config.ToBsonDocument();
        document[field] = field == "CardVersion" || field == "UpgradeStatus"
            ? (BsonValue)(int)next : next;

        Matches(document, filter).ShouldBeFalse();
    }

    [Fact]
    public void Reclaim_cannot_match_after_another_request_has_claimed_the_config()
    {
        var config = new AliPayCRMConfig { ID = 7, MallID = 10008, UpgradeStatus = 20, UpgradeTaskID = 81, UpgradeLeaseVersion = 5 };
        var filter = RenderClaim(config);
        var document = config.ToBsonDocument();
        Matches(document, filter).ShouldBeTrue();
        document["UpgradeStatus"] = 10;
        document["UpgradeTaskID"] = 0L;
        document["UpgradeLeaseVersion"] = 0L;

        Matches(document, filter).ShouldBeFalse();
    }

    private static BsonDocument RenderClaim(AliPayCRMConfig config) =>
        AliPayCardUpgradeAddMallRules.ClaimFilter(config).Render(
            BsonSerializer.LookupSerializer<AliPayCRMConfig>(), BsonSerializer.SerializerRegistry);

    // 仅执行此处使用的 Mongo 查询运算，真实 Mongo 并发由环境验收覆盖。
    private static bool Matches(BsonDocument document, BsonDocument filter) => filter.All(term =>
    {
        if (term.Name == "$and") return term.Value.AsBsonArray.All(t => Matches(document, t.AsBsonDocument));
        if (term.Name == "$or") return term.Value.AsBsonArray.Any(t => Matches(document, t.AsBsonDocument));
        var exists = document.TryGetValue(term.Name, out var value);
        if (!term.Value.IsBsonDocument) return exists && value.Equals(term.Value);
        return term.Value.AsBsonDocument.All(op => op.Name switch
        {
            "$exists" => exists == op.Value.AsBoolean,
            "$in" => exists && op.Value.AsBsonArray.Any(t => t.Equals(value)),
            _ => throw new InvalidOperationException("Unsupported filter operator: " + op.Name)
        });
    });
}
