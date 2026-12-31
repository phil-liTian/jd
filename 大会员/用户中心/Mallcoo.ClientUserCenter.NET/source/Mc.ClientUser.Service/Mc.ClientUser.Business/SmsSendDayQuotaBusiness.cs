using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Repository;
using MongoDB.Repository;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 短信发码日额（仅 Mongo），与 SmsQuotaCache 短窗分离；本类禁止写 Redis。
    /// 决策要点：
    /// 1) 日额下沉 Mongo，减轻 Redis 长寿命 key；短窗/失败锁仍 Redis。
    /// 2) 业务日 = 本地自然日，0 点分割（Day=yyyyMMdd）；跨 0 点会换日额度（固有日切双份边缘，由短窗 win 补强）。
    /// 3) ExpireAt 只做 TTL 物理删除，不参与限额；窗口为业务日结束后「次日 02:00～06:00」hash 打散
    ///    （避开 0 点定时任务高峰；2～6 点访问与大任务最少）。
    /// 4) 索引不在代码内创建，上线前人工建 TTL（见部署清单）。
    /// </summary>
    public static class SmsSendDayQuotaBusiness
    {
        /// <summary>TTL 打散窗口长度：次日 02:00 起连续 4 小时（至 06:00）。</summary>
        private const int ExpireScatterSeconds = 4 * 3600;

        private static SmsSendDayQuotaRepo Repo => RepositoryContainer.Resolve<SmsSendDayQuotaRepo>();

        private static int Cfg(string key, int def)
        {
            var s = ConfigurationManager.AppSettings[key];
            return int.TryParse(s, out var v) && v > 0 ? v : def;
        }

        /// <summary>
        /// 日额占额。超限返回 false（对外文案由 SMSCodeEnum.VCodeSendDailyLimit 提供）。
        /// </summary>
        public static async Task<bool> TryAcquireAsync(long mallId, string mobile)
        {
            int dayMax = Cfg("SmsQuota:DayMax", 30);
            var now = DateTime.Now;
            int day = now.Year * 10000 + now.Month * 100 + now.Day;
            string id = $"{mallId}:{mobile}:{day}";
            var expireAt = CalculateExpireAt(now, mallId, mobile);

            var doc = await Repo.IncrAndGetAsync(id, mallId, mobile, day, expireAt, now).ConfigureAwait(false);
            if (doc == null)
            {
                return false;
            }

            if (doc.Count > dayMax)
            {
                await Repo.DecrAsync(id).ConfigureAwait(false);
                return false;
            }

            return true;
        }

        /// <summary>
        /// 业务日 D（now 所在自然日）的文档，在 D+1 的 02:00～06:00 内稳定打散删除。
        /// 例：10.1 白天占用 → 约 10.2 02:00～06:00 删；10.2 01:00 占用 → 约 10.3 02:00～06:00 删。
        /// </summary>
        public static DateTime CalculateExpireAt(DateTime now, long mallId, string mobile)
        {
            var nextDay2Am = now.Date.AddDays(1).AddHours(2);
            var offsetSec = StableOffsetSeconds(mallId, mobile ?? string.Empty, ExpireScatterSeconds);
            return nextDay2Am.AddSeconds(offsetSec);
        }

        private static int StableOffsetSeconds(long mallId, string mobile, int modulus)
        {
            if (modulus <= 0)
            {
                return 0;
            }

            // 稳定哈希：同 mall+mobile 偏移固定，避免 Random 导致 ExpireAt 漂移
            var bytes = Encoding.UTF8.GetBytes(mallId + ":" + mobile);
            var hash = SHA256.HashData(bytes);
            var value = (uint)(hash[0] | (hash[1] << 8) | (hash[2] << 16) | (hash[3] << 24));
            return (int)(value % (uint)modulus);
        }
    }
}
