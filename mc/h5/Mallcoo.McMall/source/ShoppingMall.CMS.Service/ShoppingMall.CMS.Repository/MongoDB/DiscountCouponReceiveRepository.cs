using MongoDB.Driver;
using ShoppingMall.Entity.Coupon;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class DiscountCouponReceiveRepository : ShoppingMallBaseLogRepository_Mongo<DiscountCouponReceive, long>
    {


        /// <summary>
        /// 获取优惠投放配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="couponIds"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        public Tuple<List<DiscountCouponReceive>, long> GetList(long mallID, List<long> couponIds=null, int pageIndex = 1, int pagesize = 20)
        {
            List<FilterDefinition<DiscountCouponReceive>> filterList = new List<FilterDefinition<DiscountCouponReceive>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Ne(x => x.ReceiveStatus,Enum.DiscountCouponReceiveStatus.deleted));
            if (couponIds != null && couponIds.Count > 0) {
                filterList.Add(Filter.In(x => x.CouponID, couponIds));
            }
           
            var filter = Filter.And(filterList);
      
            var sort1 = DiscountCouponReceiveRepository.Sort.Descending(r => r.UpdateTime);
            var data = base.GetPageList(filter: filter, pageIndex: pageIndex, pageSize: pagesize, sort: sort1);
            var count = base.Count(filter);
            return new Tuple<List<DiscountCouponReceive>, long>(data, count);
        }
    }
}
