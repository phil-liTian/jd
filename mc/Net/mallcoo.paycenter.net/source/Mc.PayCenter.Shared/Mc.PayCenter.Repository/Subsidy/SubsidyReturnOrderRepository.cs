using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(SubsidyReturnOrderRepository))]
    public class SubsidyReturnOrderRepository : BaseRepositoryAsync<SubsidyReturnOrder, String>
    {
        /// <summary>
        /// 查询补差回退单号
        /// </summary>
        /// <param name="refundOrderId"></param>
        /// <returns></returns>
        public Task<SubsidyReturnOrder> GetSubsidyReturnOrder(string refundOrderId)
        {
            var filter = Filter.Eq(nameof(SubsidyReturnOrder.RefundOrderId), refundOrderId);
            var sort = Sort.Descending(nameof(SubsidyReturnOrder.CreateTime));
            return this.GetAsync(filter, sort: sort);
        }

        /// <summary>
        /// 获取补差回退订单数据
        /// </summary>
        /// <param name="refundOrderIds"></param>
        /// <returns></returns>
        public async Task<List<SubsidyReturnOrder>> GetSubsidyReturnOrderList(List<string> refundOrderIds)
        {
            var filter = Filter.In(nameof(SubsidyReturnOrder.RefundOrderId), refundOrderIds);
            return await this.GetListAsync(filter);
        }
    }
}
