using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 完结订单
    /// </summary>
    [DependencyIoc(typeof(FinishOrderSharingRepository))]
    public class FinishOrderSharingRepository : BaseRepositoryAsync<FinishSharingOrder, String>
    {
        /// <summary>
        /// 获取完结订单状态
        /// </summary>
        /// <param name="payOrderIds"></param>
        /// <returns></returns>
        public async Task<List<FinishSharingOrder>> GetFinishSharingOrders(List<string> payOrderIds)
        {
            var filter = Filter.In(nameof(FinishSharingOrder.PayOrderId), payOrderIds);
            return await this.GetListAsync(filter);
        }

        /// <summary>
        /// 获取可以进行重试的订单
        /// </summary>
        /// <returns></returns>
        public async Task<List<FinishSharingOrder>> GetCanRetryOrders()
        {
            var filter = Filter.Eq("ChannelFinishSharing.Message", "错误的签名，验签失败");
            return await this.GetListAsync(filter);
        }
    }
}
