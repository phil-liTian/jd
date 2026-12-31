using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Taskz.Repository.Orders
{
    /// <summary>
    /// 退单表仓储
    /// </summary>
    public class OrderRefundRepository : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderRefund, string>
    {
        /// <summary>
        /// 根据ID获取对应数据
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<OrderRefund> GetByID(string id)
        {
            var filter = Filter.Where(x => x.ID == id && !x.Del);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 退款失败
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="refundFailReason">失败原因</param>
        /// <returns></returns>
        public async Task Fail(string id, string refundFailReason)
        {
            var filter = Filter.Where(x => x.ID == id && x.RefundState != RefundState.Success);
            var update = Update.Set(x => x.RefundState, RefundState.Fail).Set(x => x.RefundFailReason, refundFailReason)
                .Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 退款成功
        /// </summary>
        /// <param name="id">退单ID</param>
        /// <returns></returns>
        public async Task RefundSuccess(string id)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.RefundTime, DateTime.Now).Set(x => x.RefundState, RefundState.Success).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 记录支付中心相关信息
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="payRefundId"></param>
        /// <returns></returns>
        public async Task RefordPayCenterInfo(string iD, string payRefundId)
        {
            var filter = Filter.Where(x => x.ID == iD);
            var update = Update.Set(x => x.PayRefundId, payRefundId).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 获取指定一批用户的待审核退款单
        /// </summary>
        /// <param name="mallIDs">商场ID集合</param>
        /// <param name="userIDs">用户ID集合</param>
        /// <returns></returns>
        public async Task<List<OrderRefund>> GetWaitAuditByUsers(IEnumerable<long> mallIDs, IEnumerable<long> userIDs)
        {
            var filter = Filter.Where(x => mallIDs.Contains(x.MallID) && userIDs.Contains(x.UserID) && !x.Del && x.AuditState == AuditState.Waiting && x.RefundState == RefundState.Refunding);
            var projection = Projection.Include(x => x.ID).Include(x => x.OrderID).Include(x => x.MallID).Include(x => x.UserID)
                .Include(x => x.AuditState).Include(x => x.RefundState);
            var sort = Sort.Descending(x => x.CreateTime);

            return await GetListAsync(filter, projection, sort);
        }

        /// <summary>
        /// 自动驳回审核
        /// </summary>
        /// <param name="id">退单编号</param>
        /// <returns></returns>
        public async Task<OrderRefund> RejectAudit(string id)
        {
            var filter = Filter.Where(x => x.ID == id && x.AuditState == AuditState.Waiting && x.RefundState == RefundState.Refunding);
            var update = Update.Set(x => x.AuditState, AuditState.Reject).Set(x => x.AuditTime, DateTime.Now).Set(x => x.RejectReason, "自动驳回")
                .Set(x => x.RefundState, RefundState.Fail).Set(x => x.RefundFailReason, "审核自动驳回").Set(x => x.UpdateTime, DateTime.Now);

            return await FindOneAndUpdateAsync(filter, update);
        }
    }
}
