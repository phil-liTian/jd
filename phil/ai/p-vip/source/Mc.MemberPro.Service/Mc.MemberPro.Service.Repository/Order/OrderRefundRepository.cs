using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 退单表仓储
    /// </summary>
    public class OrderRefundRepository : MemberPro_ExtBaseRepositoryAsync_Mongo<OrderRefund, string>
    {
        /// <summary>
        /// 获取退款回调对应的退单
        /// </summary>
        /// <param name="refundNo">退单编号</param>
        /// <returns></returns>
        public async Task<OrderRefund> GetByRefundNotify(string refundNo)
        {
            //注：当退款失败转为手动退款时，支付中心会有新的退款单号，所以不适合加PayRefundId做强校验
            //var filter = Filter.Where(x => x.ID == refundNo && x.PayRefundId == payRefundId && !x.Del);

            var filter = Filter.Where(x => x.ID == refundNo && !x.Del);
            return await GetAsync(filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 退款成功
        /// </summary>
        /// <param name="id">退单ID</param>
        /// <param name="transactionId">支付中心第三方退单ID</param>
        /// <param name="refundTime">退款时间</param>
        /// <returns></returns>
        public async Task RefundSuccess(string id, string transactionId, DateTime refundTime)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.PayTransactionId, transactionId).Set(x => x.RefundTime, refundTime)
                .Set(x => x.RefundState, Enum.RefundState.Success).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 退款失败
        /// </summary>
        /// <param name="id">退单ID</param>
        /// <param name="transactionId">支付中心第三方退单ID</param>
        /// <param name="refundFailReason">退款失败原因</param>
        /// <returns></returns>
        public async Task RefundFail(string id, string transactionId, string refundFailReason)
        {
            var filter = Filter.Where(x => x.ID == id && x.RefundState != Enum.RefundState.Success);
            var update = Update.Set(x => x.PayTransactionId, transactionId).Set(x => x.RefundFailReason, refundFailReason)
                .Set(x => x.RefundState, Enum.RefundState.Fail).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
    }
}
