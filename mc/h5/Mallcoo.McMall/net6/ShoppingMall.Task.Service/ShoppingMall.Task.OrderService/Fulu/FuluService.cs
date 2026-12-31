using Mc.HF.ContractModels;
using Mc.HF.Staging.Client.Factories;
using Mc.HF.Staging;
using Mc.PayCenter.Protocol;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.General.Respository;
using ShoppingMall.Task.OrderService.PackUp;
using ShoppingMall.Task.OrderService.ThirdPartyOrder;
using ShoppingMall.Task.OrderService.ThirdPartyOrder.Service;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Fulu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Service;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Request;
using ShoppingMall.ThirdParty.Service.Impl.Fulu;
using ShoppingMall.Entity;
using ShoppingMall.ThirdParty.Service.Impl.UploadImg;
using ShoppingMall.ThirdParty.Service.Model.UploadImg;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Service;
using ShoppingMall.Task.OrderService.ThridProduct;
using ShoppingMall.General;
using ShoppingMall.Repository;
using Mc.Mall.Enum;

namespace ShoppingMall.Task.OrderService.Fulu
{
    /// <summary>
    /// 福禄相关处理
    /// </summary>
    public class FuluService
    {
        #region GetInstance
        private static Lazy<FuluService> _instance = new Lazy<FuluService>(() => new FuluService());
        public static FuluService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 福禄商品变更
        /// </summary>
        FuluProductChangeTaskRepository fuluProductChangeTaskRepo => RepositoryContainer.Resolve<FuluProductChangeTaskRepository>();

        /// <summary>
        /// 福禄订单通知
        /// </summary>
        FuluOrderNotifyTaskRepository fuluOrderNotifyTaskRepo => RepositoryContainer.Resolve<FuluOrderNotifyTaskRepository>();

        /// <summary>
        /// 福禄账号配置
        /// </summary>
        FuluAccountConfigRepository fuluAccountConfigRepo => RepositoryContainer.Resolve<FuluAccountConfigRepository>();

        /// <summary>
        /// 订单拓展信息
        /// </summary>
        OrderExpandRepository orderExpandRepo => RepositoryContainer.Resolve<OrderExpandRepository>();

        /// <summary>
        /// 获取订单卡密任务
        /// </summary>
        FuluOrderCardTaskRepository fuluOrderCardTaskRepo => RepositoryContainer.Resolve<FuluOrderCardTaskRepository>();

        /// <summary>
        /// 福禄商品导入service
        /// </summary>
        private FuluProductImportService fuluProductImportService => new FuluProductImportService();

        #endregion

        /// <summary>
        /// 商品变更（商场层和公共层共用）
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> HandelProductChange()
        {
            var tasks = fuluProductChangeTaskRepo.GetBatchWait(10, 3);
            if (tasks.Count == 0)
            {
                return JobResponse.Ok("暂无可执行任务");
            }
            var appIds = tasks.Select(x => x.AppID).Distinct().ToList();
            var accountConfigList = fuluAccountConfigRepo.GetList(x => appIds.Contains(x.AppID));
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var task in tasks)
                {
                    var accountConfig = accountConfigList.FirstOrDefault(x => x.AppID == task.AppID);
                    if (accountConfig == null)
                    {
                        fuluProductChangeTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "未查询到账号配置");
                        continue;
                    }
                    var code = task.ProductID.ToString();

                    if (task.ChangedType == 1)
                    {
                        if (string.IsNullOrEmpty(task.ProductSaleStatus))
                        {
                            fuluProductChangeTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "缺少ProductSaleStatus字段");
                            continue;
                        }
                        if (task.ProductSaleStatus == "上架")
                        {
                            //上架不处理
                            fuluProductChangeTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "上架不处理");
                            continue;
                        }
                        ProductSpec innerSpec = work.ProductSpec.Get(x => x.ProductSource3TP == Enum.ProductSource3TP.Fulu && x.Code == code && x.MallID == accountConfig.MallID);
                        if (innerSpec == null)
                        {
                            //未查询指定商品
                            fuluProductChangeTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "未查询指定商品");
                            continue;
                        }
                        work.ProductRep.Offline(work, new List<long>() { innerSpec.ProductID }, "第三方通知", 0);
                        fuluProductChangeTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "成功");
                        continue;
                    }
                    if (string.IsNullOrEmpty(task.ProductPrice))
                    {
                        fuluProductChangeTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "缺少ProductPrice字段");
                        continue;
                    }
                    ProductSpec spec = work.ProductSpec.Get(x => x.ProductSource3TP == Enum.ProductSource3TP.Fulu && x.Code == code && x.MallID == accountConfig.MallID);
                    if (spec == null)
                    {
                        fuluProductChangeTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "未查询指定商品");
                    }
                    ProductSpecExpenses specExpenses = work.ProductSpecExpenses.Get(x => x.ProductSpecID == spec.ID && x.MallID == accountConfig.MallID);

                    Product product = work.ProductRep.GetByThirdCode(accountConfig.MallID, code, Enum.ProductSource3TP.Fulu);
                    //获取调整后的价格（兼容商场层和公共层）
                    decimal raisedSkuPrice = fuluProductImportService.GetRaisedSkuPrice(accountConfig.MallID, product.ChannelID, task.ProductPrice);

                    work.ProductSpecExpenses.UpdateCostPriceByID(specExpenses.ID, raisedSkuPrice, "第三方通知", 0);
                    fuluProductChangeTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "成功");

                    #region 同步到各个商场（仅公共层商品才会去实际执行此逻辑）
                    Dictionary<long, bool> specExpensesUpdateDic = new Dictionary<long, bool>();
                    specExpensesUpdateDic.Add(specExpenses.ID, true);

                    SkuSyncBusiness.GetInstance.ConductPublicProduct(product, null, specExpensesUpdateDic);
                    #endregion
                }
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 订单结果通知
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> HandelOrderNotify()
        {

            var tasks = fuluOrderNotifyTaskRepo.GetBatchWait(5, 3);
            if (tasks.Count == 0)
            {
                return JobResponse.Ok("暂无可执行任务");
            }
            var orderNos = tasks.Select(x => x.OutOrderNo).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                var orders = work.OrderRep.GetList(x => orderNos.Contains(x.OrderNo)).ToList();
                var orderDetails = work.OrderDetailRep.GetList(x => orderNos.Contains(x.OrderNo) && x.Status == Status.Normal && x.OrderMode == Enum.OrderMode.Order).ToList();
                foreach (var task in tasks)
                {
                    var order = orders.FirstOrDefault(x => x.OrderNo == task.OutOrderNo);
                    if (order == null)
                    {
                        fuluOrderNotifyTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "未查询到订单信息");
                        continue;
                    }
                    if (!string.IsNullOrWhiteSpace(task.OperatorSerialNumber))
                    {
                        var orderExpand = orderExpandRepo.Get(x => x.OrderID == order.ID);
                        orderExpand.Recharge.OperatorSerialNumber = task.OperatorSerialNumber;
                        orderExpandRepo.UpdateOne(x => x.OrderID == order.ID, x => x.Set(t => t.Recharge, orderExpand.Recharge));
                    }
                    if (task.OrderStatus == "untreated")
                    {
                        fuluOrderNotifyTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "不处理等下次通知");
                        continue;
                    }

                    if (task.OrderStatus == "success" && order.ThirdPartyOrderStatus == Enum.ThirdPartyOrderStatus.Fulu_RechargSuccess)
                    {
                        fuluOrderNotifyTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已处理 无需处理");
                        continue;
                    }
                    var orderDetail = orderDetails.FirstOrDefault(x => x.OrderID == order.ID);
                    if (task.OrderStatus == "success")
                    {
                        order.ThirdPartyOrderStatus = Enum.ThirdPartyOrderStatus.Fulu_RechargSuccess;
                        OrderNewService.GetInstance.CompleteOrder(work, order);
                        work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "第三方通知", Enum.ThirdPartyOrderStatus.Fulu_RechargSuccess, "", thirdOrderStatusMsg: "充值成功");
                        decimal price = Convert.ToDecimal(string.IsNullOrWhiteSpace(task.Price) ? "0" : task.Price);
                        if (price > 0 && orderDetail.CostPrice.Value != price)
                        {
                            //更细成本价
                            work.OrderDetailRep.UpdateCostPrice(work, orderDetail.ID, price);
                        }
                        //添加
                        fuluOrderCardTaskRepo.Insert(new Entity.Fulu.FuluOrderCardTask(order.MallID, task.AppID, order.ID, order.OrderNo));
                        fuluOrderNotifyTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已处理成功");

                        //确认使用清结算中心资金池
                        await CallSettlementEnsure(order, TransactionStatus.Ensure);

                        continue;
                    }

                    if (task.OrderStatus == "failed" && order.ThirdPartyOrderStatus == Enum.ThirdPartyOrderStatus.Fulu_RechargFail)
                    {
                        fuluOrderNotifyTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已处理 无需处理");
                        continue;
                    }
                    if (task.OrderStatus == "failed")
                    {
                        order.ThirdPartyOrderStatus = Enum.ThirdPartyOrderStatus.Fulu_RechargFail;
                        FuluOrderCreateService.GetInstance.AutoRefund(orderDetail);
                        work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "第三方通知", Enum.ThirdPartyOrderStatus.Fulu_RechargFail, "", thirdOrderStatusMsg: "充值失败");

                        //回滚占用的清结算中心资金池
                        await CallSettlementEnsure(order, TransactionStatus.RollBack);

                        fuluOrderNotifyTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "已处理成功");
                    }
                }
            }
            return JobResponse.Ok("执行成功");
        }




        /// <summary>
        /// 调用清结算中心资金预占用结果确认接口
        /// </summary>
        /// <param name="order"></param>
        /// <param name="tStatus"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task CallSettlementEnsure(Order order, TransactionStatus tStatus)
        {
            //只有公共库福禄商品需要处理
            if (order.ProductSource3TP != Enum.ProductSource3TP.Fulu || order.ShopID != WebConfig.VirtulShopID)
            {
                return;
            }

            MallSettlementEnsureRequest ensureRequest = new MallSettlementEnsureRequest()
            {
                MallID = order.MallID,
                CashPlatformID = SettlementConfig.CashPlatformID,
                CashBusinessID = SettlementConfig.CashBusinessID_Fulu,
                PreType = PreType.Use,
                RefID = order.OrderNo,
                TransactionStatus = tStatus
            };
            await MallSettlementEnsureService.GetInstance.Execute(ensureRequest, order.MallID, order.OrderNo);
        }

        /// <summary>
        /// 获取订单卡密任务
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> HandelOrderCardTask()
        {
            var tasks = fuluOrderCardTaskRepo.GetBatchWait(5, 3);
            if (tasks.Count == 0)
            {
                return JobResponse.Ok("暂无可执行任务");
            }
            var appID = WebConfig.TSPAppID;
            var request = new List<StagingRequestInt64>();
            var ids = tasks.Select(x => x.ID).ToList();
            fuluOrderCardTaskRepo.UpdateTask(ids, Enum.Custom.ExecuteStatusEnum.Executing, "执行中");
            try
            {

                foreach (var task in tasks)
                {
                    request.Add(new StagingRequestInt64()
                    {
                        AppID = appID,
                        Data = task.ID,
                        MallID = task.MallID,
                        RouteUrl = "/fulu/get/ordercard",
                        Suffix = "fulucardorder",
                        TraceID = Loger.GetInstance.GetTraceId(),
                    });
                }
                var result = StagingServiceFactory.Instance.SendBatch(request);
                if (!result.IsSuccess)
                {
                    fuluOrderCardTaskRepo.UpdateTask(ids, Enum.Custom.ExecuteStatusEnum.WaitExecute, "待执行",-1);
                    return JobResponse<string>.Bad($"执行出错");
                }

            }
            catch (Exception ex)
            {
                fuluOrderCardTaskRepo.UpdateTask(ids, Enum.Custom.ExecuteStatusEnum.WaitExecute, "待执行",-1);
                return JobResponse<string>.Bad($"执行出错:{ex.Message}");
            }

            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 获取订单卡密信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<JobResponse<string>> GetOrderCard(JobRequestInt64 request)
        {
            var task = fuluOrderCardTaskRepo.Get(x => x.ID == request.Data);
            if (task == null)
            {
                return JobResponse<string>.Bad($"未获取到指定任务");
            }
            var account = fuluAccountConfigRepo.GetByMallId(task.MallID);
            if (account == null)
            {
                return JobResponse<string>.Bad($"福禄账号未配置");
            }
            if (account.AppID != task.AppID)
            {
                return JobResponse<string>.Bad($"福禄账号AppID不匹配");
            }
            var orderExpand = orderExpandRepo.Get(x => x.OrderID == task.OrderID);
            string fuluOrderNo = orderExpand.Recharge.ThirdOrderNo;
            var res = await FuluOrderInfoService.GetInstance.Execute(new FuluOrderInfoRequest
            {
                orderNo = fuluOrderNo,
                outOrderNo = task.OrderNo
            }, account, task.MallID, task.OrderNo);

            if (!res.IsSuccess())
            {
                fuluOrderCardTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, res.msg);
                return JobResponse<string>.Bad($"获取福禄订单详情失败：" + res.msg);
            }
            var data = res.data;
            if (data.cards == null || data.cards.Count == 0)
            {
                fuluOrderCardTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "无卡密信息，无需处理");
                return JobResponse<string>.Ok($"无卡密信息，无需处理");
            }
            orderExpand.Recharge.Cards = new List<Card>();
            foreach (var card in data.cards)
            {
                Card cardEntity = new Card();
                cardEntity.CardType = card.cardType;
                cardEntity.CardPwd = FuluAESUtil.Decrypt(fuluOrderNo, account.ShopSecret, card.cardPwd);
                cardEntity.CardNumber = FuluAESUtil.Decrypt(fuluOrderNo, account.ShopSecret, card.cardNumber);
                cardEntity.CardDeadline = card.cardDeadline;
                //二维码需要上传到猫酷服务器
                if (card.cardType == 1 && !string.IsNullOrWhiteSpace(cardEntity.CardNumber))
                {
                    try
                    {
                        var uploadImgResponse = UploadImgService.GetInstance.InvokeUploadImgAPI<UploadImgResponse>(new UploadImgResquest()
                        {
                            pid = cardEntity.CardNumber,
                            folder = "mc",
                            type = 2,
                        });
                        if (uploadImgResponse.err == null)
                        {
                            cardEntity.CardNumber = "mc/" + uploadImgResponse.filePath;
                        }
                        else
                        {
                            fuluOrderCardTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "二维码图片上传报错");
                            return JobResponse<string>.Bad($"二维码图片上传报错");
                        }
                    }
                    catch (Exception ex)
                    {
                        fuluOrderCardTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, "二维码图片上传报错");
                        return JobResponse<string>.Bad($"二维码图片上传报错:" + ex.Message);
                    }
                }
                orderExpand.Recharge.Cards.Add(cardEntity);

            }
            orderExpandRepo.UpdateOne(x => x.ID == orderExpand.ID, x => x.Set(t => t.Recharge, orderExpand.Recharge));

            fuluOrderCardTaskRepo.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "处理成功");
            return JobResponse<string>.Ok($"处理成功");
        }
    }
}
