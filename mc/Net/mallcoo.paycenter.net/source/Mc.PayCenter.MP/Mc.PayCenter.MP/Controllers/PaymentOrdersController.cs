using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models.PaymentOrder;
using Mc.PayCenter.MP.Service;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.DICT;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Mc.PayCenter.MP.Controllers
{
    [CheckPermission(PayCenterPermissionList.OrdersExport)]
    public class PaymentOrdersController : BaseController
    {
        /// <summary>
        /// 支付订单
        /// </summary>
        private PaymentOrderService paymentOrderSer = new PaymentOrderService();

        /// <summary>
        /// 应用类型
        /// </summary>
        private AppAccountService appAcountSer = AppAccountService.Instance;
        PayAccountService payAccountService = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountService>();


        ShopPayAccountService _shopPayAccountService = GlobalAppContext.ServiceProvider.GetRequiredService<ShopPayAccountService>();


        /// <summary>
        /// 任务
        /// </summary>
        private ExportTaskService exportTaskSer = new ExportTaskService();
        private SubsidyService subsidyService = new SubsidyService();
        private RefundOrderService refundOrderService = new RefundOrderService();
        private FinishOrderSharingService FinishOrderSharingService = new FinishOrderSharingService();

        private PayChannelService _channelService = new PayChannelService();

        private FundOverseaService fundOverseaService = GlobalAppContext.ServiceProvider.GetRequiredService<FundOverseaService>();

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<ActionResult> List(long mallid, string combineOrderId = "", string payOrderId = "", string transactionId = "")
        {
            ViewBag.AppAccountList = await appAcountSer.GetMallAppAccountList(mallid);
            ViewBag.PayChannels = await PayCenter_DICT.GetChannelsByMallId(mallid);
            ViewBag.CombineOrderId = combineOrderId;
            ViewBag.PayOrderId = payOrderId;
            ViewBag.TransactionId = transactionId;
            return View();
        }


        /// <summary>
        /// 查询支付单列表
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="id">id</param>
        /// <param name="payState">支付状态</param>
        /// <param name="payChannel">支付类型</param>
        /// <param name="payTarget">应用类型</param>
        /// <param name="startPaymentTime">支付开始时间</param>
        /// <param name="endPaymentTime">支付结束时间</param>
        /// <param name="jsFunc">js调用方法</param>
        /// <param name="pageIndex">页数(从第一页开始)</param>
        /// <param name="pageSize">每页数据量</param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(SearchPaymentOrderModel searchModel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallID))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }
            //创建时间不能为空
            if (!searchModel.StartPaymentTime.HasValue || !searchModel.EndPaymentTime.HasValue)
            {
                throw new McPayMpException(ResponseCode.CreateTimeCannotNull);
            }
            //查询时间间隔不能超过3个月（92天）
            var timeSpan = searchModel.EndPaymentTime - searchModel.StartPaymentTime;
            if (timeSpan.Value.TotalDays > 92)
            {
                throw new McPayMpException(ResponseCode.CreateTimeNoMoreThreeMonths);
            }
            var payAccounts = await payAccountService.GetPayAccountConfigsByMallId(searchModel.MallID);

            //转换渠道
            List<PayChannel> payChannels = new List<PayChannel>();
            if (!string.IsNullOrEmpty(searchModel.Channel) && searchModel.Channel != "0")
            {
                var ary = searchModel.Channel.Split(',');
                foreach (var c in ary)
                {
                    int chan;
                    if (int.TryParse(c, out chan))
                    {
                        payChannels.Add((PayChannel)chan);
                    }
                }
            }
            var accountId = string.Empty;
            //通过收款方查询accountId
            if (!string.IsNullOrEmpty(searchModel.Payee))
            {
                //先去查payAccountConfig
                var payAccount = payAccounts.FirstOrDefault(l => l.DisplayName == searchModel.Payee);
                if (payAccount != null)
                {
                    accountId = payAccount.ID;
                }
                else
                {
                    //再查shopAccount
                    var shopAccount = await payAccountService.GetShopPayAccountByShopName(searchModel.MallID, searchModel.Payee);
                    if (shopAccount != null)
                    {
                        accountId = "ISV" + "_" + searchModel.MallID + "_" + shopAccount.ID;
                    }
                }
                //找不到数据
                if (string.IsNullOrEmpty(accountId))
                {
                    ViewBag.list = new List<PaymentOrder>();
                    ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, 0, jsFunc + "({0})");
                    return View();
                }
            }

            var trupleItem = paymentOrderSer.GetList_Sync(mallID: searchModel.MallID, id: searchModel.ID, combineOrderId: searchModel.CombineOrderId, orderno: searchModel.OrderNo, transactionid: searchModel.TransactionId, payState: searchModel.PayState, payChannels: payChannels, payTarget: searchModel.PayTarget, startPaymentTime: searchModel.StartPaymentTime, endPaymentTime: searchModel.EndPaymentTime, startPaymentTime2: searchModel.StartPaymentTime2, endPaymentTime2: searchModel.EndPaymentTime2, accountId: accountId, payeeAccount: searchModel.PayeeAccount, pageIndex: pageIndex, pageSize: pageSize);
            var list = trupleItem.Item1;
            var listExt = new List<PayOrderExtend>();
            var appAcountList = new List<Entity.App.AppAccount>();
            var subsidyOrderList = new List<SubsidyOrder>();
            var refundOrderList = new List<string>();
            var shopPayAccount = new List<ShopAccount>();
            var finishOrderList = new List<FinishSharingOrder>();
            if (list.Count > 0)
            {
                //查询应用类型数据
                var idlist = list.Select(x => x.PayTarget).ToList();
                appAcountList = await appAcountSer.GetListByIDList_Async(idlist: idlist);
                //查询订单扩展表
                var orderIds = list.Select(x => x.Id).ToList();
                listExt = await paymentOrderSer.GetOrderExtenList_Async(orderIds);
                subsidyOrderList = await subsidyService.GetSubsidyOrders(orderIds);
                refundOrderList = await refundOrderService.GetRefundOrderList(orderIds);
                shopPayAccount = await _shopPayAccountService.GetShopAccountByIds(listExt.Where(l => l.SharingExtend != null).Select(l => l.SharingExtend.MchId).ToList());
                //订单解冻数据
                finishOrderList = await FinishOrderSharingService.GetFinishSharingOrders(orderIds);
            }
            ViewBag.list = list;
            //支付渠道信息
            var channels = await _channelService.GetAllChannelInfos();

            ViewBag.PaymentOrderModelList = list.Select(l =>
            {
                var orderExtend = listExt.Where(x => x.ID == l.Id).FirstOrDefault();
                var appAcountName = "";
                var appEntity = appAcountList.Find(x => x.ID == l.PayTarget);
                if (appEntity != null)
                {
                    appAcountName = appEntity.Name;
                };
                var subsidyOrder = subsidyOrderList.FirstOrDefault(k => k.PayOrderId == l.Id);
                var payaccount = payAccounts.FirstOrDefault(k => k.ID == l.AccountId);
                //商户账号
                ShopAccount shopAccount = null;
                if (orderExtend != null && orderExtend.SharingExtend != null)
                {
                    shopAccount = shopPayAccount.FirstOrDefault(w => w.ID == orderExtend.SharingExtend.MchId);
                };
                //收款方
                string accountName = "";
                if (payaccount != null)
                {
                    accountName = payaccount.DisplayName;
                }
                else
                {
                    accountName = shopAccount != null ? shopAccount.ShopName : "--";
                }

                var freezeDesc = string.Empty;
                if (orderExtend != null && orderExtend.SharingExtend != null && (orderExtend.SharingExtend.NeedFreeze | (orderExtend.SubsidyExtend != null && orderExtend.SubsidyExtend.NeedSubsidy)))
                {
                    FinishSharingOrder finishOrder = null;
                    //完结分账单，这里有得业务会调用多次完结分帐单
                    if (finishOrderList.Any(w => w.PayOrderId == l.Id && w.SharingStatus == SharingStatus.FINISHED))
                    {
                        finishOrder = finishOrderList.FirstOrDefault(w => w.PayOrderId == l.Id && w.SharingStatus == SharingStatus.FINISHED);
                    }
                    else
                    {
                        finishOrder = finishOrderList.FirstOrDefault(w => w.PayOrderId == l.Id);
                    }
                    if (finishOrder != null && finishOrder.SharingStatus == SharingStatus.FINISHED)
                    {
                        if (!orderExtend.SharingExtend.NeedFreeze)
                        {
                            freezeDesc = "无需冻结";
                        }
                        else
                        {
                            freezeDesc = "已解冻";
                        }
                    }
                    else
                    {
                        freezeDesc = "未解冻";
                    }
                }
                else
                {
                    freezeDesc = "无需冻结";
                }

                var payChannelInfo = channels.Where(p => p.EnumValue == l.Channel).FirstOrDefault();
                return new PaymentOrderModel()
                {
                    Id = l.Id,
                    CombineOrderId = l.CombineOrderId,
                    OrderNo = l.OrderNo,
                    AppName = appAcountName,
                    Channel = l.Channel > 0 && payChannelInfo != null ? payChannelInfo.DetailName : "",
                    TransactionId = l.TransactionId,
                    IsSubsidy = orderExtend != null && orderExtend.SubsidyExtend != null && orderExtend.SubsidyExtend.SubsidyAmount > 0,
                    IsSharing = orderExtend != null && orderExtend.SubsidyExtend != null && orderExtend.SharingExtend.NeedShare,
                    IsNeedFreeze = orderExtend != null && orderExtend.SharingExtend != null && orderExtend.SharingExtend.NeedFreeze,
                    AccountName = accountName,
                    ExtensionString = orderExtend != null && !string.IsNullOrEmpty(orderExtend.ExtendString) ? orderExtend.ExtendString : "",
                    Amount = l.Amount,
                    RefundableAmonut = l.RefundableAmonut,
                    SubsidyAmount = orderExtend == null || orderExtend.SubsidyExtend == null ? 0 : (orderExtend.SubsidyExtend.SubsidyAmount / 100.0),
                    FreezeStateDesc = freezeDesc,
                    PayStateDesc = l.PayState.Description(),
                    CreateTime = l.CreateTime == DateTime.MinValue ? "" : l.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    PaymentTime = l.PaymentTime == DateTime.MinValue ? "" : l.PaymentTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    HasRefund = refundOrderList.Contains(l.Id),
                    ShowShareOrder = l.Channel == 47 || l.SharingChannel == PayChannel.AllInSharing,
                    PayeeAccount = l.SellerId,
                    IsNeedFundOversea = orderExtend != null && orderExtend.FundOverseaExtend != null && orderExtend.FundOverseaExtend.NeedFundOversea,
                    SharingChannel = l.SharingChannel
                };
            }).ToList();

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, trupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        /// <summary>
        /// 查看详细数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ActionResult> Check(string id)
        {
            var entity = paymentOrderSer.Get_Sync(id: id);

            if (entity != null && entity.PayTarget > 0)
            {
                if (entity.Channel > 0)
                {
                    var channels = await _channelService.GetAllChannelInfos();
                    var payChannelInfo = channels.Where(p => p.EnumValue == entity.Channel).FirstOrDefault();
                    ViewBag.PayChannelName = payChannelInfo != null ? payChannelInfo.DetailName : "";
                }
                ViewBag.AppAcount = await appAcountSer.GetById(id: entity.PayTarget);
                ViewBag.PayChannels = await PayCenter_DICT.GetChannelsByMallId(entity.MallId);
            }

            ViewBag.Entity = entity;

            return View();
        }

        /// <summary>
        /// 支付单下载
        /// </summary>
        /// <param name="searchModel">支付单实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> PayMentOrdersExport(Mc.PayCenter.Entity.Models.SearchPaymentOrderModel searchModel)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0 && searchModel.MallID > 0)
            {
                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallID))
                {
                    return Json(new { success = false, mess = "没有此权限" });
                }


                //创建时间不能为空
                if (!searchModel.StartPaymentTime.HasValue || !searchModel.EndPaymentTime.HasValue)
                {
                    throw new McPayMpException(ResponseCode.CreateTimeCannotNull);
                }
                //查询时间间隔不能超过一年，因为有闰年
                var timeSpan = searchModel.EndPaymentTime - searchModel.StartPaymentTime;
                if (timeSpan.Value.TotalDays > 366)
                {
                    throw new McPayMpException(ResponseCode.CreateTimeNoMoreOneYear);
                }

                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var isExists = await exportTaskSer.IsExists(mallid: searchModel.MallID, uid: Identity.CMSUser.ID, exportType: ExportTaskType.PaymentOrdersList, minute: _minute, FilterExp: JsonConvert.SerializeObject(searchModel));
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.PaymentOrdersList;
                        exportTask.FilterExp = JsonConvert.SerializeObject(searchModel);
                        exportTask.MallID = searchModel.MallID;
                        exportTask.Status = ExportTaskStatus.Queue;
                        exportTask.UID = Identity.CMSUser.ID;
                        await exportTaskSer.InsertAsync(entity: exportTask);
                        return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
                    }
                }
                else
                {
                    return Json(new { success = false, mess = "配置文件分钟设置错误,请联系管理员" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }



        /// <summary>
        /// 支付合单列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<ActionResult> CombineOrderList(long mallid)
        {
            ViewBag.AppAccountList = await appAcountSer.GetMallAppAccountList(mallid);
            ViewBag.PayChannels = await PayCenter_DICT.GetChannelsByMallId(mallid);
            return View();
        }

        public async Task<ActionResult> CombineOrderListView(Mc.PayCenter.Entity.Models.SearchCombineOrderModel searchModel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallID))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }


            //创建时间不能为空
            if (!searchModel.StartCreateTime.HasValue || !searchModel.EndCreateTime.HasValue)
            {
                throw new McPayMpException(ResponseCode.CreateTimeCannotNull);
            }
            //查询时间间隔不能超过一年，因为有闰年
            var timeSpan = searchModel.EndCreateTime - searchModel.StartCreateTime;
            if (timeSpan.Value.TotalDays > 366)
            {
                throw new McPayMpException(ResponseCode.CreateTimeNoMoreOneYear);
            }

            var trupleItem = paymentOrderSer.GetCombineOrderList_Sync(mallID: searchModel.MallID, id: searchModel.ID, combineOrderNo: searchModel.CombineOrderNo, payState: searchModel.PayState,
                payChannel: searchModel.Channel, payTarget: searchModel.PayTarget, startCreateTime: searchModel.StartCreateTime, endCreateTime: searchModel.EndCreateTime, pageIndex: pageIndex, pageSize: pageSize);

            var list = trupleItem.Item1;
            if (list.Count > 0)
            {
                //查询应用类型数据
                var idlist = list.Select(x => x.PayTarget).ToList();
                ViewBag.appAcountList = await appAcountSer.GetListByIDList_Async(idlist: idlist);
                //支付渠道信息
                ViewBag.channelInfoList = await _channelService.GetAllChannelInfos();
            }
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, trupleItem.Item2, jsFunc + "({0})");
            return View();
        }

        /// <summary>
        /// 支付合单下载
        /// </summary>
        /// <param name="searchModel">支付单实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> CombineOrderExport(Mc.PayCenter.Entity.Models.SearchCombineOrderModel searchModel)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0 && searchModel.MallID > 0)
            {

                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallID))
                {
                    return Json(new { success = false, mess = "没有此权限" });
                }

                //创建时间不能为空
                if (!searchModel.StartCreateTime.HasValue || !searchModel.EndCreateTime.HasValue)
                {
                    throw new McPayMpException(ResponseCode.CreateTimeCannotNull);
                }
                //查询时间间隔不能超过一年，因为有闰年
                var timeSpan = searchModel.EndCreateTime - searchModel.StartCreateTime;
                if (timeSpan.Value.TotalDays > 366)
                {
                    throw new McPayMpException(ResponseCode.CreateTimeNoMoreOneYear);
                }

                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var isExists = await exportTaskSer.IsExists(mallid: searchModel.MallID, uid: Identity.CMSUser.ID, exportType: ExportTaskType.CombinePaymentOrderList, minute: _minute, FilterExp: JsonConvert.SerializeObject(searchModel));
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.CombinePaymentOrderList;
                        exportTask.FilterExp = JsonConvert.SerializeObject(searchModel);
                        exportTask.MallID = searchModel.MallID;
                        exportTask.Status = ExportTaskStatus.Queue;
                        exportTask.UID = Identity.CMSUser.ID;
                        await exportTaskSer.InsertAsync(entity: exportTask);
                        return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
                    }
                }
                else
                {
                    return Json(new { success = false, mess = "配置文件分钟设置错误,请联系管理员" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }

    }
}