using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.Code;
using Mc.AppStore.Entity;
using Mc.AppStore.MP.Repository;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.AppStore.Enum;
using System.Linq.Expressions;


namespace Mc.AppStore.MP.Business
{
    /// <summary>
    /// 商场插件管理
    /// </summary>
    public class PluginOrderBusiness
    {
        private static readonly PluginOrderRepository pluginOrderRepository =
            MongoDB.Repository.RepositoryContainer.Resolve<PluginOrderRepository>();

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<PluginOrder> GetModel(long id)
        {
            return await pluginOrderRepository.Get(id);
        }

        /// <summary>
        /// 更新插件信息
        /// </summary>
        /// <param name="mallPlugIn"></param>
        /// <returns></returns>
        public static async Task UpdatePluginOrder(PluginOrder mallPlugIn)
        {
            await pluginOrderRepository.UpdatePluginOrder(mallPlugIn);
        }

        /// <summary>
        /// 新增插件信息
        /// </summary>
        /// <param name="mallPlugIn"></param>
        /// <returns></returns>
        public static async Task AddMallPluginOrder(PluginOrder mallPlugIn)
        {
            await pluginOrderRepository.AddMallPluginOrder(mallPlugIn);
        }

        /// <summary>
        /// 插件是否已添加
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public static async Task<bool> IsExistPluginOrder(long mallID, long pid)
        {
            return await pluginOrderRepository.IsExistPluginOrder(mallID, pid);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public static async Task UpdateStatus(long id, OrderStatus status, string remark)
        {
            await pluginOrderRepository.UpdateStatus(id, status, remark);
        }

        /// <summary>
        /// 根据商场查询所选择插件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<PluginOrder>> GetMallPlugInListByMallID(long? mallID, long? mallPluginID = null)
        {
            return await pluginOrderRepository.GetListByMallID(mallID, mallPluginID);
        }

        /// <summary>
        /// 批量更新插件过期状态
        /// </summary>
        /// <returns></returns>
        public static async Task UpdateExpiredPluginOrder()
        {
            await pluginOrderRepository.UpdateExpiredPluginOrder();
        }

        /// <summary>
        /// 是否已享受免费试用版本
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public static async Task<bool> IsFreeUse(long mallID, long pid)
        {
            return await pluginOrderRepository.ExistsAsync(e => e.MallID == mallID && e.PID == pid && e.Status != OrderStatus.Cancel && e.IsFree);
        }

        /// <summary>
        /// 查询最新的插件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public static async Task<PluginOrder> GetLastPlugIn(long pid,long mallPluginID)
        {
            return await pluginOrderRepository.GetAsync(PluginOrderRepository.Filter.Where(e => e.MallPluginID == mallPluginID && e.PID == pid && e.Status != OrderStatus.Cancel), sort: PluginOrderRepository.Sort.Descending(e => e.CreateTime));
        }

        /// <summary>
        /// 更改服务金额
        /// </summary>
        /// <param name="oid"></param>
        /// <param name="amount"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateAmount(long oid, double amount, string remark)
        {
            var updator = PluginOrderRepository.Update.Set(e => e.Price, amount).Set(e => e.PriceRemark, remark);
            var result = await pluginOrderRepository.UpdateOneAsync(PluginOrderRepository.Filter.Where(e => e.ID == oid), updator, writeConcern: WriteConcern.Acknowledged);
            return result.ModifiedCount > 0;
        }

        /// <summary>
        /// 修改结算状态
        /// </summary>
        /// <param name="oid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateSettleStatus(long oid, SettlementStatus status = SettlementStatus.Settled)
        {
            var result = await pluginOrderRepository.UpdateOneAsync(PluginOrderRepository.Filter.Where(e => e.ID == oid), PluginOrderRepository.Update.Set(e => e.SettlementStatus, status), writeConcern: WriteConcern.Acknowledged);
            return result.ModifiedCount > 0;
        }

        /// <summary>
        /// 修改流水信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateSettleStruct(PluginOrder order)
        {
            var result = await pluginOrderRepository.UpdateOneAsync(PluginOrderRepository.Filter.Where(e => e.ID == order.ID), PluginOrderRepository.Update.Set(e => e.SettlementList, order.SettlementList).Set(e => e.PaymentList, order.PaymentList), writeConcern: WriteConcern.Acknowledged);
            return result.ModifiedCount > 0;
        }

        /// <summary>
        /// 根据商场查询所选择插件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<PluginOrder>> GetListByMallPluginID(long mallID, long mallPluginID)
        {
            return await pluginOrderRepository.GetListByMallPluginID(mallID, mallPluginID);
        }

        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <param name="mallPluginId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<PluginOrder>,long>> GetOrderList(long mallPluginId, int pageIndex = 1, int pageSize = 10){
            var count = await pluginOrderRepository.CountAsync(e=>e.MallPluginID == mallPluginId);

            var list = await pluginOrderRepository.GetListAsync(PluginOrderRepository.Filter.Where(e => e.MallPluginID == mallPluginId), sort: PluginOrderRepository.Sort.Descending(e => e.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<PluginOrder>, long>(list,count);
        }


        /// <summary>
        /// 查询订单列表
        /// </summary>
        /// <param name="mallPluginId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<List<PluginOrder>> GetOrderList(long? mallPluginID, long? mallID, long? pluginID, string keyWord, OrderStatus? status, string pluginTypeID, SettlementStatus? settlementStatus)
        {
            var filterdef = PluginOrderRepository.Filter;
            var filter = filterdef.Where(e => true);
            if (mallPluginID.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.MallPluginID == mallPluginID));
            }
            if (mallID.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.MallID == mallID));
            }
            if (pluginID.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.PID == pluginID));
            }
            if (status.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.Status == status));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.OrderNo.Contains(keyWord)));
            }
            if (!string.IsNullOrEmpty(pluginTypeID))
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.PPlugInTypeID == pluginTypeID));
            }
            if (settlementStatus.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.SettlementStatus == settlementStatus));
            }
            return await pluginOrderRepository.GetListAsync(filter, sort: PluginOrderRepository.Sort.Descending(e => e.CreateTime));
        }

        /// <summary>
        /// 修改合同编号
        /// </summary>
        /// <param name="oid"></param>
        /// <param name="contractNo"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateContractNo(long oid, string contractNo, string remark)
        {
            var updator = PluginOrderRepository.Update.Set(e => e.ContractNo, contractNo).Set(e => e.ContractNoRemark, remark);
            var result = await pluginOrderRepository.UpdateOneAsync(PluginOrderRepository.Filter.Where(e => e.ID == oid), updator, writeConcern: WriteConcern.Acknowledged);
            return result.ModifiedCount > 0;
        }


        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pluginID"></param>
        /// <param name="keyWord"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<PluginOrder>, long>> GetOrderList(long? mallID, long? pluginID, string keyWord, OrderStatus? status,string pluginTypeID, SettlementStatus? settlementStatus, int pageIndex = 1, int pageSize = 10)
        {

            var filterdef = PluginOrderRepository.Filter;
            var filter = filterdef.Where(e=>true);
            if(mallID.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.MallID == mallID));
            }
            if (pluginID.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.PID == pluginID));
            }
            if (status.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.Status == status));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.OrderNo.Contains(keyWord)));
            }
            if(!string.IsNullOrEmpty(pluginTypeID))
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.PPlugInTypeID == pluginTypeID));
            }
            if(settlementStatus.HasValue)
            {
                filter = filterdef.And(filter, filterdef.Where(e => e.SettlementStatus == settlementStatus));
            }
            var count = await pluginOrderRepository.CountAsync(filter);

            var list = await pluginOrderRepository.GetListAsync(filter, sort: PluginOrderRepository.Sort.Descending(e => e.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<PluginOrder>, long>(list, count);
        }

        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<PluginOrder>, long>> GetPluginOrderList(long mallID, string orderNo, long? pID, OrderStatus? orderStatus, SettlementStatus? settlementStatus, int pageIndex = 1, int pageSize = 10)
        {
            return await pluginOrderRepository.GetPluginOrderList(mallID, orderNo, pID, orderStatus, settlementStatus, pageIndex, pageSize);
        }
    }
}
