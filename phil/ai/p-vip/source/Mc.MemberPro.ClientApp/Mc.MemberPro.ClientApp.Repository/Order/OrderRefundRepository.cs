using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 退单表仓储
    /// </summary>
    public class OrderRefundRepository : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderRefund, string>
    {
        /// <summary>
        /// 获取指定用户对应的最新一条退款单
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<OrderRefund> GetNewByUser(long mallID, long userID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.UserID == userID && !x.Del);
            var projection = Projection.Include(x => x.ID).Include(x => x.OrderID).Include(x => x.OrderNo)
                .Include(x => x.AuditState).Include(x => x.RefundState);
            var sort = Sort.Descending(x => x.CreateTime);

            return await GetAsync(filter, projection, sort);
        }
    }
}
