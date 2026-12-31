using Mc.Custom.Entity;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.Custom.Entity.LD;
using Mc.Custom.Enum.LD;
using Mc.Custom.Entity.XC;

namespace Mc.Custom.MP.Business.XC
{
    /// <summary>
    /// 关键字
    /// </summary>
    public class MarketingProductRelatedCouponBusiness
    {
        private static MarketingProductRelatedCouponRepository marketingProductRelatedCouponRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MarketingProductRelatedCouponRepository>(); }
        }

        public static async Task<Tuple<long, List<MarketingProductRelatedCoupon>>> GetRelatedCouponList(long mallId, string marketingProductID, string ruleNo,
            int pageIndex = 1, int pageSize = 10)
        {
            var filter = MarketingProductRelatedCouponRepository.Filter.Where(e =>!e.IsDel && e.MallID == mallId);
            if (!string.IsNullOrEmpty(marketingProductID))
            {
                filter = MarketingProductRelatedCouponRepository.Filter.And(filter, MarketingProductRelatedCouponRepository.Filter.Where(e => e.ProductID.Contains(marketingProductID)));
            }
            if (!string.IsNullOrEmpty(ruleNo))
            {
                filter = MarketingProductRelatedCouponRepository.Filter.And(filter, MarketingProductRelatedCouponRepository.Filter.Where(e => e.Coupon.RuleNo == ruleNo));
            }
            var count = await marketingProductRelatedCouponRepository.CountAsync(filter);
            var list = await marketingProductRelatedCouponRepository.GetListAsync(filter, sort: MarketingProductRelatedCouponRepository.Sort.Descending(e => e.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<MarketingProductRelatedCoupon>>(count, list);
        }

        public static async Task<MarketingProductRelatedCoupon> GetEntity(long id)
        {
            return await marketingProductRelatedCouponRepository.GetAsync(id);
        }


        public static async Task UpdateRelatedCouponStatus(MarketingProductRelatedCoupon entity)
        {
            await marketingProductRelatedCouponRepository.UpdateOneAsync(entity);
        }

        
    }
}