using Mc.ClientUser.Business;
using Xunit;

namespace Mc.ClientUser.Service.Tests.Sms
{
    public class SmsSendDayQuotaExpireAtTests
    {
        [Fact]
        public void CalculateExpireAt_IsNextDay_Between2And6Am_AndStable()
        {
            var now = new DateTime(2025, 10, 1, 15, 30, 0);
            var a = SmsSendDayQuotaBusiness.CalculateExpireAt(now, 12066, "13800138000");
            var b = SmsSendDayQuotaBusiness.CalculateExpireAt(now, 12066, "13800138000");

            Assert.Equal(a, b);
            Assert.Equal(new DateTime(2025, 10, 2), a.Date);
            Assert.True(a.Hour >= 2 && a.Hour < 6, $"ExpireAt={a:O}");
            Assert.True(a >= new DateTime(2025, 10, 2, 2, 0, 0));
            Assert.True(a < new DateTime(2025, 10, 2, 6, 0, 0));
        }

        [Fact]
        public void CalculateExpireAt_EarlyMorningSameCalendarDay_StillExpiresNextDayWindow()
        {
            // 10.2 01:00 仍属自然日 10.2，删除窗在 10.3 02:00～06:00
            var now = new DateTime(2025, 10, 2, 1, 0, 0);
            var expireAt = SmsSendDayQuotaBusiness.CalculateExpireAt(now, 12066, "13900139000");

            Assert.Equal(new DateTime(2025, 10, 3), expireAt.Date);
            Assert.True(expireAt >= new DateTime(2025, 10, 3, 2, 0, 0));
            Assert.True(expireAt < new DateTime(2025, 10, 3, 6, 0, 0));
        }

        [Fact]
        public void CalculateExpireAt_DifferentMobiles_SpreadInWindow()
        {
            var now = new DateTime(2025, 10, 1, 12, 0, 0);
            var set = new HashSet<DateTime>();
            for (var i = 0; i < 200; i++)
            {
                set.Add(SmsSendDayQuotaBusiness.CalculateExpireAt(now, 12066, "138" + i.ToString("D8")));
            }

            Assert.True(set.Count > 50, $"distinct ExpireAt={set.Count}");
            Assert.True(set.Min() >= new DateTime(2025, 10, 2, 2, 0, 0));
            Assert.True(set.Max() < new DateTime(2025, 10, 2, 6, 0, 0));
        }
    }
}
