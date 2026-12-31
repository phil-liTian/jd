using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons.Comboine;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon.CouponComboine
{
    /// <summary>
    /// 券组合配置
    /// </summary>
    public class CouponComboineConfigRepo : MLong_CustomRepostory<CouponComboineConfig>
    {
        /// <summary>
        /// 获取有效且可能适用的规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="cvrNos"></param>
        /// <returns></returns>
        public async Task<List<CouponComboineConfig>> GetConfigsByConsume(long mallId, long shopId, IEnumerable<string> cvrNos)
        {
            var filter = Filter.And(
                Filter.Eq(o => o.MallID, mallId),
                Filter.Eq(o => o.IsDel, false),
                Filter.Eq(o => o.Status, Enum.Coupons.CouponComboine.Status.Effective)
                //Filter.ElemMatch(o => o.ShopIds, new FilterDefinitionBuilder<long>().Eq(o => o, shopId))
                //Filter.ElemMatch(o => o.CouponRuleList, new FilterDefinitionBuilder<CouponComboineConfigCVRItemModel>().In(o => o.CVRNo, cvrNos.ToList()))
                );
            var entitys = await GetListAsync(filter);
            if (entitys != null && entitys.Count > 0)
            {
                var list = entitys.Where(o => o.ShopIds.Contains(shopId));
                var res = new List<CouponComboineConfig>();
                foreach (var item in list)
                {
                    foreach (var cvrNo in cvrNos)
                    {
                        if (item.CouponRuleList.Exists(o => o.CVRNo == cvrNo) == false)
                        {
                            return new List<CouponComboineConfig>();
                        }
                    }
                    res.Add(item);
                }
                return res;
            }
            return new List<CouponComboineConfig>();
        }

        /// <summary>
        /// 获取券组合配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="configId"></param>
        /// <returns></returns>
        public async Task<CouponComboineConfig> GetConfigById(long mallId, long configId)
        {
            var filter = Filter.And(Filter.Eq(o => o.MallID, mallId), Filter.Eq(o => o.ID, configId));
            return await GetAsync(filter);
        }
    }
}
