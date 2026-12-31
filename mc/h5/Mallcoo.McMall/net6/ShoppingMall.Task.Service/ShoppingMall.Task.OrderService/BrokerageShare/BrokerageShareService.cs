using Mc.HF.ContractModels;
using Mc.PayCenter.Protocol.Std;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Task;
using ShoppingMall.General;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Model;
using ShoppingMall.Task.Repository.Task;

namespace ShoppingMall.Task.OrderService.BrokerageShare
{
    /// <summary>
    /// 分账service
    /// </summary>
    public class BrokerageShareService
    {
        #region GetInstance
        private static Lazy<BrokerageShareService> lazy = new Lazy<BrokerageShareService>(() => { return new BrokerageShareService(); });
        private BrokerageShareService() { }
        public static BrokerageShareService GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 佣金分账任务表 仓储实例
        /// </summary>
        private BrokerageShareTaskRepository brokerageShareTaskRep => RepositoryContainer.Resolve<BrokerageShareTaskRepository>();

        /// <summary>
        /// 佣金分账任务表 仓储实例
        /// </summary>
        private BrokerageShareUnFreezeTaskRepository brokerageShareUnFreezeTaskRep => RepositoryContainer.Resolve<BrokerageShareUnFreezeTaskRepository>();

        /// <summary>
        /// 交易单表 仓储实例
        /// </summary>
        private TradeRebateRepository tradeRebateRep => RepositoryContainer.Resolve<TradeRebateRepository>();

        /// <summary>
        /// 增长唯一值
        /// </summary>
        private AutoIncrementedRepository autoIncrementedRep => RepositoryContainer.Resolve<AutoIncrementedRepository>();

        /// <summary>
        /// 订单明细拓展表 仓储实例
        /// </summary>
        private OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();
        #endregion

        /// <summary>
        /// 每次获取任务条数
        /// </summary>
        private const int SHARE_TASK_LIMIT = 5;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int SHARE_TASK_EXCUTECOUNT = 2;


        /// <summary>
        /// 每次获取任务条数
        /// </summary>
        private const int UNFREEZE_TASK_LIMIT = 10;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int UNFREEZE_TASK_EXCUTECOUNT = 3;

        #region 标准分账
        /// <summary>
        /// 标准分账
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> Share()
        {
            #region 获取一批待处理任务
            List<BrokerageShareTask> taskList = brokerageShareTaskRep.GetTaskList(SHARE_TASK_LIMIT, SHARE_TASK_EXCUTECOUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到待处理任务");
            }
            #endregion

            //获取其对应的一批订单相关信息
            IEnumerable<long> orderIds = taskList.Select(x => x.OrderID);
            List<Order> orderList = GetOrderListByIds(orderIds);
            List<OrderDetailForSkuBoughtEventRepModel> orderDetailList = GetDetailListByOrderIds(orderIds);
            List<TradeRebate> tradeRebateList = tradeRebateRep.GetListByNos(orderList.Select(x => x.TradeRebateNo));


            //记录本次已处理TradeRebateNo集合
            List<string> processedTradeRebateList = new List<string>();

            //循环处理分账任务
            foreach (BrokerageShareTask task in taskList)
            {
                Order order = orderList.FirstOrDefault(x => x.ID == task.OrderID);
                List<OrderDetailForSkuBoughtEventRepModel> oneOrderDetailList = orderDetailList.Where(x => x.OrderId == task.OrderID).ToList();
                if (order == null)
                {
                    brokerageShareTaskRep.AllFail(task.ID, "未找到订单数据，无需分账");
                    continue;
                }

                //退款中等待下次执行 
                if (order.IsRefunding)
                {
                    brokerageShareTaskRep.DelayOneDay(task.ID, "订单正在退款中，推迟一天执行");
                    continue;
                }



                TradeRebate tradeRebate = tradeRebateList.FirstOrDefault(x => x.TradeRebateNo == order.TradeRebateNo);
                if (tradeRebate == null)
                {
                    brokerageShareTaskRep.AllFail(task.ID, "未找到对应TradeRebate数据");
                    continue;
                }

                //无可分账金额直接分账失败
                if (order.TotalPrice2 <= 0)
                {
                    brokerageShareTaskRep.AllFail(task.ID, "订单无可用金额，无需分账");
                    processedTradeRebateList.Add(order.TradeRebateNo);

                    //记录已处理订单号
                    UpdateProcessedTradeRebateNo(order, tradeRebate);
                    continue;
                }

                //本次已执行，直接下次再执行
                if (processedTradeRebateList.Contains(order.TradeRebateNo))
                {
                    continue;
                }

                //多方分账结果集合
                List<bool> shareResultList = new List<bool>(task.ShareTeamList.Count);

                //循环处理分账方
                foreach (ShareTeam shareTeam in task.ShareTeamList)
                {
                    //分账成功的不用再次处理
                    if (shareTeam.TeamStatus == 2)
                    {
                        continue;
                    }

                    //计算分账金额
                    var shareAmount = Math.Floor(order.TotalPrice2 * (decimal)shareTeam.ShareRate) / 100;
                    if (shareAmount <= 0)
                    {
                        ShareItemFail(shareTeam, "", $"佣金计算结果为0，无需分账。TotalPrice2:{order.TotalPrice2},ShareRate:{shareTeam.ShareRate}");
                        shareResultList.Add(true);
                        continue;
                    }

                    //发起分账
                    shareResultList.Add(CreateShreOrder(task, order, shareTeam, shareAmount));
                }
                processedTradeRebateList.Add(order.TradeRebateNo);
                //如果多方都分账成功了，则解冻（不管分账几次，都只用解冻一次）
                if (shareResultList.Count > 0 && shareResultList.Count(x => x) == shareResultList.Count)
                {
                    //记录已处理订单号
                    UpdateProcessedTradeRebateNo(order, tradeRebate);
                    //分账解冻（task.ShareTeamList.FirstOrDefault()：因为不可能有多个主账户做分账，所以直接这样写）
                    ShreOrderFinish(task.ShareTeamList.FirstOrDefault().ShareType, tradeRebate.ID, order.ID, order.MallID, order.ShopID, tradeRebate.VOPPayAccount ?? 0, order.TradeRebateNo);
                }

                //任务执行结束
                TaskFinish(task);

                //记录分佣信息
                OrderDetailRecord(orderDetailList);
            }

            int successCount = taskList.Count(x => x.IsSuccess);
            int failCount = taskList.Count - successCount;
            return JobResponse.Ok(null, $"任务处理完成，本次共获取到 {taskList.Count} 条任务，处理成功 {successCount} 条，失败 {failCount} 条");
        }

        private void UpdateProcessedTradeRebateNo(Order order, TradeRebate tradeRebate)
        {
            if (tradeRebate.ProcessedOrderNos == null)
            {
                tradeRebate.ProcessedOrderNos = new List<string>();
            }
            tradeRebate.ProcessedOrderNos.Add(order.OrderNo);
            tradeRebateRep.UpdateProcessOrderNo(tradeRebate);
        }

        /// <summary>
        /// 发起分账
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="shareTeam"></param>
        /// <param name="shareAmount"></param>
        /// <returns></returns>
        private bool CreateShreOrder(BrokerageShareTask task, Order order, ShareTeam shareTeam, decimal shareAmount)
        {
            if (string.IsNullOrWhiteSpace(shareTeam.ShareAccount)) { return false; }
            string shareOrderNo = string.IsNullOrWhiteSpace(shareTeam.ShareOrderNo) ? autoIncrementedRep.GetStandardShareNo(order.MallID) : shareTeam.ShareOrderNo;
            var sharingData = new SharingData
            {
                Amount = shareAmount,
                Description = "佣金",
                MchId = long.Parse(shareTeam.ShareAccount),
                ShareOrderNo = shareOrderNo,
                ShopId = 0,
                Type = Mc.PayCenter.Enum.Std.ProfitShareType.Commission
            };
            if (shareOrderNo != shareTeam.ShareOrderNo)
            {
                shareTeam.ShareOrderNo = shareOrderNo;
                //先存一下分账单号，为接口幂等做准备
                brokerageShareTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ShareTeamList, task.ShareTeamList));
            }
            AsyncShareOrderRequest request = new AsyncShareOrderRequest();
            request.OrderNo = order.TradeRebateNo;
            request.PayTarget = 8;
            request.MallId = order.MallID;
            request.ShopId = order.ShopID;
            request.SharingDataExtend = new AsyncSharingDataExtend();
            request.SharingDataExtend.SharingData = new List<SharingData>() { sharingData };
            var res = Mc.PayCenter.Client.PayService.Instance.AsyncCreateShareOrder(request);
            var requestStr = Newtonsoft.Json.JsonConvert.SerializeObject(request);
            var responseStr = Newtonsoft.Json.JsonConvert.SerializeObject(res);
            if (res.Code != 1 || !(res.Data?.IsSuccess ?? false))
            {
                //分账失败，推迟一天再执行
                DelayOneDay(task.ID, shareTeam, requestStr, responseStr);
                return false;
            }

            //记录分账信息
            var shareOrder = res.Data.ShareOrderList.FirstOrDefault();
            ShareItemSuccess(shareTeam, sharingData.Amount, sharingData.ShareOrderNo, shareOrder?.PayShareOrderId, requestStr, responseStr);
            //立即存储防止 程序中断
            brokerageShareTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.ShareTeamList, task.ShareTeamList));
            return true;
        }

        /// <summary>
        /// 分账解冻
        /// </summary>
        /// <param name="shareType"></param>
        /// <param name="shopId"></param>
        /// <param name="orderID"></param>
        /// <param name="mallId"></param>
        /// <param name="payAccount">支付主账号</param>
        /// <param name="tradeRebateNo"></param>
        private void ShreOrderFinish(int shareType, long tradeID, long orderID, long mallId, long shopId, long payAccount, string tradeRebateNo)
        {
            //分账后解冻(无需单独创建任务，分账成功后直接解冻)
            SharingFinishOrderRequest request = GetPartSharingFinishRequest(mallId, tradeRebateNo);
            //VOP的收款主账号是“VOP专项收款账号”，标准版是商户
            if (shareType == 3 || payAccount == 0)
            {
                request.ShopId = shopId;
            }
            else
            {
                request.MchId = payAccount;
            }

            //添加一条对应的订单解冻任务（异步进行解冻）
            BrokerageShareUnFreezeTask unFreezeTask = new BrokerageShareUnFreezeTask()
            {
                MallID = mallId,
                TradeRebateID = tradeID,
                OrderID = orderID,
                Request = Newtonsoft.Json.JsonConvert.SerializeObject(request)
            };
            unFreezeTask.CreateTime = unFreezeTask.UpdateTime = unFreezeTask.ExcuteTime = DateTime.Now;
            brokerageShareUnFreezeTaskRep.Add(unFreezeTask);
        }

        /// <summary>
        /// 获取部分分账解冻入参对象
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        private SharingFinishOrderRequest GetPartSharingFinishRequest(long mallId, string orderNo)
        {
            // 完结分账单号，业务完结分账单号，注意唯一
            string sharingOrderNo = autoIncrementedRep.GetStandardShareNo(mallId);
            return new SharingFinishOrderRequest()
            {
                MallId = mallId,
                //ShopId = 0,
                //MchId = payAccount,
                SharingOrderNo = sharingOrderNo,
                OrderNo = orderNo,
                Description = "电商解冻",
                PayTarget = 8
            };
        }

        /// <summary>
        /// 任务执行结束
        /// </summary>
        /// <param name="task"></param>
        private void TaskFinish(BrokerageShareTask task)
        {
            int teamSuccessCount = task.ShareTeamList.Count(x => x.TeamStatus == 2);
            task.IsSuccess = teamSuccessCount == task.ShareTeamList.Count;
            task.ShareStatus = task.IsSuccess ? 3 : task.ShareStatus;
            task.Desc = "成功";
            if (!task.IsSuccess)
            {
                if (teamSuccessCount == 0)
                {
                    task.Desc = "全部分账失败";
                }
                else
                {
                    task.Desc = "部分分账失败";
                }
            }
            brokerageShareTaskRep.Finish(task.ID, task.ShareTeamList, task.ShareStatus, task.IsSuccess, task.Desc);
        }

        /// <summary>
        /// 分账方分账失败
        /// </summary>
        /// <param name="shareTeam"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void ShareItemFail(ShareTeam shareTeam, string request, string response)
        {
            shareTeam.TeamStatus = 3;
            shareTeam.Request = request;
            shareTeam.Response = response;
        }

        /// <summary>
        /// 分账方分账成功
        /// </summary>
        /// <param name="shareTeam"></param>
        /// <param name="shareAmount"></param>
        /// <param name="shareOrderNo"></param>
        /// <param name="payShareOrderId"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void ShareItemSuccess(ShareTeam shareTeam, decimal shareAmount, string shareOrderNo, string payShareOrderId, string request, string response)
        {
            shareTeam.ShareAmount = (double)shareAmount;
            shareTeam.ShareOrderNo = shareOrderNo;
            shareTeam.PayShareOrderId = payShareOrderId;
            shareTeam.TeamStatus = 2;
            shareTeam.Request = request;
            shareTeam.Response = response;
        }

        /// <summary>
        /// 延迟一天执行
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        private void DelayOneDay(string id, ShareTeam shareTeam, string request, string response)
        {
            ShareItemFail(shareTeam, request, response);

            brokerageShareTaskRep.DelayOneDay(id);
        }


        /// <summary>
        /// 获取对应订单集合
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        private List<Order> GetOrderListByIds(IEnumerable<long> orderIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderRep.GetListByIds(orderIds);
            }
        }

        /// <summary>
        /// 根据订单ID集合获取其对应的订单明细集合
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        private List<OrderDetailForSkuBoughtEventRepModel> GetDetailListByOrderIds(IEnumerable<long> orderIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.OrderDetailRep.GetOrderDetails(x => orderIds.Contains(x.OrderID) && x.OrderMode == Enum.OrderMode.Order);
            }
        }

        /// <summary>
        /// 订单明细扩展表中记录分佣金额
        /// </summary>
        /// <param name="orderDetailList"></param>
        private void OrderDetailRecord(List<OrderDetailForSkuBoughtEventRepModel> orderDetailList)
        {
            if (orderDetailList.Count == 0)
            {
                return;
            }

            //获取其所有的订单明细扩展信息，并对其做分佣记录修改（此处一定有值，因为创建分账任务时已经设置过）
            List<OrderDetailExpand> detailExpandList = orderDetailExpandRep.GetListByODIds(orderDetailList.Select(x => x.Id));
            foreach (OrderDetailForSkuBoughtEventRepModel orderDetail in orderDetailList)
            {
                OrderDetailExpand detailExpand = detailExpandList.FirstOrDefault(x => x.OrderDetailID == orderDetail.Id);
                if (detailExpand == null)
                {
                    continue;
                }

                //计算分佣金额，并记录
                decimal mbAmount = OrderCalculateHelper.GetShareAmount(orderDetail.SubTotalPrice2, detailExpand.MBScale);
                decimal pbAmount = OrderCalculateHelper.GetShareAmount(orderDetail.SubTotalPrice2, detailExpand.PBScale);
                orderDetailExpandRep.UpdateBrokerageAmount(detailExpand.ID, (double)mbAmount, (double)pbAmount);
            }
        }
        #endregion



        #region 分账资金解冻任务
        /// <summary>
        /// 分账资金解冻任务
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> UnFreeze()
        {
            //获取一批待处理任务
            List<BrokerageShareUnFreezeTask> taskList = brokerageShareUnFreezeTaskRep.GetWaitList(UNFREEZE_TASK_LIMIT, UNFREEZE_TASK_EXCUTECOUNT);
            if (taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未获取到待处理任务");
            }
            var tradeRebateIdList = taskList.Select(x => x.TradeRebateID);
            var tradeRebateList = tradeRebateRep.GetListByIds(tradeRebateIdList);
            foreach (BrokerageShareUnFreezeTask task in taskList)
            {
                var tradeRebate = tradeRebateList.FirstOrDefault(x => x.ID == task.TradeRebateID);
                if (tradeRebate == null)
                {
                    //任务执行结束
                    brokerageShareUnFreezeTaskRep.Finish(task.ID, "数据错误，未查询到指定tradeRebate数据", false);
                    continue;
                }
                if (tradeRebate.OrderNoList != null && tradeRebate.OrderNoList.Count > 0 && tradeRebate.ProcessedOrderNos != null)
                {
                    //未全部分账完，部分历史订单可能需要手动调整
                    if (tradeRebate.OrderNoList.Count != tradeRebate.ProcessedOrderNos.Count) {
                        //任务执行结束
                        brokerageShareUnFreezeTaskRep.Finish(task.ID, "当前分账的订单未全部抽佣完成", false,excuteCount:0);
                        continue;
                    }
                }

                SharingFinishOrderRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<SharingFinishOrderRequest>(task.Request);
                var response = Mc.PayCenter.Client.PayService.Instance.SharingFinishOrder(request);

                task.Response = Newtonsoft.Json.JsonConvert.SerializeObject(response);
                task.IsSuccess = response.Code == 1;
                //任务执行结束
                brokerageShareUnFreezeTaskRep.Finish(task.ID, task.Response, task.IsSuccess);

                //将交易分账表上置为已解冻
                if (task.IsSuccess)
                {
                    tradeRebateRep.UpdateThawed(task.TradeRebateID, request.SharingOrderNo);
                }
            }

            int successCount = taskList.Count(x => x.IsSuccess);
            int failCount = taskList.Count - successCount;
            return JobResponse.Ok(null, $"任务处理完成，本次共获取到 {taskList.Count} 条任务，处理成功 {successCount} 条，失败 {failCount} 条");
        }
        #endregion
    }
}
