using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IFinishSharingOrderRepository))]
    public class FinishSharingOrderRepository : PayCenterBaseRepository<FinishSharingOrder, string>, IFinishSharingOrderRepository
    {
        /// <summary>
        /// 添加完结分账
        /// </summary>
        /// <param name="sharingOrder"></param>
        /// <returns></returns>
        public async Task Add(FinishSharingOrder sharingOrder)
        {

            
            await this.InsertAsync(sharingOrder);
        }

        /// <summary>
        /// 更新渠道分账单号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="sharingOrderNo"></param>
        /// <returns></returns>
        public async Task FillSharingNo(string id, FinishSharingOrder sharingOrder)
        {
            var filter = Filter.Eq(nameof(FinishSharingOrder.ID), id);
            var update = Update.Set(nameof(FinishSharingOrder.SharingNo), sharingOrder.SharingNo)
                .Set(nameof(FinishSharingOrder.FinishSharingTime), DateTime.Now)
                .Set(nameof(FinishSharingOrder.ChannelFinishSharing), sharingOrder.ChannelFinishSharing)
                .Set(nameof(FinishSharingOrder.SharingStatus), sharingOrder.SharingStatus);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 更新完结分账的相关状态
        /// </summary>
        /// <param name="sharingOrder"></param>
        /// <returns></returns>
        public async Task FillSharingStatus(FinishSharingOrder sharingOrder)
        {
            var filter = Filter.Eq(nameof(FinishSharingOrder.ID), sharingOrder.ID);
            var update = Update.Set(nameof(FinishSharingOrder.SharingStatus), sharingOrder.SharingStatus)
                .Set(nameof(FinishSharingOrder.CloseReason), sharingOrder.CloseReason)
                .Set(nameof(FinishSharingOrder.ChannelFinishSharingQuery), sharingOrder.ChannelFinishSharingQuery)
                .Set(nameof(FinishSharingOrder.StatusUpdateDate), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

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
        /// 根据支付中心订单号获取完结分账单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task<FinishSharingOrder> GetOrderByPayOrderId(string payOrderId)
        {
            var filter = Filter.Eq(nameof(FinishSharingOrder.PayOrderId), payOrderId);
            return await this.GetAsync(filter);
        }
    }
}
