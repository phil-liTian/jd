using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Repository;
using Mc.Incentive.Task.Repository.Rule;

namespace Mc.Incentive.Task.Repository
{
    /// <summary>
    /// 满赠订单
    /// </summary>
    public class IncentiveOrderRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<IncentiveOrder, long>
    {
        /// <summary>
        /// 满赠活动基础规则表-异步仓储
        /// </summary>
        private IncentiveBaseRuleRepositoryAsync incentiveRepAsync
        {
            get { return RepositoryContainer.Resolve<IncentiveBaseRuleRepositoryAsync>(); }
        }

        /// <summary>
        /// 扣除积分后调整该订单状态
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateByPay(IncentiveOrder entity)
        {
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => x.ID == entity.ID);
            var update = Update.Set(x => x.OrderState, entity.OrderState).Set(x => x.UpdateTime, entity.UpdateTime);
            await UpdateOneAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 发送赠品后更新订单的发送状态
        /// </summary>
        /// <param name="id">满赠参与订单ID</param>
        /// <param name="sendState">订单总发送状态</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<IncentiveOrder> UpdateBySend(long id, Enum.OrderSendStateType sendState)
        {
            var nowTime = DateTime.Now;
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.SendState, sendState).Set(x => x.UpdateTime, nowTime);

            return await FindOneAndUpdateAsync(filter: filter, update: update);
            //await UpdateOneAsync(filter: filter, update: update);
        }

        ///// <summary>
        ///// 获取一条待支付的订单并锁住该订单数据（积分扣除任务使用）【单条，原先准备多台部署的时候使用】
        ///// </summary>
        ///// <returns></returns>
        //public async Task<IncentiveOrder> GetByWaitPay()
        //{
        //    //获取正常的、需要扣除积分的、等待系统处理的订单
        //    var filter = Filter.Where(x => x.State == Enum.StateType.Normal && x.OrderState == Enum.OrderStateType.ProcessWait && x.IsSubtractScore);
        //    var update = Update.Set(x => x.OrderState, Enum.OrderStateType.Processing);

        //    return await FindOneAndUpdateAsync(filter: filter, update: update);
        //}

        /// <summary>
        /// 获取一批待支付的订单（积分扣除任务使用）
        /// </summary>
        /// <param name="limit">每批次获取的数量</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> GetByWaitPay(int limit)
        {
            //获取正常的、需要扣除积分的、等待系统处理的订单
            var filter = Filter.Where(x => x.State == Enum.StateType.Normal && x.OrderState == Enum.OrderStateType.ProcessWait && x.IsSubtractScore);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);

            return await GetListAsync(filter: filter, projection: projection, limit: limit);
        }

        /// <summary>
        /// 批量将待处理的订单修改为处理中
        /// </summary>
        /// <param name="ids">id集合</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SetWaitPayPayToProcessing(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && x.State == Enum.StateType.Normal && x.OrderState == Enum.OrderStateType.ProcessWait && x.IsSubtractScore);
            var update = Update.Set(x => x.OrderState, Enum.OrderStateType.Processing).Set(x => x.UpdateTime, DateTime.Now);
            await UpdateManyAsync(filter: filter, update: update);
        }

        #region 获取一条待发放赠品的订单并锁住该订单数据（赠品发送任务使用）
        ///// <summary>
        ///// 获取一条待发放赠品的订单并锁住该订单数据（赠品发送任务使用）【单条，原先准备多台部署的时候使用】
        ///// </summary>
        ///// <returns></returns>
        //public async Task<IncentiveOrder> GetByWaitSend()
        //{
        //    //获取成功的、等待发送赠品的订单
        //    var filter = Filter.Where(x => x.State == Enum.StateType.Normal && x.OrderState == Enum.OrderStateType.Success
        //    && x.SendState == Enum.OrderSendStateType.SendLater);
        //    var update = Update.Set(x => x.SendState, Enum.OrderSendStateType.Sending);

        //    return await FindOneAndUpdateAsync(filter: filter, update: update);
        //}
        #endregion

        #region 获取一批待发放赠品的订单（赠品发送任务使用）
        /// <summary>
        /// 获取一批待发放赠品的订单（赠品发送任务使用）
        /// </summary>
        /// <param name="limit">每批次获取的数量</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> GetByWaitSend(int limit)
        {
            //获取成功的、等待发送赠品的订单
            var filter = Filter.Where(x => x.State == Enum.StateType.Normal && x.OrderState == Enum.OrderStateType.Success
            && x.SendState == Enum.OrderSendStateType.SendLater);
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);

            return await GetListAsync(filter: filter, projection: projection, limit: limit);
        }

        /// <summary>
        /// 批量将待发放赠品的订单修改为赠品发放中
        /// </summary>
        /// <param name="ids">订单ID集合</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SetWaitSendToSending(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && x.State == Enum.StateType.Normal && x.OrderState == Enum.OrderStateType.Success
            && x.SendState == Enum.OrderSendStateType.SendLater);
            var update = Update.Set(x => x.SendState, Enum.OrderSendStateType.Sending).Set(x => x.UpdateTime, DateTime.Now);
            await UpdateManyAsync(filter: filter, update: update);
        }
        #endregion


        /// <summary>
        /// 根据ID获取满赠订单实体
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <returns></returns>
        public async Task<IncentiveOrder> GetByID(long id)
        {
            var filter = Filter.Where(x => x.ID == id);
            //主从库同步问题，可能会导致查不到订单
            return await GetAsync(filter: filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 根据一批id获取对应的订单基础信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> GetBaseListByIds(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.IBRID).Include(x => x.UserID);

            return await GetListAsync(filter, projection);
        }

        /// <summary>
        /// 获取指定ID集合的、处于发放中状态的订单集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> GetWaitListByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID) && x.SendState == Enum.OrderSendStateType.Sending);

            return await GetListAsync(filter);
        }


        #region 用户参与满赠成功后推送消息队列任务
        /// <summary>
        /// 获取指定ID集合的、带小票信息的订单集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> GetSTListByIds(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.OrderNumber).Include(x => x.MallID).Include(x => x.UserID)
                .Include(x => x.IBRID).Include(x => x.IARID).Include(x => x.CreateTime).Include(x => x.SmallTicketList);

            return await GetListAsync(filter, projection);
        }
        #endregion




        #region 刷数据使用
        /// <summary>
        /// 获取一批指定ID对应的商场ID集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> FlushGetListByIDs(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);

            return await GetListAsync(filter, projection);
        }
        #endregion
    }
}
