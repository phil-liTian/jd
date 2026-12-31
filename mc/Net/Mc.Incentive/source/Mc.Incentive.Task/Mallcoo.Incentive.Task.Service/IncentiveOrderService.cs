using Mc.Incentive.Entity;
using Mc.Incentive.Entity.Other;
using Mc.Incentive.Entity.Record;
using Mc.Incentive.Enum;
using Mc.Incentive.Task.Repository;
using Mc.Incentive.Task.Repository.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Repository;
using MongoDB.Driver;

namespace Mc.Incentive.Task.Service
{
    public class IncentiveOrderService
    {
        #region 仓储
        public IncentiveOrderRepositoryAsync orderRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<IncentiveOrderRepositoryAsync>();
            }
        }

        public IncentiveOrderItemRepositoryAsync orderItemRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<IncentiveOrderItemRepositoryAsync>();
            }
        }

        public OrderPoolTaskRepositoryAsync orderPoolRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<OrderPoolTaskRepositoryAsync>();
            }
        }

        public OrderLifeCycleRepositoryAsync orderLifeRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<OrderLifeCycleRepositoryAsync>();
            }
        }
        
        private readonly MallRepository _mallRepo = RepositoryContainer.Resolve<MallRepository>();
        #endregion

        #region Init

        private static readonly Lazy<IncentiveOrderService> _lazy = new Lazy<IncentiveOrderService>(() => { return new IncentiveOrderService(); });
        public static IncentiveOrderService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private IncentiveOrderService() { }

        #endregion

        ///// <summary>
        ///// 获取一条待支付的订单并锁住该订单数据（积分扣除任务使用）
        ///// </summary>
        ///// <returns></returns>
        //public async Task<IncentiveOrder> GetByWaitPay()
        //{
        //    var result = await orderRep.GetByWaitPay();
        //    return result;
        //}
        /// <summary>
        /// 获取一批待支付的订单（积分扣除任务使用）
        /// </summary>
        /// <param name="limit">每批次获取的数量</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> GetByWaitPay(int limit)
        {
            return await orderRep.GetByWaitPay(limit);
        }
        /// <summary>
        /// 批量将待处理的订单修改为处理中
        /// </summary>
        /// <param name="ids">id集合</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SetWaitPayPayToProcessing(IEnumerable<long> ids)
        {
            await orderRep.SetWaitPayPayToProcessing(ids);
        }


        ///// <summary>
        ///// 获取一条待发放赠品的订单并锁住该订单数据（赠品发送任务使用）
        ///// </summary>
        ///// <returns></returns>
        //public async Task<IncentiveOrder> GetByWaitSend()
        //{
        //    var result = await orderRep.GetByWaitSend();
        //    return result;
        //}

        /// <summary>
        /// 获取一批待发放赠品的订单（赠品发送任务使用）
        /// </summary>
        /// <param name="limit">每批次获取的数量</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> GetByWaitSend(int limit)
        {
            return await orderRep.GetByWaitSend(limit);
        }

        /// <summary>
        /// 批量将待发放赠品的订单修改为赠品发放中
        /// </summary>
        /// <param name="ids">订单ID集合</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SetWaitSendToSending(IEnumerable<long> ids)
        {
            await orderRep.SetWaitSendToSending(ids);
        }

        /// <summary>
        /// 新增一条订单支付任务数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task InsertPayTask(OrderPoolTask entity)
        {
            await orderPoolRep.Insert(entity);
        }

        /// <summary>
        /// 获取一条待处理的订单任务
        /// </summary>
        /// <param name="type">任务类别</param>
        /// <param name="executeCount">最多执行次数</param>
        /// <param name="intervalSeconds">每次任务之间的执行间隔（单位：秒）</param>
        /// <returns></returns>
        public async Task<OrderPoolTask> GetOrderPoolByLock(PoolTaskType type, int executeCount, int intervalSeconds)
        {
            return await orderPoolRep.GetByLock(type, executeCount, intervalSeconds);
        }

        /// <summary>
        /// 锁定一批准备处理的任务
        /// </summary>
        /// <param name="ids">主键集合</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SetOrderPoolManyLock(IEnumerable<string> ids)
        {
            await orderPoolRep.SetManyLock(ids);
        }

        /// <summary>
        /// 获取待处理的订单任务的集合
        /// </summary>
        /// <param name="type">任务类别</param>
        /// <param name="executeCount">最多执行次数</param>
        /// <param name="intervalSeconds">每次任务之间的执行间隔（单位：秒）</param>
        /// <param name="takeCount">获取的条数</param>
        /// <returns></returns>
        public async Task<List<OrderPoolTask>> GetOrderPoolList(PoolTaskType type, int executeCount, int intervalSeconds, int takeCount)
        {
            return await orderPoolRep.GetList(type, executeCount, intervalSeconds, takeCount);
        }

        /// <summary>
        /// 根据订单ID集合获取其对应的订单子项集合
        /// </summary>
        /// <param name="orderIDs">订单ID集合</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrderItem>> GetOrderItemListByOrderIDs(IEnumerable<long> orderIDs)
        {
            return await orderItemRep.GetListByOrderIDs(orderIDs);
        }

        /// <summary>
        /// 扣除积分后调整该订单状态
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateOrderByPay(IncentiveOrder entity)
        {
            await orderRep.UpdateByPay(entity);
        }

        /// <summary>
        /// 发送赠品后更新订单的发送状态
        /// </summary>
        /// <param name="id">满赠参与订单ID</param>
        /// <param name="sendState">订单总发送状态</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<IncentiveOrder> UpdateBySend(long id, OrderSendStateType sendState)
        {
            return await orderRep.UpdateBySend(id, sendState);
        }

        /// <summary>
        /// 根据ID获取满赠订单实体
        /// </summary>
        /// <param name="id">订单ID</param>
        /// <returns></returns>
        public async Task<IncentiveOrder> GetOrderByID(long id)
        {
            return await orderRep.GetByID(id);
        }

        /// <summary>
        /// 更新订单池任务状态
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateOrderPoolTask(OrderPoolTask entity)
        {
            await orderPoolRep.UpdateTask(entity);
        }

        /// <summary>
        /// 添加一条订单生命周期实体
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task AddOrderLife(OrderLifeCycle entity)
        {
            await orderLifeRep.Insert(entity);
        }

        /// <summary>
        /// 根据订单ID获取其对应的所有订单子项集合
        /// </summary>
        /// <param name="orderID">OrderID</param>
        /// <returns></returns>
        public async Task<List<IncentiveOrderItem>> GetOrderItemList(long orderID)
        {
            return await orderItemRep.GetList(orderID);
        }

        /// <summary>
        /// 更新某个订单子项中的所有赠品发放情况
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateItemSend(IncentiveOrderItem entity)
        {
            await orderItemRep.UpdateSend(entity);
        }

        /// <summary>
        /// 批量更新订单池任务
        /// </summary>
        /// <param name="ids">订单池任务主键集合</param>
        /// <param name="request">请求参数</param>
        /// <param name="response">返回参数</param>
        /// <param name="state"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateOrderPoolTaskBranch(IEnumerable<string> ids, string request, string response, Enum.StateType state)
        {
            await orderPoolRep.UpdateTaskBranch(ids, request, response, state);
        }


        #region 订单发放赠品报错的处理（将一直处于“等待发放”的赠品状态变更为发放失败）
        
        /// <summary>
        /// 获取指定ID集合的、处于发放中状态的订单集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<IncentiveOrder>> GetWaitListByIDs(IEnumerable<long> ids)
        {
            return await orderRep.GetWaitListByIDs(ids);
        }

        /// <summary>
        /// 更新一条订单子项的积分发送情况
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="sendScore">积分赠品实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateBySendScore(long orderID, SendScore sendScore)
        {
            await orderItemRep.UpdateBySendScore(orderID, sendScore);
        }

        /// <summary>
        /// 更新一条订单子项中指定的一条抽奖的发送情况
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="sendLottery">抽奖赠品实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateBySendLottery(long orderID, SendLottery sendLottery)
        {
            await orderItemRep.UpdateBySendLottery(orderID, sendLottery);
        }

        /// <summary>
        /// 更新一条子订单项中指定的一条卡券的发送情况
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="sendCoupon">卡券赠品实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task UpdateBySendCoupon(long orderID, SendCoupon sendCoupon)
        {
            await orderItemRep.UpdateBySendCoupon(orderID, sendCoupon);
        }

        /// <summary>
        /// 变更一条已处理的订单发送状态变更任务为待处理
        /// 注：如果没有，则新增一条待处理的订单任务
        /// </summary>
        /// <param name="id">订单任务实体主键ID</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task AddSendState(string id, long orderID, long mid)
        {
            await orderPoolRep.AddSendState(id, orderID, mid);
        }
        #endregion
        
        
        #region { 刷新集团版数据 }

        public async System.Threading.Tasks.Task RefreshFieldsForLevelTypeAndMallNameAsync()
        {
            var limit = 1000;
            var count = await orderRep.CountAsync(x => x.LevelType != LevelType.Group && x.LevelType != LevelType.Mall);
            Console.WriteLine("执行中：刷新集团满赠订单表, 时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + ", 总数量: " + count);

            while (count > 0)
            {
                var entities = await orderRep.GetListAsync(x => x.LevelType != LevelType.Group && x.LevelType != LevelType.Mall, limit: limit);
                Console.WriteLine("执行中：刷新集团满赠订单表, 时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")+", 数量: "+entities.Count);

                var mallIDs = entities.Select(x => x.MallID).Distinct();
                // TODO: add cache
                var malls = await _mallRepo.GetListAsync(x => mallIDs.Contains(x.ID));
                foreach (var entity in entities)
                {
                    var mall = malls.FirstOrDefault(x => x.ID == entity.MallID);
                    entity.LevelType = LevelType.Mall;
                    entity.MallName = mall.Name;
                    await orderRep.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }

                count = await orderRep.CountAsync(x => x.LevelType != LevelType.Group && x.LevelType != LevelType.Mall, readPreference: ReadPreference.Primary);
            }
        }

        #endregion
    }
}
