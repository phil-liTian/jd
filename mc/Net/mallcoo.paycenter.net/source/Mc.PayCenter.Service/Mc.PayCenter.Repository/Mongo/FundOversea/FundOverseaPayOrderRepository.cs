using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 出境单仓储
    /// </summary>
    [DependencyIoc(typeof(IFundOverseaPayOrderRepository))]
    public class FundOverseaPayOrderRepository : PayCenterBaseRepository<FundOverseaPayOrder, string>, IFundOverseaPayOrderRepository
    {
        /// <summary>
        /// 根据ids获取资金出境单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<FundOverseaPayOrder>> GetListByIds(long mallId, List<string> ids)
        {
            return await this.GetListAsync(l => ids.Contains(l.ID) && l.MallId == mallId);
        }

        /// <summary>
        /// 根据支付单号列表获取资金出境单列表
        /// </summary>
        /// <param name="payOrderIds"></param>
        /// <returns></returns>
        public async Task<List<FundOverseaPayOrder>> GetOrdersByPayOrderIds(List<string> payOrderIds)
        {
            var filter = Filter.In(nameof(FundOverseaPayOrder.PaymentOrderId), payOrderIds);
            return await this.GetListAsync(filter);
        }


        /// <summary>
        /// 根据业务订单号查询出境单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<FundOverseaPayOrder> GetByOrderNo(long mallId, string orderNo)
        {
            var filter = Filter.Eq(nameof(FundOverseaPayOrder.MallId), mallId)
                               & Filter.Eq(nameof(FundOverseaPayOrder.OrderNo), orderNo);
            return await this.GetAsync(filter);
        }


        /// <summary>
        /// 根据业务资金出境单号获取
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="fundOverseaOrderNo"></param>
        /// <returns></returns>
        public async Task<FundOverseaPayOrder> GetByFundOverseaOrderNo(long mallId, string fundOverseaOrderNo)
        {
            var filter = Filter.Eq(nameof(FundOverseaPayOrder.MallId), mallId)
                               & Filter.Eq(nameof(FundOverseaPayOrder.FundOverseaOrderNo), fundOverseaOrderNo);
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<bool> ExistsByFundOverseaOrderNo(long mallId, string fundOverseaOrderNo)
        {
            var filter = Filter.Eq(nameof(FundOverseaPayOrder.MallId), mallId)
                                       & Filter.Eq(nameof(FundOverseaPayOrder.FundOverseaOrderNo), fundOverseaOrderNo);
            return await this.ExistsAsync(filter);
        }



        /// <summary>
        /// 根据支付单号查询出境单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task<List<FundOverseaPayOrder>> GetByPayOrderId(long mallId, string payOrderId)
        {
            var filter = Filter.Eq(nameof(FundOverseaPayOrder.MallId), mallId)
                               & Filter.Eq(nameof(FundOverseaPayOrder.PaymentOrderId), payOrderId);
            return await this.GetListAsync(filter);
        }

        /// <summary>
        /// 判断是否存在订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task<bool> ExistsOrder(long mallId, string payOrderId)
        {
            var filter = Filter.Eq(nameof(FundOverseaPayOrder.MallId), mallId)
                                & Filter.Eq(nameof(FundOverseaPayOrder.PaymentOrderId), payOrderId);
            return await this.ExistsAsync(filter, null, ReadPreference.PrimaryPreferred);
        }


        /// <summary>
        /// 填充完结分账状态
        /// </summary>
        /// <param name="fundOverseaOrder"></param>
        /// <returns></returns>
        public async Task FillFinishSharingStatus(FundOverseaPayOrder fundOverseaOrder)
        {
            var filter = Filter.Eq(nameof(FundOverseaPayOrder.ID), fundOverseaOrder.ID);
            var update = Update.Set(nameof(FundOverseaPayOrder.FinishSharingStatus), fundOverseaOrder.FinishSharingStatus)
                .Set(nameof(FundOverseaPayOrder.FinishSharingTime), fundOverseaOrder.FinishSharingTime)
                .Set(nameof(FundOverseaPayOrder.UpdateTime), fundOverseaOrder.UpdateTime)
                .Set(nameof(FundOverseaPayOrder.RefundExpireTime), fundOverseaOrder.RefundExpireTime);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="statusList"></param>
        /// <returns></returns>
        public async Task<List<FundOverseaPayOrder>> GetOrdersByMchIdAndPayTime(long mallId, long mchId, int channel, string beginTime, string endTime,
          List<FundOverseaOrderState> statusList = null)
        {
            var filter = Filter.Where(p => p.MallId == mallId && p.MchId == mchId && p.PayChannel == channel);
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
                filter = filter & Filter.Where(p => statusList.Contains(p.Status));
            }

            var sort = Sort.Descending(p => p.PayTime);
            var projection = Projection.Include(nameof(FundOverseaPayOrder.OrderNo))
                   .Include(nameof(FundOverseaPayOrder.PayTarget))
                   .Include(nameof(FundOverseaPayOrder.PaymentOrderId))
                               .Include(nameof(FundOverseaPayOrder.OverseaAmount))
                               .Include(nameof(FundOverseaPayOrder.OrderAmount))
                               .Include(nameof(FundOverseaPayOrder.PayTime))
                               .Include(nameof(FundOverseaPayOrder.FinishSharingTime))
                               .Include(nameof(FundOverseaPayOrder.FinishSharingStatus))
                               .Include(nameof(FundOverseaPayOrder.Status))
                               .Include(nameof(FundOverseaPayOrder.GoodsInfoList))
                               .Include(nameof(FundOverseaPayOrder.FundOverseaOrderNo))
                               .Include(nameof(FundOverseaPayOrder.RefundExpireTime))
                               .Include(nameof(FundOverseaPayOrder.ID));

            return await this.GetListAsync(filter, projection, sort);
        }

        /// <summary>
        /// 更新出境单状态
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateFundOverseaOrderStatus(FundOverseaPayOrder fundOverseaPayOrder, string fundOverseaRecordId)
        {
            var filter = Filter.Eq(nameof(FundOverseaPayOrder.ID), fundOverseaPayOrder.ID);
            var update = Update.Set(nameof(FundOverseaPayOrder.Status), FundOverseaOrderState.Apply)
                .Set(nameof(FundOverseaPayOrder.SellerInfo), fundOverseaPayOrder.SellerInfo)
                .Set(nameof(FundOverseaPayOrder.PayeeInfo), fundOverseaPayOrder.PayeeInfo)
                .Set(nameof(FundOverseaPayOrder.FundOverseaRecordId), fundOverseaRecordId)
                .Set(nameof(FundOverseaPayOrder.ForeignCurrency), fundOverseaPayOrder.ForeignCurrency)
                .Set(nameof(FundOverseaPayOrder.UpdateTime), DateTime.Now);
            var result = await this.UpdateManyAsync(filter, update, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            return result.ModifiedCount != 0;//要求修改条数不能为0
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="refundPeriod"></param>
        /// <returns></returns>
        public async Task<List<FundOverseaPayOrder>> GetOutboundOrdersByMchId(long mallId, long mchId, int channel, int refundPeriod)
        {
            var filter = Filter.Where(p => p.MallId == mallId && p.MchId == mchId && p.PayChannel == channel
            && p.FinishSharingStatus == Enum.SharingStatus.FINISHED && p.RefundExpireTime < DateTime.Now
                       && (p.Status == FundOverseaOrderState.NotApply || p.Status == FundOverseaOrderState.Fail));
            var projection = Projection.Include(nameof(FundOverseaPayOrder.OrderNo))
                   .Include(nameof(FundOverseaPayOrder.PaymentOrderId))
                               .Include(nameof(FundOverseaPayOrder.OverseaAmount))
                               .Include(nameof(FundOverseaPayOrder.OrderAmount))
                               .Include(nameof(FundOverseaPayOrder.PayTime))
                               .Include(nameof(FundOverseaPayOrder.ID));
            return await this.GetListAsync(filter, projection);
        }

        /// <summary>
        /// 分页获取
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<FundOverseaPayOrder>> GetPage(FundOverseaPayOrder condition, QueryFundOverSeaStatus QueryStatus, int pageIndex, int pageSize)
        {
            var filter = GetSearchCondition(condition, QueryStatus);
            var skip = (pageIndex - 1) * pageSize;
            var sort = Sort.Descending(p => p.CreateTime);
            return await this.GetListAsync(filter, sort: sort, limit: pageSize, skip: skip);

        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        public async Task<long> GetTotalCount(FundOverseaPayOrder condition, QueryFundOverSeaStatus QueryStatus)
        {
            var filter = GetSearchCondition(condition, QueryStatus);
            return await this.CountAsync(filter);
        }

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="fundOverseaPayOrder"></param>
        /// <returns></returns>
        private FilterDefinition<FundOverseaPayOrder> GetSearchCondition(FundOverseaPayOrder fundOverseaPayOrder, QueryFundOverSeaStatus QueryStatus)
        {
            var filter = Filter.Eq(nameof(FundOverseaPayOrder.MallId), fundOverseaPayOrder.MallId);



            if (!string.IsNullOrEmpty(fundOverseaPayOrder.ID))
            {
                filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.ID), fundOverseaPayOrder.ID);
            }

            if (!string.IsNullOrEmpty(fundOverseaPayOrder.PaymentOrderId))
            {
                filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.PaymentOrderId), fundOverseaPayOrder.PaymentOrderId);
            }

            if (!string.IsNullOrEmpty(fundOverseaPayOrder.FundOverseaOrderNo))
            {
                filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.FundOverseaOrderNo), fundOverseaPayOrder.FundOverseaOrderNo);
            }

            if (!string.IsNullOrEmpty(fundOverseaPayOrder.TransactionId))
            {
                filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.TransactionId), fundOverseaPayOrder.TransactionId);
            }

            if (!string.IsNullOrEmpty(fundOverseaPayOrder.FundOverseaRecordId))
            {
                filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.FundOverseaRecordId), fundOverseaPayOrder.FundOverseaRecordId);
            }

            if (!string.IsNullOrEmpty(fundOverseaPayOrder.ChannelFundOverseaId))
            {
                filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.ChannelFundOverseaId), fundOverseaPayOrder.ChannelFundOverseaId);
            }

            if (fundOverseaPayOrder.ForeignCurrency != Enum.CurrencyType.None)
            {
                filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.ForeignCurrency), fundOverseaPayOrder.ForeignCurrency);
            }

            if (fundOverseaPayOrder.MchId > 0)
            {
                filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.MchId), fundOverseaPayOrder.MchId);
            }

            if (!string.IsNullOrEmpty(fundOverseaPayOrder.MchNo))
            {
                filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.MchNo), fundOverseaPayOrder.MchNo);
            }

            if (fundOverseaPayOrder.ExchangeStartRateTime != null)
            {
                filter = filter & Filter.Gt(nameof(FundOverseaPayOrder.ExchangeRateTime), fundOverseaPayOrder.ExchangeStartRateTime);
            }

            if (fundOverseaPayOrder.ExchangeEndRateTime != null)
            {
                filter = filter & Filter.Lt(nameof(FundOverseaPayOrder.ExchangeRateTime), fundOverseaPayOrder.ExchangeEndRateTime);
            }

            if (!string.IsNullOrEmpty(fundOverseaPayOrder.ChargeMchNo))
            {

                if (fundOverseaPayOrder.ChargeMchNo.Trim() == "服务商")
                {
                    filter = filter & Filter.Where(p => p.MchNo != p.ChargeMchNo);
                }
                else
                {
                    filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.ChargeMchNo), fundOverseaPayOrder.ChargeMchNo);
                }
            }

            #region 物流信息
            if (!string.IsNullOrEmpty(fundOverseaPayOrder.ExpressInfo?.ExpressCompanyName))
            {
                filter = filter & Filter.Where(l => l.ExpressInfo.ExpressCompanyName.Contains(fundOverseaPayOrder.ExpressInfo.ExpressCompanyName));
            }

            if (!string.IsNullOrEmpty(fundOverseaPayOrder.ExpressInfo?.CourierNumber))
            {
                filter = filter & Filter.Eq(nameof(fundOverseaPayOrder.ExpressInfo) + "." + nameof(fundOverseaPayOrder.ExpressInfo.CourierNumber), fundOverseaPayOrder.ExpressInfo.CourierNumber);
            }
            #endregion


            if (QueryStatus != QueryFundOverSeaStatus.None)
            {
                switch (QueryStatus)
                {
                    case QueryFundOverSeaStatus.CanApply:
                        filter = filter & Filter.Where(p => p.Status == FundOverseaOrderState.NotApply && p.FinishSharingStatus == SharingStatus.FINISHED
                      && p.RefundExpireTime < DateTime.Now);
                        break;
                    case QueryFundOverSeaStatus.Accept:
                        filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.Status), (int)QueryFundOverSeaStatus.Accept);
                        break;
                    case QueryFundOverSeaStatus.Success:
                        filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.Status), (int)QueryFundOverSeaStatus.Success);
                        break;
                    case QueryFundOverSeaStatus.Fail:
                        filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.Status), (int)QueryFundOverSeaStatus.Fail);
                        break;
                    case QueryFundOverSeaStatus.Locked:
                        filter = filter & Filter.Where(p => p.Status == FundOverseaOrderState.NotApply && p.FinishSharingStatus != SharingStatus.FINISHED);
                        break;
                    case QueryFundOverSeaStatus.NotOverRefundPeriod:
                        filter = filter & Filter.Where(p => p.Status == FundOverseaOrderState.NotApply && p.FinishSharingStatus == SharingStatus.FINISHED
                        && p.RefundExpireTime >= DateTime.Now);
                        break;
                }
            }

            if (fundOverseaPayOrder.Status != Enum.FundOversea.FundOverseaOrderState.None)
            {
                filter = filter & Filter.Eq(nameof(FundOverseaPayOrder.Status), (int)fundOverseaPayOrder.Status);
            }
            //商品信息
            if (fundOverseaPayOrder.GoodsInfoList != null && fundOverseaPayOrder.GoodsInfoList.Count > 0 && !string.IsNullOrEmpty(fundOverseaPayOrder.GoodsInfoList.FirstOrDefault()?.GoodsName))
            {
                filter = filter & Filter.Where(l => l.GoodsInfoList.Any(p => p.GoodsName.Contains(fundOverseaPayOrder.GoodsInfoList.FirstOrDefault().GoodsName)));
            }

            //收款人识别号
            if (!string.IsNullOrEmpty(fundOverseaPayOrder.PayeeInfo?.PayeeId))
            {
                filter = filter & Filter.Eq(nameof(fundOverseaPayOrder.PayeeInfo) + "." + nameof(fundOverseaPayOrder.PayeeInfo.PayeeId), fundOverseaPayOrder.PayeeInfo.PayeeId);
            }

            //卖家信息，境外卖家经营主体名称
            if (!string.IsNullOrEmpty(fundOverseaPayOrder.SellerInfo?.OverseaBusinessName))
            {
                filter = filter & Filter.Eq(nameof(fundOverseaPayOrder.SellerInfo) + "." + nameof(fundOverseaPayOrder.SellerInfo.OverseaBusinessName), fundOverseaPayOrder.SellerInfo.OverseaBusinessName);
            }
            return filter;
        }
    }
}
