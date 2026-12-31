using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Lease
{
    /// <summary>
    /// 物品租借订单
    /// </summary>
    public class LeaseOrderRepo : CustomBaseRepository_Mongo<LeaseOrder, long>
    {
        public async Task ChangeStatusByOrderNoAsync(LeaseOrder entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Update
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Logs, entity.Logs)
                );
        }
        public async Task ChangeUFStatusByOrderNoAsync(LeaseOrder entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Update
                .Set(o => o.UFStatus, entity.UFStatus)
                .Set(o => o.UFUseBonus, entity.UFUseBonus)
                .Set(o => o.UFPayOrderID, null)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Logs, entity.Logs)
                );
        }
        /// <summary>
        /// 退款  更新状态为退款中，修改退款单号refundOrderID
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Refund(LeaseOrder entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.Status, LeaseOrderStatus.Refunding)
                .Set(o => o.refundOrderID, entity.refundOrderID)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.RemandTime, entity.RemandTime)
                .Set(o => o.RefundTime, entity.RefundTime)
                .Set(o => o.Logs, entity.Logs)
                );
        }


        /// <summary>
        /// 退款失败  更新状态为退款失败，修改退款单号refundOrderID
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task RefundFaild(LeaseOrder entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.Status, LeaseOrderStatus.RefundFailed)
                .Set(o => o.refundOrderID, entity.refundOrderID)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Logs, entity.Logs)
                );
        }

        /// <summary>
        /// 获取待归还订单 - 按归还截止时间
        /// </summary>
        /// <param name="span"></param>
        /// <returns></returns>
        public async Task<List<LeaseOrder>> GetWaitRemandList(DateTime tagTimeStart,DateTime tagTimeEnd)
        {
            var filter = Filter.Eq(o => o.Status, LeaseOrderStatus.WaitRemand);
            filter = Filter.And(filter, Filter.Exists(o => o.RemandLimitTime, true));
            filter = Filter.And(filter, Filter.Gte(o => o.RemandLimitTime, tagTimeStart));
            filter = Filter.And(filter, Filter.Lt(o => o.RemandLimitTime, tagTimeEnd));
            return await GetListAsync(filter);
        }
    }
}
