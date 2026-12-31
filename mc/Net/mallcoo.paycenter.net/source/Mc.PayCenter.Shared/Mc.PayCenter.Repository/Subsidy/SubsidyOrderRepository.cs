using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(SubsidyOrderRepository))]
    public class SubsidyOrderRepository : BaseRepositoryAsync<SubsidyOrder, String>
    {
        /// <summary>
        /// 获取补差订单相关数据
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<SubsidyOrder>> GetSubsidyOrderList(SubsidyOrder condition, int pageIndex, int pageSize, int status, string startCreateTime, string endCreateTime)
        {
            Pager<SubsidyOrder> result = new Pager<SubsidyOrder>();
            var filter = Filter.Eq(nameof(SubsidyOrder.MallId), condition.MallId);
            if (!string.IsNullOrEmpty(condition.ID))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.ID), condition.ID);
            }

            if (!string.IsNullOrEmpty(condition.SubsidyOrderNo))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.SubsidyOrderNo), condition.SubsidyOrderNo);
            }

            if (!string.IsNullOrEmpty(condition.PayOrderId))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.PayOrderId), condition.PayOrderId);
            }

            if (!string.IsNullOrEmpty(condition.SubMchId))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.SubMchId), condition.SubMchId);
            }

            //补差中
            if (status == 1)
            {
                SubsidyDataStatus[] subsiding = new SubsidyDataStatus[]
                {
                    SubsidyDataStatus.None,
                    SubsidyDataStatus.WaitData,
                    SubsidyDataStatus.DataComplete,
                    SubsidyDataStatus.Processing
                };
                SubsidiesStatus[] channelSubsiding = new SubsidiesStatus[]
                {
                    SubsidiesStatus.None
                };
                SubsidyCombineStatus[] subsidyCombineStatuses = new SubsidyCombineStatus[] {
                    SubsidyCombineStatus.Subsiding,
                };

                filter = filter & (
                   (Filter.In(nameof(SubsidyOrder.SettlementSubsidy) + "." + nameof(SubsidyOrder.SettlementSubsidy.SubsidyDataStatus), subsiding) &
                    Filter.In(nameof(SubsidyOrder.PayChannelSubsidy) + "." + nameof(SubsidyOrder.PayChannelSubsidy.SubsidiesStatus), channelSubsiding) &
                    Filter.Ne(nameof(SubsidyOrder.SharingChannel), PayChannel.AllInSharing)) |
                    Filter.In(nameof(SubsidyOrder.SubsidyCombineStatus), subsidyCombineStatuses));
            }

            //补差失败
            if (status == 2)
            {
                SubsidyDataStatus[] subsiding = new SubsidyDataStatus[] { SubsidyDataStatus.FundNotEnough, SubsidyDataStatus.Fail, SubsidyDataStatus.FundRoolBack };
                SubsidiesStatus[] channelSubsiding = new SubsidiesStatus[] { SubsidiesStatus.FAIL, SubsidiesStatus.REFUND };
                filter = filter & (
                         Filter.In("SettlementSubsidy.SubsidyDataStatus", subsiding) |
                         Filter.In("PayChannelSubsidy.SubsidiesStatus", channelSubsiding) |
                         Filter.Eq("SubsidyCombineStatus", SubsidyCombineStatus.SubsidyFail));
            }

            //补差成功
            if (status == 3)
            {
                SubsidyDataStatus[] subsiding = new SubsidyDataStatus[] { SubsidyDataStatus.Complete };

                SubsidiesStatus[] channelSubsiding = new SubsidiesStatus[] { SubsidiesStatus.SUCCESS };
                filter = filter & (
                         (Filter.Eq("SettlementSubsidy.SubsidyDataStatus", SubsidyDataStatus.Complete) &
                         Filter.Eq("PayChannelSubsidy.SubsidiesStatus", SubsidiesStatus.SUCCESS)) |
                         Filter.Eq("SubsidyCombineStatus", SubsidyCombineStatus.SubsidySucces));
            }
            //待补差
            if (status == 4)
            {
                filter = filter & (
                             Filter.Eq("SubsidyCombineStatus", SubsidyCombineStatus.SubsidyWait));
            }

            if (!string.IsNullOrEmpty(startCreateTime))
            {
                DateTime beginTime = DateTime.Now;
                if (DateTime.TryParse(startCreateTime, out beginTime))
                {
                    filter = filter & Filter.Gte(nameof(SubsidyOrder.CreateTime), beginTime);
                }
            }
            if (!string.IsNullOrEmpty(endCreateTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(endCreateTime, out endTime))
                {
                    filter = filter & Filter.Lte(nameof(SubsidyOrder.CreateTime), endTime);
                }
            }
            var skip = (pageIndex - 1) * pageSize;
            var sort = Sort.Descending(nameof(SubsidyOrder.CreateTime));
            result.Data = await this.GetListAsync(filter, sort: sort, limit: pageSize, skip: skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }

        /// <summary>
        /// 通过订单Id，获取补差订单表
        /// </summary>
        /// <param name="lists"></param>
        /// <returns></returns>
        public Task<List<SubsidyOrder>> GetSubsidyOrders(List<string> lists)
        {
            var filter = Filter.In(nameof(SubsidyOrder.PayOrderId), lists);
            return this.GetListAsync(filter);
        }

        /// <summary>
        /// 将补差订单置为已重试
        /// </summary>
        /// <param name="subsidyOrder"></param>
        /// <returns></returns>
        public async Task<bool> SetSubsidyRetried(SubsidyOrder subsidyOrder)
        {
            var filter = Filter.Eq(nameof(SubsidyOrder.ID), subsidyOrder.ID);
            var update = Update.Set(nameof(SubsidyOrder.IsRetried), true);
            var result = await this.UpdateOneAsync(filter, update);
            return true;
        }

        /// <summary>
        /// 通过支付单订单号获取补差订单
        /// </summary>
        /// <returns></returns>
        public async Task<SubsidyOrder> GetSubsidyOrderByPayOrderId(string payOrderId)
        {
            var filter = Filter.Eq(nameof(SubsidyOrder.PayOrderId), payOrderId);
            var sort = Sort.Descending(nameof(SubsidyOrder.CreateTime));
            return await this.GetAsync(filter, sort: sort);
        }


        /// <summary>
        /// 获取补差统计金额
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="status"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<long> GettSubsidyStatisticsAmountAsync(SubsidyOrder condition, int status, string startCreateTime, string endCreateTime)
        {

            //补差成功金额
            long amount = 0;
            //补差非成功状态
            if (status == 1 || status == 2)
            {
                return amount;
            }
            var filter = Filter.Eq(nameof(SubsidyOrder.MallId), condition.MallId);
            if (!string.IsNullOrEmpty(condition.ID))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.ID), condition.ID);
            }

            if (!string.IsNullOrEmpty(condition.SubsidyOrderNo))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.SubsidyOrderNo), condition.SubsidyOrderNo);
            }

            if (!string.IsNullOrEmpty(condition.PayOrderId))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.PayOrderId), condition.PayOrderId);
            }

            if (!string.IsNullOrEmpty(condition.SubMchId))
            {
                filter = filter & Filter.Eq(nameof(SubsidyOrder.SubMchId), condition.SubMchId);
            }

            if (!string.IsNullOrEmpty(startCreateTime))
            {
                DateTime beginTime = DateTime.Now;
                if (DateTime.TryParse(startCreateTime, out beginTime))
                {
                    filter = filter & Filter.Gte(nameof(SubsidyOrder.CreateTime), beginTime);
                }

            }
            if (!string.IsNullOrEmpty(endCreateTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(endCreateTime, out endTime))
                {

                    filter = filter & Filter.Lte(nameof(SubsidyOrder.CreateTime), endTime);
                }
            }
            //补差成功
            filter = filter & (
                          (Filter.Eq("SettlementSubsidy.SubsidyDataStatus", SubsidyDataStatus.Complete) &
                          Filter.Eq("PayChannelSubsidy.SubsidiesStatus", SubsidiesStatus.SUCCESS)) |
                           Filter.Eq("SubsidyCombineStatus", SubsidyCombineStatus.SubsidySucces));

            var project = Projection.Include(nameof(SubsidyOrder.ID)).Include(nameof(SubsidyOrder.Amount));
            var data = await this.GetListAsync(filter, project);
            if (data != null && data.Count > 0)
            {
                amount = data.Sum(p => p.Amount);
            }
            return amount;
        }



        /// <summary>
        /// 通过订单Id，获取补差订单表
        /// </summary>
        /// <param name="lists"></param>
        /// <returns></returns>
        public Task<SubsidyOrder> GetBySubsidyOrderIdAndMallId(long mallId, string subsidyOrderId)
        {
            var filter = Filter.Eq(nameof(SubsidyOrder.MallId), mallId)
                      & Filter.Eq(nameof(SubsidyOrder.ID), subsidyOrderId);
            return this.GetAsync(filter, readPreference: ReadPreference.Primary);
        }
    }
}
