using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(FundOverseaPayOrderRepository))]
    public class FundOverseaPayOrderRepository : BaseRepositoryAsync<FundOverseaPayOrder, string>
    {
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
        /// 获取分享
        /// </summary>
        /// <param name="fundOverseaPayOrder"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Pager<FundOverseaPayOrder>> GetFundOverseaOrderList(FundOverseaPayOrder fundOverseaPayOrder, QueryFundOverSeaStatus QueryStatus, int pageSize, int pageIndex)
        {
            var filter = GetSearchCondition(fundOverseaPayOrder, QueryStatus);
            var skip = (pageIndex - 1) * pageSize;
            var limit = pageSize;
            var data = await this.GetListAsync(filter, null, Sort.Descending(l => l.ID), limit, skip);
            var count = await this.CountAsync(filter);
            var result = new Pager<FundOverseaPayOrder>();
            result.Data = data;
            result.PageIndex = pageIndex;
            result.PageSize = pageSize;
            result.TotalCount = count;
            return result;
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
