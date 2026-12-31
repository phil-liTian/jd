using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.SCActivity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 电商电子券订单明细 仓储
    /// </summary>
    public class CouponOrderDetailRepository : ShoppingMallBaseRepository_Mongo<CouponOrderDetail, long>
    {

        public List<CouponOrderDetail> GetListByFilter(FilterDefinition<CouponOrderDetail> filter)
        {
            var project = Projection.Include(x => x.OrderID);
            return this.GetList(filter: filter, projection: project);
        }

        /// <summary>
        /// 数据查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="orderId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="verifyShopID"></param>
        /// <param name="verifyStartTime"></param>
        /// <param name="verifyEndTime"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<long, List<CouponOrderDetail>>> GetListAsync(long mallID, long shopID, long orderId, string vCode, DateTime startTime, DateTime endTime, long verifyShopID, DateTime? verifyStartTime, DateTime? verifyEndTime, int status, int pageIndex, int pageSize)
        {
            FilterDefinition<CouponOrderDetail> filter = Filter.Where(x => x.MallID == mallID && x.CreateTIme >= startTime && x.CreateTIme <= endTime && x.CoupoonCategory == 1);
            if (!string.IsNullOrWhiteSpace(vCode))
            {
                filter &= Filter.Where(x => x.VCode == vCode);
            }
            if (orderId > 0)
            {
                filter &= Filter.Where(x => x.OrderID == orderId);
            }
            if (shopID > 0)
            {
                filter &= Filter.Where(x => x.ShopID == shopID);
            }
            if (verifyShopID > 0)
            {
                filter &= Filter.Where(x => x.VerifyShopID == verifyShopID);
            }
            if (verifyStartTime.HasValue && verifyEndTime.HasValue)
            {
                filter &= Filter.Where(x => x.VerifyTime >= verifyStartTime.Value && x.VerifyTime <= verifyEndTime.Value);
            }
            if (status > 0)
            {
                CODetailStatus state = (CODetailStatus)status;
                filter &= Filter.Where(x => x.CODetailStatus == state);
            }
            long count = await CountAsync(filter);
            if (count == 0)
            {
                return new Tuple<long, List<CouponOrderDetail>>(0, new List<CouponOrderDetail>());
            }

            var sort = Sort.Descending(x => x.CreateTIme);

            var data = await GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);

            return new Tuple<long, List<CouponOrderDetail>>(count, data);
        }


    }
}
