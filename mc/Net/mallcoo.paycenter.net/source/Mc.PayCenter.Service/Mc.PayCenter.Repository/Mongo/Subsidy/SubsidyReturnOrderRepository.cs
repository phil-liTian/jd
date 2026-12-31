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
    [DependencyIoc(typeof(ISubsidyReturnOrderRepository))]
    public class SubsidyReturnOrderRepository : PayCenterBaseRepository<SubsidyReturnOrder, string>, ISubsidyReturnOrderRepository
    {
        /// <summary>
        /// 获取补差回退订单数据
        /// </summary>
        /// <param name="lists"></param>
        /// <returns></returns>
        public async Task<List<SubsidyReturnOrder>> GetSubsidyReturnOrderList(List<string> lists)
        {
            var filter = Filter.In(nameof(SubsidyReturnOrder.RefundOrderId), lists);
            var refundOrderList = await this.GetListAsync(filter);
            //处理数据，分组显示最新一条
            var group = refundOrderList.GroupBy(l => l.RefundOrderId).Select(l =>
            {
                return l.OrderByDescending(m => m.CreateTime).FirstOrDefault();
            });
            return group.ToList();
        }

        /// <summary>
        /// 更新补差回退状态
        /// </summary>
        /// <param name="subsidyReturnOrder"></param>
        /// <returns></returns>
        public Task UpdateReturnData(SubsidyReturnOrder subsidyReturnOrder)
        {
            subsidyReturnOrder.SetCommonData();
            var filter = Filter.Eq(nameof(SubsidyReturnOrder.ID), subsidyReturnOrder.ID);
            var update = Update.Set(nameof(SubsidyReturnOrder.SettlementUseReturnData), subsidyReturnOrder.SettlementUseReturnData)
                .Set(nameof(SubsidyReturnOrder.ChannelSubsidyReturnOrderData), subsidyReturnOrder.ChannelSubsidyReturnOrderData)
                .Set(nameof(SubsidyReturnOrder.SubsidyReturnCombineStatus), subsidyReturnOrder.SubsidyReturnCombineStatus)
                .Set(nameof(SubsidyReturnOrder.SubsidyReturnCombineCompleteTime), subsidyReturnOrder.SubsidyReturnCombineCompleteTime);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 获取完成补差回退的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<List<SubsidyReturnOrder>> GetCompleteSubsidyReturnOrders(long mallId, string beginTime, string endTime, long accountId)
        {
            var filter = Filter.Eq(nameof(SubsidyReturnOrder.MallId), mallId)
                      & Filter.Eq(nameof(SubsidyReturnOrder.ShopMchId), accountId)
                      & Filter.Eq(nameof(SubsidyReturnOrder.SubsidyReturnCombineStatus), SubsidyReturnCombineStatus.Success)
                      & Filter.Gte(nameof(SubsidyReturnOrder.SubsidyReturnCombineCompleteTime), DateTime.Parse(beginTime + " 00:00:00"))
                      & Filter.Lte(nameof(SubsidyReturnOrder.SubsidyReturnCombineCompleteTime), DateTime.Parse(endTime + " 23:59:59"));
            return await this.GetListAsync(filter);
        }

        /// <summary>
        /// 获取完成补差回退的渠道订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<List<SubsidyReturnOrder>> GetCompleteChannelSubsidyReturnOrders(long mallId, string beginTime, string endTime, long accountId, int channel)
        {
            var filter = Filter.Eq(nameof(SubsidyReturnOrder.MallId), mallId)
                      & Filter.Eq(nameof(SubsidyReturnOrder.ShopMchId), accountId)
                      & Filter.Eq(nameof(SubsidyReturnOrder.Channel), channel)
                      & Filter.Eq(nameof(SubsidyReturnOrder.SubsidyReturnCombineStatus), SubsidyReturnCombineStatus.Success)
                      & Filter.Gte(nameof(SubsidyReturnOrder.SubsidyReturnCombineCompleteTime), DateTime.Parse(beginTime + " 00:00:00"))
                      & Filter.Lte(nameof(SubsidyReturnOrder.SubsidyReturnCombineCompleteTime), DateTime.Parse(endTime + " 23:59:59"));
            return await this.GetListAsync(filter);
        }

    }
}
