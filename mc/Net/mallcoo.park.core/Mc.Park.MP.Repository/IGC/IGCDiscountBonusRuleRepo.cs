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
    /// IGC商场积分优惠规则
    /// </summary>
    public class IGCDiscountBonusRuleRepo : ParkBaseRepository_Mongo<IGCDiscountBonusRule, long>
    {
        #region 根据商场ID与停车场ID查询
        /// <summary>
        /// 根据商场ID与停车场ID查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parkID">停车场ID</param>
        /// <returns></returns>
        public async Task<IGCDiscountBonusRule> GetRule(long mallID, long parkID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.ParkID, parkID)
                );
            return await base.GetAsync(filter: filter);
        }
        #endregion

        #region 修改积分优惠配置数据
        /// <summary>
        /// 修改积分优惠配置数据
        /// </summary>
        /// <param name="id">编号</param>
        /// <param name="entity">商场积分规则</param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.IGCDiscountBonusRule", IDFieldType = IDFieldType.Long)]
        public async Task<IGCDiscountBonusRule> ModifyMallBonusRule(long id,IGCDiscountBonusRule entity)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.BonusRuleList, entity.BonusRuleList)
                               .Set(x => x.IsIntellegent, entity.IsIntellegent)
                               .Set(x => x.UpdatorID, entity.UpdatorID)
                               .Set(x => x.Updator, entity.Updator)
                               .Set(x => x.UpdateTime, entity.UpdateTime);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        #endregion
    }
}
