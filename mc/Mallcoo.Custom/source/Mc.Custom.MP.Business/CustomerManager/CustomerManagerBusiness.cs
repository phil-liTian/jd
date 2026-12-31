using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.Entity.ZDGC;
using Mc.Custom.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public static class CustomerManagerBusiness
    {

        private static MLong_CustomRepostory<CustomerManager> customerManagerRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomerManager>>();

        private static MLong_CustomRepostory<CustomerManagerForMemberCoupon> customerManagerForMemberCouponRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomerManagerForMemberCoupon>>();


        public async static Task<Tuple<List<CustomerManagerForMemberCoupon>, long>> GetListAsync(long mallId, string customerID, string mobile, string cardNo, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize)
        {
            var Filter = MLong_CustomRepostory<CustomerManagerForMemberCoupon>.Filter;
            var where = Filter.Where(o => o.MallID == mallId);
            if (mallId > 0)
            {
                where = Filter.And(where, Filter.Where(o => o.MallID == mallId));
            }
            if (!string.IsNullOrEmpty(customerID))
            {
                where = Filter.And(where, Filter.Where(o => o.CustomerID == customerID));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                where = Filter.And(where, Filter.Where(o => o.Mobile == mobile.Trim()));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                where = Filter.And(where, Filter.Where(o => o.CardNo == cardNo.Trim()));
            }
            if (startDate.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.OverdueTime >= startDate));
            }
            if (endDate.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.OverdueTime <= endDate));
            }
            return await customerManagerForMemberCouponRepository.TupleList(where, sort: MLong_CustomRepostory<CustomerManagerForMemberCoupon>.Sort.Descending(e => e.EnableTime), pageIndex: pageIndex, pageSize: pageSize);
        }

        public async static Task<List<CustomerManagerForMemberCoupon>> GetListAsync(long mallId, string customerID, string mobile, string cardNo, DateTime? startDate, DateTime? endDate)
        {
            var Filter = MLong_CustomRepostory<CustomerManagerForMemberCoupon>.Filter;
            var where = Filter.Where(o => o.MallID == mallId);
            if (mallId > 0)
            {
                where = Filter.And(where, Filter.Where(o => o.MallID == mallId));
            }
            if (!string.IsNullOrEmpty(customerID))
            {
                where = Filter.And(where, Filter.Where(o => o.CustomerID == customerID));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                where = Filter.And(where, Filter.Where(o => o.Mobile == mobile.Trim()));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                where = Filter.And(where, Filter.Where(o => o.CardNo == cardNo.Trim()));
            }
            if (startDate.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.OverdueTime >= startDate));
            }
            if (endDate.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.OverdueTime <= endDate));
            }
            return await customerManagerForMemberCouponRepository.GetListAsync(where, sort: MLong_CustomRepostory<CustomerManagerForMemberCoupon>.Sort.Descending(e => e.EnableTime));
        }


        public static async Task<List<CustomerManager>> GetCustomerList(long mallId)
        {
            return await customerManagerRepository.GetListAsync(MLong_CustomRepostory<CustomerManager>.Filter.Where(e => e.MallID == mallId), sort: MLong_CustomRepostory<CustomerManager>.Sort.Descending(e => e.CreateTime));
        }
    }
}
