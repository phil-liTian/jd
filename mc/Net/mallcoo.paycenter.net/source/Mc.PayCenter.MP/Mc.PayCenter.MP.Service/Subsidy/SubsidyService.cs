using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mc.PayCenter.Service
{

    [DependencyIoc(typeof(SubsidyService))]
    public class SubsidyService
    {
        private SubsidyOrderRepository subsidyOrderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<SubsidyOrderRepository>();
        private SubsidyReturnTempOrderTaskRepository subsidyReturnTempOrderTaskRepository = GlobalAppContext.ServiceProvider.GetRequiredService<SubsidyReturnTempOrderTaskRepository>();
        private SubsidyReturnOrderRepository subsidyReturnOrderRepository = GlobalAppContext.ServiceProvider.GetRequiredService<SubsidyReturnOrderRepository>();
        private PayOrderExtendRepository payOrderExtendRepository = GlobalAppContext.ServiceProvider.GetRequiredService<PayOrderExtendRepository>();
        private RefundOrderRepository refundOrderRep = new RefundOrderRepository();
        private SubsidyCombineOrderTaskRepository _subsidyCombineOrderTaskRepository = new SubsidyCombineOrderTaskRepository();
        readonly IDistributedCache distributedCache;

        public SubsidyService()
        {
            distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
        }

        /// <summary>
        /// 获取补差订单相关数据
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<SubsidyOrder>> GetSubsidyOrderList(SubsidyOrder condition, int pageIndex, int pageSize, int status, string startCreateTime, string endCreateTime)
        {
            return await subsidyOrderRepository.GetSubsidyOrderList(condition, pageIndex, pageSize, status, startCreateTime, endCreateTime);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="status"></param>
        /// <param name="startCreateTime"></param>
        /// <param name="endCreateTime"></param>
        /// <returns></returns>
        public async Task<long> GettSubsidyStatisticsAmount(SubsidyOrder condition, int status, string startCreateTime, string endCreateTime)
        {
            return await subsidyOrderRepository.GettSubsidyStatisticsAmountAsync(condition, status, startCreateTime, endCreateTime);
        }


        /// <summary>
        /// 重试补差
        /// </summary>
        /// <param name="subsidyOrderId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<bool> RetrySubsidy(string subsidyOrderId, long mallId)
        {
            var key = $"pay_subsidyOrderId_{subsidyOrderId}";
            using (var lockItem = distributedCache.DistributedLock(key, 10000))
            {
                var subsidyOrder = await subsidyOrderRepository.GetBySubsidyOrderIdAndMallId(mallId, subsidyOrderId);
                //判断补差单是否存在
                if (subsidyOrder == null || string.IsNullOrEmpty(subsidyOrder.ID))
                {
                    return false;
                }
                if (!subsidyOrder.IsFail())
                {
                    return false;
                }
                if (subsidyOrder.Channel == (int)ApplyChannelType.AllInSharing) {
                    return false;
                }
                //如果未竞争到锁，跳出本次任务
                if (!lockItem.GetLockResult())
                {
                    return false;
                }
                //检查是否已经进行重试
                if (subsidyOrder.IsRetried)
                {
                    return false;
                }

                //标记当前订单已经重试补差，后续当前订单不再能重试补差
                await subsidyOrderRepository.SetSubsidyRetried(subsidyOrder);

                //插入重试补差业务
                await _subsidyCombineOrderTaskRepository.InsertAsync(new SubsidyCombineOrderTask()
                {
                    ID = subsidyOrder.PayOrderId,
                    Channel = subsidyOrder.Channel,
                    MallId = subsidyOrder.MallId,
                    IsCombineOrder = false
                });
            }
            return true;
        }



        /// <summary>
        /// 通过退款订单查询最后一笔补差回退订单
        /// </summary>
        /// <param name="refundOrderId"></param>
        /// <returns></returns>
        public async Task<SubsidyReturnOrder> GetSubsidyReturnOrder(string refundOrderId)
        {
            var returnSubsidyOrder = await subsidyReturnOrderRepository.GetSubsidyReturnOrder(refundOrderId);
            return returnSubsidyOrder;
        }

        /// <summary>
        /// 通过支付单订单号获取补差订单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task<SubsidyOrder> GetSubsidyOrder(string payOrderId)
        {
            return await subsidyOrderRepository.GetSubsidyOrderByPayOrderId(payOrderId);
        }

        /// <summary>
        /// 获取补差回退订单数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<SubsidyReturnOrder>> GetSubsidyReturnOrderList(List<string> refundOrderIds)
        {
            var refundOrderList = await subsidyReturnOrderRepository.GetSubsidyReturnOrderList(refundOrderIds);
            //处理数据，分组显示最新一条
            var group = refundOrderList.GroupBy(l => l.RefundOrderId).Select(l =>
            {
                return l.OrderByDescending(m => m.CreateTime).FirstOrDefault();
            });
            return group.ToList();
        }

        /// <summary>
        /// 通过订单Id，获取补差订单表
        /// </summary>
        /// <param name="lists"></param>
        /// <returns></returns>
        public async Task<List<SubsidyOrder>> GetSubsidyOrders(List<string> lists)
        {
            var subsidyOrderList = new List<SubsidyOrder>();
            var subsidyOrders = await subsidyOrderRepository.GetSubsidyOrders(lists);
            if (subsidyOrders != null)
            {
                subsidyOrderList = subsidyOrders.GroupBy(l => l.PayOrderId).Select(l =>
                 {
                     return l.OrderBy(m => m.CreateTime).FirstOrDefault();
                 }).ToList(); ;
            }
            return subsidyOrderList;
        }

        /// <summary>
        /// 重试补差退回
        /// </summary>
        /// <returns></returns>
        public async Task<bool> RertySubsidyReturn(string subsidyReturnOrderId)
        {
            bool result = false;

            var key = $"pay_subsidyReturnOrderId_{subsidyReturnOrderId}";
            using (var lockItem = distributedCache.DistributedLock(key, 10000))
            {
                var subsidyReturnOrder = await subsidyReturnOrderRepository.GetAsync(subsidyReturnOrderId);
                var refundOrder = refundOrderRep.Get_Sync(subsidyReturnOrder.RefundOrderId);
                //如果未竞争到锁，跳出本次任务
                if (!lockItem.GetLockResult())
                {
                    return false;
                }

                if (subsidyReturnOrder.GetSubsidyReturnStatus() == Enum.SubsidyReturnStatus.Fail)
                {
                    await subsidyReturnTempOrderTaskRepository.RertySubsidyReturn(subsidyReturnOrder.RefundOrderId, subsidyReturnOrder.MallId, refundOrder.PayTarget);
                    result = true;
                }
            }
            return result;
        }

        #region 刷数据，需要删除的代码


        /// <summary>
        /// 获取所有的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<SubsidyOrder>> GetAllSubsidyOrders()
        {
            return await subsidyOrderRepository.GetListAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subsidy"></param>
        /// <returns></returns>
        public async Task UpdateSubsidy(SubsidyOrder subsidy)
        {
            subsidy.SetCommonData();
            var orderExtend = await payOrderExtendRepository.GetAsync(subsidy.PayOrderId);
            subsidy.ShopMchId = orderExtend.SharingExtend.MchId;
            await subsidyOrderRepository.UpdateOneAsync(l => l.ID == subsidy.ID, subsidy); ;
        }

        /// <summary>
        /// 获取所有的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<SubsidyReturnOrder>> GetAllSubsidyReturnOrders()
        {
            return await subsidyReturnOrderRepository.GetListAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subsidy"></param>
        /// <returns></returns>
        public async Task UpdateSubsidyReturn(SubsidyReturnOrder subsidyReturnOrder)
        {
            subsidyReturnOrder.SetCommonData();
            var orderExtend = await payOrderExtendRepository.GetAsync(subsidyReturnOrder.PayOrderId);
            subsidyReturnOrder.ShopMchId = orderExtend.SharingExtend.MchId;
            if (subsidyReturnOrder.SubsidyReturnCombineStatus == Enum.SubsidyReturnCombineStatus.Success)
            {
                subsidyReturnOrder.SettlementUseReturnData.CompleteTime = subsidyReturnOrder.SettlementUseReturnData.CreateTime;
                subsidyReturnOrder.SubsidyReturnCombineCompleteTime = subsidyReturnOrder.SettlementUseReturnData.CreateTime;
            }
            await subsidyReturnOrderRepository.UpdateOneAsync(l => l.ID == subsidyReturnOrder.ID, subsidyReturnOrder); ;
        }

        #endregion
    }
}
