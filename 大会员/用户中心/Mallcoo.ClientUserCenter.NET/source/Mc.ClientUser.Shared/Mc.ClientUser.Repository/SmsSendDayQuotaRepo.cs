using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 短信发码日额仓储。
    /// 决策：沿用仓库 Filter/Update/FindOneAndUpdateAsync/InsertAsync 风格；
    /// 不在代码内建索引（TTL 由部署清单人工执行）。
    /// </summary>
    public class SmsSendDayQuotaRepo : ClientUserBaseRepository_Mongo<SmsSendDayQuota, string>
    {
        /// <summary>
        /// 日额 +1 并返回最新文档。先 Update，不存在再 Insert；并发首插撞唯一键则再 Update。
        /// </summary>
        public async Task<SmsSendDayQuota> IncrAndGetAsync(string id, long mallId, string mobile, int day, DateTime expireAt, DateTime now)
        {
            var touched = await FindOneAndUpdateAsync(
                x => x.ID == id,
                Update.Inc(x => x.Count, 1).Set(x => x.UpdateTime, now),
                writeConcern: WriteConcern.Acknowledged).ConfigureAwait(false);

            if (touched != null)
            {
                // 基类 FindOneAndUpdate 返回前/后文档不统一依赖，再读 Primary 取权威 Count
                return await GetAsync(x => x.ID == id, readPreference: ReadPreference.Primary).ConfigureAwait(false);
            }

            try
            {
                var created = new SmsSendDayQuota
                {
                    ID = id,
                    MallID = mallId,
                    Mobile = mobile,
                    Day = day,
                    Count = 1,
                    ExpireAt = expireAt,
                    UpdateTime = now
                };
                await InsertAsync(created, WriteConcern.Acknowledged).ConfigureAwait(false);
                return created;
            }
            catch (MongoWriteException ex) when (ex.WriteError != null && ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                await FindOneAndUpdateAsync(
                    x => x.ID == id,
                    Update.Inc(x => x.Count, 1).Set(x => x.UpdateTime, now),
                    writeConcern: WriteConcern.Acknowledged).ConfigureAwait(false);
                return await GetAsync(x => x.ID == id, readPreference: ReadPreference.Primary).ConfigureAwait(false);
            }
        }

        public Task DecrAsync(string id)
        {
            return FindOneAndUpdateAsync(
                x => x.ID == id,
                Update.Inc(x => x.Count, -1),
                writeConcern: WriteConcern.Acknowledged);
        }
    }
}
