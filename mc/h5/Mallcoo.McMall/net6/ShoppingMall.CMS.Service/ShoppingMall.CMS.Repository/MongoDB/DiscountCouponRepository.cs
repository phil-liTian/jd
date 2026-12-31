using MongoDB.Driver;
using ShoppingMall.Entity.Coupon;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class PromotionCouponRepository : ShoppingMallBaseLogRepository_Mongo<DiscountCoupon, long>
    {

        /// <summary>
        /// 获取优惠列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="couponName"></param>
        /// <param name="couponCode"></param>
        /// <param name="couponType"></param>
        /// <param name="couponStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        public Tuple<List<DiscountCoupon>, long> GetList(long mallID, string couponName, string couponCode, bool? isFold = null, CouponType? couponType = null, DiscountCouponStatus? couponStatus = null, int pageIndex = 1, int pagesize = 20)
        {
            List<FilterDefinition<DiscountCoupon>> filterList = new List<FilterDefinition<DiscountCoupon>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Ne(x => x.DiscountCouponStatus, DiscountCouponStatus.deleted));
            if (isFold.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.IsFold, isFold.Value));
            }
            if (!string.IsNullOrEmpty(couponName))
            {
                couponName = couponName.Trim();
                filterList.Add(Filter.Where(x => x.CouponName.Contains(couponName)));
            }
            if (!string.IsNullOrEmpty(couponCode))
            {
                couponCode = couponCode.Trim();
                filterList.Add(Filter.Where(x => x.CouponCode.Contains(couponCode)));
            }
            if (couponType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CouponType, couponType.Value));
            }
            if (couponStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.DiscountCouponStatus, couponStatus.Value));
            }
            var filter = Filter.And(filterList);
            // GetAsync(filter: filter);
            var sort1 = PromotionCouponRepository.Sort.Descending(r => r.UpdateTime);
            var data = base.GetPageList(filter: filter, pageIndex: pageIndex, pageSize: pagesize, sort: sort1);
            var count = base.Count(filter);
            return new Tuple<List<DiscountCoupon>, long>(data, count);
        }

        /// <summary>
        /// 根据id集合说券规则信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<DiscountCoupon> GetListByIds(long mallID, List<long> ids)
        {
            return base.GetList(o => o.MallID == mallID && ids.Contains(o.ID) && o.DiscountCouponStatus != DiscountCouponStatus.deleted);
        }

        /// <summary>
        /// 根据id集合说券规则信息,包含删除的
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<DiscountCoupon> GetListAllByIds(long mallID, List<long> ids)
        {
            return base.GetList(o => o.MallID == mallID && ids.Contains(o.ID));
        }
    }
}
