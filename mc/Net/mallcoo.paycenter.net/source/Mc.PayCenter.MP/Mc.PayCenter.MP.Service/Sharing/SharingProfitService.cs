using Mc.PayCenter.Config;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 分账Service
    /// </summary>
    [DependencyIoc(typeof(SharingProfitService))]
    public class SharingProfitService
    {
        private SharingProfitOrderRepository _sharingProfitOrderRep = GlobalAppContext.ServiceProvider.GetRequiredService<SharingProfitOrderRepository>();

        private SharingProfitReturnOrderRepository _sharingReturnOrderRep = GlobalAppContext.ServiceProvider.GetRequiredService<SharingProfitReturnOrderRepository>();

        private SharingProfitOrderTaskRepository _sharingProfitOrderTaskRep = GlobalAppContext.ServiceProvider.GetRequiredService<SharingProfitOrderTaskRepository>();

        static BaseRepositoryAsync<AppAccount, int> _appAccountRepository = AppAccountRepositoryAsync.Instance;

        static CacheService _cacheService = GlobalAppContext.ServiceProvider.GetRequiredService<CacheService>();

        private SharingProfitReturnQueryTaskRepository _sharingProfitReturnQueryTaskRep= GlobalAppContext.ServiceProvider.GetRequiredService<SharingProfitReturnQueryTaskRepository>();


        readonly IDistributedCache distributedCache;

        public SharingProfitService()
        {
            distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
        }
        /// <summary>
        /// 获取分账订单相关数据
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<SharingProfitOrder>> GetShareOrderList(SharingProfitOrder condition, int pageIndex, int pageSize)
        {
            return await _sharingProfitOrderRep.GetShareOrderList(condition, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取分账回退订单相关数据
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<SharingProfitReturnOrder>> GetShareReturnOrderList(SharingProfitReturnOrder condition, int pageIndex, int pageSize)
        {
            return await _sharingReturnOrderRep.GetShareReturnOrderList(condition, pageIndex, pageSize);
        }

        /// <summary>
        /// 根据分账回退单号查询分账回退单
        /// </summary>
        /// <param name="shareReturnOrderId"></param>
        /// <returns></returns>
        public async Task<SharingProfitReturnOrder> GetShareReturnOrderById(string shareReturnOrderId)
        {
            return await _sharingReturnOrderRep.GetAsync(shareReturnOrderId);
        }

        /// <summary>
        /// 重试分账回退查询
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <returns></returns>
        public async Task<string> ReDoQueryShareReturn(SharingProfitReturnOrder shareReturnOrder)
        {
            var key = $"pay_resharereturn_{shareReturnOrder.ID}";
            string result = string.Empty;
            using (var lockItem = distributedCache.DistributedLock(key, 10000))
            {
                //如果未竞争到锁，跳出本次任务
                if (!lockItem.GetLockResult())
                    return "resource busy";
                #region  分账任务

                //生成查询回退任务
                await _sharingProfitReturnQueryTaskRep.InsertAsync(new SharingProfitReturnQueryTask()
                {
                    MallId = shareReturnOrder.MallId,
                    ID = shareReturnOrder.ID,
                    Interval = 60,
                    NextExeTime = DateTime.Now.AddSeconds(10),
                    Channel = shareReturnOrder.Channel
                });
                #endregion
            }
            return result;
        }

        /// <summary>
        /// 根据分账单号获取分账单
        /// </summary>
        /// <param name="shareOrderId"></param>
        /// <returns></returns>
        public async Task<SharingProfitOrder> GetShareOrderById(string shareOrderId)
        {
            return await _sharingProfitOrderRep.GetAsync(shareOrderId);
        }


        /// <summary>
        /// 重试分账
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <returns></returns>
        public async Task<string> ReShare(SharingProfitOrder shareOrder)
        {

            var app = await _appAccountRepository.GetAsync(shareOrder.PayTarget);
            var appName = app?.IdPre ?? "";

            var key = $"pay_reshare_{shareOrder.ID}";
            string result = string.Empty;
            using (var lockItem = distributedCache.DistributedLock(key, 10000))
            {
                //如果未竞争到锁，跳出本次任务
                if (!lockItem.GetLockResult())
                    return "resource busy";

                if (shareOrder.ShareStatus != Enum.SharingProfitStatus.Failed)
                {
                    return "分账单状态不正确";
                }

                //标记当前订单已经重试分账
                await _sharingProfitOrderRep.SetRetryShareFields(shareOrder.ID, SharingProfitStatus.WaitShare);

                #region  分账任务

                //插入重试分账业务
                await _sharingProfitOrderTaskRep.InsertAsync(new SharingProfitOrderTask()
                {
                    ID = Guid.NewGuid().ToString("N"),
                    Channel = shareOrder.Channel,
                    MallId = shareOrder.MallId,
                    SharingOrderId = shareOrder.ID,
                    ShareProfitFlowId = StringUtils.GenerateId(PayCenterConst.ShareProfitFlowOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                    PaymentOrderId = shareOrder.PayOrderId,
                    NextExeTime = DateTime.Now.AddSeconds(60 * 5),
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                });
                #endregion
            }
            return result;
        }


        /// <summary>
        /// 重试分账
        /// </summary>
        /// <param name="subsidyOrderId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ResponseCode> ManualRetryShare(string shareOrderId, long mallId)
        {
            var key = $"pay_shareOrderId_{shareOrderId}";
            using (var lockItem = distributedCache.DistributedLock(key, 10000))
            {
                var shareOrder= await _sharingProfitOrderRep.GetAsync(shareOrderId, readPreference: ReadPreference.Primary);
                if (shareOrder==null)
                {
                    return ResponseCode.ShareOrderNotExist;
                }
                //如果未竞争到锁，跳出本次任务
                if (!lockItem.GetLockResult())
                {
                    return ResponseCode.ResourceBusy;
                }
                //检查是否能够进行重试
                if (shareOrder.IsCanRetry==false || shareOrder.ShareStatus!= SharingProfitStatus.Failed)
                {
                    return ResponseCode.RetryShareStatusError;
                }

                //标记当前订单已经重试分账
                await _sharingProfitOrderRep.SetRetryShareFields(shareOrder.ID, SharingProfitStatus.WaitShare);

                var app = await _appAccountRepository.GetAsync(shareOrder.PayTarget);
                var appName = app?.IdPre ?? "";
                //插入重试分账业务
                await _sharingProfitOrderTaskRep.InsertAsync(new SharingProfitOrderTask()
                {
                    ID = Guid.NewGuid().ToString("N"),
                    Channel = shareOrder.Channel,
                    MallId = shareOrder.MallId,
                    SharingOrderId=shareOrder.ID,
                    ShareProfitFlowId= StringUtils.GenerateId(PayCenterConst.ShareProfitFlowOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                    PaymentOrderId = shareOrder.PayOrderId,
                    NextExeTime =DateTime.Now.AddSeconds(5),
                    CreateTime = DateTime.Now,
                    UpdateTime=DateTime.Now
                });
            }
            return ResponseCode.Success;
        }

        /// <summary>
        /// 根据页码获取分账单
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<SharingProfitOrder>> GetOrdersByIndex(int pageIndex, int pageSize)
        {
            return await _sharingProfitOrderRep.GetOrdersByIndex(pageIndex, pageSize);
        }

        /// <summary>
        /// 变更分账单
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <returns></returns>
        public async Task<bool> UpdateOrder(SharingProfitOrder shareOrder)
        {
            return await (_sharingProfitOrderRep.UpdateOneAsync(filterExp: x => x.ID == shareOrder.ID, shareOrder, 
                false, WriteConcern.Acknowledged)) != null;
        }
    }
}
