using Mc.HF.ContractModels;
using Mc.MemberPro.Code;
using Mc.MemberPro.Taskz.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 订单相关
    /// </summary>
    public class OrderTaskService
    {
        #region 仓储
        private readonly Redis_MemberProRepository redisRep;

        private readonly OrderService orderService;
        public OrderTaskService(Redis_MemberProRepository redis_MemberProRepository, OrderService orderService)
        {
            this.redisRep = redis_MemberProRepository;
            this.orderService = orderService;
        }
        #endregion

        private const int _limit = 100; //每次获取数据条数

        /// <summary>
        /// redis 前缀
        /// </summary>
        private readonly string LOCKKEY_PREFIX = "Order";


        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string ORDEREXPIRE_LOCKKEY = "OrderExpire";

        /// <summary>
        /// 订单过期
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> OrderExpire()
        {
            var result = new JobResponse();
            try
            {

                bool isLocked = redisRep.LockeTake(ORDEREXPIRE_LOCKKEY, LOCKKEY_PREFIX, 60);
                if (!isLocked)
                {
                    result.Message = "正在执行中...";
                    LogUtil.GetInstance.LogInfo($"订单过期[OrderExpire]:redis锁中");
                    return result;
                }
                #region 基本数据获取及校验
                var traceId = LogUtil.GetInstance.GetTraceId();
                //获取需要过期的订单任务
                var orderExpireTaskList = await orderService.GetOrderExpire(_limit);
                if (orderExpireTaskList == null || orderExpireTaskList.Count == 0)
                {
                    redisRep.LockRelease(ORDEREXPIRE_LOCKKEY, LOCKKEY_PREFIX);
                    LogUtil.GetInstance.LogInfo($"订单过期[OrderExpire]:未获取到数据", traceId);
                    return result;
                }
                #endregion
                //保存实际过期掉的订单数据
                List<Entity.OrderExpireTask> realExpireList = new List<Entity.OrderExpireTask>();
                realExpireList.AddRange(orderExpireTaskList);
                LogUtil.GetInstance.LogInfo($"订单过期[OrderExpire]:获取到数据——{JsonConvert.SerializeObject(realExpireList)}", traceId);

                #region 开始过期指定订单并限购记录表count-1
                var BCExpiredOrdersRequest = new ContractModel.Service.V1.Order.BCExpiredOrdersRequest()
                {
                    OrderIDs = orderExpireTaskList.Select(A => A.OrderID).ToList(),
                    Comment = "超时自动关闭"
                };
                var BCExpiredOrdersResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.BulkCloseExpiredOrders(BCExpiredOrdersRequest);
                if (BCExpiredOrdersResponse.Code != CodeEnum.Success.GetValue() && BCExpiredOrdersResponse.Code != CodeEnum.RepeatSubmit.GetValue())
                {
                    LogUtil.GetInstance.LogInfo($"订单过期[OrderExpire]:BulkCloseExpiredOrders Fail——{JsonConvert.SerializeObject(BCExpiredOrdersResponse)}", traceId);
                }
                #endregion

                //完成任务
                await orderService.TaskComplete(orderExpireTaskList.Select(x => x.ID).ToList());

                ////批量添加订单变更流水日志  [Perry]该方法已经移到Service-BulkCloseExpiredOrders接口中
                //await OrderFlowLogAdd(realExpireList);

                //#region 开始执行下一批
                //if (orderExpireTaskList.Count >= _limit)
                //{
                //    System.Threading.Thread.Sleep(20);
                //    await OrderExpire();
                //}
                //#endregion

                redisRep.LockRelease(ORDEREXPIRE_LOCKKEY, LOCKKEY_PREFIX);
                return result;

            }
            catch (Exception ex)
            {
                redisRep.LockRelease(ORDEREXPIRE_LOCKKEY, LOCKKEY_PREFIX);
                LogUtil.GetInstance.LogError($"订单过期[OrderExpire]", ex);
                result.Code = (int)CodeEnum.Error;
                result.Message = ex.Message;
                return result;
            }
        }
    }
}
