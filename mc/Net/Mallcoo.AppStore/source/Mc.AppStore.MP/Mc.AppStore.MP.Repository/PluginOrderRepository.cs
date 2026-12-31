using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.BaseRepository.Mongo;
using Mc.AppStore.Code;
using Mc.AppStore.Entity;
using MongoDB.Driver;
using Mc.AppStore.Enum;

namespace Mc.AppStore.MP.Repository
{
    public class PluginOrderRepository : AppStoreBaseRepository_Mongo<PluginOrder, long>
    {
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PluginOrder> Get(long id)
        {
            return await base.GetAsync(e => e.ID == id);
        }

        /// <summary>
        /// 更新插件信息
        /// </summary>
        /// <param name="mallPlugIn"></param>
        /// <returns></returns>
        public async Task UpdatePluginOrder(PluginOrder pluginOrder)
        {
            var updator = Builders<PluginOrder>.Update.Set(e => e.StartTime, pluginOrder.StartTime)
                .Set(e => e.EndTime, pluginOrder.EndTime)
                .Set(e => e.PName, pluginOrder.PName)
                 .Set(e => e.PSerialNo, pluginOrder.PSerialNo)
                .Set(e => e.IsFree, pluginOrder.IsFree).Set(e => e.Remark, pluginOrder.Remark)
                .Set(e => e.UpdateTime, pluginOrder.UpdateTime)
                .Set(e => e.Updator, pluginOrder.Updator).Set(e => e.UpdatorID, pluginOrder.UpdatorID);
            await base.UpdateOneAsync(e => e.ID == pluginOrder.ID, updator);
        }

        /// <summary>
        /// 新增插件信息
        /// </summary>
        /// <param name="mallPlugIn"></param>
        /// <returns></returns>
        public async Task AddMallPluginOrder(PluginOrder mallPlugIn)
        {
            await base.InsertAsync(mallPlugIn);
        }

        /// <summary>
        /// 插件是否已添加
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<bool> IsExistPluginOrder(long mallID,long pid)
        {
            return await base.ExistsAsync(Filter.Where(e => e.MallID == mallID && e.PID == pid && e.Status != OrderStatus.Cancel));
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public async Task UpdateStatus(long id,OrderStatus status, string remark)
        {
           await base.UpdateOneAsync(e => e.ID == id, Builders<PluginOrder>.Update.Set(e => e.Status, status).Set(e => e.OrderStatusRemark, remark));
        }

        /// <summary>
        /// 根据商场查询所选择插件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<PluginOrder>> GetListByMallID(long? mallID, long? mallPluginID = null)
        {
            var filter = Filter.Where(e => e.Status != OrderStatus.Cancel);
            if (mallPluginID.HasValue)
            {
                filter = Filter.Where(e => e.MallPluginID == mallPluginID);
                if (mallID.HasValue && mallID.Value > 0)
                {
                    filter = Filter.And(filter, Filter.Where(e => e.MallID == mallID));
                }
                return await base.GetListAsync(filter, sort: Sort.Descending(e => e.CreateTime));
            }
            if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.MallID == mallID));
            }
            
            return await base.GetListAsync(filter, sort:Sort.Descending(e => e.Status).Descending(e=>e.CreateTime));
        }

        /// <summary>
        /// 批量更新插件过期状态
        /// </summary>
        /// <returns></returns>
        public async Task UpdateExpiredPluginOrder()
        {
            var filter = Filter.Where(e => e.Status == OrderStatus.NoPayed && e.EndTime <= DateTime.Today);
            await base.UpdateManyAsync(filter, Builders<PluginOrder>.Update.Set(e => e.Status, OrderStatus.Expired));
        }


        /// <summary>
        /// 根据商场查询所选择插件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<PluginOrder>> GetListByMallPluginID(long mallID, long mallPluginID)
        {
            var filter = Filter.Where(e => e.Status != OrderStatus.Cancel && e.MallID == mallID && e.MallPluginID == mallPluginID);

            return await base.GetListAsync(filter, sort: Sort.Descending(e => e.CreateTime), readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Tuple<List<PluginOrder>, long>> GetPluginOrderList(long mallID,string orderNo, long? pID, OrderStatus? orderStatus, SettlementStatus? settlementStatus, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(e =>e.MallID == mallID);
            if (!string.IsNullOrEmpty(orderNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.OrderNo.Contains(orderNo)));
            }
            if (pID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.PID == pID));
            }
            if (orderStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.Status == orderStatus));
            }
            if (settlementStatus.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.SettlementStatus == settlementStatus));
            }

            var count = await base.CountAsync(filter);
            var list = await base.GetListAsync(filter, sort: Sort.Descending(e => e.Status).Descending(e => e.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);

            return new Tuple<List<PluginOrder>, long>(list,count);
        }
    }
}
