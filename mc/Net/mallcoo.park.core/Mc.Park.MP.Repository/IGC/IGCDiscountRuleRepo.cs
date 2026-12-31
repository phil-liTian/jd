using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    /// <summary>
    /// IGC定制停车券优惠券与积分每日使用上限
    /// </summary>
    public class IGCDiscountRuleRepo : ParkBaseRepository_Mongo<IGCDiscountRule, long>
    {
        #region 根据商场ID与停车场ID查询
        /// <summary>
        /// 根据商场ID与停车场ID查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parkID">停车场ID</param>
        /// <returns></returns>
        public async Task<IGCDiscountRule> GetRule(long mallID,long parkID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.ParkID, parkID)
                );
            return await base.GetAsync(filter: filter);
        }
        #endregion

        #region 修改停车券积分每日使用上限数据
        /// <summary>
        /// 修改停车券积分每日使用上限数据
        /// </summary>
        /// <param name="id">编号</param>
        /// <param name="entity"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.IGCDiscountRule", IDFieldType = IDFieldType.Long)]
        public async Task<IGCDiscountRule> ModifyDiscountRule(long id, IGCDiscountRule entity)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.HolidayHourLimit, entity.HolidayHourLimit)
                               .Set(x => x.WorkDayHourLimit, entity.WorkDayHourLimit)
                               .Set(x => x.IsIntellegent, entity.IsIntellegent)
                               .Set(x => x.UpdatorID, entity.UpdatorID)
                               .Set(x => x.Updator, entity.Updator)
                               .Set(x => x.UpdateTime, entity.UpdateTime);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion
    }
}
