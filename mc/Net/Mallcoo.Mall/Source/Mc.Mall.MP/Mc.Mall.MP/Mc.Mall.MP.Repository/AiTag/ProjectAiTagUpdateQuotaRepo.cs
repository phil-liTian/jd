using System;
using System.Configuration;
using System.Globalization;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository.AiTag
{
    /// <summary>按项目记录每天三个时间段各一次的标签更新机会，供单个和批量更新共用。</summary>
    public sealed class ProjectAiTagUpdateQuotaRepo
    {
        private readonly bool _enforceQuota;

        // 测试可临时关闭时段计次，但仍通过同一条记录防止项目重复更新。
        public ProjectAiTagUpdateQuotaRepo(bool enforceQuota = true)
        {
            _enforceQuota = enforceQuota;
        }

        // 一条记录对应一个商场（项目），而不是一个商户或操作人。
        // UsedMask 用三个二进制位记录当日已使用的时段：1=00:00-11:59，2=12:00-17:59，4=18:00-23:59。
        // RunningToken/RunningUntilUtc 是执行中的互斥锁；Version 用于并发占用时的条件更新。
        private sealed class QuotaDocument
        {
            [BsonId]
            public long MallID { get; set; }
            public int Day { get; set; }
            public int UsedMask { get; set; }
            public int Version { get; set; }
            public string RunningToken { get; set; }
            public DateTime RunningUntilUtc { get; set; }
        }

        private static readonly MongoClient Client = new MongoClient(
            ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall"].ConnectionString);
        private static readonly IMongoCollection<QuotaDocument> Collection = Client.GetDatabase("SP_Mall")
            .GetCollection<QuotaDocument>("ProjectAiTagUpdateQuota");

        public async Task<ProjectAiTagUpdateAvailability> GetAvailabilityAsync(long mallID)
        {
            // 只供页面控制按钮和展示提示；真正占用必须在提交更新时调用 TryAcquireAsync。
            var record = await Collection.Find(x => x.MallID == mallID).FirstOrDefaultAsync();
            return Evaluate(record, DateTime.Now, DateTime.UtcNow);
        }

        /// <summary>用项目 ID 唯一键和版本条件原子占用当前时间段，禁止同项目并发更新。</summary>
        public async Task<ProjectAiTagUpdateClaim> TryAcquireAsync(long mallID)
        {
            for (var attempt = 0; attempt < 20; attempt++)
            {
                var now = DateTime.Now;
                var utcNow = DateTime.UtcNow;
                var day = Day(now);
                var record = await Collection.Find(x => x.MallID == mallID).FirstOrDefaultAsync();
                var token = Guid.NewGuid().ToString("N");
                if (record == null)
                {
                    // 首次使用通过 MallID(_id) 的唯一性防止两个请求同时创建并占用名额。
                    // 插入发生重复键时重新读取，再按已有记录判断可用性。
                    try
                    {
                        await Collection.InsertOneAsync(new QuotaDocument
                        {
                            MallID = mallID, Day = day, UsedMask = _enforceQuota ? SlotBit(now) : 0, Version = 1,
                            RunningToken = token, RunningUntilUtc = utcNow.AddMinutes(30)
                        });
                        return new ProjectAiTagUpdateClaim { Token = token };
                    }
                    catch (MongoWriteException ex)
                    {
                        if (ex.WriteError == null || ex.WriteError.Category != ServerErrorCategory.DuplicateKey)
                            throw;
                        continue;
                    }
                }

                var availability = Evaluate(record, now, utcNow);
                if (!availability.CanUpdate)
                    return new ProjectAiTagUpdateClaim { Reason = availability.Reason };

                // 跨天按新的一天重新计算已用时段；版本条件确保单个和批量更新并发时只有一个占用成功。
                // 成功匹配后同时写入时段标记及 30 分钟运行锁，调用失败也不回退该时段标记。
                var mask = record.Day == day ? record.UsedMask : 0;
                var filter = Builders<QuotaDocument>.Filter.Eq(x => x.MallID, mallID)
                    & Builders<QuotaDocument>.Filter.Eq(x => x.Version, record.Version);
                var update = Builders<QuotaDocument>.Update.Set(x => x.Day, day)
                    .Set(x => x.UsedMask, _enforceQuota ? mask | SlotBit(now) : mask)
                    .Set(x => x.RunningToken, token)
                    .Set(x => x.RunningUntilUtc, utcNow.AddMinutes(30))
                    .Inc(x => x.Version, 1);
                var result = await Collection.UpdateOneAsync(filter, update);
                if (result.IsAcknowledged && result.MatchedCount == 1)
                    return new ProjectAiTagUpdateClaim { Token = token };
            }
            return new ProjectAiTagUpdateClaim { Reason = "AI标签正在更新中，请勿重复操作" };
        }

        /// <summary>结束时只释放本次运行锁；请求成功或失败均不退还时段机会。</summary>
        public async Task ReleaseAsync(long mallID, string token)
        {
            // 只释放本次请求持有的运行锁，不清除 UsedMask；后续请求须等下一个时段。
            var filter = Builders<QuotaDocument>.Filter.Eq(x => x.MallID, mallID)
                & Builders<QuotaDocument>.Filter.Eq(x => x.RunningToken, token);
            var update = Builders<QuotaDocument>.Update.Set(x => x.RunningToken, null)
                .Set(x => x.RunningUntilUtc, default(DateTime)).Inc(x => x.Version, 1);
            await Collection.UpdateOneAsync(filter, update);
        }

        private ProjectAiTagUpdateAvailability Evaluate(QuotaDocument record, DateTime now, DateTime utcNow)
        {
            var next = now.Hour < 12 ? now.Date.AddHours(12) :
                now.Hour < 18 ? now.Date.AddHours(18) : now.Date.AddDays(1);
            if (record != null && !string.IsNullOrEmpty(record.RunningToken) && record.RunningUntilUtc > utcNow)
                return new ProjectAiTagUpdateAvailability { Reason = "AI标签正在更新中，请勿重复操作", NextAvailableTime = next };
            if (_enforceQuota && record != null && record.Day == Day(now) && (record.UsedMask & SlotBit(now)) != 0)
                return new ProjectAiTagUpdateAvailability
                {
                    Reason = "当前时段的更新次数已使用，请于" + next.ToString("yyyy-MM-dd HH:mm") + "后再试",
                    NextAvailableTime = next
                };
            return new ProjectAiTagUpdateAvailability { CanUpdate = true, NextAvailableTime = next };
        }

        private static int Day(DateTime now)
        {
            return int.Parse(now.ToString("yyyyMMdd", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        }

        private static int SlotBit(DateTime now) { return now.Hour < 12 ? 1 : now.Hour < 18 ? 2 : 4; }
    }

    public sealed class ProjectAiTagUpdateAvailability
    {
        public bool CanUpdate { get; set; }
        public string Reason { get; set; }
        public DateTime NextAvailableTime { get; set; }
    }

    public sealed class ProjectAiTagUpdateClaim
    {
        public string Token { get; set; }
        public string Reason { get; set; }
        public bool Acquired { get { return !string.IsNullOrEmpty(Token); } }
    }
}
