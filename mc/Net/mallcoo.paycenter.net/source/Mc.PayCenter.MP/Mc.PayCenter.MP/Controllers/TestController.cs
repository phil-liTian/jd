using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.Fund;
using Mc.PayCenter.Service.Offline;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.MP.Controllers
{
    public class TestController : Controller
    {
        private PaymentOrderService paymentOrderSer = new PaymentOrderService();
        PayAccountService _service = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountService>();
        private FinishOrderSharingService finishOrderSharingService = new FinishOrderSharingService();
        private RefundOrderService refundOrderService = new RefundOrderService();

        private FundService fundService = new FundService();

        private OffLineConsumeService offLineConsumeService = new OffLineConsumeService();
        private PayChannelService _channelService = new PayChannelService();
        private AppAccountService _appAccountService = AppAccountService.Instance;
        SharingProfitService sharingProfitService = new SharingProfitService();
        //商户支付账号Service
        ShopPayAccountService _shopPayAccountService = GlobalAppContext.ServiceProvider.GetRequiredService<ShopPayAccountService>();

        // GET: Test
        public ActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// 重新修复订单的appid
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetAppId()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            var orders = await refundOrderService.GetOrderNotExistOrders();
            List<string> ErrorOrder = new List<string>();
            foreach (var order in orders)
            {
                var appid = await refundOrderService.GetAppIdFromOrder(order);
                if (string.IsNullOrEmpty(appid))
                {
                    ErrorOrder.Add(order);
                }
                else
                {
                    await refundOrderService.SetAppId(order, appid);
                }
            }
            return Json(orders.Count()); ;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetOrderNotExistOrders()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            var orders = await refundOrderService.GetOrderNotExistOrders();
            return Json(orders.Count() + Newtonsoft.Json.JsonConvert.SerializeObject(orders)); ;
        }

        [HttpGet]
        public async Task<JsonResult> GetOneAppId()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            var orders = await refundOrderService.GetOrderNotExistOrders();
            var appid = await refundOrderService.GetAppIdFromOrder(orders.First());
            return Json(appid); ;
        }

        public async Task<JsonResult> SetOneAppId()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            var orders = await refundOrderService.GetOrderNotExistOrders();
            var appid = await refundOrderService.GetAppIdFromOrder(orders.First());
            await refundOrderService.SetAppId(orders.First(), appid);
            return Json("Success：" + orders.First()); ;
        }





        /// <summary>
        /// 重新解冻异常订单
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetFreezeOrder()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            var orders = await finishOrderSharingService.GetCanRetryOrders();
            return Json(orders.Count() + Newtonsoft.Json.JsonConvert.SerializeObject(orders)); ;
        }

        /// <summary>
        /// 重新解冻异常订单
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> RetryFreezeOrder()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            var orders = await finishOrderSharingService.GetCanRetryOrders();
            int count = 0;
            string result = string.Empty;
            foreach (var item in orders)
            {
                try
                {
                    await finishOrderSharingService.RetrySharingOrder(item);
                    count++;
                }
                catch (Exception ex)
                {
                    result += ex.Message;
                }
            }
            return Json(result + count.ToString()); ;
        }


        #region 添加冻结字段

        /// <summary>
        /// 添加新字段NeedFreeze，这个数据需要和NeedShare保持一致
        /// </summary>
        /// <param name="month"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> ModifyFreezeOrders(int month)
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            var date1 = new DateTime(2020, month, 1);
            var date2 = new DateTime(2020, month + 1, 1);
            var orderList = new List<string>();
            while (date1 < date2)
            {
                orderList.AddRange(await Modify__GetAllPaymentOrders(date1, date1.AddDays(1)));
                date1 = date1.AddDays(1);
            }
            string result = "OK";
            int count = 1;
            foreach (var item in orderList)
            {
                count++;
                try
                {
                    await ModifyFreezeOrder(item);
                }
                catch (Exception ex)
                {
                    result += ex.Message;
                }
            }
            return Json(result + count); ;
        }

        /// <summary>
        /// 添加新字段NeedFreeze，这个数据需要和NeedShare保持一致
        /// </summary>
        /// <returns></returns>
        private async Task ModifyFreezeOrder(string payOrderId)
        {
            await paymentOrderSer.Modify__FreezeOrder(payOrderId);
        }
        #endregion



        /// <summary>
        /// 刷支付中心订单数据
        /// 1、只刷微信电商收付通的数据
        /// 2、payOrderExtend 更新SubsidyData结构
        /// 3、paymentOrder 更新AccountId
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> ModifyPaymentOrders(int month)
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            var date1 = new DateTime(2020, month, 1);
            var date2 = new DateTime(2020, month + 1, 1);
            var orderList = new List<string>();
            while (date1 < date2)
            {
                orderList.AddRange(await Modify__GetAllPaymentOrders(date1, date1.AddDays(1)));
                date1 = date1.AddDays(1);
            }

            string result = "OK";
            int count = 0;
            foreach (var item in orderList)
            {
                try
                {
                    await ModifyPaymentOrder(item);
                    count++;
                }
                catch (Exception ex)
                {
                    result += ex.Message;
                }
            }
            return Json(result + ":" + count); ;
        }

        /// <summary>
        /// 刷新商户支付账号数据
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> ModifyShopPayAccount(int index)
        {
            var result = await _service.EditMallShopPayAccountByPage(index);

            return Json(result);
        }




        private async Task<List<string>> Modify__GetAllPaymentOrders(DateTime dateTime1, DateTime dateTime2)
        {
            return await paymentOrderSer.Modify__GetAllPaymentOrders(dateTime1, dateTime2);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task ModifyPaymentOrder(string payOrderId)
        {
            await paymentOrderSer.Modify__PaymentOrder(payOrderId);
        }

        /// <summary>
        ///重置京东进件图片Num
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> UpdateAttachRecordAttachNum(long shopId)
        {
            var result = await _service.UpdateAttachRecordAttachNum(shopId);

            return Json(result);
        }

        #region 刷补差订单数据
        [HttpGet]
        public async Task<JsonResult> ModifySubsidyOrders()
        {
            SubsidyService subsidyService = new SubsidyService();
            string result = string.Empty;
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            var orderList = await subsidyService.GetAllSubsidyOrders();
            foreach (var item in orderList)
            {
                try
                {
                    await subsidyService.UpdateSubsidy(item);
                }
                catch (Exception ex)
                {
                    result += ex.Message;
                }
            }
            return Json(result); ;
        }

        #endregion

        #region 刷补差回退数据
        [HttpGet]
        public async Task<JsonResult> ModifySubsidyReturnOrders()
        {
            SubsidyService subsidyService = new SubsidyService();
            string result = string.Empty;
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            var orderList = await subsidyService.GetAllSubsidyReturnOrders();
            foreach (var item in orderList)
            {
                try
                {
                    await subsidyService.UpdateSubsidyReturn(item);
                }
                catch (Exception ex)
                {
                    result += ex.Message;
                }
            }
            return Json(result); ;
        }

        #endregion



        #region 拆分账号


        /// <summary>
        /// 刷新商户账号数据
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> ModifyMallShopAccountByPage(int index)
        {
            var result = await _service.InsertMallShopAccountByPage(index);

            return Json(result);
        }

        /// <summary>
        /// 刷新历史数据
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> ModifyTransferApplyDataTask()
        {
            TransferApplyDataTask exportTask = new TransferApplyDataTask();
            exportTask.Status = Enum.TaskExecuteStatus.Queue;
            exportTask.CreateTime = DateTime.Now;
            exportTask.ApplyUserName = "jason";
            var result = await _service.InsertTransferApplyDataTask(exportTask);
            return Json(result);
        }


        #endregion


        #region 刷商场支付渠道基础配置历史数据
        /// <summary>
        /// 刷商场支付渠道基础配置历史数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> ModifyMallShopPayChannelConfig()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var result = await _service.DoBrushMallPayChannelConfig();
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json($"异常，{ex.Message}");
            }
        }


        #endregion


        //刷结算信息状态数据
        [HttpGet]
        public async Task<JsonResult> SettlementInfoDoBrush()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }

            try
            {
                var resultCount = await _service.SettlementInfoDoBrush();

                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);

            }
        }
        //电商账单刷数据
        [HttpGet]
        public async Task<JsonResult> DoFundRecovery(string billDate, long spMchId)
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                FundBillSingleGainTask task = new FundBillSingleGainTask()
                {
                    BillDate = billDate,
                    Channel = (int)Enum.PayChannel.WxPayNew,
                    CreateTime = DateTime.Now,
                    NextExeTime = DateTime.Now.AddMinutes(10),
                    SPMchId = spMchId,
                };

                await fundService.InsertFundBillSingleGainTask(task);

                if (task.ID > 0)
                {
                    return Json("成功");
                }
                else
                {
                    return Json("失败");
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }


        //刷结消费订单数据
        [HttpGet]
        public async Task<JsonResult> SetOfflineConsumeOrderDoBrush()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }

            try
            {
                var resultCount = await offLineConsumeService.DoOfflineConsumeOrderBrush();

                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        /// <summary>
        /// 批量刷平台业务数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetPlatformAppDoBrush()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await _appAccountService.SetAppAccountDoBrush();
                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        /// <summary>
        /// 刷支付渠道组数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetPayChannelGroupDoBrush()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                var resultCount = await _channelService.SetPayChannelGroupDoBrush();

                return Json(resultCount);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }


        /// <summary>
        /// 刷商场支付渠道配置数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> SetShopMallPayChannelConfigDoBrush()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                int UpdateCount = 0;
                //获取所有支付渠道组
                var channelGroupList = await _channelService.GetAllGroup();
                var shopMallPayChannelConfigList = await _shopPayAccountService.GetEnabledShopMallPayChannelConfigList();

                if (shopMallPayChannelConfigList != null && shopMallPayChannelConfigList.Count > 0)
                {
                    foreach (var shopMallPayChannelConfig in shopMallPayChannelConfigList)
                    {

                        var result = await UpdateMallPayChannelConfig(shopMallPayChannelConfig, channelGroupList);
                        if (result)
                        {
                            UpdateCount++;
                        }
                    }
                }
                string resultMsg = $"执行刷{UpdateCount}条记录";
                return Json(resultMsg);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="shopMallPayChannelConfig"></param>
        /// <param name="channelGroupList"></param>
        /// <returns></returns>
        private async Task<bool> UpdateMallPayChannelConfig(ShopMallPayChannelConfig shopMallPayChannelConfig, List<Entity.PayChannels.PayChannelGroup> channelGroupList)
        {
            if (shopMallPayChannelConfig.ApplyCategories == ApplyCategories.WxBusiness)
            {
                //添加支付渠道支持的业务
                var payChannelGroup = channelGroupList.Where(p => p.EnName == "wxPayNew").FirstOrDefault();
                if (payChannelGroup != null)
                {
                    List<int> appIdList = new List<int>();
                    if (payChannelGroup.AppRangeType == AppRangeType.Specific)
                    {
                        if (payChannelGroup.AppIds != null && payChannelGroup.AppIds.Length > 0)
                        {
                            appIdList.AddRange(payChannelGroup.AppIds);

                            WxPayNewBaseExt wxPayNewExt = null;

                            if (shopMallPayChannelConfig.Extend != null)
                            {
                                wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(shopMallPayChannelConfig.Extend);

                                if (wxPayNewExt == null)
                                {
                                    wxPayNewExt = new WxPayNewBaseExt();
                                }
                            }
                            else
                            {
                                wxPayNewExt = new WxPayNewBaseExt();
                            }
                            wxPayNewExt.AppIds = appIdList;
                            shopMallPayChannelConfig.Extend = wxPayNewExt.ToBsonDocument();
                            return await _shopPayAccountService.EditShopMallPayChannelConfig(shopMallPayChannelConfig, false);
                        }
                    }
                }
            }
            else if (shopMallPayChannelConfig.ApplyCategories == ApplyCategories.JdAggregate)
            {
                //添加支付渠道支持的业务
                var payChannelGroup = channelGroupList.Where(p => p.EnName == "JdAggregate").FirstOrDefault();
                if (payChannelGroup != null)
                {

                    List<int> appIdList = new List<int>();

                    if (payChannelGroup.AppRangeType == AppRangeType.Specific)
                    {
                        JdAggregatePayBaseExt jdAggregateExt = null;

                        if (payChannelGroup.AppIds != null && payChannelGroup.AppIds.Length > 0)
                        {
                            appIdList.AddRange(payChannelGroup.AppIds);


                            if (shopMallPayChannelConfig.Extend != null)
                            {
                                jdAggregateExt = BsonSerializer.Deserialize<JdAggregatePayBaseExt>(shopMallPayChannelConfig.Extend);

                                if (jdAggregateExt == null)
                                {
                                    jdAggregateExt = new JdAggregatePayBaseExt();
                                }
                            }
                            else
                            {
                                jdAggregateExt = new JdAggregatePayBaseExt();
                            }
                            jdAggregateExt.AppIds = appIdList;
                            shopMallPayChannelConfig.Extend = jdAggregateExt.ToBsonDocument();
                            return await _shopPayAccountService.EditShopMallPayChannelConfig(shopMallPayChannelConfig, false);

                        }
                    }
                }
            }
            else if (shopMallPayChannelConfig.ApplyCategories == ApplyCategories.WxBusinessCircle)
            {
                //添加支付渠道支持的业务
                var payChannelGroup = channelGroupList.Where(p => p.EnName == "wxBusinessCircle").FirstOrDefault();
                if (payChannelGroup != null)
                {

                    List<int> appIdList = new List<int>();

                    if (payChannelGroup.AppRangeType == AppRangeType.Specific)
                    {

                        if (payChannelGroup.AppIds != null && payChannelGroup.AppIds.Length > 0)
                        {
                            appIdList.AddRange(payChannelGroup.AppIds);

                            WxbCirclePayBaseExt wxbCircleExtend = null;

                            if (shopMallPayChannelConfig.Extend != null)
                            {
                                wxbCircleExtend = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(shopMallPayChannelConfig.Extend);

                                if (wxbCircleExtend == null)
                                {
                                    wxbCircleExtend = new WxbCirclePayBaseExt();
                                }
                            }
                            else
                            {
                                wxbCircleExtend = new WxbCirclePayBaseExt();

                            }
                            wxbCircleExtend.AppIds = appIdList;
                            shopMallPayChannelConfig.Extend = wxbCircleExtend.ToBsonDocument();

                            return await _shopPayAccountService.EditShopMallPayChannelConfig(shopMallPayChannelConfig, false);
                        }
                    }
                }
            }
            return false;
        }



        /// <summary>
        /// 刷分账单数据
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> SetShareOrderInvoiceDoBrush(int index)
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                int UpdateCount = 0;
                int updateFinishTime = 0;
                //获取所有支付渠道组
                var channelGroupList = await _channelService.GetAllGroup();
                var shopShareOrders = await sharingProfitService.GetOrdersByIndex(index, 1000);

                if (shopShareOrders != null && shopShareOrders.Count > 0)
                {
                    var oids = shopShareOrders.Select(p => p.PayOrderId).Distinct().ToList();
                    var paymentOrderList = await paymentOrderSer.GetOrderListByOrderIds(oids);

                    var finishOrderList = await finishOrderSharingService.GetFinishSharingOrders(oids);
                    foreach (var shareOrder in shopShareOrders)
                    {
                        shareOrder.InvoiceStatus = InvoiceStatus.None;
                        var paymentOrder = paymentOrderList.Where(p => p.Id == shareOrder.PayOrderId).FirstOrDefault();
                        shareOrder.PayTime = paymentOrder.PaymentTime;

                        if (shareOrder.ShareStatus == SharingProfitStatus.Finished)
                        {
                            var finishOrder = finishOrderList.Where(p => p.PayOrderId == shareOrder.PayOrderId).FirstOrDefault();
                            if (finishOrder != null && (finishOrder.SharingStatus == SharingStatus.FINISHED
                                || (finishOrder.SharingStatus == SharingStatus.FAIL &&
                               finishOrder.ChannelFinishSharing != null && finishOrder.ChannelFinishSharing.Code == "INVALID_REQUEST" && finishOrder.ChannelFinishSharing.Message == "分账金额不足")))
                            {
                                shareOrder.FinishSharingTime = finishOrder.FinishSharingTime;
                                shareOrder.InvoiceStatus = InvoiceStatus.NotInvoiced;
                                shareOrder.FinishSharingStatus = SharingStatus.FINISHED;
                                updateFinishTime++;
                            }
                        }
                        var result = await sharingProfitService.UpdateOrder(shareOrder);
                        if (result)
                        {
                            UpdateCount++;
                        }
                    }
                }
                string resultMsg = $"执行刷{UpdateCount}条记录,开票记录{updateFinishTime}条";
                return Json(resultMsg);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }




        /// <summary>
        /// 跟定分账单号重试分账
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> ReDoShareOrderById(string id)
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                int UpdateCount = 0;
                string result = "";
                var shareOrder = await sharingProfitService.GetShareOrderById(id);

                if (shareOrder != null)
                {
                    result = await sharingProfitService.ReShare(shareOrder);
                }
                else
                {
                    return Json("数据为空");
                }

                string resultMsg = "";
                if (string.IsNullOrEmpty(result))
                {
                    UpdateCount++;
                    resultMsg = $"执行刷{UpdateCount}条记录";
                    return Json(resultMsg);
                }
                else
                {
                    return Json(result);
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }


        /// <summary>
        /// 跟定分账单号重试分账
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> ShareReturnOrderReDoById(string returnOrderId)
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                int UpdateCount = 0;
                string result = "";
                var shareOrder = await sharingProfitService.GetShareReturnOrderById(returnOrderId);

                if (shareOrder != null && shareOrder.ReturnStatus == ShareProfitReturnStatus.Returned)
                {
                    result = await sharingProfitService.ReDoQueryShareReturn(shareOrder);
                }
                else
                {
                    return Json("数据为空");
                }

                string resultMsg = "";
                if (string.IsNullOrEmpty(result))
                {
                    UpdateCount++;
                    resultMsg = $"执行刷{UpdateCount}条记录";
                    return Json(resultMsg);
                }
                else
                {
                    return Json(result);
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }


        /// <summary>
        /// 刷商场支付渠道配置,进件类型
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> SetShopMallPayChannelConfigApplyOrgType()
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }
            try
            {
                int UpdateCount = 0;
                var shopMallPayChannelConfigList = await _shopPayAccountService.GetAllShopMallPayChannelConfigList();

                if (shopMallPayChannelConfigList != null && shopMallPayChannelConfigList.Count > 0)
                {
                    foreach (var shopMallPayChannelConfig in shopMallPayChannelConfigList)
                    {
                        if (shopMallPayChannelConfig.ApplyCategories == ApplyCategories.JdAggregate)
                        {
                            continue;
                        }
                        var result = await UpdateMallPayChannelConfigApplyOrgType(shopMallPayChannelConfig);
                        if (result)
                        {
                            UpdateCount++;
                        }
                    }
                }
                string resultMsg = $"执行刷{UpdateCount}条记录";
                return Json(resultMsg);
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }

        /// <summary>
        /// 更改商户支付渠道配置进件主体类型
        /// </summary>
        /// <param name="shopMallPayChannelConfig"></param>
        /// <returns></returns>
        private async Task<bool> UpdateMallPayChannelConfigApplyOrgType(ShopMallPayChannelConfig shopMallPayChannelConfig)
        {
            if (shopMallPayChannelConfig.ApplyCategories == ApplyCategories.WxBusiness)
            {
                WxPayNewBaseExt wxPayNewExt = null;

                if (shopMallPayChannelConfig.Extend != null)
                {
                    wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(shopMallPayChannelConfig.Extend);

                    if (wxPayNewExt == null)
                    {
                        wxPayNewExt = new WxPayNewBaseExt();
                    }
                }
                else
                {
                    wxPayNewExt = new WxPayNewBaseExt();
                }
                wxPayNewExt.OrgIds = GetOrgInfoList();
                shopMallPayChannelConfig.Extend = wxPayNewExt.ToBsonDocument();
                return await _shopPayAccountService.EditShopMallPayChannelConfig(shopMallPayChannelConfig, false);
            }
            else if (shopMallPayChannelConfig.ApplyCategories == ApplyCategories.WxBusinessCircle)
            {
                WxbCirclePayBaseExt wxbCircleExtend = null;

                if (shopMallPayChannelConfig.Extend != null)
                {
                    wxbCircleExtend = BsonSerializer.Deserialize<WxbCirclePayBaseExt>(shopMallPayChannelConfig.Extend);

                    if (wxbCircleExtend == null)
                    {
                        wxbCircleExtend = new WxbCirclePayBaseExt();
                    }
                }
                else
                {
                    wxbCircleExtend = new WxbCirclePayBaseExt();

                }
                wxbCircleExtend.OrgIds = GetOrgInfoList();
                shopMallPayChannelConfig.Extend = wxbCircleExtend.ToBsonDocument();

                return await _shopPayAccountService.EditShopMallPayChannelConfig(shopMallPayChannelConfig, false);
            }
            return false;
        }

        /// <summary>
        /// 获取进件主体类型
        /// </summary>
        /// <returns></returns>
        private List<int> GetOrgInfoList()
        {
            List<int> orgTypeLsit = new List<int>();
            var applyOrgTypeDict = ApplyOrgTypeConst.applyOrgTypDict;
            if (applyOrgTypeDict != null)
            {
                foreach (var dict in applyOrgTypeDict)
                {
                    ApplyOrgTypEntityConst constInfo = dict.Value;
                    orgTypeLsit.Add((int)dict.Key);
                }
            }
            return orgTypeLsit;
        }




        #region 刷商户号进件相关信息


        //电商账单刷数据
        public async Task<JsonResult> DoBrushShopPayAccountApplyInfo(long sourceShopId, long brushShopId)
        {
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            if (environmentType == "2")
            {
                return Json("No");
            }

            if (sourceShopId <= 0)
            {
                return Json("数据源商户账号Id不能为空");
            }

            if (brushShopId <= 0)
            {
                return Json("待刷入商户账号Id不能为空");
            }


            try
            {

                var sourceShopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(sourceShopId);
                if (sourceShopAccount == null || sourceShopAccount.ID <= 0)
                {
                    return Json("数据源商户账号异常");
                }


                var brushShopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(brushShopId);
                if (brushShopAccount == null || brushShopAccount.ID <= 0)
                {
                    return Json("待刷入商户账号异常");
                }


                string sourceApplyRecordId = $"{sourceShopAccount.ID}_{(int)ApplyChannelType.WxPayNew}";
                var sourceApplyRecord = await _shopPayAccountService.GetApplyRecordById(sourceApplyRecordId);
                if (sourceApplyRecord == null || sourceApplyRecord.ApplyMentStatus != ApplyMentStatus.ApplyFinished)
                {
                    return Json("数据源商户进件状态异常");
                }
                //获取配置关联关系
                string sorceRelationId = $"{sourceShopAccount.ID}_{(int)ApplyCategories.WxBusiness}";
                var sourceApplyConfigRelation = await _shopPayAccountService.GetApplyConfigRelationsById(sorceRelationId);
                if (sourceApplyConfigRelation == null || sourceApplyConfigRelation.ApplyConfigId<=0)
                {
                    return Json("数据源商户配置关联关系异常");
                }
                //数据源进件工单
                var sourceShopApplyOrder = await _service.GetShopApplyMentOrderByShopAccountId(sourceShopAccount.ID);
                //数据源进件工单
                var sourceShopApplyInfo = await _service.GetShopApplyMentInfoByShopId(sourceShopId);

                if (sourceShopApplyOrder == null || sourceShopApplyInfo == null)
                {
                    return Json("数据源商户进件信息异常");
                }



                string brushApplyRecordId = $"{brushShopAccount.ID}_{(int)ApplyChannelType.WxPayNew}";
                var brushApplyRecord = await _shopPayAccountService.GetApplyRecordById(brushApplyRecordId);
                if (brushApplyRecord != null && brushApplyRecord.ApplyMentStatus != ApplyMentStatus.WaitApply)
                {
                    return Json("待刷入商户进件状态异常");
                }


                var brushShopApplyInfo = await _service.GetInfoByShopAccountId(brushShopAccount.ID);
                //数据源进件工单
                var brushShopApplyOrder = await _service.GetShopApplyMentOrderByShopAccountId(brushShopAccount.ID);
                if (brushShopApplyOrder != null && brushShopApplyOrder.WxMerchantState== MerchantState.Finish)
                {
                    return Json("待刷入商户进件工单异常");
                }

                //插入进件信息
                var applyMentInfo = sourceShopApplyInfo;
                applyMentInfo.Updator = "刷数据";
                applyMentInfo.UpdateTime = DateTime.Now;

                applyMentInfo.Creator = "刷数据";
                applyMentInfo.AccountId = brushShopAccount.ID;
                applyMentInfo.ShopId = brushShopAccount.ShopID;
                applyMentInfo.CreateTime = DateTime.Now;
                applyMentInfo.StoreUrl= WebConfig.Site_CClient + "shopping/" + brushShopAccount.MallId + "/product/list?shopID=" + brushShopAccount.ShopID;

                if (brushShopApplyInfo!=null && brushShopApplyInfo.ID > 0)//编辑
                {
                    applyMentInfo.ID = brushShopApplyInfo.ID;
                    await _service.UpdateShopApplyMent(applyMentInfo);
                }
                else
                {
                    applyMentInfo.ID = 0;
                    await _service.InsertShopApplyMent(applyMentInfo);
                }

                //插入进件工单
                var applyMentOrder = sourceShopApplyOrder;
                applyMentOrder.UpdateTime = DateTime.Now;
                applyMentOrder.ShopAccountId = brushShopAccount.ID;
                applyMentOrder.ShopID = brushShopAccount.ShopID;
                applyMentOrder.CreateTime = DateTime.Now;
                applyMentOrder.ShopName = brushShopAccount.ShopName;
                applyMentOrder.MallId = brushShopAccount.MallId;

                applyMentOrder.ApplyMentOrderId = "APPLYMENT_" + brushShopAccount.ID + "_" + applyMentInfo.ID;


                if (brushShopApplyOrder != null && brushShopApplyOrder.ID > 0)
                {
                    applyMentOrder.ID = brushShopApplyOrder.ID;
                }
                else
                {
                    applyMentOrder.ID = 0;
                }

                await _service.InsertOrUpdateShopApplyMentOrder(applyMentOrder);

                #region 进件记录


                //创建进件记录
                ShopApplyRecord record = new ShopApplyRecord
                {
                    MallId = brushShopAccount.MallId,
                    ShopAccountId = brushShopAccount.ID,
                    ShopId = brushShopAccount.ShopID,
                    ApplyMentStatus = sourceApplyRecord.ApplyMentStatus,
                    ShopShortName = sourceShopApplyOrder.ShopShortName,
                    OrganizationType = (int)sourceShopApplyInfo.OrganizationType,
                    ApplyChannel = ApplyChannelType.WxPayNew,

                    Name = brushShopAccount.ShopName,
                    AccountType = brushShopAccount.AccountType,
                    ChannelMerchantNum = sourceShopApplyOrder.MchId,
                    ChannelShopNum = "",
                    ChannelSettleNum = "",
                    ChannelMchId = sourceShopApplyOrder.MchId,

                    UpdateTime = DateTime.Now,
                    UpdatorId = sourceShopApplyOrder.ApplyUserId,
                    Updator = sourceShopApplyOrder.ApplyUserName,
                    ID = $"{brushShopAccount.ID}_{(int)ApplyChannelType.WxPayNew}"
                };

                 await _shopPayAccountService.UpdateChannelApplyRecord(record);

                #endregion




                #region         //新增商户渠道支付账号配置

                //新增商户渠道支付账号配置
                ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                {
                    ID = $"{brushShopAccount.ID}_{(int)PayChannel.WxPayNew}",
                    MallId = brushShopAccount.MallId,
                    MchNum = sourceShopApplyOrder.MchId,
                    ShopAccountId = brushShopAccount.ID,
                    ShopID = brushShopAccount.ShopID,
                    Channel = (int)PayChannel.WxPayNew,
                    CustomerNum = sourceShopApplyOrder.MchId,
                    UpdateTime = DateTime.Now
                };
                await _shopPayAccountService.EditShopChannelPayAccountConfig(channelPayAccount);



                #endregion

                //只有待激活得商户，需要更新支付业务状态
                if (brushShopAccount.PayBusinessStatus == PayBusinessStatus.WaitActive)
                {
                    //更改商户表支付业务状态
                    await _shopPayAccountService.SuccessDoSetShopAccount(brushShopAccount.ID);
                }

                //添加关联关系
                ShopApplyConfigRelation relation = new ShopApplyConfigRelation()
                {
                    ID = $"{brushShopAccount.ID}_{(int)ApplyCategories.WxBusiness}",
                    ShopAccountId = brushShopAccount.ID,
                    ApplyConfigId = sourceApplyConfigRelation.ApplyConfigId,
                    MallId = brushShopAccount.MallId,
                    ApplyCategories = ApplyCategories.WxBusiness,
                    UpdateTime = DateTime.Now,
                    Updator = "刷数据",
                    UpdatorId = 0
                };
                //插入数据
                await _shopPayAccountService.EditShopApplyConfigRelation(relation);

                return Json("成功");
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }
        #endregion
    }
}