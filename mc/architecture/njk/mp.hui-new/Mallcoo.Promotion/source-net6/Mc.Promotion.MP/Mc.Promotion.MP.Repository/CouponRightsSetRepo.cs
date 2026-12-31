using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 券权益
    /// </summary>
    public class CouponRightsSetRepo : MallBase_OPLogRepo<CouponRightsSet, long>
    {
        /// <summary>
        /// 根据MallID获取券优惠配置信息
        /// </summary>
        /// <param name="MallID"></param>
        /// <returns></returns>
        public async Task<CouponRightsSet> GetModelByMallID(long MallID)
        {
            var filter = Filter.Where(t => t.MallID == MallID && t.Status == Status.Normal);
            CouponRightsSet result = new CouponRightsSet();
            try
            {
                result = await GetAsync(filter);
            }
            catch (Exception e)
            {

            }
            return result;
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> InsertModelAsync(CouponRightsSet entity)
        {
            await InsertAsync(entity);
            return entity.ID > 0;
        }

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> ModifyModelAsync(CouponRightsSet entity)
        {
            var filter = Filter.Eq(nameof(CouponRightsSet.MallID), entity.MallID);
            var update = Update.Set(nameof(CouponRightsSet.CouponLimitType), entity.CouponLimitType)
                               .Set(nameof(CouponRightsSet.CouponUseNumber), entity.CouponUseNumber)
                               .Set(nameof(CouponRightsSet.CouponUseNumberEverytime), entity.CouponUseNumberEverytime)
                               .Set(nameof(CouponRightsSet.IsIntellegent), entity.IsIntellegent)
                               .Set(nameof(CouponRightsSet.UpdateTime), entity.UpdateTime)
                               .Set(nameof(CouponRightsSet.UpdatorID), entity.UpdatorID)
                               .Set(nameof(CouponRightsSet.Updator), entity.Updator);

            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;
        }
    }
}
