using Mallcoo.BzLog.AOP;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Bson;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class TimeLimitBonusProSettingRepo : DiscountBase_OPLog_Repository_Mongo<TimeLimitBonusProSetting, long>
    {
        // <summary>
        /// 更新，接入BzLog
        /// </summary>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.TimeLimitBonusProSetting")]
        public async Task UpdateAsync(long id, TimeLimitBonusProSetting entity, BsonDocument oldEntity)
        {
            await base.UpdateAsync(x => x.ID == id, entity, oldEntity);
        }

        // <summary>
        /// 插入，接入BzLog
        /// </summary>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.TimeLimitBonusProSetting")]
        public async Task InsertOneAsync(TimeLimitBonusProSetting entity)
        {
            await base.InsertAsync(entity);
        }
    }
}
