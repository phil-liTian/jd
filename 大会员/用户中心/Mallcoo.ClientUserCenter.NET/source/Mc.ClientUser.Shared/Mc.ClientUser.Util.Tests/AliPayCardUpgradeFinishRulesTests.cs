using Mc.ClientUser.Util.AliPay;
using Shouldly;

namespace Mc.ClientUser.Util.Tests;

public class AliPayCardUpgradeFinishRulesTests
{
    [Theory]
    [InlineData(0, 3, true)]
    [InlineData(2, 3, true)]
    [InlineData(3, 3, false)]
    public void CanAutoRetry_uses_max_retry(int retryCount, int maxRetry, bool expected)
    {
        AliPayCardUpgradeFinishRules.CanAutoRetry(retryCount, maxRetry).ShouldBe(expected);
    }

    [Theory]
    [InlineData(true, 5, 0, 0, 30)]
    [InlineData(true, 5, 0, 2, 30)]
    [InlineData(true, 5, 0, 5, 30)]
    [InlineData(true, 5, 1, 0, null)]
    [InlineData(true, 5, 3, 2, null)]
    [InlineData(false, 5, 0, 0, null)]
    [InlineData(true, 0, 0, 0, 30)]
    [InlineData(true, 5, 0, 6, null)]
    [InlineData(true, 5, 2, 4, null)]
    [InlineData(true, 0, 0, 1, null)]
    [InlineData(true, -1, 0, 0, null)]
    [InlineData(true, 5, -1, 0, null)]
    [InlineData(true, 5, 0, -1, null)]
    public void ResolveTaskOutcome_uses_detail_state_not_parent_counter(
        bool detailGenerated, int totalCount, int inflightCount, int failedCount, int? expectedStatus)
    {
        AliPayCardUpgradeFinishRules
            .ResolveTaskOutcome(detailGenerated, totalCount, inflightCount, failedCount)
            .ShouldBe(expectedStatus);
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(0, 1, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 1, false)]
    [InlineData(2, 0, false)]
    [InlineData(3, 0, false)]
    public void CanLockDetail_only_pending_and_unlocked(int status, int lockState, bool expected)
    {
        AliPayCardUpgradeFinishRules.CanLockDetail(status, lockState).ShouldBe(expected);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(2, false)]
    [InlineData(3, false)]
    public void CanSucceedDetail_rejects_terminal_states(int status, bool expected)
    {
        AliPayCardUpgradeFinishRules.CanSucceedDetail(status).ShouldBe(expected);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(2, false)]
    [InlineData(3, false)]
    public void CanFailDetail_rejects_terminal_states(int status, bool expected)
    {
        AliPayCardUpgradeFinishRules.CanFailDetail(status).ShouldBe(expected);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(2, false)]
    [InlineData(3, false)]
    public void IsDetailExecutable_allows_only_pending_and_locked(int status, bool expected)
    {
        AliPayCardUpgradeFinishRules.IsDetailExecutable(status).ShouldBe(expected);
    }

    [Fact]
    public void ShouldSkipCardAsSuccess_when_local_card_missing()
    {
        AliPayCardUpgradeFinishRules.ShouldSkipCardAsSuccess(localCardExists: false).ShouldBeTrue();
        AliPayCardUpgradeFinishRules.ShouldSkipCardAsSuccess(localCardExists: true).ShouldBeFalse();
    }

    [Fact]
    public void SelectIdsToLock_locks_only_ids_absent_from_failed_set()
    {
        var locked = AliPayCardUpgradeFinishRules.SelectIdsToLock(
            new long[] { 1, 2, 3 }, succeededCount: 2, hasFailed: true, failedCount: 1, failedIds: new long[] { 2 });
        locked.ShouldBe(new long[] { 1, 3 });
    }

    [Fact]
    public void SelectIdsToLock_locks_all_when_batch_succeeds()
    {
        var locked = AliPayCardUpgradeFinishRules.SelectIdsToLock(
            new long[] { 1, 2 }, succeededCount: 2, hasFailed: false, failedCount: 0, failedIds: Array.Empty<long>());
        locked.ShouldBe(new long[] { 1, 2 });
    }

    [Theory]
    [InlineData(0, false, 0)]
    [InlineData(5, true, 0)]
    [InlineData(5, true, 2)]
    public void SelectIdsToLock_locks_nothing_when_success_cannot_be_proven(int succeededCount, bool hasFailed, int failedCount)
    {
        long[] failedIds = hasFailed && failedCount > 0 ? null : Array.Empty<long>();
        var locked = AliPayCardUpgradeFinishRules.SelectIdsToLock(
            new long[] { 1, 2 }, succeededCount, hasFailed, failedCount, failedIds);
        locked.ShouldBeEmpty();
    }
}
