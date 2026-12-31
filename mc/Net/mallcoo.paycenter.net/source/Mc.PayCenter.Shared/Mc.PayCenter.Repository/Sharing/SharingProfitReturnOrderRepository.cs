using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 
    /// </summary>
    [DependencyIoc(typeof(SharingProfitReturnOrderRepository))]
    public class SharingProfitReturnOrderRepository : BaseRepositoryAsync<SharingProfitReturnOrder, String>
    {
        /// <summary>
        /// 获取补差订单相关数据
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<SharingProfitReturnOrder>> GetShareReturnOrderList(SharingProfitReturnOrder condition, int pageIndex, int pageSize)
        {
            Pager<SharingProfitReturnOrder> result = new Pager<SharingProfitReturnOrder>();
            var filter = Filter.Eq(nameof(SharingProfitReturnOrder.MallId), condition.MallId);

            if (!string.IsNullOrEmpty(condition.ShareOrderId))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitReturnOrder.ShareOrderId), condition.ShareOrderId);
            }

            if (!string.IsNullOrEmpty(condition.PayOrderId))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitReturnOrder.PayOrderId), condition.PayOrderId);
            }

            if (!string.IsNullOrEmpty(condition.PayRefundOrderId))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitReturnOrder.PayRefundOrderId), condition.PayRefundOrderId);
            }

            //支付渠道相关
            if (!string.IsNullOrEmpty(condition.TransactionId))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitReturnOrder.TransactionId), condition.TransactionId);
            }
            if (condition.Channel != (int)Enum.PayChannel.None)
            {
                filter = filter & Filter.Eq(nameof(SharingProfitReturnOrder.Channel), condition.Channel);
            }

            if (condition.ReturnType != Enum.ShareProfitReturnType.None)
            {
                filter = filter & Filter.Eq(nameof(SharingProfitReturnOrder.ReturnType), condition.ReturnType);
            }
            if (condition.ReturnStatus != Enum.ShareProfitReturnStatus.None)
            {
                filter = filter & Filter.Eq(nameof(SharingProfitReturnOrder.ReturnStatus), condition.ReturnStatus);
            }
            if (!string.IsNullOrEmpty(condition.ID))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitReturnOrder.ID), condition.ID);
            }
            //商户信息
            if (!string.IsNullOrEmpty(condition.ReturnMchNo))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitReturnOrder.ReturnMchNo), condition.ReturnMchNo);
            }

            if (!string.IsNullOrEmpty(condition.ReturnMerchantName))
            {
                filter = filter & Filter.Where(p => p.ReturnMerchantName.Contains(condition.ReturnMerchantName));
            }
            if (condition.AccountType != Enum.MerchantAccountType.None)
            {
                filter = filter & Filter.Eq(nameof(SharingProfitReturnOrder.AccountType), condition.AccountType);
            }
            var skip = (pageIndex - 1) * pageSize;
            var sort = Sort.Descending(nameof(SharingProfitReturnOrder.CreateTime));
            result.Data = await this.GetListAsync(filter, sort: sort, limit: pageSize, skip: skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }
    }
}
