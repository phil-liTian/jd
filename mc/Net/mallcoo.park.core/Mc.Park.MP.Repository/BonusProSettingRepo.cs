using Mallcoo.BzLog.AOP;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class BonusProSettingRepo : DiscountBaseRepository_Mongo<BonusProSetting, long>
    {
        // <summary>
        /// 更新，接入BzLog
        /// </summary>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.BonusProSetting")]
        public async Task UpdateAsync(long id, BonusProSetting entity, bool isUpset = false)
        {
            await base.FindOneAndUpdateAsync(x => x.ID == id, entity);
        }

        // <summary>
        /// 插入，接入BzLog
        /// </summary>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.BonusProSetting")]
        public async Task InsertAsync(BonusProSetting entity)
        {
            await base.InsertAsync(entity);
        }
    }
}
