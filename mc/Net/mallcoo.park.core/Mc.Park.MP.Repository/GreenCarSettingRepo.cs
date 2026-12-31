using Mallcoo.BzLog.AOP;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class GreenCarSettingRepo : DiscountBaseRepository_Mongo<GreenCarSetting, long>
    {
        // <summary>
        /// 更新，接入BzLog
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        /// <param name="isUpset"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.GreenCarSetting")]
        public async Task UpdateAsync(long id, GreenCarSetting entity, bool isUpset = false)
        {
            await base.FindOneAndUpdateAsync(x => x.ID == id, entity);
        }

        // <summary>
        /// 插入，接入BzLog
        /// </summary>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.GreenCarSetting")]
        public async Task InsertAsync(GreenCarSetting entity)
        {
            await base.InsertAsync(entity);
        }
    }
}
