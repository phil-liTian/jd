using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 分帐单仓储
    /// </summary>
    [DependencyIoc(typeof(SharingProfitOrderRepository))]
    public class SharingProfitOrderRepository : BaseRepositoryAsync<SharingProfitOrder, String>
    {
        /// <summary>
        /// 获取分账订单相关数据
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<SharingProfitOrder>> GetShareOrderList(SharingProfitOrder condition, int pageIndex, int pageSize)
        {
            Pager<SharingProfitOrder> result = new Pager<SharingProfitOrder>();
            var filter = Filter.Eq(nameof(SharingProfitOrder.MallId), condition.MallId);
            if (!string.IsNullOrEmpty(condition.ID))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.ID), condition.ID);
            }

            if (!string.IsNullOrEmpty(condition.ChannelOrderId))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.ChannelOrderId), condition.ChannelOrderId);
            }

            if (!string.IsNullOrEmpty(condition.PayOrderId))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.PayOrderId), condition.PayOrderId);
            }
            //支付渠道相关
            if (!string.IsNullOrEmpty(condition.TransactionId))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.TransactionId), condition.TransactionId);
            }
            if (condition.Channel != (int)Enum.PayChannel.None)
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.Channel), condition.Channel);

            }
            else if (condition.SharingChannel != (int)Enum.PayChannel.None)
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.SharingChannel), condition.SharingChannel);
            }

            if (condition.ShareType != Enum.ProfitShareType.None)
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.ShareType), condition.ShareType);
            }
            if (condition.ShareStatus != Enum.SharingProfitStatus.None)
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.ShareStatus), condition.ShareStatus);
            }

            //商户信息
            if (!string.IsNullOrEmpty(condition.MchNo))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.MchNo), condition.MchNo);
            }
            if (!string.IsNullOrEmpty(condition.MerchantName))
            {
                filter = filter & Filter.Where(p => p.MerchantName.Contains(condition.MerchantName));
            }
            if (condition.AccountType != Enum.MerchantAccountType.None)
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.AccountType), condition.AccountType);
            }

            //业务分账单号
            if (!string.IsNullOrEmpty(condition.ShareOrderNo))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.ShareOrderNo), condition.ShareOrderNo);
            }

            //分账流水单号
            if (!string.IsNullOrEmpty(condition.ShareFlowId))
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.ShareFlowId), condition.ShareFlowId);
            }

            var skip = (pageIndex - 1) * pageSize;
            var sort = Sort.Descending(nameof(SharingProfitOrder.CreateTime));
            result.Data = await this.GetListAsync(filter, sort: sort, limit: pageSize, skip: skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }

        public async Task<List<SharingProfitOrder>> GetOrdersByMchIdAndPayTime(long mchId, int channel, string beginTime, string endTime, List<InvoiceStatus> statusList = null)
        {
            Pager<SharingProfitOrder> result = new Pager<SharingProfitOrder>();
            var filter = Filter.Where(p => p.MchId == mchId && p.Channel == channel &&
             p.ShareStatus == SharingProfitStatus.Finished
             && p.ShareType == ProfitShareType.TradeCharge
             && p.RefundableAmonut > 0
             );

            if (channel != (int)Enum.PayChannel.None)
            {
                filter = filter & Filter.Eq(nameof(SharingProfitOrder.Channel), channel);
            }
            if (statusList != null && statusList.Count > 0)
            {
                filter = filter & Filter.Where(p => statusList.Contains(p.InvoiceStatus));
            }

            if (!string.IsNullOrEmpty(beginTime))
            {
                filter = filter & Filter.Where(p => p.PayTime > DateTime.Parse(beginTime + " 00:00:00"));
            }
            if (!string.IsNullOrEmpty(endTime))
            {
                filter = filter & Filter.Where(p => p.PayTime <= DateTime.Parse(endTime + " 23:59:59"));
            }

            var sort = Sort.Descending(nameof(SharingProfitOrder.CreateTime));

            var projection = Projection.Include(nameof(SharingProfitOrder.Amount))
           .Include(nameof(SharingProfitOrder.RefundableAmonut))

                          .Include(nameof(SharingProfitOrder.PayOrderId))
                          .Include(nameof(SharingProfitOrder.PayTime))
                          .Include(nameof(SharingProfitOrder.InvoiceStatus))
                          .Include(nameof(SharingProfitOrder.ID));
            return await this.GetListAsync(filter, projection, sort: sort);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetOrdersByIndex(int pageIndex, int pageSize)
        {
            Pager<SharingProfitOrder> result = new Pager<SharingProfitOrder>();

            var sort = Sort.Descending(nameof(SharingProfitOrder.ID));
            var skip = (pageIndex - 1) * pageSize;
            return await this.GetListAsync(null, null, sort: sort, limit: pageSize, skip: skip);
        }


        /// <summary>
        /// 设置重试分账字段
        /// </summary>
        /// <param name="shareOrderId"></param>
        /// <param name="sharingProfitStatus"></param>
        /// <returns></returns>
        public async Task<bool> SetRetryShareFields(string shareOrderId, SharingProfitStatus sharingProfitStatus)
        {
            var filter = Filter.Eq(nameof(SharingProfitOrder.ID), shareOrderId);
            var update = Update.Set(nameof(SharingProfitOrder.ShareStatus), sharingProfitStatus)
                .Set(nameof(SharingProfitOrder.IsCanRetry), false)
                .Set(nameof(SharingProfitOrder.UpdateTime), DateTime.Now);
            var result = await this.UpdateOneAsync(filter, update);
            return true;
        }
    }
}
