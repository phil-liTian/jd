using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Entity.Subsidies;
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
    /// 分账单仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitOrderRepository))]
    public class SharingProfitOrderRepository : PayCenterBaseRepository<SharingProfitOrder, string>, ISharingProfitOrderRepository
    {
        /// <summary>
        /// 根据支付中心订单号获取分账订单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetOrdersByPayOrderId(string payOrderId)
        {
            var filter = Filter.Eq(nameof(SharingProfitOrder.PayOrderId), payOrderId);
            return await this.GetListAsync(filter);
        }

        /// <summary>
        /// 根据订单号获取分帐单
        /// </summary>
        /// <param name="payOrderIds"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetOrdersByPayOrderIds(List<string> payOrderIds)
        {
            var filter = Filter.Where(p => payOrderIds.Contains(p.PayOrderId));
            return await this.GetListAsync(filter: filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }


        /// <summary>
        /// 计算可回退分账金额
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <param name="subsidyReturnAmount"></param>
        /// <returns></returns>
        public async Task<bool> ReduceRefundableAmonut(string shareOrderId, long shareReturnAmount)
        {
            var filter = Filter.Eq(nameof(SharingProfitOrder.ID), shareOrderId)
                & Filter.Gte(nameof(SharingProfitOrder.RefundableAmonut), shareReturnAmount);
            var update = Update.Inc(nameof(SharingProfitOrder.RefundableAmonut), -shareReturnAmount);
            var result = await this.FindOneAndUpdateAsync(filter, update);
            return result != null;
        }


        /// <summary>
        /// 回滚可回退分账金额
        /// </summary>
        /// <param name="shareOrderId"></param>
        /// <param name="shareReturnAmount"></param>
        /// <returns></returns>
        public async Task<bool> RollbackRefundableAmonut(string shareOrderId, long shareReturnAmount)
        {
            var filter = Filter.Eq(nameof(SharingProfitOrder.ID), shareOrderId);
            var update = Update.Inc(nameof(SharingProfitOrder.RefundableAmonut), shareReturnAmount);
            var result = await this.FindOneAndUpdateAsync(filter, update);
            return result != null;
        }

        /// <summary>
        /// 获取商户渠道分账单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetOrdersByMchIdAndChannel(long mchId, int channel)
        {
            var filter = Filter.Where(p => p.MchId == mchId && p.Channel == channel && p.ShareStatus == SharingProfitStatus.Finished);
            var projection = Projection.Include(nameof(SharingProfitOrder.Amount))
                           .Include(nameof(SharingProfitOrder.MchId))
                           .Include(nameof(SharingProfitOrder.ID));
            return await this.GetListAsync(filter, projection);
        }

        /// <summary>
        /// 获取商户渠道分账单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetSharingOrdersByMchIdAndChannel(long mchId, PayChannel channel)
        {
            var filter = Filter.Where(p => p.MchId == mchId && p.SharingChannel == channel);
            var projection = Projection.Include(nameof(SharingProfitOrder.Amount))
                           .Include(nameof(SharingProfitOrder.RefundableAmonut))
                           .Include(nameof(SharingProfitOrder.ShareStatus))
                           .Include(nameof(SharingProfitOrder.ShareType))
                           .Include(nameof(SharingProfitOrder.MchId))
                           .Include(nameof(SharingProfitOrder.ID));
            return await this.GetListAsync(filter, projection);
        }

        /// <summary>
        /// 获取归属商户的订单
        /// </summary>
        /// <param name="belongMchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetOrdersByBelongMchIdChannelAndTime(long belongMchId, int channel, string beginTime, string endTime)
        {

            var sharingStatusList = new SharingProfitStatus[] { SharingProfitStatus.Finished, SharingProfitStatus.Sharing, SharingProfitStatus.WaitUnFreeze };

            var filter = Filter.Where(p => p.BelongMchId == belongMchId && p.Channel == channel && sharingStatusList.Contains(p.ShareStatus)
            && p.FinishTime > DateTime.Parse(beginTime + " 00:00:00") && p.FinishTime <= DateTime.Parse(endTime + " 23:59:59")
            );
            var projection = Projection.Include(nameof(SharingProfitOrder.Amount))
                           .Include(nameof(SharingProfitOrder.MchId))
                           .Include(nameof(SharingProfitOrder.ShareType))
                           .Include(nameof(SharingProfitOrder.ID));
            return await this.GetListAsync(filter, projection);
        }


        /// <summary>
        /// 获取商户渠道规定时间分账单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetOrdersByMchIdChannelTime(long mchId, int channel, string beginTime, string endTime)
        {
            //  var filter = Filter.Eq(nameof(SubsidyOrder.MallId), mallId)
            //& Filter.Eq(nameof(SubsidyOrder.ShopMchId), accountId)
            //& Filter.Eq(nameof(SubsidyOrder.SubsidyCombineStatus), SubsidyCombineStatus.SubsidySucces)
            //& Filter.Gte(nameof(SubsidyOrder.SubsidyCombineCompleteTime), DateTime.Parse(beginTime + " 00:00:00"))
            //& Filter.Lte(nameof(SharingProfitOrder.SubsidyCombineCompleteTime), DateTime.Parse(endTime + " 23:59:59"));

            //var filter = Filter.Lt(nameof(ApplyMentQuerySettlementTask.NextExeTime), DateTime.Now);
            //if (!string.IsNullOrEmpty(lastId))
            //    filter = Filter.And(filter, Filter.Gt(nameof(ApplyMentQuerySettlementTask.ID), lastId));


            var sharingStatusList = new SharingProfitStatus[] { SharingProfitStatus.Finished, SharingProfitStatus.Sharing, SharingProfitStatus.WaitUnFreeze };

            var filter = Filter.Where(p => p.MchId == mchId && p.Channel == channel && sharingStatusList.Contains(p.ShareStatus)
            && p.FinishTime > DateTime.Parse(beginTime + " 00:00:00") && p.FinishTime <= DateTime.Parse(endTime + " 23:59:59")
            );
            var projection = Projection.Include(nameof(SharingProfitOrder.Amount))
                           .Include(nameof(SharingProfitOrder.MchId))
                           .Include(nameof(SharingProfitOrder.ID));
            return await this.GetListAsync(filter, projection);
        }
        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public async Task<long> GetTotalCount(SharingProfitOrder condition)
        {
            var filter = Filter.Where(p => p.MallId == condition.MallId);
            if (!string.IsNullOrEmpty(condition.ID))
            {
                filter = filter & Filter.Where(p => p.ID == condition.ID);
            }
            if (!string.IsNullOrEmpty(condition.ChannelOrderId))
            {
                filter = filter & Filter.Where(p => p.ChannelOrderId == condition.ChannelOrderId);
            }
            if (!string.IsNullOrEmpty(condition.PayOrderId))
            {
                filter = filter & Filter.Where(p => p.PayOrderId == condition.PayOrderId);
            }

            if (condition.ShareType != Enum.ProfitShareType.None)
            {
                filter = filter & Filter.Where(p => p.ShareType == condition.ShareType);
            }
            if (condition.ShareStatus != Enum.SharingProfitStatus.None)
            {
                filter = filter & Filter.Where(p => p.ShareStatus == condition.ShareStatus);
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
            else if (condition.SharingChannel != (int)Enum.PayChannel.None)
            {
                filter = filter & Filter.Where(x => x.SharingChannel == condition.SharingChannel);
            }

            //商户信息
            if (!string.IsNullOrEmpty(condition.MchNo))
            {
                filter = filter & Filter.Where(p => p.MchNo == condition.MchNo);
            }
            if (!string.IsNullOrEmpty(condition.MerchantName))
            {
                filter = filter & Filter.Where(p => p.MerchantName.Contains(condition.MerchantName));
            }
            if (condition.AccountType != Enum.MerchantAccountType.None)
            {
                filter = filter & Filter.Where(p => p.AccountType == condition.AccountType);
            }
            return await this.CountAsync(filter);
        }
        /// <summary>
        /// 分页获取分账单
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetPage(SharingProfitOrder condition, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(p => p.MallId == condition.MallId);
            if (!string.IsNullOrEmpty(condition.ID))
            {
                filter = filter & Filter.Where(p => p.ID == condition.ID);
            }
            if (!string.IsNullOrEmpty(condition.ChannelOrderId))
            {
                filter = filter & Filter.Where(p => p.ChannelOrderId == condition.ChannelOrderId);
            }
            if (!string.IsNullOrEmpty(condition.PayOrderId))
            {
                filter = filter & Filter.Where(p => p.PayOrderId == condition.PayOrderId);
            }

            if (condition.ShareType != Enum.ProfitShareType.None)
            {
                filter = filter & Filter.Where(p => p.ShareType == condition.ShareType);
            }
            if (condition.ShareStatus != Enum.SharingProfitStatus.None)
            {
                filter = filter & Filter.Where(p => p.ShareStatus == condition.ShareStatus);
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
            else if (condition.SharingChannel != (int)Enum.PayChannel.None)
            {
                filter = filter & Filter.Where(x => x.SharingChannel == condition.SharingChannel);
            }

            //商户信息
            if (!string.IsNullOrEmpty(condition.MchNo))
            {
                filter = filter & Filter.Where(p => p.MchNo == condition.MchNo);
            }
            if (!string.IsNullOrEmpty(condition.MerchantName))
            {
                filter = filter & Filter.Where(p => p.MerchantName.Contains(condition.MerchantName));
            }
            if (condition.AccountType != Enum.MerchantAccountType.None)
            {
                filter = filter & Filter.Where(p => p.MerchantName == condition.MerchantName);
            }
            var skip = (pageIndex - 1) * pageSize;
            var sort = Sort.Descending(nameof(SubsidyOrder.CreateTime));
            return await this.GetListAsync(filter, sort: sort, limit: pageSize, skip: skip);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="payOrderIds"></param>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="profitStatus"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetOrdersByPayOrderIds(List<string> payOrderIds, long mchId, int channel, SharingProfitStatus profitStatus)
        {
            var filter = Filter.Where(p => p.BelongMchId == mchId && p.Channel == channel &&
                                     p.ShareStatus == SharingProfitStatus.Finished
                                     && p.ShareType == ProfitShareType.TradeCharge
                                     && p.FinishSharingStatus == SharingStatus.FINISHED
                                     && p.RefundableAmonut > 0
                                     && payOrderIds.Contains(p.PayOrderId)
                                     );
            return await this.GetListAsync(filter: filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }


        /// <summary>
        /// 根据账号和支付时间获取手续费列表
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="statusList"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetOrdersByMchIdAndPayTime(long mchId, int channel, string beginTime, string endTime,
            List<InvoiceStatus> statusList = null)
        {
            var filter = Filter.Where(p => p.BelongMchId == mchId && p.Channel == channel &&
            p.ShareStatus == SharingProfitStatus.Finished
            && p.ShareType == ProfitShareType.TradeCharge
            && p.FinishSharingStatus == SharingStatus.FINISHED
            && p.RefundableAmonut > 0
            );
            if (!string.IsNullOrEmpty(beginTime))
            {
                filter = filter & Filter.Where(p => p.PayTime > DateTime.Parse(beginTime + " 00:00:00"));
            }
            if (!string.IsNullOrEmpty(endTime))
            {
                filter = filter & Filter.Where(p => p.PayTime <= DateTime.Parse(endTime + " 23:59:59"));
            }

            if (statusList != null && statusList.Count > 0)
            {
                filter = filter & Filter.Where(p => statusList.Contains(p.InvoiceStatus));
            }
            var projection = Projection.Include(nameof(SharingProfitOrder.Amount))

                .Include(nameof(SharingProfitOrder.RefundableAmonut))
                   .Include(nameof(SharingProfitOrder.PayTarget))
                               .Include(nameof(SharingProfitOrder.PayOrderId))
                               .Include(nameof(SharingProfitOrder.PayTime))
                                .Include(nameof(SharingProfitOrder.FinishSharingTime))
                               .Include(nameof(SharingProfitOrder.InvoiceStatus))
                               .Include(nameof(SharingProfitOrder.ID));
            return await this.GetListAsync(filter, projection);
        }


        /// <summary>
        /// 查询手续费账单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="refundPeriod"></param>
        /// <param name="statusList"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetOrdersByMchIdAndPayTimeV2(long mchId, int channel, string beginTime,
            string endTime, int refundPeriod, int pageIndex, int pageSize, QueryInvoiceStatus status = QueryInvoiceStatus.None)
        {
            var filter = Filter.Where(p => p.BelongMchId == mchId && p.Channel == channel &&
            p.ShareStatus == SharingProfitStatus.Finished
            && p.ShareType == ProfitShareType.TradeCharge
            && p.FinishSharingStatus == SharingStatus.FINISHED
            && p.RefundableAmonut > 0
            );

            if (status != QueryInvoiceStatus.None)
            {
                if (status == QueryInvoiceStatus.CanInvoiced)
                {
                    filter = filter & Filter.Where(p => p.InvoiceStatus == InvoiceStatus.NotInvoiced &&
                     p.FinishSharingTime < DateTime.Now.AddDays(-refundPeriod));
                }
                else if (status == QueryInvoiceStatus.LockInvoice)
                {
                    filter = filter & Filter.Where(p => p.FinishSharingTime >= DateTime.Now.AddDays(-refundPeriod) && p.InvoiceStatus == InvoiceStatus.NotInvoiced);
                }
                else if (status == QueryInvoiceStatus.Invoicing)
                {
                    filter = filter & Filter.Where(p => p.InvoiceStatus == InvoiceStatus.Invoicing);
                }
                else
                {
                    filter = filter & Filter.Where(p => p.InvoiceStatus == InvoiceStatus.Invoiced);
                }
            }
            if (!string.IsNullOrEmpty(beginTime))
            {
                filter = filter & Filter.Where(p => p.PayTime > DateTime.Parse(beginTime + " 00:00:00"));
            }
            if (!string.IsNullOrEmpty(endTime))
            {
                filter = filter & Filter.Where(p => p.PayTime <= DateTime.Parse(endTime + " 23:59:59"));
            }

            var projection = Projection.Include(nameof(SharingProfitOrder.Amount))

                .Include(nameof(SharingProfitOrder.RefundableAmonut))
                 .Include(nameof(SharingProfitOrder.PayTarget))
                               .Include(nameof(SharingProfitOrder.PayOrderId))
                               .Include(nameof(SharingProfitOrder.PayTime))
                               .Include(nameof(SharingProfitOrder.FinishSharingTime))
                               .Include(nameof(SharingProfitOrder.InvoiceStatus))
                               .Include(nameof(SharingProfitOrder.ID));
            var skip = (pageIndex - 1) * pageSize;
            var sort = Sort.Descending(nameof(SubsidyOrder.ID));
            return await this.GetListAsync(filter, sort: sort, limit: pageSize, skip: skip);
        }

        /// <summary>
        /// 查询开票数量
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="refundPeriod"></param>
        /// <param name="statusList"></param>
        /// <returns></returns>
        public async Task<long> GetCountAsyncV2(long mchId, int channel, string beginTime,
            string endTime, int refundPeriod, QueryInvoiceStatus status = QueryInvoiceStatus.None)
        {
            var filter = Filter.Where(p => p.BelongMchId == mchId && p.Channel == channel &&
            p.ShareStatus == SharingProfitStatus.Finished
            && p.ShareType == ProfitShareType.TradeCharge
            && p.FinishSharingStatus == SharingStatus.FINISHED
            && p.RefundableAmonut > 0
            );
            if (status != QueryInvoiceStatus.None)
            {
                if (status == QueryInvoiceStatus.CanInvoiced)
                {
                    filter = filter & Filter.Where(p => p.InvoiceStatus == InvoiceStatus.NotInvoiced &&
                     p.FinishSharingTime < DateTime.Now.AddDays(-refundPeriod));
                }
                else if (status == QueryInvoiceStatus.LockInvoice)
                {
                    filter = filter & Filter.Where(p => p.FinishSharingTime >= DateTime.Now.AddDays(-refundPeriod) && p.InvoiceStatus == InvoiceStatus.NotInvoiced);
                }
                else if (status == QueryInvoiceStatus.Invoicing)
                {
                    filter = filter & Filter.Where(p => p.InvoiceStatus == InvoiceStatus.Invoicing);
                }
                else
                {
                    filter = filter & Filter.Where(p => p.InvoiceStatus == InvoiceStatus.Invoiced);
                }
            }
            if (!string.IsNullOrEmpty(beginTime))
            {
                filter = filter & Filter.Where(p => p.PayTime > DateTime.Parse(beginTime + " 00:00:00"));
            }
            if (!string.IsNullOrEmpty(endTime))
            {
                filter = filter & Filter.Where(p => p.PayTime <= DateTime.Parse(endTime + " 23:59:59"));
            }
            return await this.CountAsync(filter);
        }


        /// <summary>
        /// 分頁获取分账的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetPageByCombineOrderId(int pageIndex, int pageSize, string combineOrderId, ProfitShareType ShareType)
        {
            SharingProfitStatus[] notifyStateList = new SharingProfitStatus[] { SharingProfitStatus.WaitShare, SharingProfitStatus.Failed, SharingProfitStatus.AutoRetry };
            var filter = Filter.Eq(nameof(SharingProfitOrder.CombineSharingOrderId), combineOrderId)
                      & Filter.Eq(nameof(SharingProfitOrder.ShareType), ShareType)
                      & Filter.In(nameof(SharingProfitOrder.ShareStatus), notifyStateList);
            var skip = pageIndex * pageSize;
            var sort = Sort.Descending(p => p.CreateTime);

            var projection = Projection.Include(nameof(SharingProfitOrder.ID))
                .Include(nameof(SharingProfitOrder.Amount))
                .Include(nameof(SharingProfitOrder.RefundableAmonut));
            return await this.GetListAsync(filter, projection, sort: sort, limit: pageSize, skip: skip, readPreference: ReadPreference.PrimaryPreferred);
        }
        public async Task<List<SharingProfitOrder>> GetPageListByCombineOrderId(int pageIndex, int pageSize, string combineOrderId, ProfitShareType ShareType)
        {
            var filter = Filter.Eq(nameof(SharingProfitOrder.CombineSharingOrderId), combineOrderId)
                      & Filter.Eq(nameof(SharingProfitOrder.ShareType), ShareType);
            var skip = pageIndex * pageSize;
            var sort = Sort.Descending(p => p.CreateTime);
            return await this.GetListAsync(filter, sort: sort, limit: pageSize, skip: skip, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 批量更新分账的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task BatchUpdatSharingOrder(SharingCombineProfitOrder sharingCombineOrder)
        {
            ProfitShareType[] profitShareTypeList = new ProfitShareType[] { ProfitShareType.ShopPayment, ProfitShareType.Commission };
            var filter = Builders<SharingProfitOrder>.Filter.Eq(nameof(SharingProfitOrder.CombineSharingOrderId), sharingCombineOrder.ID)
                 & Filter.In(nameof(SharingProfitOrder.ShareType), profitShareTypeList);
            var update = Builders<SharingProfitOrder>.Update
                .Set(x => x.ShareStatus, sharingCombineOrder.ShareStatus)
                .Set(x => x.ErrMsg, sharingCombineOrder.ErrMsg)
                .Set(x => x.UpdateTime, sharingCombineOrder.UpdateTime)
                .Set(x => x.ChannelOrderId, sharingCombineOrder.ChannelOrderId)
                .Set(x => x.ShareProfitFlowId, sharingCombineOrder.ShareProfitFlowId)
                .Set(x => x.FinancedMchNo, sharingCombineOrder.FinancedMchNo)
                .Set(x => x.ShareFlowId, sharingCombineOrder.ShareFlowId)
                .Set(x => x.IsCanRetry, sharingCombineOrder.IsCanRetry);
            await UpdateManyAsync(filter, update);


            if (sharingCombineOrder.ShareType == ProfitShareType.ShopPayment)
            {
                var chargeFilter = Builders<SharingProfitOrder>.Filter.Eq(nameof(SharingProfitOrder.CombineSharingOrderId), sharingCombineOrder.ID)
                     & Filter.Eq(nameof(SharingProfitOrder.ShareType), ProfitShareType.TradeCharge);
                var chargeUpdate = Builders<SharingProfitOrder>.Update
                    .Set(x => x.ShareStatus, sharingCombineOrder.ShareStatus)
                    .Set(x => x.ErrMsg, sharingCombineOrder.ErrMsg)
                    .Set(x => x.UpdateTime, sharingCombineOrder.UpdateTime)
                    .Set(x => x.IsCanRetry, sharingCombineOrder.IsCanRetry);
                await UpdateManyAsync(chargeFilter, chargeUpdate);
            }
        }

        /// <summary>
        /// 批量更新分账的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task BatchUpdatSharingFinshOrder(SharingCombineProfitOrder sharingCombineOrder)
        {
            ProfitShareType[] profitShareTypeList = new ProfitShareType[] { ProfitShareType.ShopPayment, ProfitShareType.Commission };
            var filter = Builders<SharingProfitOrder>.Filter.Eq(nameof(SharingProfitOrder.CombineSharingOrderId), sharingCombineOrder.ID)
                & Filter.In(nameof(SharingProfitOrder.ShareType), profitShareTypeList);
            var update = Builders<SharingProfitOrder>.Update
                .Set(x => x.ShareStatus, sharingCombineOrder.ShareStatus)
                .Set(x => x.ShareCheckStatus, sharingCombineOrder.ShareCheckStatus)
                .Set(x => x.ErrMsg, sharingCombineOrder.ErrMsg)
                .Set(x => x.IsCanRetry, sharingCombineOrder.IsCanRetry)
                .Set(x => x.FinishTime, sharingCombineOrder.FinishTime)
                .Set(x => x.FinancedMchNo, sharingCombineOrder.FinancedMchNo)
                .Set(x => x.DetailId, sharingCombineOrder.DetailId)
                .Set(x => x.UpdateTime, sharingCombineOrder.UpdateTime);
            await UpdateManyAsync(filter, update);

            if (sharingCombineOrder.ShareType == ProfitShareType.ShopPayment)
            {
                var chargeFilter = Builders<SharingProfitOrder>.Filter.Eq(nameof(SharingProfitOrder.CombineSharingOrderId), sharingCombineOrder.ID)
                     & Filter.Eq(nameof(SharingProfitOrder.ShareType), ProfitShareType.TradeCharge);
                var chargeUpdate = Builders<SharingProfitOrder>.Update
                    .Set(x => x.ShareStatus, sharingCombineOrder.ShareStatus)
                    .Set(x => x.ErrMsg, sharingCombineOrder.ErrMsg)
                    .Set(x => x.IsCanRetry, sharingCombineOrder.IsCanRetry)
                    .Set(x => x.FinishTime, sharingCombineOrder.FinishTime)
                    .Set(x => x.UpdateTime, sharingCombineOrder.UpdateTime);
                await UpdateManyAsync(chargeFilter, chargeUpdate);
            }
        }

        /// <summary>
        /// 合并分账单号查询分账的订单
        /// </summary>
        /// <param name="combineSharingId"></param>
        /// <returns></returns>
        public async Task<List<string>> GetPayOrderIdByCombineSharingId(string combineSharingId)
        {
            var filter = Builders<SharingProfitOrder>.Filter.Eq(a => a.CombineSharingOrderId, combineSharingId);
            var projection = Projection.Include(nameof(SharingProfitOrder.ID))
               .Include(nameof(SharingProfitOrder.PayOrderId));
            List<SharingProfitOrder> sharingProfitOrders = await GetListAsync(filter, projection);
            return sharingProfitOrders.Select(a => a.PayOrderId).ToList();
        }

        /// <summary>
        /// 支付单号+类型查询分账的订单
        /// </summary>
        /// <param name="combineSharingId"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetByPayOrderIdAndType(string payOrderId, ProfitShareType ShareType)
        {
            var filter = Builders<SharingProfitOrder>.Filter.Eq(a => a.PayOrderId, payOrderId)
                 & Filter.Eq(nameof(SharingProfitOrder.ShareType), ShareType);
            return await this.GetListAsync(filter);
        }

        /// <summary>
        /// 合并支付单号查询分账的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<List<string>> GetPayOrderIdByCombineId(string combineId)
        {
            var filter = Builders<SharingProfitOrder>.Filter.Eq(a => a.CombineOrderId, combineId);
            var projection = Projection.Include(nameof(SharingProfitOrder.ID))
               .Include(nameof(SharingProfitOrder.PayOrderId));
            List<SharingProfitOrder> sharingProfitOrders = await GetListAsync(filter, projection);
            return sharingProfitOrders.Select(a => a.PayOrderId).ToList();
        }

        /// <summary>
        /// 锁定分账的订单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task LockSharingOrder(string payOrderId, bool locked)
        {
            var filter = Builders<SharingProfitOrder>.Filter.Eq(a => a.PayOrderId, payOrderId);
            var update = Builders<SharingProfitOrder>.Update
                .Set(x => x.Locked, locked);
            await UpdateManyAsync(filter, update);
        }


        /// <summary>
        /// 获取商户渠道规定时间分账单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<long> GetCountByMchIdChannelTime(long mchId, PayChannel sharingChannel, string beginTime, string endTime)
        {

            var filter = Filter.Where(p => p.MchId == mchId && p.SharingChannel == sharingChannel
            && p.CreateTime > DateTime.Parse(beginTime + " 00:00:00") && p.CreateTime <= DateTime.Parse(endTime + " 23:59:59")
            );
            return await this.CountAsync(filter);
        }

        /// <summary>
        /// 获取商户渠道规定时间分账单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="sharingChannel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetByMchIdChannelTime(long mchId, PayChannel sharingChannel, string beginTime, string endTime)
        {
            var filter = Filter.Where(p => p.MchId == mchId && p.SharingChannel == sharingChannel
             && p.CreateTime > DateTime.Parse(beginTime + " 00:00:00") && p.CreateTime <= DateTime.Parse(endTime + " 23:59:59")
             );
            return await this.GetListAsync(filter);
        }
    }
}
