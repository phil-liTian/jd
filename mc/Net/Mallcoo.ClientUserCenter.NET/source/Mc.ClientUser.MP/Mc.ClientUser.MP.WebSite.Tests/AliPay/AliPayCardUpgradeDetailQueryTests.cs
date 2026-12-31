using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.AliPay;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayCardUpgradeDetailQueryTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Empty_user_filter_means_all_users_in_this_task(string value)
    {
        AliPayCardUpgradeDetailQuery.TryParseUserId(value, out var userId).ShouldBeTrue();
        userId.ShouldBeNull();
        Render(false, userId, null).ShouldBe(new BsonDocument("TaskID", 7L));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("abc")]
    [InlineData("9223372036854775808")]
    public void Invalid_user_filter_is_rejected_instead_of_querying_everyone(string value)
    {
        AliPayCardUpgradeDetailQuery.TryParseUserId(value, out _).ShouldBeFalse();
    }

    [Fact]
    public void Large_user_id_remains_exact_and_is_scoped_to_the_task()
    {
        AliPayCardUpgradeDetailQuery.TryParseUserId(" 9007199254740993 ", out var userId).ShouldBeTrue();
        var filter = Render(true, userId, "failed");
        filter["TaskID"].AsInt64.ShouldBe(7);
        filter["UserID"].AsInt64.ShouldBe(9007199254740993L);
        filter["ProcessState"].AsInt32.ShouldBe((int)ProcessState.Fail);
        filter.Contains("Status").ShouldBeFalse();
    }

    [Theory]
    [InlineData("pending", 0)]
    [InlineData("processing", 1)]
    [InlineData("success", 2)]
    [InlineData("failed", 3)]
    public void Legacy_queries_use_status_instead_of_the_default_new_state(string status, int expected)
    {
        var filter = Render(false, null, status);
        filter["Status"].AsInt32.ShouldBe(expected);
        filter.Contains("ProcessState").ShouldBeFalse();
        var detail = new AliPayCardUpgradeDetail { Status = expected, ProcessState = ProcessState.NotProcess };
        AliPayCardUpgradeDetailQuery.StatusKey(detail, false).ShouldBe(status);
    }

    [Theory]
    [InlineData("pending", ProcessState.NotProcess)]
    [InlineData("processing", ProcessState.Processing)]
    [InlineData("success", ProcessState.Success)]
    [InlineData("failed", ProcessState.Fail)]
    public void Modern_queries_ignore_the_obsolete_legacy_status(string status, ProcessState expected)
    {
        var filter = Render(true, null, status);
        filter["ProcessState"].AsInt32.ShouldBe((int)expected);
        filter.Contains("Status").ShouldBeFalse();
        AliPayCardUpgradeDetailQuery.StatusKey(new AliPayCardUpgradeDetail
            { Status = 0, ProcessState = expected }, true).ShouldBe(status);
    }

    [Fact]
    public void Skipped_success_is_distinguished_from_an_actual_upgrade()
    {
        var skipped = Render(true, null, "skipped");
        skipped["ProcessState"].AsInt32.ShouldBe((int)ProcessState.Success);
        skipped["Outcome"].AsString.ShouldBe("Skipped");
        var excluded = Render(true, null, "success")["Outcome"]["$nin"].AsBsonArray;
        excluded.ShouldContain("Skipped");
        excluded.ShouldContain("RollbackOnly");
        AliPayCardUpgradeDetailQuery.StatusName(new AliPayCardUpgradeDetail
            { ProcessState = ProcessState.Success, Outcome = "Skipped" }, true).ShouldBe("跳过");
    }

    [Fact]
    public void Old_retry_outcome_does_not_override_the_current_process_state()
    {
        var detail = new AliPayCardUpgradeDetail { ProcessState = ProcessState.Processing, Outcome = "Retry" };
        AliPayCardUpgradeDetailQuery.StatusName(detail, true).ShouldBe("处理中");
        detail.ProcessState = ProcessState.NotProcess;
        AliPayCardUpgradeDetailQuery.StatusName(detail, true).ShouldBe("待重试");
    }

    [Fact]
    public void Unknown_status_and_invalid_task_are_rejected()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => AliPayCardUpgradeDetailQuery.CreateFilter(7, true, null, "bad"));
        Should.Throw<ArgumentOutOfRangeException>(() => AliPayCardUpgradeDetailQuery.CreateFilter(0, true, null, null));
    }

    private static BsonDocument Render(bool modern, long? userId, string status) =>
        AliPayCardUpgradeDetailQuery.CreateFilter(7, modern, userId, status).Render(
            BsonSerializer.SerializerRegistry.GetSerializer<AliPayCardUpgradeDetail>(), BsonSerializer.SerializerRegistry);
}
