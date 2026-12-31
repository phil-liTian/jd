using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Incentive.Service.Repository.Record
{
    /// <summary>
    /// 满赠订单-异步仓储
    /// </summary>
    public class IncentiveOrderRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<IncentiveOrder, long>
    {
        /// <summary>
        /// 根据ID获取满赠参与记录实体
        /// </summary>
        /// <param name="groupID">groupID</param>
        /// <param name="mid">MallID</param>
        /// <param name="uid">UserID</param>
        /// <param name="id">满赠参与记录主键ID</param>
        /// <returns></returns>
        public async Task<IncentiveOrder> GetByID(long groupID, long mid, long uid, long id)
        {
            var filter = Filter.Where(x => x.ID == id && (x.MallID == mid || x.GroupID == groupID) && x.UserID == uid);
            return await GetAsync(filter: filter);
        }

        /// <summary>
        /// 查询某个交易单是否在线上已参与过满赠
        /// </summary>
        /// <param name="tradeID">消费小票tradeID</param>
        /// <returns></returns>
        public async Task<bool> IsJoinForTradeID(long mid, string tradeID)
        {
            var filter = Filter.Where(x => x.MallID == mid && x.State == Enum.StateType.Normal
            && x.OrderState != Enum.OrderStateType.Fail
            && (x.ReturnOrderState == Enum.ReturnOrderStateType.None
            || x.ReturnOrderState == Enum.ReturnOrderStateType.Process || x.ReturnOrderState == Enum.ReturnOrderStateType.ReturnFail));
            filter = Filter.And(filter, Filter.ElemMatch<SmallTicket>(x => x.SmallTicketList, f => f.InnerSerialID == tradeID));
            //注：ReturnOrderState（退单状态），只有0（未退单）、1（退单中）、5（退单失败）的消费小票才属于已使用，其它属于未使用
            //OrderState（下单状态）：3（下单失败）的小票属于未使用
            var projection = Projection.Include(x => x.ID);

            var result = await GetAsync(filter: filter, projection: projection);
            if (result != null && result.ID > 0)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 获取当前用户在当前商场下的当前满赠所有已经使用过的小票信息
        /// </summary>
        /// <param name="uid">UserID</param>
        /// <param name="midList">MallID集合</param>
        /// <param name="ibrID">满赠基础表主键ID</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> GetSTUseListByMallAndIBR(long uid, List<long> midList, long ibrID)
        {
            return await GetSTUseList(uid, midList, ibrID);
        }

        /// <summary>
        /// 获取当前用户所有已使用的小票信息
        /// </summary>
        /// <param name="uid">UserID</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> GetSTUseListByUser(long uid)
        {
            return await GetSTUseList(uid);
        }

        /// <summary>
        /// 获取当前用户在当前商场下的当前满赠所有已经使用过的小票信息
        /// </summary>
        /// <param name="uid">UserID</param>
        /// <param name="midList">MallID集合</param>
        /// <param name="ibrID">满赠基础表主键ID</param>
        /// <returns></returns>
        private async Task<List<IncentiveOrder>> GetSTUseList(long uid, List<long> midList = null, long ibrID = 0)
        {
            var filter = Filter.Where(x => x.UserID == uid && x.State == Enum.StateType.Normal
                                           && x.OrderState != Enum.OrderStateType.Fail
                                           && (x.ReturnOrderState == Enum.ReturnOrderStateType.None
                                               || x.ReturnOrderState == Enum.ReturnOrderStateType.Process || x.ReturnOrderState == Enum.ReturnOrderStateType.ReturnFail));

            if (midList != null && midList.Count > 0)
            {
                filter &= Filter.Where(x => midList.Contains(x.MallID));
            }
            if (ibrID > 0)
            {
                filter &= Filter.Where(x => x.IBRID == ibrID);
            }

            var projection = Projection.Include("SmallTicketList.InnerID");
            //注：ReturnOrderState（退单状态），只有0（未退单）、1（退单中）、5（退单失败）的消费小票才属于已使用，其它属于未使用
            //OrderState（下单状态）：3（下单失败）的小票属于未使用
            return await GetListAsync(filter: filter, projection: projection);
        }

        /// <summary>
        /// 获取该用户在当前满赠详细规则下指定时间范围内的参与次数
        /// </summary>
        /// <param name="groupID"></param>
        /// <param name="mid">MallID</param>
        /// <param name="uid">UserID</param>
        /// <param name="ibrID">满赠基础规则主键ID</param>
        /// <param name="iarID">满赠详细规则主键ID</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns></returns>
        public async Task<int> GetSTCountByIATimeRange(long groupID, long mid, long uid, long ibrID, long iarID, DateTime startTime, DateTime endTime)
        {
            //注：退满赠的也算作名额和参与次数
            //OrderState（下单状态）：3（下单失败）的不算作名额和参与次数
            var filter = groupID > 0
                ? Filter.Where(x => x.GroupID == groupID && x.UserID == uid && x.IBRID == ibrID && x.OrderState != Enum.OrderStateType.Fail
                                    && x.State == Enum.StateType.Normal && x.IARID == iarID && x.CreateTime >= startTime && x.CreateTime <= endTime)
                : Filter.Where(x => x.MallID == mid && x.UserID == uid && x.IBRID == ibrID && x.OrderState != Enum.OrderStateType.Fail
                                    && x.State == Enum.StateType.Normal && x.IARID == iarID && x.CreateTime >= startTime && x.CreateTime <= endTime);
            var projection = Projection.Include(x => x.SendIARCount);

            var list = await GetListAsync(filter: filter, projection: projection);
            int count = 0;
            if (list != null && list.Any())
            {
                count = list.Count;
            }
            return count;
        }

        #region { 新增满赠订单 }

        /// <summary>
        /// 新增满赠订单
        /// </summary>
        /// <param name="entity">满赠订单实体</param>
        /// <returns>订单新增结果（true：新增成功）</returns>
        public async Task<bool> Insert(IncentiveOrder entity)
        {
            var orderCreateOK = false;
            try
            {
                await InsertAsync(entity, WriteConcern.Acknowledged);
                orderCreateOK = true;
            }
            catch
            {
                orderCreateOK = false;
            }
            return orderCreateOK;
        }

        #endregion

        #region { 将订单状态从删除改为正常 }

        /// <summary>
        /// 将订单状态从删除改为正常
        /// </summary>
        /// <param name="id">订单主ID</param>
        /// <returns></returns>
        public async Task<bool> UpdateState(long id)
        {
            var orderUpdateOK = false;
            try
            {
                var filter = Filter.Where(x => x.ID == id && x.State == Enum.StateType.Deleted);
                var update = Update.Set(x => x.State, Enum.StateType.Normal);
                var result = await UpdateOneAsync(filter: filter, update: update, isUpsert: false, writeConcern: WriteConcern.Acknowledged);
                if (result.ModifiedCount == 1)
                {
                    orderUpdateOK = true;
                }
            }
            catch
            {
                orderUpdateOK = false;
            }
            return orderUpdateOK;
        }

        #endregion
    }
}
