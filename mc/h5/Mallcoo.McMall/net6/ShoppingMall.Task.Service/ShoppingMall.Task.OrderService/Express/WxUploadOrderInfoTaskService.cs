using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.OP.Service;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Response;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class WxUploadOrderInfoTaskService
    {
        #region GetInstance
        private static Lazy<WxUploadOrderInfoTaskService> _instance = new Lazy<WxUploadOrderInfoTaskService>(() => new WxUploadOrderInfoTaskService());
        public static WxUploadOrderInfoTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }


        #endregion

        #region 仓储

        private WxUploadOrderInfoTaskRepository wxUploadOrderInfoTaskRep => RepositoryContainer.Resolve<WxUploadOrderInfoTaskRepository>();

        private TradeRebateRepository tradeRebateRep => RepositoryContainer.Resolve<TradeRebateRepository>();

        private MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        private ExpressCompanyRepository expressCompanyRep => RepositoryContainer.Resolve<ExpressCompanyRepository>();
        #endregion


        private static ConcurrentDictionary<long, string> MALL_APPID_DICT = new ConcurrentDictionary<long, string>();




        /// <summary>
        /// 新增发货信息录入任务
        /// </summary>
        /// <param name="express"></param>
        public async System.Threading.Tasks.Task SaveTask(Entity.Express express)
        {
            var mallconfig = mallConfigRep.GetByMallID(express.MallID) ?? new MallConfig();
            if (!mallconfig.WxOrderUpload)
            {
                return;
            }
            WxUploadOrderInfoTask task = new WxUploadOrderInfoTask(express.MallID, express.ShopID, express.OrderID, express.OrderNo, express.CompanyName, express.ExpressNumber);
            await wxUploadOrderInfoTaskRep.InsertAsync(task);
        }

        /// <summary>
        /// 新增发货信息录入任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="orderID"></param>
        /// <param name="orderNo"></param>
        public void SaveTask(long mallID, long shopID, long orderID, string orderNo)
        {
            var mallconfig = mallConfigRep.GetByMallID(mallID) ?? new MallConfig();
            if (!mallconfig.WxOrderUpload)
            {
                return;
            }
            WxUploadOrderInfoTask task = new WxUploadOrderInfoTask(mallID, shopID, orderID, orderNo);
            wxUploadOrderInfoTaskRep.Insert(task);
        }

        /// <summary>
        /// 微信发货信息录入任务
        /// </summary>
        /// <param name="maxExecute"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> Job(int maxExecute = 3, int limit = 10)
        {
            List<WxUploadOrderInfoTask> taskList = await wxUploadOrderInfoTaskRep.GetListAsync(maxExecute, limit);
            if (taskList.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            var mallIds = taskList.Select(x => x.MallID).Distinct().ToList();
            var mallConfigList = await mallConfigRep.GetListAsync(x => mallIds.Contains(x.MallID));
            List<Order> orders = new List<Order>();
            List<OrderTrade> orderTradeList = new List<OrderTrade>();
            List<OrderDetail> orderDetailList = new List<OrderDetail>();
            var orderIds = taskList.Select(x => x.OrderID).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                orders = await work.OrderRep.GetListAsync(x => orderIds.Contains(x.ID));
                var orderTradeIds = orders.Select(x => x.OrderTradeID).Distinct().ToList();
                orderTradeList = await work.OrderTradeRep.GetListAsync(x => orderTradeIds.Contains(x.ID));
                orderDetailList = await work.OrderDetailRep.GetListAsync(x => orderIds.Contains(x.OrderID) && x.OrderMode == Enum.OrderMode.Order);
            }
            foreach (var task in taskList)
            {
                var mallConfig = mallConfigList.FirstOrDefault(x => x.MallID == task.MallID) ?? new MallConfig();
                if (!mallConfig.WxOrderUpload)
                {
                    await wxUploadOrderInfoTaskRep.FinishTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "未开通录入配置");
                    continue;
                }
                var order = orders.FirstOrDefault(x => x.ID == task.OrderID);
                if (order == null || !DataDict.CAN_UPLOAD_PAYTYPELIST.Contains(order.PayType))
                {
                    await wxUploadOrderInfoTaskRep.FinishTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "当前订单无需发货录入");
                    continue;
                }
                var orderTrade = orderTradeList.FirstOrDefault(x => x.ID == order.OrderTradeID);
                if (orderTrade.TotalAmount == 0)
                {
                    await wxUploadOrderInfoTaskRep.FinishTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "当前交易单无金额无需发货录入");
                    continue;
                }
                var appId = "";
                if (!MALL_APPID_DICT.ContainsKey(task.MallID))
                {
                    var res = await GetWxAppIDListService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetWxAppIDListRequest { MallID = task.MallID }, task.MallID);
                    if (res.Code != 1 || res.Data == null || res.Data.Count == 0)
                    {
                        await wxUploadOrderInfoTaskRep.FinishTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, $"获取商场小程序appId失败:{res.Msg}", DateTime.Now.AddMinutes(1));
                        continue;
                    }
                    appId = res.Data[0].Authorizer_AppId;
                    MALL_APPID_DICT.TryAdd(task.MallID, appId);
                }
                else
                {
                    appId = MALL_APPID_DICT[task.MallID];
                }

                //获取当前用户的openid
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfoAsync(new Mc.ClientUser.Service.ContractModel.GetUserSNSInfoRequest { MallID = task.MallID, UserID = order.UID, SNSType = Mc.Mall.Enum.SNSType.WeiXin });
                if (userRes.Code != 1)
                {
                    await wxUploadOrderInfoTaskRep.FinishTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, $"获取当前用户微信小程序openid失败:{userRes.Message}", DateTime.Now.AddMinutes(1));
                    continue;
                }

                var tokenRes = await GetMiniAccessTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetMiniAccessTokenRequest { AppID = appId }, task.MallID, appId);
                if (tokenRes.Code != 1)
                {
                    await wxUploadOrderInfoTaskRep.FinishTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, $"获取商场小程序token失败:{tokenRes.Msg}", DateTime.Now.AddMinutes(1));
                    continue;
                }


                string openId = userRes.Data.WxMiniOpenID;
                string accessToken = tokenRes.Data;
                ExpressCompany expressCompany = null;
                if (!string.IsNullOrWhiteSpace(task.CompanyName) && !string.IsNullOrWhiteSpace(task.ExpressNumber))
                {
                    expressCompany = await expressCompanyRep.GetAsync(x => x.CompanyName == task.CompanyName);
                    if (expressCompany == null || string.IsNullOrWhiteSpace(expressCompany.WxDeliveryID))
                    {
                        await wxUploadOrderInfoTaskRep.FinishTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, $"未匹配到指定运力公司", DateTime.Now);
                        //消息提醒
                        Loger.GetInstance.LogError($"{order.OrderNo}:未匹配到指定运力公司");
                        continue;
                    }
                }

                await UploadOrderInfo(orderTradeList, orderDetailList, task, order, openId, accessToken, expressCompany);
            }
            return JobResponse<string>.Ok("执行成功");
        }

        /// <summary>
        /// 订单发货信息录入
        /// </summary>
        /// <param name="orderTradeList"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <param name="openId"></param>
        /// <param name="accessToken"></param>
        /// <param name="delivery"></param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task UploadOrderInfo(List<OrderTrade> orderTradeList, List<OrderDetail> orderDetailList, WxUploadOrderInfoTask task, Order order, string openId, string accessToken, ExpressCompany expressCompany)
        {
            var deliveryCompany = expressCompany?.WxDeliveryID ?? "";

            var orderTrade = orderTradeList.FirstOrDefault(x => x.ID == order.OrderTradeID);
            var request = new ThirdParty.Service.Impl.WxMini.Request.UploadShippingInfoRequest();
            request.payer.openid = openId;

            request.order_key.order_number_type = 2;

            request.order_key.transaction_id = orderTrade!.PaymentTradeNo;

            if (orderTrade.IsCombinePay)
            {
                var tradeRebate = await tradeRebateRep.GetAsync(x => x.OrderTradeID == orderTrade.ID && x.TradeRebateNo == order.TradeRebateNo);
                request.order_key.transaction_id = tradeRebate?.TransactionId ?? "";
            }

            request.logistics_type = 1;
            if (order.DeliverType == Enum.DeliverType.Coupon || order.DeliverType == Enum.DeliverType.Virtual)
            {
                request.logistics_type = 3;
            }
            else if (order.DeliverType == Enum.DeliverType.StorePickup)
            {
                request.logistics_type = 4;
            }
            request.delivery_mode = 1;

            var orderDetails = orderDetailList.Where(x => x.OrderID == task.OrderID);
            var shippingInfo = new ThirdParty.Service.Impl.WxMini.Request.ShippingInfo
            {
                express_company = deliveryCompany,
                tracking_no = task.ExpressNumber,
                item_desc = "",
            };
            shippingInfo.item_desc = string.Join(",", orderDetails.Where(x => !x.IsAllRefund).Select(x => x.ProductName + "*" + (x.Quantity - x.BackQuantity)).ToList());
            shippingInfo.contact.receiver_contact = StringUtility.ReplaceWithSpecialChars(order.ReceiverPhone, 3, 4);
            request.shipping_list.Add(shippingInfo);
            request.upload_time = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz");

            var result = await UploadShippingInfoService.GetInstance.Execute(request, task.MallID, accessToken);
            if (!result.IsSuccess())
            {   //消息提醒
                Loger.GetInstance.LogError($"{order.OrderNo}:发货信息录入失败：{result.errmsg}");
                await wxUploadOrderInfoTaskRep.FinishTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, $"发货信息录入失败：{result.errmsg}", DateTime.Now.AddMinutes(1));
                return;
            }
            await wxUploadOrderInfoTaskRep.FinishTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, $"发货信息录入成功");
        }
    }
}
