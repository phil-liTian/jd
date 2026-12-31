using Mallcoo.Incentive.Entity.Taskz;
using Mallcoo.Incentive.Task.Repository.Taskz;
using Mc.ClientUser.Service.ContractModel;
using Mc.HF.ContractModels;
using Mc.Incentive.Entity;
using Mc.Incentive.Entity.Other;
using Mc.Incentive.Entity.Record;
using Mc.Incentive.Entity.Taskz;
using Mc.Incentive.Enum.Taskz;
using Mc.Incentive.Service.Code;
using Mc.Incentive.Task.Repository;
using Mc.Incentive.Task.Repository.Other;
using Mc.Incentive.Task.Repository.Taskz;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Service
{
    /// <summary>
    /// 订单相关
    /// </summary>
    public class OrderService
    {
        #region Init

        private static readonly Lazy<OrderService> _lazy = new Lazy<OrderService>(() => { return new OrderService(); });
        public static OrderService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private OrderService() { }

        #endregion

        #region 仓储
        /// <summary>
        /// 满赠订单任务表
        /// </summary>
        private static OrderPoolTaskRepositoryAsync orderPoolRepAsync => RepositoryContainer.Resolve<OrderPoolTaskRepositoryAsync>();

        /// <summary>
        /// 满赠推送队列任务 异步仓储实例
        /// </summary>
        private IncentivePushMqTaskRepositoryAsync _incentivePushMqTaskRepoAsync => RepositoryContainer.Resolve<IncentivePushMqTaskRepositoryAsync>();

        /// <summary>
        /// 奖励全部发放成功发消息通知用户任务表 异步仓储实例
        /// </summary>
        private AwardSuccessMsgTaskRepositoryAsync awardSuccessMsgTaskRepAsync => RepositoryContainer.Resolve<AwardSuccessMsgTaskRepositoryAsync>();

        /// <summary>
        /// redis缓存
        /// </summary>
        private Incentive_Redis redisRep => RepositoryContainer.Resolve<Incentive_Redis>();


        #endregion

        /// <summary>
        /// redis 前缀
        /// </summary>
        private readonly string LOCKKEY_PREFIX = "Order";

        #region 扫描订单表，并将需要扣除积分的订单添加到任务表中
        /// <summary>
        /// 每次获取数量
        /// </summary>
        private readonly int PAYTOPOOL_LIMIT = 100;

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string PAYTOPOOL_LOCKKEY = "PayToPool";

        /// <summary>
        /// 将待扣积分的订单压入任务池中
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> PayToPool()
        {
            JobResponse result = new JobResponse();
            bool isLocked = redisRep.LockeTake(PAYTOPOOL_LOCKKEY, LOCKKEY_PREFIX, 50);
            if (!isLocked)
            {
                result.Message = "正在执行中...";
                Loger.GetInstance.LogInfo($"扫描待扣积分的订单任务[PayToPool]:redis锁中");
                return result;
            }
            string tracId = Loger.GetInstance.GetTraceId();

            var orderList = await IncentiveOrderService.GetInstance.GetByWaitPay(PAYTOPOOL_LIMIT);
            if (orderList == null || orderList.Count == 0)
            {
                redisRep.LockRelease(PAYTOPOOL_LOCKKEY, LOCKKEY_PREFIX);
                Loger.GetInstance.LogInfo($"扫描待扣积分的订单任务[PayToPool]:未获取到可执行数据", tracId);
                return result;
            }
            //批量将已取到的待扣除订单从“待处理”变更为“处理中”
            await IncentiveOrderService.GetInstance.SetWaitPayPayToProcessing(orderList.Select(x => x.ID));
            var nowTime = DateTime.Now;
            Loger.GetInstance.LogInfo($"扫描待扣积分的订单任务[PayToPool]:当前执行数据为—{JsonConvert.SerializeObject(orderList)}", tracId);
            foreach (var order in orderList)
            {
                Entity.Other.OrderPoolTask poolTaskModel = new Entity.Other.OrderPoolTask()
                {
                    OrderID = order.ID,
                    CreateTime = nowTime,
                    ExecuteCount = 0,
                    IsLock = false,
                    PoolTaskType = Entity.Other.PoolTaskType.Pay,
                    MallID = order.MallID,
                    State = Enum.StateType.Normal,
                    UpdateTime = nowTime
                };
                await IncentiveOrderService.GetInstance.InsertPayTask(poolTaskModel);
            }
            redisRep.LockRelease(PAYTOPOOL_LOCKKEY, LOCKKEY_PREFIX);
            Loger.GetInstance.LogInfo($"扫描待扣积分的订单任务[PayToPool]:本次执行完成", tracId);
            return result;
        }

        #endregion

        #region 获取需要扣除积分的订单任务

        /// <summary>
        /// 每次数据获取条数
        /// </summary>
        private readonly int GETORDERPAY_LIMIT = 100;

        /// <summary>
        /// 重试执行次数
        /// </summary>
        private readonly int EXECUTECOUNT = 1;

        /// <summary>
        /// 重试间隔（单位：秒）
        /// </summary>
        private readonly int INTERVALSECONDS = 60;

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string GETORDERPAY_LOCKKEY = "GetOrderPay";

        /// <summary>
        /// 扣除积分任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> GetOrderPay()
        {
            var result = new JobResponse();
            bool isLocked = redisRep.LockeTake(GETORDERPAY_LOCKKEY, LOCKKEY_PREFIX, 50);
            if (!isLocked)
            {
                result.Message = "正在执行中...";
                Loger.GetInstance.LogInfo($"扣除积分任务[PayToPool]:redis锁中");
                return result;
            }
            string tracId = Loger.GetInstance.GetTraceId();

            var orderTaskList = await IncentiveOrderService.GetInstance.GetOrderPoolList(PoolTaskType.Pay, EXECUTECOUNT, INTERVALSECONDS, GETORDERPAY_LIMIT);
            if (orderTaskList == null || orderTaskList.Count == 0)
            {
                redisRep.LockRelease(GETORDERPAY_LOCKKEY, LOCKKEY_PREFIX);
                Loger.GetInstance.LogInfo($"扣除积分任务[GetOrderPay]:未获取到可执行数据", tracId);
                return result;
            }
            //锁定这批准备执行的任务
            await IncentiveOrderService.GetInstance.SetOrderPoolManyLock(orderTaskList.Select(x => x.ID));
            Loger.GetInstance.LogInfo($"扣除积分任务[GetOrderPay]:获取到可执行数据—{JsonConvert.SerializeObject(orderTaskList)}", tracId);
            foreach (var orderTask in orderTaskList)
            {
                try
                {
                    await ToPay(orderTask, tracId);
                }
                catch (Exception ex)
                {
                    result.Code = -1;
                    result.Message = ex.Message;
                    Loger.GetInstance.LogError($"扣除积分任务[GetOrderPay]:获取到本次执行失败[id({orderTask.OrderID})]—{ex.Message}", tracId);
                }
            }

            redisRep.LockRelease(GETORDERPAY_LOCKKEY, LOCKKEY_PREFIX);
            Loger.GetInstance.LogInfo($"扣除积分任务[GetOrderPay]:本次执行完成", tracId);
            return result;
        }

        /// <summary>
        /// 订单支付（扣除积分）
        /// </summary>
        /// <param name="orderTask">订单任务</param>
        /// <param name="order"></param>
        private async System.Threading.Tasks.Task ToPay(OrderPoolTask orderTask, string tracId)
        {
            var nowTime = DateTime.Now;
            //获取订单实体
            var order = await IncentiveOrderService.GetInstance.GetOrderByID(orderTask.OrderID);
            Loger.GetInstance.LogInfo($"扣除积分任务[GetOrderPay]:执行订单Id({orderTask.OrderID})—{JsonConvert.SerializeObject(order ?? new IncentiveOrder())}", tracId);

            //扣除积分
            ClientUser.Service.ContractModel.BonusPostResponse response = await ModifyVipBonus(order, orderTask);

            Loger.GetInstance.LogInfo($"扣除积分任务[GetOrderPay]:执行订单扣除积分结果[Id({orderTask.OrderID})]—{JsonConvert.SerializeObject(response ?? new BonusPostResponse())}", tracId);

            Enum.OrderOperationType ooType = Enum.OrderOperationType.PlaceAnOrder;
            orderTask.ExecuteCount += 1;
            orderTask.IsLock = false;
            orderTask.LockTime = nowTime;
            orderTask.UpdateTime = nowTime;
            //TaskCode.Success 1   TaskCode.RepeatSubmit 3
            if (response.Code == 1 || response.Code == 3)
            {
                orderTask.State = Enum.StateType.Deleted;
                order.OrderState = Enum.OrderStateType.Success;
                //添加统计信息及后续处理任务
                await OrderSuccessFollowUp(order, nowTime);
            }
            else
            {
                order.OrderState = Enum.OrderStateType.Fail;
                ooType = Enum.OrderOperationType.PlaceAnOrderFail;
                //添加一条库存回滚任务（当积分扣除失败时）
                await AddRollBackTask(order, nowTime);
            }
            //记录订单生命周期
            await AddOrderLifeCycle(order, ooType, nowTime);
            //更新订单池任务状态
            await IncentiveOrderService.GetInstance.UpdateOrderPoolTask(orderTask);
            //如果当前已达该任务池最大执行次数或当前任务已经执行成功，则更新对应订单状态
            if (orderTask.ExecuteCount >= EXECUTECOUNT || orderTask.State == Enum.StateType.Deleted)
            {
                await IncentiveOrderService.GetInstance.UpdateOrderByPay(order);
            }
        }

        /// <summary>
        /// 记录订单生命周期
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="ooType">操作类别</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task AddOrderLifeCycle(IncentiveOrder order, Enum.OrderOperationType ooType, DateTime nowTime)
        {
            OrderLifeCycle orderLifeModel = new OrderLifeCycle()
            {
                MallID = order.MallID,
                OrderID = order.ID,
                OrderNumber = order.OrderNumber,
                OrderOperationType = ooType,
                OperatingMsg = "自动扣除积分",
                OperatingTime = nowTime
            };
            await IncentiveOrderService.GetInstance.AddOrderLife(orderLifeModel);
        }

        /// <summary>
        /// 添加一条库存回滚任务
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task AddRollBackTask(IncentiveOrder order, DateTime nowTime)
        {
            InventoryRollbackTask irTaskModel = new InventoryRollbackTask()
            {
                CreateTime = nowTime,
                ExcuteCount = 0,
                IARID = order.IARID,
                IBRID = order.IBRID,
                //MallID = order.MallID,
                State = Enum.StateType.Normal,
                StoreCount = order.SendIARCount,
                UpdateTime = nowTime
            };
            await InventoryRollbackTaskService.GetInstance.InsertTask(irTaskModel);
        }


        /// <summary>
        /// 扣除积分
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="orderTask">订单任务实体</param>
        /// <returns></returns>
        private async Task<BonusPostResponse> ModifyVipBonus(IncentiveOrder order, OrderPoolTask orderTask)
        {
            var bonus = -(order.SubtractScore * order.SendIARCount);
            var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
            {
                Bonus = bonus,
                BonusAction = ClientUser.Enum.BonusAction.FullGift_Redu,
                BonusTime = order.CreateTime,
                MallID = order.MallID,
                RefID = order.OrderNumber,
                UserID = order.UserID
            };
            ClientUser.Service.ContractModel.BonusPostResponse response = null;
            try
            {
                response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
            }
            catch (Exception ex)
            {
                response = new ClientUser.Service.ContractModel.BonusPostResponse() { Code = -1, Message = ex.ToString() };
            }

            orderTask.Request = Newtonsoft.Json.JsonConvert.SerializeObject(bonusRequest);
            orderTask.Response = string.IsNullOrEmpty(response.Message) ? "流程完成" : response.Message;

            return response;
        }

        /// <summary>
        /// 订单成功后续逻辑
        /// </summary>
        /// <param name="order"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task OrderSuccessFollowUp(IncentiveOrder order, DateTime nowTime)
        {
            //调整统计数量
            await Statisice(order, nowTime);

            //记录满赠成功推送队列任务
            await AddPushMqTask(order);
        }

        /// <summary>
        /// 统计
        /// </summary>
        /// <param name="order"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task Statisice(IncentiveOrder order, DateTime nowTime)
        {
            #region 当前满赠的每日统计
            DailyStatisice dailySModel = new DailyStatisice()
            {
                CreateTime = nowTime,
                IARID = order.IARID,
                IBRID = order.IBRID,
                JoinCount = order.SendIARCount,
                MallID = order.MallID,
                ReturnCount = 0,
                CreateDay = Mc.Web.Util.Common.GetDaysNumber()
            };
            await StatisiceService.GetInstance.DailyUpdateOrInsert(dailySModel);
            #endregion
            #region 不分满赠的每日统计
            TotalStatisice totalSModel = new TotalStatisice()
            {
                CreateTime = nowTime,
                CreateDay = Mc.Web.Util.Common.GetDaysNumber(),
                JoinCount = order.SendIARCount,
                MallID = order.MallID,
                ReturnCount = 0,
            };
            await StatisiceService.GetInstance.TotalUpdateOrInsert(totalSModel);
            #endregion
        }

        /// <summary>
        /// 记录满赠成功推送队列任务
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task AddPushMqTask(IncentiveOrder order)
        {
            IncentivePushMqTask task = new IncentivePushMqTask()
            {
                MallID = order.MallID,
                OrderID = order.ID,
                IncentiveChange = Enum.Other.IncentiveChangeType.Order,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            await _incentivePushMqTaskRepoAsync.Add(task);
        }
        #endregion

        #region 处理需要发放赠品的订单

        /// <summary>
        /// 每次数据获取条数
        /// </summary>
        private readonly int SENDTOPOOL_LIMIT = 100;

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string SENDTOPOOL_LOCKKEY = "SendToPool";

        /// <summary>
        /// 读取一条需要发放赠品的订单，并将其加入赠品发放任务表中
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> SendToPool()
        {
            JobResponse result = new JobResponse();
            bool isLocked = redisRep.LockeTake(SENDTOPOOL_LOCKKEY, LOCKKEY_PREFIX, 50);
            if (!isLocked)
            {
                result.Message = "正在执行中...";
                Loger.GetInstance.LogInfo($"扫描需要发放赠品的订单任务[SendToPool]:redis锁中");
                return result;
            }
            string tracId = Loger.GetInstance.GetTraceId();

            var orderList = await IncentiveOrderService.GetInstance.GetByWaitSend(SENDTOPOOL_LIMIT);
            if (orderList == null || orderList.Count == 0)
            {
                redisRep.LockRelease(SENDTOPOOL_LOCKKEY, LOCKKEY_PREFIX);
                Loger.GetInstance.LogInfo($"扫描需要发放赠品的订单任务[SendToPool]:未查到可执行数据");
                return result;
            }
            Loger.GetInstance.LogInfo($"扫描需要发放赠品的订单任务[SendToPool]:本次执行数据—{JsonConvert.SerializeObject(orderList)}");

            //将订单状态从“待发放”变更为“发放中”
            await IncentiveOrderService.GetInstance.SetWaitSendToSending(orderList.Select(x => x.ID));

            var nowTime = DateTime.Now;

            foreach (var order in orderList)
            {
                Entity.Other.OrderPoolTask poolTaskModel = new Entity.Other.OrderPoolTask()
                {
                    OrderID = order.ID,
                    CreateTime = nowTime,
                    ExecuteCount = 0,
                    IsLock = false,
                    PoolTaskType = Entity.Other.PoolTaskType.SendGift,
                    MallID = order.MallID,
                    State = Enum.StateType.Normal,
                    UpdateTime = nowTime
                };
                await IncentiveOrderService.GetInstance.InsertPayTask(poolTaskModel);
            }
            redisRep.LockRelease(SENDTOPOOL_LOCKKEY, LOCKKEY_PREFIX);
            Loger.GetInstance.LogInfo($"扫描需要发放赠品的订单任务[SendToPool]:本次执行成功");
            return result;
        }

        #endregion

        #region 自动发放赠品任务

        /// <summary>
        /// 重试执行次数
        /// </summary>
        private const int GETORDERSEND_EXECUTECOUNT = 2;

        /// <summary>
        /// 重试间隔（单位：秒）
        /// </summary>
        private const int GETORDERSEND_INTERVALSECONDS = 120;

        /// <summary>
        /// 每批次获取的任务条数
        /// </summary>
        private const int GETORDERSEND_LIMIT = 100;

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string GETORDERSEND_LOCKKEY = "GetOrderSend";

        /// <summary>
        /// 获取需要发放赠品的订单任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> GetOrderSend()
        {
            JobResponse result = new JobResponse();
            bool isLocked = redisRep.LockeTake(GETORDERSEND_LOCKKEY, LOCKKEY_PREFIX, 50);
            if (!isLocked)
            {
                result.Message = "正在执行中...";
                Loger.GetInstance.LogInfo($"发放赠品任务[GetOrderSend]:redis锁中");
                return result;
            }
            string tracId = Loger.GetInstance.GetTraceId();
            var orderTaskList = await IncentiveOrderService.GetInstance.GetOrderPoolList(PoolTaskType.SendGift, GETORDERSEND_EXECUTECOUNT, GETORDERSEND_INTERVALSECONDS, GETORDERSEND_LIMIT);
            if (orderTaskList == null || orderTaskList.Count == 0)
            {
                redisRep.LockRelease(GETORDERSEND_LOCKKEY, LOCKKEY_PREFIX);
                Loger.GetInstance.LogInfo($"发放赠品任务[GetOrderSend]:未查询到可执行数据", tracId);
                return result;
            }
            Loger.GetInstance.LogInfo($"发放赠品任务[GetOrderSend]:本次执行数据({orderTaskList.Count}条)——{JsonConvert.SerializeObject(orderTaskList)}", tracId);

            //锁定这批准备执行的任务
            await IncentiveOrderService.GetInstance.SetOrderPoolManyLock(orderTaskList.Select(x => x.ID));
            foreach (var orderPayTask in orderTaskList)
            {
                try
                {
                    await ToSend(orderPayTask, tracId);
                }
                catch (Exception ex)
                {
                    result.Code = -1;
                    result.Message = ex.Message;
                    Loger.GetInstance.LogError($"发放赠品任务[GetOrderSend]:执行任务失败——{JsonConvert.SerializeObject(orderPayTask)}", tracId);
                }

            }
            redisRep.LockRelease(GETORDERSEND_LOCKKEY, LOCKKEY_PREFIX);
            Loger.GetInstance.LogInfo($"发放赠品任务[GetOrderSend]:本次执行成功({orderTaskList.Count}条)", tracId);
            return result;
        }

        /// <summary>
        /// 发放赠品
        /// </summary>
        /// <param name="orderTask">订单任务</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ToSend(OrderPoolTask orderTask, string tracId)
        {
            var nowTime = DateTime.Now;
            orderTask.ExecuteCount += 1;

            var order = await IncentiveOrderService.GetInstance.GetOrderByID(orderTask.OrderID);

            //发放赠品
            await GetAllBySend(order, orderTask, nowTime, tracId);

            #region 更新订单任务池的执行状态
            //在修改时直接设置
            //orderTask.IsLock = false;
            //orderTask.LockTime = nowTime;
            //orderTask.UpdateTime = nowTime;
            await IncentiveOrderService.GetInstance.UpdateOrderPoolTask(orderTask);
            #endregion

            #region 当任务执行完成时，处理“等待发送”状态的赠品（注：发送报错时就可能会有此情况）
            if (orderTask.State == Enum.StateType.Deleted)
            {
                await SendMaxHandle(order.ID, orderTask);
            }
            #endregion
        }
        /// <summary>
        /// 调用赠品发放接口
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="orderTask">订单任务实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task GetAllBySend(IncentiveOrder order, OrderPoolTask orderTask, DateTime nowTime, string tracId)
        {
            var incentiveRequest = new Incentive.Service.ContractModel.DTO.V1.Order.GetAllBySendParam()
            {
                MallID = orderTask.MallID,
                OrderID = order.ID,
                SendState = Enum.SendStateType.SendWait,
                SendTime = nowTime,
                UserID = order.UserID,
                OperatingMsg = "赠品自动发放（发放所有赠品）"
            };
            orderTask.Request += Newtonsoft.Json.JsonConvert.SerializeObject(incentiveRequest);
            try
            {
                var incentiveResponse = await Incentive.Service.Client.APIClient.GetInstance.GetAllBySendAsync(incentiveRequest);
                Loger.GetInstance.LogInfo($"发放赠品任务[GetOrderSend]:本次发放结果—{JsonConvert.SerializeObject(order)}—{JsonConvert.SerializeObject(incentiveResponse)}", tracId);

                if (incentiveResponse.Code == Incentive.Service.Code.ServiceCode.Success)
                {
                    orderTask.State = Enum.StateType.Deleted;
                    orderTask.Response = String.Format("赠品自动发放流程完成（{0}）", Newtonsoft.Json.JsonConvert.SerializeObject(incentiveResponse));
                }
                else
                {
                    orderTask.Response = incentiveResponse.Message;
                }
            }
            catch (Exception ex)
            {
                //Mc.Log.Log4Helper.GetInstance.Error("[1]SendGiftTask Error，{0}", ex.ToString());
                orderTask.Response = ex.ToString();
                Loger.GetInstance.LogError($"发放赠品任务[GetOrderSend]:本次发放接口出错—{JsonConvert.SerializeObject(order)}", ex, tracId);
            }
            finally
            {
                //当执行已达最大次数且该任务还未执行完时，直接将该任务状态置为：“完成”（注：完成不代表执行成功）
                if (orderTask.ExecuteCount >= EXECUTECOUNT && orderTask.State == Enum.StateType.Normal)
                {
                    orderTask.State = Enum.StateType.Deleted;
                }
            }
        }

        /// <summary>
        /// 处理已达到任务最大执行次数的未完成任务（将发放赠品任务的状态置为“完成”，将订单明细中处于“等待发送”的赠品状态改为“发送失败”）
        /// 注：发放赠品任务执行完成，不一定就是成功的，也有可能是失败了且达到最大执行次数的
        /// </summary>
        /// <param name="orderID">主订单ID</param>
        /// <param name="orderTask">订单赠品发放任务实体</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task SendMaxHandle(long orderID, OrderPoolTask orderTask)
        {
            var nowTime = DateTime.Now;

            var orderItemList = await IncentiveOrderService.GetInstance.GetOrderItemList(orderID);
            //需要去更新订单总状态（false：不需要更新订单总的发送状态，true：需要更新）
            bool isUpdateSendState = false;

            foreach (var orderItem in orderItemList)
            {
                #region 积分
                var sendScore = orderItem.SendScore;
                if (sendScore != null && !string.IsNullOrEmpty(sendScore.ScoreNumber) && sendScore.SendState == Enum.SendStateType.SendWait)
                {
                    isUpdateSendState = true;
                    sendScore.SendState = Enum.SendStateType.SendFail;
                    sendScore.SendMsg = "系统异常";
                    sendScore.SendTime = nowTime;
                    await IncentiveOrderService.GetInstance.UpdateBySendScore(orderItem.OrderID, sendScore);
                }
                #endregion
                #region 抽奖机会
                var sendLotteryList = orderItem.SendLotteryList;
                if (sendLotteryList != null && sendLotteryList.Any())
                {
                    foreach (var sendLottery in sendLotteryList)
                    {
                        if (sendLottery.SendState == Enum.SendStateType.SendWait)
                        {
                            isUpdateSendState = true;
                            sendLottery.SendState = Enum.SendStateType.SendFail;
                            sendLottery.SendMsg = "系统异常";
                            sendLottery.SendTime = nowTime;
                            await IncentiveOrderService.GetInstance.UpdateBySendLottery(orderItem.OrderID, sendLottery);
                        }
                    }
                }
                #endregion
                #region 卡券
                var sendCouponList = orderItem.SendCouponList;
                if (sendCouponList != null && sendCouponList.Any())
                {
                    foreach (var sendCoupon in sendCouponList)
                    {
                        if (sendCoupon.SendState == Enum.SendStateType.SendWait)
                        {
                            isUpdateSendState = true;
                            sendCoupon.SendState = Enum.SendStateType.SendFail;
                            sendCoupon.SendMsg = "系统异常";
                            sendCoupon.SendTime = nowTime;
                            await IncentiveOrderService.GetInstance.UpdateBySendCoupon(orderItem.OrderID, sendCoupon);
                        }
                    }
                }
                #endregion
            }
            //如果有赠品的发送状态被更改，则需要去更新订单总的发送状态
            if (isUpdateSendState)
            {
                string id = string.Format("{0}_{1}", Entity.Other.PoolTaskType.OrderSendState.ToString(), orderID);
                await orderPoolRepAsync.AddSendState(id, orderID, orderTask.MallID);
            }
        }

        #endregion

        #region 库存回滚任务

        /// <summary>
        /// 重试次数
        /// </summary>
        private readonly int STOREBACK_EXECUTECOUNT = 1;

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string STOREBACK_LOCKKEY = "StoreRollback";

        /// <summary>
        /// 库存退回
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> StoreRollback()
        {
            JobResponse result = new JobResponse();
            bool isLocked = redisRep.LockeTake(STOREBACK_LOCKKEY, LOCKKEY_PREFIX, 50);
            if (!isLocked)
            {
                result.Message = "正在执行中...";
                Loger.GetInstance.LogInfo($"库存回滚任务[StoreRollback]:redis锁中");
                return result;
            }
            string traceId = Loger.GetInstance.GetTraceId();
            var storeRollTaskList = await InventoryRollbackTaskService.GetInstance.GetListByRoll(STOREBACK_EXECUTECOUNT);
            if (storeRollTaskList == null || storeRollTaskList.Count == 0)
            {
                redisRep.LockRelease(STOREBACK_LOCKKEY, LOCKKEY_PREFIX);
                Loger.GetInstance.LogInfo($"库存回滚任务[StoreRollback]:未获取到可执行数据", traceId);
                return result;
            }
            Loger.GetInstance.LogInfo($"库存回滚任务[StoreRollback]:本次执行数据为({storeRollTaskList.Count}条)—{JsonConvert.SerializeObject(storeRollTaskList)}", traceId);

            var nowTime = DateTime.Now;

            foreach (var item in storeRollTaskList)
            {
                await IncentiveAdvancedRuleService.GetInstance.CountRollBack(item.IARID, item.StoreCount);
                item.UpdateTime = nowTime;
                item.State = Enum.StateType.Deleted;
                item.Msg = "成功";
                await InventoryRollbackTaskService.GetInstance.UpdateTask(item);
            }
            redisRep.LockRelease(STOREBACK_LOCKKEY, LOCKKEY_PREFIX);
            Loger.GetInstance.LogInfo($"库存回滚任务[StoreRollback]:本次执行完成", traceId);
            return result;
        }

        #endregion

        #region 订单总发送状态自动更新服务

        /// <summary>
        /// 重试次数
        /// </summary>
        private const int SENDSTATEUPDATE_EXECUTECOUNT = 2;

        /// <summary>
        /// 重试间隔
        /// </summary>
        private const int SENDSTATEUPDATE_INTERVALSECONDS = 60;

        /// <summary>
        /// 每批次获取的数据条数
        /// </summary>
        private const int SENDSTATEUPDATE_LIMIT = 100;

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string SENDSTATEUPDATE_LOCKKEY = "SendStateUpdate";

        /// <summary>
        /// 变更订单总的赠品发放状态
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> SendStateUpdate()
        {
            JobResponse result = new JobResponse();
            bool isLocked = redisRep.LockeTake(SENDSTATEUPDATE_LOCKKEY, LOCKKEY_PREFIX, 50);
            if (!isLocked)
            {
                result.Message = "正在执行中...";
                Loger.GetInstance.LogInfo($"变更订单总的赠品发放状态任务[SendStateUpdate]:redis锁中");
                return result;
            }
            var nowTime = DateTime.Now;
            string tracId = Loger.GetInstance.GetTraceId();
            var sendStateTaskList = await IncentiveOrderService.GetInstance.GetOrderPoolList(Entity.Other.PoolTaskType.OrderSendState, SENDSTATEUPDATE_EXECUTECOUNT
                , SENDSTATEUPDATE_INTERVALSECONDS, SENDSTATEUPDATE_LIMIT);
            if (sendStateTaskList == null || !sendStateTaskList.Any())
            {
                redisRep.LockRelease(SENDSTATEUPDATE_LOCKKEY, LOCKKEY_PREFIX);
                Loger.GetInstance.LogInfo($"变更订单总的赠品发放状态任务[SendStateUpdate]:未获取到可执行数据", tracId);
                return result;
            }
            Loger.GetInstance.LogInfo($"变更订单总的赠品发放状态任务[SendStateUpdate]:本次执行数据—{JsonConvert.SerializeObject(sendStateTaskList)}", tracId);

            var orderIDs = sendStateTaskList.Select(x => x.OrderID);
            var orderItemList = await IncentiveOrderService.GetInstance.GetOrderItemListByOrderIDs(orderIDs);
            var orderItem_Dic = orderItemList.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);
            /*
             * 订单总的赠品发送状态变更规则如下：
             * 1. 若其所有订单子项中的所有赠品的状态都处于“发送成功”，则总状态为“发送成功”
             * 2. 若其所有订单子项中的所有赠品的状态都处于“发送失败”，则总状态为“发送失败”
             * 3. 若其所有订单子项中的部分赠品状态处于“发送成功”、部分赠品状态处于“发送失败”，则总状态为“部分成功”
             * 注：总状态“待发送”和“发送中”由自动发放赠品服务处理，此处不管
             */
            //是否全部成功（默认：是）
            var isAllSuccess = true;
            //是否全部失败（默认：是）
            var isAllFail = true;
            foreach (var orderIDKey in orderItem_Dic.Keys)
            {
                var orderItemValus = orderItem_Dic[orderIDKey];
                foreach (var orderItem in orderItemValus)
                {
                    var checkTup = CheckOrderItemSend(orderItem);
                    isAllSuccess = isAllSuccess && checkTup.Item1;
                    isAllFail = isAllFail && checkTup.Item2;
                }
                string request = "订单总发送赠品状态自动更新";
                #region 更新订单总的发送状态
                Enum.OrderSendStateType sendState = Enum.OrderSendStateType.PartialSuccess;
                if (isAllSuccess)
                {
                    sendState = Enum.OrderSendStateType.SendSuccess;
                }
                if (isAllFail)
                {
                    sendState = Enum.OrderSendStateType.SendFail;
                }
                string response = "订单总发送状态：" + sendState.Desc();
                IncentiveOrder order = await IncentiveOrderService.GetInstance.UpdateBySend(orderIDKey, sendState);
                #endregion

                #region 记录订单生命周期
                if (orderItemValus != null && orderItemValus.Any())
                {
                    await AddOrderLifeCycle(order, nowTime);
                }
                #endregion

                //全部发放成功
                if (sendState == Enum.OrderSendStateType.SendSuccess)
                {
                    //添加一条所有奖励发放成功之后发消息通知用户的任务
                    await AddAwardSuccessMsgTask(order);
                }

                //批量更新当前执行的所有订单任务池的任务状态
                var orderPoolIDs = sendStateTaskList.Select(x => x.ID);
                await IncentiveOrderService.GetInstance.UpdateOrderPoolTaskBranch(orderPoolIDs, request, response, Enum.StateType.Deleted);
            }
            redisRep.LockRelease(SENDSTATEUPDATE_LOCKKEY, LOCKKEY_PREFIX);
            Loger.GetInstance.LogInfo($"变更订单总的赠品发放状态任务[SendStateUpdate]:本次执行完成", tracId);
            return result;
        }

        /// <summary>
        /// 添加一条所有奖励发放成功之后发消息通知用户的任务
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task AddAwardSuccessMsgTask(IncentiveOrder order)
        {
            AwardSuccessMsgTask task = new AwardSuccessMsgTask
            {
                MallID = order.MallID,
                OrderID = order.ID,
                AwardSendTime = DateTime.Now,
                TaskStatus = TaskStatusEnum.Wait,
                Count = 0,
                Desc = "创建任务",
                ExecTime = DateTime.Now,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            await awardSuccessMsgTaskRepAsync.Add(task);
        }

        /// <summary>
        /// 添加订单生命周期
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task AddOrderLifeCycle(IncentiveOrder order, DateTime nowTime)
        {
            OrderLifeCycle orderLifeModel = new OrderLifeCycle()
            {
                MallID = order.MallID,
                OrderID = order.ID,
                OrderNumber = order.OrderNumber,
                OrderOperationType = Enum.OrderOperationType.OrderSendStateChange,
                OperatingMsg = "自动更新订单总的发送状态",
                OperatingTime = nowTime
            };
            await IncentiveOrderService.GetInstance.AddOrderLife(orderLifeModel);
        }

        /// <summary>
        /// 检查订单子项中的所有赠品发放状态
        /// key：isAllSuccess  
        /// value：isAllFail
        /// </summary>
        /// <param name="orderItem">订单子项实体</param>
        /// <returns></returns>
        private Tuple<bool, bool> CheckOrderItemSend(IncentiveOrderItem orderItem)
        {
            //是否全部成功（默认：是）
            var isAllSuccess = true;
            //是否全部失败（默认：是）
            var isAllFail = true;

            //如果有积分赠品
            if (orderItem.SendScore != null && !string.IsNullOrEmpty(orderItem.SendScore.ScoreNumber))
            {
                if (orderItem.SendScore.SendState == Enum.SendStateType.SendSuccess)
                {
                    isAllFail = false;
                }
                else
                {
                    isAllSuccess = false;
                }
            }
            //如果有抽奖机会赠品
            if (orderItem.SendLotteryList != null && orderItem.SendLotteryList.Any())
            {
                var sendItemFailList = orderItem.SendLotteryList.Where(x => x.SendState == Enum.SendStateType.SendFail);
                if (sendItemFailList == null || !sendItemFailList.Any())
                {
                    isAllFail = false;
                }
                else
                {
                    isAllSuccess = false;
                }
            }
            //如果有卡券赠品
            if (orderItem.SendCouponList != null && orderItem.SendCouponList.Any())
            {
                var sendItemFailList = orderItem.SendCouponList.Where(x => x.SendState == Enum.SendStateType.SendFail);
                if (sendItemFailList == null || !sendItemFailList.Any())
                {
                    isAllFail = false;
                }
                else
                {
                    isAllSuccess = false;
                }
            }

            return new Tuple<bool, bool>(isAllSuccess, isAllFail);
        }

        #endregion

    }
}
