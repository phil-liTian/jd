using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 分账回退订单表仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitReturnOrderRepository))]
    public class SharingProfitReturnOrderRepository : PayCenterBaseRepository<SharingProfitReturnOrder, string>, ISharingProfitReturnOrderRepository
    {
        /// <summary>
        /// 根据支付单号获取分账回退订单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitReturnOrder>> GetOrdersByPayOrderId(string payOrderId)
        {
            var filter = Filter.Eq(nameof(SharingProfitReturnOrder.PayOrderId), payOrderId);
            return await this.GetListAsync(filter);
        }
        /// <summary>
        /// 根据支付中心退款单号获取分账回退单
        /// </summary>
        /// <param name="payRefundOrderId"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitReturnOrder>> GetOrdersByPayRefundOrderId(string payRefundOrderId)
        {
            var filter = Filter.Where(p => p.PayRefundOrderId == payRefundOrderId && p.ReturnStatus != Enum.ShareProfitReturnStatus.Returned);
            return await this.GetListAsync(filter);
        }
        /// <summary>
        /// 根据支付中心退款单号获取分账回退单
        /// </summary>
        /// <param name="payRefundOrderId"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitReturnOrder>> GetOrdersByPayRefundOrderNo(string payRefundOrderNo)
        {
            var filter = Filter.Where(p => p.PayRefundOrderNo == payRefundOrderNo && p.ReturnStatus != Enum.ShareProfitReturnStatus.Returned);
            return await this.GetListAsync(filter);
        }
        /// <summary>
        /// 设置回退单执行状态
        /// </summary>
        /// <param name="shareReturnId"></param>
        /// <returns></returns>
        public async Task<bool> SetReturnOrderExeStatus(string shareReturnId)
        {
            UpdateDefinitionBuilder<SharingProfitReturnOrder> Update = new UpdateDefinitionBuilder<SharingProfitReturnOrder>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.IsCanReturn, true);
            var result = await (UpdateManyAsync(filterExp: x => x.ID == shareReturnId && x.IsCanReturn == false, update: update)) != null;
            return result;
        }
        /// <summary>
        /// 获取商户渠道回退单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitReturnOrder>> GetReturnOrdersByMchIdAndChannel(long mchId, int channel)
        {
            var sharingReturnStatusList = new ShareProfitReturnStatus[] { ShareProfitReturnStatus.Refunding, ShareProfitReturnStatus.Returned };

            var filter = Filter.Where(p => p.ReturnMchId == mchId && p.Channel == channel && sharingReturnStatusList.Contains(p.ReturnStatus));
            var projection = Projection.Include(nameof(SharingProfitReturnOrder.ReturnAmount))
                  .Include(nameof(SharingProfitReturnOrder.ReturnMchId))
                  .Include(nameof(SharingProfitReturnOrder.ID));
            return await this.GetListAsync(filter, projection);
        }

        /// <summary>
        /// 获取商户渠道回退单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitReturnOrder>> GetSharingReturnOrdersByMchIdAndChannel(long mchId, PayChannel channel)
        {
            var sharingReturnStatusList = new ShareProfitReturnStatus[] { ShareProfitReturnStatus.Refunding, ShareProfitReturnStatus.Returned };

            var filter = Filter.Where(p => p.ReturnMchId == mchId && p.SharingChannel == channel && sharingReturnStatusList.Contains(p.ReturnStatus));
            var projection = Projection.Include(nameof(SharingProfitReturnOrder.ReturnAmount))
                  .Include(nameof(SharingProfitReturnOrder.ReturnMchId))
                  .Include(nameof(SharingProfitReturnOrder.ID));
            return await this.GetListAsync(filter, projection);
        }

        /// <summary>
        /// 获取商户渠道回退单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitReturnOrder>> GetReturnOrdersByBelongMchIdChannelTime(long mchId, int channel, string beginTime, string endTime)
        {
            var sharingReturnStatusList = new ShareProfitReturnStatus[] { ShareProfitReturnStatus.Refunding, ShareProfitReturnStatus.Returned };

            var filter = Filter.Where(p => p.ReturnMchId == mchId && p.Channel == channel && sharingReturnStatusList.Contains(p.ReturnStatus)
                        && p.FinishTime > DateTime.Parse(beginTime + " 00:00:00") && p.FinishTime <= DateTime.Parse(endTime + " 23:59:59"));
            var projection = Projection.Include(nameof(SharingProfitReturnOrder.ReturnAmount))
                  .Include(nameof(SharingProfitReturnOrder.ReturnMchId))
                  .Include(nameof(SharingProfitReturnOrder.ID));
            return await this.GetListAsync(filter, projection);
        }



        /// <summary>
        /// 获取商户渠道规定时间分账回退单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitReturnOrder>> GetReturnOrdersByMchIdAndChannelTime(long mchId, int channel, string beginTime, string endTime)
        {
            var sharingReturnStatusList = new ShareProfitReturnStatus[] { ShareProfitReturnStatus.Refunding, ShareProfitReturnStatus.Returned };

            var filter = Filter.Where(p => p.ReturnMchId == mchId && p.Channel == channel && sharingReturnStatusList.Contains(p.ReturnStatus)
            && p.FinishTime > DateTime.Parse(beginTime + " 00:00:00") && p.FinishTime <= DateTime.Parse(endTime + " 23:59:59"));
            var projection = Projection.Include(nameof(SharingProfitReturnOrder.ReturnAmount))
                  .Include(nameof(SharingProfitReturnOrder.ReturnMchId))
                  .Include(nameof(SharingProfitReturnOrder.ID));
            return await this.GetListAsync(filter, projection);
        }
        /// <summary>
        /// 分页获取分帐单
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitReturnOrder>> GetPage(SharingProfitReturnOrder condition, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(p => p.MallId == condition.MallId);
            if (!string.IsNullOrEmpty(condition.ID))
            {
                filter = filter & Filter.Where(p => p.ID == condition.ID);
            }
            if (!string.IsNullOrEmpty(condition.ShareOrderId))
            {
                filter = filter & Filter.Where(p => p.ShareOrderId == condition.ShareOrderId);
            }
            if (!string.IsNullOrEmpty(condition.PayOrderId))
            {
                filter = filter & Filter.Where(p => p.PayOrderId == condition.PayOrderId);
            }

            if (!string.IsNullOrEmpty(condition.PayRefundOrderId))
            {
                filter = filter & Filter.Where(p => p.PayRefundOrderId == condition.PayRefundOrderId);
            }

            if (condition.ReturnType != Enum.ShareProfitReturnType.None)
            {
                filter = filter & Filter.Where(p => p.ReturnType == condition.ReturnType);
            }
            if (condition.ReturnStatus != Enum.ShareProfitReturnStatus.None)
            {
                filter = filter & Filter.Where(p => p.ReturnStatus == condition.ReturnStatus);
            }
            //支付渠道相关
            if (!string.IsNullOrEmpty(condition.TransactionId))
            {
                filter = filter & Filter.Where(p => p.TransactionId == condition.TransactionId);
            }
            if (condition.Channel != (int)Enum.PayChannel.None)
            {
                filter = filter & Filter.Where(p => p.Channel == condition.Channel);
            }

            //商户信息
            if (!string.IsNullOrEmpty(condition.ReturnMchNo))
            {
                filter = filter & Filter.Where(p => p.ReturnMchNo == condition.ReturnMchNo);
            }
            if (!string.IsNullOrEmpty(condition.ReturnMerchantName))
            {
                filter = filter & Filter.Where(p => p.ReturnMerchantName.Contains(condition.ReturnMerchantName));
            }
            if (condition.AccountType != Enum.MerchantAccountType.None)
            {
                filter = filter & Filter.Where(p => p.AccountType == condition.AccountType);
            }
            var skip = (pageIndex - 1) * pageSize;
            var sort = Sort.Descending(p => p.CreateTime);
            return await this.GetListAsync(filter, sort: sort, limit: pageSize, skip: skip);

        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public async Task<long> GetTotalCount(SharingProfitReturnOrder condition)
        {
            var filter = Filter.Where(p => p.MallId == condition.MallId);
            if (!string.IsNullOrEmpty(condition.ID))
            {
                filter = filter & Filter.Where(p => p.ID == condition.ID);
            }
            if (!string.IsNullOrEmpty(condition.ShareOrderId))
            {
                filter = filter & Filter.Where(p => p.ShareOrderId == condition.ShareOrderId);
            }
            if (!string.IsNullOrEmpty(condition.PayOrderId))
            {
                filter = filter & Filter.Where(p => p.PayOrderId == condition.PayOrderId);
            }

            if (!string.IsNullOrEmpty(condition.PayRefundOrderId))
            {
                filter = filter & Filter.Where(p => p.PayRefundOrderId == condition.PayRefundOrderId);
            }

            if (condition.ReturnType != Enum.ShareProfitReturnType.None)
            {
                filter = filter & Filter.Where(p => p.ReturnType == condition.ReturnType);
            }
            if (condition.ReturnStatus != Enum.ShareProfitReturnStatus.None)
            {
                filter = filter & Filter.Where(p => p.ReturnStatus == condition.ReturnStatus);
            }
            //支付渠道相关
            if (!string.IsNullOrEmpty(condition.TransactionId))
            {
                filter = filter & Filter.Where(p => p.TransactionId == condition.TransactionId);
            }
            if (condition.Channel != (int)Enum.PayChannel.None)
            {
                filter = filter & Filter.Where(p => p.Channel == condition.Channel);
            }

            //商户信息
            if (!string.IsNullOrEmpty(condition.ReturnMchNo))
            {
                filter = filter & Filter.Where(p => p.ReturnMchNo == condition.ReturnMchNo);
            }
            if (!string.IsNullOrEmpty(condition.ReturnMerchantName))
            {
                filter = filter & Filter.Where(p => p.ReturnMerchantName.Contains(condition.ReturnMerchantName));
            }
            if (condition.AccountType != Enum.MerchantAccountType.None)
            {
                filter = filter & Filter.Where(p => p.AccountType == condition.AccountType);
            }
            return await this.CountAsync(filter);
        }

    }
}
