using System;
using Mc.ClientUser.Entity;
using Xunit;

namespace Mc.ClientUser.Util.Tests;

public class MemberReimplementationRulesTests
{
    [Fact]
    public void All_three_operations_require_exact_project_confirmation_reason_and_acknowledgement()
    {
        foreach (var operation in new[]
                 {
                     MemberReimplementationOperation.WechatConfig, MemberReimplementationOperation.WechatUsers,
                     MemberReimplementationOperation.Alipay
                 })
        {
            var task = new MemberReimplementationTask { MallID = 10435, MallName = "测试项目", Operation = operation };
            var confirmation = MemberReimplementationRules.Confirmation(task);
            Assert.Null(MemberReimplementationRules.ValidateConfirmation(task, 9, confirmation, "重新实施", true));
            Assert.NotNull(MemberReimplementationRules.ValidateConfirmation(task, 9, "10435", "重新实施", true));
            Assert.NotNull(MemberReimplementationRules.ValidateConfirmation(task, 9, confirmation, " ", true));
            Assert.NotNull(MemberReimplementationRules.ValidateConfirmation(task, 9, confirmation, new string('a', 501),
                true));
            Assert.NotNull(MemberReimplementationRules.ValidateConfirmation(task, 9, confirmation, "重新实施", false));
            Assert.NotNull(MemberReimplementationRules.ValidateConfirmation(task, 0, confirmation, "重新实施", true));
        }

        Assert.False(MemberReimplementationRules.IsValid((MemberReimplementationOperation)0));
        Assert.False(MemberReimplementationRules.IsValid((MemberReimplementationOperation)4));
    }

    [Fact]
    public void Confirmation_accepts_half_width_parentheses_and_surrounding_whitespace()
    {
        var task = new MemberReimplementationTask { MallID = 10008, MallName = "猫酷测试商场", Operation = MemberReimplementationOperation.WechatConfig };
        Assert.Null(MemberReimplementationRules.ValidateConfirmation(task, 9, "猫酷测试商场(10008)", "重新实施", true));
        Assert.Null(MemberReimplementationRules.ValidateConfirmation(task, 9, " 猫酷测试商场（10008） ", "重新实施", true));
        Assert.Null(MemberReimplementationRules.ValidateConfirmation(task, 9, "猫酷测试商场 ( 10008 )", "重新实施", true));
        Assert.NotNull(MemberReimplementationRules.ValidateConfirmation(task, 9, "猫酷测试商场(10009)", "重新实施", true));
        Assert.NotNull(MemberReimplementationRules.ValidateConfirmation(task, 9, "其他商场(10008)", "重新实施", true));
    }

    [Fact]
    public void Preview_expires_after_thirty_minutes_and_rejects_future_times()
    {
        var now = new DateTime(2026, 11, 9, 12, 0, 0, DateTimeKind.Utc);
        Assert.Equal(30, MemberReimplementationRules.PreviewValidMinutes);
        Assert.False(MemberReimplementationRules.IsPreviewExpired(now.AddMinutes(-29), now));
        Assert.False(MemberReimplementationRules.IsPreviewExpired(now.AddMinutes(-30), now));
        Assert.True(MemberReimplementationRules.IsPreviewExpired(now.AddMinutes(-31), now));
        Assert.True(MemberReimplementationRules.IsPreviewExpired(now.AddMinutes(1), now));
    }
}
