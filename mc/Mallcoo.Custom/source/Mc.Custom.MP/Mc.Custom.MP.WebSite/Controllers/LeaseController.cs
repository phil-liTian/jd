using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filter;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.PayCenter.Protocol;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Mall.Code;
using Mallcoo.PMS.Client;
using System.Collections;
using System.Security.Cryptography;
using Mc.Custom.MP.WebSite.Controllers.MQ;
using static Senparc.Weixin.MP.AdvancedAPIs.OrderqueryResult;
using Mc.Web.Util;
using RabbitMQ.Client.Framing.Impl;

namespace Mc.Custom.MP.WebSite.Controllers
{
    [CheckMaint("YYSClease")]
    public class LeaseController : BaseController
    {
        [CheckPermission(PermissionList.LeaseConfigEdit)]
        // GET: Lease
        public async Task<ActionResult> Config(long mallId)
        {
            var model = await LeaseBusiness.GetConfigAsync(mallId);
            if (model == null)
            {
                model = new Entity.Lease.LeaseConfig() { MallID = mallId };
                //debug
                //#if DEBUG
                //                model.IsInventoryReminder = true;
                //                model.IsOnlyReservation = true;
                //#endif
            }
            return View(model);
        }
        [CheckPermission(PermissionList.LeaseConfigEdit)]
        [ValidateInput(false)]
        public async Task<ActionResult> ConfigSave(string postData,long mallId)
        {
            var config = JsonConvert.DeserializeObject<LeaseConfig>(postData);
            config.UpdatorID = Identity.CMSUser.ID;
            config.Updator = Identity.CMSUser.Name;

            var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
            {
                MallID = config.MallID
            });
            config.MallName = mall.Data.MallName;
            try
            {
                if (!await LeaseBusiness.ConfigExists(config.MallID))
                {
                    config.CreatorID = Identity.CMSUser.ID;
                    config.Creator = Identity.CMSUser.Name;
                    await LeaseBusiness.AddConfigAsync(config);
                }
                else
                {
                    await LeaseBusiness.UpdateConfigAsync(config);
                    //更新各商品地址
                    await LeaseBusiness.UpdateAddressAsync(config);
                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
            return JsonResult(new { success = true });
        }

        [CheckPermission(PermissionList.LeaseItemList)]
        public async Task<ActionResult> ItemList(long mallId)
        {
            var addresses = await LeaseBusiness.GetStocks(mallId);
            ViewBag.Stocks = addresses;

            return View();
        }
        [CheckPermission(PermissionList.LeaseItemList)]
        public async Task<ActionResult> ItemListView(long mallId, int pageIndex, int pageSize, string jsFunc, string name, long? id, LeaseDateLimit? leaseDateLimit, LeaseItemStatus? status, LeaseItemListSortType sortType = LeaseItemListSortType.RankDesc)
        {
            var tuple = await LeaseBusiness.GetLeaseItemListAsync(mallId, pageIndex, pageSize, name, id, leaseDateLimit, status, sortType);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.DataList = tuple.Item1;
            ViewBag.pager = pager;
            ViewBag.sortType = (int)sortType;
            return View();
        }

        [CheckPermission(PermissionList.LeaseItemList)]
        public async Task<ActionResult> ItemDetail(long mallId, long? id)
        {
            var entity = new LeaseItemInfo();
            var addresses = await LeaseBusiness.GetStocks(mallId);
            ViewBag.Stocks = addresses;
            //TODO:获取会员等级配置
            var cardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = mallId
            });
            if (cardResult.Code == 1)
            {
                ViewBag.MemberCardConfigModelList = cardResult.Data;
            }
            else
            {
                ViewBag.MemberCardConfigModelList = null;
            }

            if (id.HasValue)
            {
                entity = await LeaseBusiness.GetLeaseItemAsync(mallId, id.Value);
                ViewBag.Stocks = entity.StockAddressList;
            }
            return View(entity);
        }

        [CheckPermission(PermissionList.LeaseItemEdit)]

        public async Task<ActionResult> ItemEdit(long mallId, long? id)
        {
            var entity = new LeaseItemInfo();
            var addresses = await LeaseBusiness.GetStocks(mallId);
            ViewBag.Stocks = addresses;
            //TODO:获取会员等级配置
            var cardResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = mallId
            });
            if (cardResult.Code == 1)
            {
                ViewBag.MemberCardConfigModelList = cardResult.Data;
            }
            else
            {
                ViewBag.MemberCardConfigModelList = null;
            }

            if (id.HasValue)
            {
                entity = await LeaseBusiness.GetLeaseItemAsync(mallId, id.Value);
            }
            else
            {
                entity.StockAddressList = new List<StockAddress>();
                entity.ServiceCharge = new ServiceCharge();
            }
            return View(entity);
        }
        [CheckPermission(PermissionList.LeaseItemEdit)]
        [ValidateInput(false)]
        public async Task<ActionResult> ItemSave(string postData, long mallId)
        {
            try
            {
                var itemInfo = JsonConvert.DeserializeObject<LeaseItemInfo>(postData);

                if (itemInfo.StockAddressList != null)
                {
                    itemInfo.Inventory = itemInfo.StockAddressList.Sum(d => d.Count);
                }
                if (itemInfo.DateLimitType == LeaseDateLimitType.FixedTimeInterval)
                {
                    itemInfo.LeaseTimeLimit = new TimeSpan((int)itemInfo.LeaseDateLimit, itemInfo.LeaseTimeLimit.Hours, itemInfo.LeaseTimeLimit.Minutes, 0);
                }
                else if (itemInfo.DateLimitType == LeaseDateLimitType.EffectiveTime)
                {

                    itemInfo.LeaseTimeLimit = TimeSpan.FromHours(itemInfo.LeaseTimeLimitEF.Value);
                }
                itemInfo.UpdatorID = Identity.CMSUser.ID;
                itemInfo.Updator = Identity.CMSUser.Name;


                if (itemInfo.ID == 0)
                {
                    itemInfo.CreatorID = Identity.CMSUser.CreatorID;
                    itemInfo.Creator = Identity.CMSUser.Creator;
                    await LeaseBusiness.AddItemAsync(itemInfo);
                }
                else
                {
                    await LeaseBusiness.UpdateItemAsync(itemInfo);
                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
            return JsonResult(new { success = true });
        }

        [CheckPermission(PermissionList.LeaseItemEdit)]
        [HttpPost]
        public async Task<ActionResult> ItemOnShelves(LeaseItemInfo leaseItemInfo)
        {
            try
            {
                if (leaseItemInfo.ID == 0 || leaseItemInfo.MallID == 0)
                {
                    return JsonResult(new { success = false, msg = "参数错误" });
                }
                leaseItemInfo.Status = LeaseItemStatus.OnShelves;
                leaseItemInfo.UpdatorID = Identity.CMSUser.ID;
                leaseItemInfo.Updator = Identity.CMSUser.Name;
                await LeaseBusiness.ItemChangeStatusAsync(leaseItemInfo);
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
            return JsonResult(new { success = true });
        }
        [CheckPermission(PermissionList.LeaseItemEdit)]
        [HttpPost]
        public async Task<ActionResult> ItemOutShelves(LeaseItemInfo leaseItemInfo)
        {
            try
            {
                if (leaseItemInfo.ID == 0 || leaseItemInfo.MallID == 0)
                {
                    return JsonResult(new { success = false, msg = "参数错误" });
                }
                leaseItemInfo.Status = LeaseItemStatus.OutShelves;
                leaseItemInfo.UpdatorID = Identity.CMSUser.ID;
                leaseItemInfo.Updator = Identity.CMSUser.Name;
                await LeaseBusiness.ItemChangeStatusAsync(leaseItemInfo);
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
            return JsonResult(new { success = true });
        }

        [CheckPermission(PermissionList.LeaseItemEdit)]
        [HttpPost]
        public async Task<ActionResult> ItemDelete(LeaseItemInfo leaseItemInfo)
        {
            try
            {
                if (leaseItemInfo.ID == 0 || leaseItemInfo.MallID == 0)
                {
                    return JsonResult(new { success = false, msg = "参数错误" });
                }
                leaseItemInfo.Status = LeaseItemStatus.Delete;
                leaseItemInfo.UpdatorID = Identity.CMSUser.ID;
                leaseItemInfo.Updator = Identity.CMSUser.Name;
                await LeaseBusiness.ItemChangeStatusAsync(leaseItemInfo);
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
            return JsonResult(new { success = true });
        }

        [CheckPermission(PermissionList.LeaseItemEdit)]
        [HttpPost]
        public async Task<ActionResult> ItemChangeRank(long mallId, long id, int? rank)
        {
            try
            {
                if (mallId == 0 || id == 0 || !rank.HasValue)
                {
                    return JsonResult(new { success = false, msg = "参数错误" });
                }
                await LeaseBusiness.ItemChangeRankAsync(new LeaseItemInfo()
                {
                    MallID = mallId,
                    ID = id,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                }, rank.Value);
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
            return JsonResult(new { success = true });
        }

        /// <summary>
        /// 订单页面 修改库存
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.LeaseItemEdit)]
        [HttpPost]
        public async Task<ActionResult> ItemChangeInventory(long mallId, long id, int? num)
        {
            try
            {
                if (mallId == 0 || id == 0 || !num.HasValue)
                {
                    return JsonResult(new { success = false, msg = "参数错误" });
                }
                var result = await LeaseBusiness.ItemChangeInventoryAsync(new LeaseItemInfo()
                {
                    MallID = mallId,
                    ID = id,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                }, num.Value);
                if (result == true)
                {
                    return JsonResult(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
            return JsonResult(new { success = false });
        }

        /// <summary>
        /// 修改 各领取点库存，2023.1.28 问题：修改领取点库存，未能同步增加总库存 Inventory 的值；
        /// 物品列表页，手动修改库存
        /// </summary>
        /// <param name="stockInfo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.LeaseItemEdit)]
        [HttpPost]
        public async Task<ActionResult> ItemChangeStockAddressInventory(LeaseItemInfo stockInfo)
        {
            try
            {
                if (stockInfo.MallID == 0 || stockInfo.ID == 0 || stockInfo.StockAddressList ==null || stockInfo.StockAddressList.Count <= 0)
                {
                    return JsonResult(new { success = false, msg = "参数错误" });
                }
                if (stockInfo.StockAddressList != null)
                {
                    stockInfo.Inventory = stockInfo.StockAddressList.Sum(d => d.Count);
                }
                var result = await LeaseBusiness.ItemChangeStockAddressInventoryAsync(new LeaseItemInfo()
                {
                    MallID = stockInfo.MallID,
                    ID = stockInfo.ID,
                    Inventory = stockInfo.Inventory,
                    StockAddressList = stockInfo.StockAddressList,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID,
                });
                if (result == true)
                {
                    return JsonResult(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
            return JsonResult(new { success = false });
        }

        [CheckPermission(PermissionList.LeaseOrderList)]
        public async Task<ActionResult> OrderList(long mallID)
        {
            //var orders = await LeaseBusiness.GetOrderListAsync(mallId, null, "", "");
            //查询商场配置
            var config = await LeaseBusiness.GetConfigAsync(mallID);

            ViewBag.AddressList = new List<StockAddress>();

            if (config != null)
            {
                ViewBag.AddressList = config.AddressList;
            }

            return View();
        }
        [CheckPermission(PermissionList.LeaseOrderList)]
        public async Task<ActionResult> OrderListView(long mallId, int pageIndex, int pageSize, string jsFunc, DateTime? leaseTimeStart, DateTime? leaseTimeEnd, DateTime? payTimeStart, DateTime? payTimeEnd, DateTime? remandTimeStart, DateTime? remandTimeEnd, DateTime? reservationTimeStart, DateTime? reservationTimeEnd, LeaseOrderStatus? status, string cardNo, string lName, string mobile, string orderNo, Mc.Mall.Enum.PayType? payType, string receivekAddress, string remandAddress)
        {
            var tuple = await LeaseBusiness.GetOrderListAsync(mallId, leaseTimeStart, leaseTimeEnd, payTimeStart, payTimeEnd, remandTimeStart, remandTimeEnd, reservationTimeStart, reservationTimeEnd, status, cardNo, lName, mobile, orderNo, payType, receivekAddress, remandAddress, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.DataList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }
        [CheckPermission(PermissionList.LeaseOrderList)]
        [HttpPost]
        public async Task<ActionResult> OrderLog(long mallId, string orderNo)
        {
            var order = await LeaseBusiness.GetOrderAsync(mallId, orderNo);
            var result = JsonConvert.SerializeObject(new { success = true, data = order.Logs }, new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            });
            return Content(result, "application/json", System.Text.Encoding.UTF8);
        }
        [HttpPost]
        public async Task<ActionResult> GetLeaseItemStockAddress(long lid)
        {
            var stocks = await LeaseBusiness.GetLeaseItemStockAddress(lid);
            return Json(new { success = true, d = stocks });
        }
        [HttpPost]
        public async Task<ActionResult> GetLeaseItemOrderStockAddress(long mallID, long lid, string oid)
        {
            //查询物品地点配置
            var stocks = await LeaseBusiness.GetLeaseItemStockAddress(lid);

            //查询商场配置
            var config = await LeaseBusiness.GetConfigAsync(mallID);
            if (config != null && config.IsSameAddress)
            {
                var order = await LeaseBusiness.GetOrderAsync(mallID, oid);
                if (order != null && order.ReceivekAddress != null)
                {
                    int index = stocks.FindIndex(p => p.AddressId == order.ReceivekAddress.AddressId);
                    if (index != -1)
                    {
                        StockAddress address = stocks[index];
                        stocks.RemoveAt(index);
                        stocks.Insert(0, address);
                    }
                }
            }
            return Json(new { success = true, d = stocks });
        }
        /// <summary>
        /// 确认出借
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.LeaseOrderEdit)]
        [HttpPost]
        public async Task<ActionResult> LeaseItem(long mallId, string orderNo)
        {
            var config = await LeaseBusiness.GetConfigAsync(mallId);//获取配置
            if (config == null)
            {
                return Json(new { success = false, msg = "配置不存在" });
            }
            var entity = await LeaseBusiness.GetOrderAsync(mallId, orderNo);
            if (entity == null)
            {
                return Json(new { success = false, msg = "订单不存在" });
            }
            //判断时间
            var tagTime = DateTime.Now.AddHours(-config.DeliveryDeadline);
            switch (entity.Status)
            {
                case LeaseOrderStatus.Reservation:
                    if (entity.CreateTime < tagTime)
                    {
                        return Json(new { success = false, msg = "租借到期,不再出借" });
                    }
                    break;
                case LeaseOrderStatus.WaitLend:
                    if (entity.PayTime < tagTime)
                    {
                        return Json(new { success = false, msg = "租借到期,不再出借" });
                    }
                    break;
                default:
                    return Json(new { success = false, msg = "该订单不支持出借" });
                    //break;
            }
            ////判断时间
            //tagTime = DateTime.Now.Date + entity.LeaseTimeLimit;
            //if (DateTime.Now > tagTime)
            //{
            //    return Json(new { success = false, msg = "订单已逾期" });
            //}
            entity.Status = LeaseOrderStatus.WaitRemand;
            entity.Log("后台操作", "确认出借，订单状态变更为:待归还", Identity.CMSUser.ID, Identity.CMSUser.Name);
            await LeaseBusiness.LeaseByOrderNoAsync(entity);
            return Json(new { success = true });
        }
        /// <summary>
        /// 验证出借
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<ActionResult> CheckLeaseItem(long mallid, string orderNo)
        {
            var config = await LeaseBusiness.GetConfigAsync(mallid);//获取配置
            if (config == null)
            {
                return Json(new { success = false, msg = "配置不存在" });
            }
            var entity = await LeaseBusiness.GetOrderAsync(mallid, orderNo);
            if (entity == null)
            {
                return Json(new { success = false, msg = "订单不存在" });
            }
            //判断时间
            var tagTime = DateTime.Now.AddHours(-config.DeliveryDeadline);
            switch (entity.Status)
            {
                case LeaseOrderStatus.Reservation:
                    if (entity.CreateTime < tagTime)
                    {
                        return Json(new { success = false, msg = "租借到期,不再出借" });
                    }
                    break;
                case LeaseOrderStatus.WaitLend:
                    if (entity.PayTime < tagTime)
                    {
                        return Json(new { success = false, msg = "租借到期,不再出借" });
                    }
                    break;
                default:
                    return Json(new { success = false, msg = "该订单不支持出借" });
                    //break;
            }
            DateTime? remandTime = null;
            var now = DateTime.Now;
            if (entity.DateLimitType == LeaseDateLimitType.FixedTimeInterval)
            {
                remandTime = now.Date + entity.LeaseTimeLimit;//计算应该归还的时间
            }
            if (entity.DateLimitType == LeaseDateLimitType.EffectiveTime)
            {
                remandTime = now + entity.LeaseTimeLimit;//计算应该归还的时间 
            }
            if ((remandTime - now).Value.TotalMinutes <= 1)
            {
                return Json(new { success = true, isSoonRemand = true });
            }

            return Json(new { success = true, isSoonRemand = false });
        }
        /// <summary>
        /// 确认归还
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.LeaseOrderEdit)]
        public async Task<ActionResult> RemandItem(long mallId, string orderNo, string addressId)
        {
            var order = await LeaseBusiness.GetOrderAsync(mallId, orderNo);
            if (order == null)
            {
                return Json(new { success = false, msg = "订单不存在" });
            }
            //判断状态
            if (order.Status == LeaseOrderStatus.WaitUFPay || order.Status == LeaseOrderStatus.Refunding || order.Status == LeaseOrderStatus.Success)
            {
                return Json(new { m = 2, e = "当前订单已完结，请勿重复操作" });
            }
            // 去除待支付使用费状态归还 && order.Status != LeaseOrderStatus.WaitUFPay
            if (order.Status != LeaseOrderStatus.TimeOutWaitRemand && order.Status != LeaseOrderStatus.WaitRemand)
            {
                return Json(new { m = 2, e = "该订单不支持做归还操作" });
            }

            var config = await LeaseBusiness.GetConfigAsync(mallId);
            var leaseItemInfo = await LeaseBusiness.GetLeaseItemAsync(mallId, order.LID);


            //计算费用
            var useMoney = order.ServiceCharge.Money;
            var useEndTime = DateTime.Now;
            if (order.ServiceCharge.ServiceType == ServiceChargeEnum.Time)
            {
                var useTime = Convert.ToDecimal((useEndTime - order.LeaseTime.Value).TotalMinutes / 30.0);
                useMoney = useTime * order.ServiceCharge.Money;
            }
            var totalMoney = useMoney;
            //TODO::判断超时
            if (DateTime.Now > order.RemandLimitTime)
            {
                var b = Convert.ToDecimal((useEndTime - order.RemandLimitTime.Value).TotalMinutes / 30.0);
                var overTime = decimal.Ceiling(b);
                if (b <= 1M)
                    overTime = decimal.Floor(b);
               
                var overMoney = Math.Round(overTime * leaseItemInfo.OverTimeMoney, 2);
                if (leaseItemInfo.OverTimeMoneyLimit.HasValue && overMoney > leaseItemInfo.OverTimeMoneyLimit.Value)
                {
                    overMoney = leaseItemInfo.OverTimeMoneyLimit.Value;
                }
                totalMoney = useMoney + overMoney;
            }

            //todo 物品租借归还成功事件
            LeaseOrderSuccessNotification(order);


            //已归还，待支付
            if (totalMoney > 0)
            {
                //修改订单状态
                order.Status = LeaseOrderStatus.WaitUFPay;
                order.Log("后台操作", $"确认归还，订单状态变更为:已归还，待支付使用费", Identity.CMSUser.ID, Identity.CMSUser.Name);

                //更新库存 RevertStock //更新 归还点信息
                await LeaseBusiness.RemandUpdateOrderRemandAddress(config, order, addressId); //20250519 费用大于0，更新记录归还点信息 不更新库存
                //归还物品 
                await LeaseBusiness.RemandByOrderNoAsync(order);

                return Json(new { success = true , msg = "请提醒用户手机端支付租借使用费" });

            }
            else
            {
                //无费用直接完结订单
                order.Log("后台操作", $"确认归还，无使用费，直接完结订单", Identity.CMSUser.ID, Identity.CMSUser.Name);

                //存在支付信息 退押金
                if (!string.IsNullOrEmpty(order.PayOrderID))
                {
                    //退款
                    order.Status = LeaseOrderStatus.Refunding;
                    var refundOrderID = "ZJ_refund_" + order.OrderNo;
                    order.refundOrderID = refundOrderID;
                    var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                    {
                        Amount = (decimal)order.Amount,
                        OperatorName = Identity.CMSUser.Name,
                        OperatorUserId = Identity.CMSUser.ID,
                        OrderNo = order.PayOrderID,
                        RefundDes = "订单完成,退还押金",
                        RefundNo = refundOrderID
                    });
                    order.Log("后台操作", "确认归还，订单状态变更为:退款中", Identity.CMSUser.ID, Identity.CMSUser.Name);

                    if (refundRes.Code == 1)
                    {
                        await LeaseBusiness.OrderRefund(order);
                    }
                    else
                    {
                        order.Status = LeaseOrderStatus.RefundFailed;
                        order.Log("后台操作", $"退款失败，订单状态变更为:退款失败，{refundRes.Code}:{refundRes.Message}", Identity.CMSUser.ID, Identity.CMSUser.Name);
                        await LeaseBusiness.OrderRefundFaild(order);

                        //更新库存
                        await LeaseBusiness.RevertStock(config, order, addressId);
                        //归还物品
                        await LeaseBusiness.RemandByOrderNoAsync(order);

                        //发送归还退押金通知
                        if (!string.IsNullOrWhiteSpace(order.PayOrderID))
                        {
                            SendMessage(config, order, LeaseRemindType.Remand);
                        }

                        return Json(new { success = false, msg = refundRes.Message, data = refundRes });
                    }
                    //退款回调需处理归还时的退款
                }
                else
                {
                    order.Status = LeaseOrderStatus.Success;
                    order.Log("后台操作", "确认归还，订单状态变更为:已完成", Identity.CMSUser.ID, Identity.CMSUser.Name);
                }
                //更新库存
                await LeaseBusiness.RevertStock(config, order, addressId);
                //归还物品
                await LeaseBusiness.RemandByOrderNoAsync(order);

                //发送归还退押金通知
                if (!string.IsNullOrWhiteSpace(order.PayOrderID))
                {
                    SendMessage(config, order, LeaseRemindType.Remand);
                }

                return Json(new { success = true });

            }

        }

        /// <summary>
        /// 强制归还，退押金
        /// 不考虑是否已支付使用费
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.LeaseOrderEdit)]
        public async Task<ActionResult> OverItem(long mallId, string orderNo)
        {
            var config = await LeaseBusiness.GetConfigAsync(mallId);
            var order = await LeaseBusiness.GetOrderAsync(mallId, orderNo);
            if (order == null)
            {
                return Json(new { success = false, msg = "订单不存在" });
            }
            //判断状态 已归还待支付使用费
            if (order.Status != LeaseOrderStatus.WaitUFPay)
            {
                return Json(new { m = 2, e = "该订单不支持做强制退押金操作" });
            }

            ////todo 物品租借归还成功事件
            //LeaseOrderSuccessNotification(order);

            //存在支付信息
            if (!string.IsNullOrEmpty(order.PayOrderID))
            {
                //退款
                order.Status = LeaseOrderStatus.Refunding;
                var refundOrderID = "ZJ_refund_" + order.OrderNo;
                order.refundOrderID = refundOrderID;
                var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                {
                    Amount = (decimal)order.Amount,
                    OperatorName = Identity.CMSUser.Name,
                    OperatorUserId = Identity.CMSUser.ID,
                    OrderNo = order.PayOrderID,
                    RefundDes = "强制退还押金",
                    RefundNo = refundOrderID
                });
                order.Log("后台操作", "强制退押金，订单状态变更为:退款中", Identity.CMSUser.ID, Identity.CMSUser.Name);

                if (refundRes.Code == 1)
                {
                    await LeaseBusiness.OrderRefund(order);
                    //return Json(new { success = true });
                }
                else
                {
                    order.Status = LeaseOrderStatus.RefundFailed;
                    order.Log("后台操作", $"退款失败，订单状态变更为:退款失败，{refundRes.Code}:{refundRes.Message}", Identity.CMSUser.ID, Identity.CMSUser.Name);
                    await LeaseBusiness.OrderRefundFaild(order);

                    //更新库存
                    await LeaseBusiness.OverItemRevertStock(config, order); //20250722 强制退押金，主动更新库存，返还租借资格

                    //发送归还退押金通知
                    if (!string.IsNullOrWhiteSpace(order.PayOrderID))
                    {
                        SendMessage(config, order, LeaseRemindType.Remand);
                    }

                    return Json(new { success = false, msg = refundRes.Message, data = refundRes });
                }
                //退款回调需处理归还时的退款
            }
            else
            {
                //无退款，直接成功
                order.Status = LeaseOrderStatus.Success;
                order.Log("后台操作", "强制退押金，订单状态变更为:已完成", Identity.CMSUser.ID, Identity.CMSUser.Name);
                await LeaseBusiness.OrderRefundSuccess(order);
            }
            //更新库存
            await LeaseBusiness.OverItemRevertStock(config, order);  //20250722 强制退押金，主动更新库存，返还租借资格

            //发送归还退押金通知
            if (!string.IsNullOrWhiteSpace(order.PayOrderID))
            {
                SendMessage(config, order, LeaseRemindType.Remand);
            }

            return Json(new { success = true });
        }

        /// <summary>
        /// 物品遗失操作-LCL
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.LeaseOrderEdit)]
        public async Task<ActionResult> LossItem(long mallId, string orderNo, string lossRemark)
        {
            var config = await LeaseBusiness.GetConfigAsync(mallId);
            var order = await LeaseBusiness.GetOrderAsync(mallId, orderNo);
            if (order == null)
            {
                return Json(new { success = false, msg = "订单不存在" });
            }
            //判断状态
            if (order.Status != LeaseOrderStatus.TimeOutWaitRemand && order.Status != LeaseOrderStatus.WaitRemand)
            {
                return Json(new { m = 2, e = "该订单不支持做归还操作" });
            }
            order.LossRemark = lossRemark;
            order.Status = LeaseOrderStatus.Loss;
            order.Log("后台操作", "遗失备注:" + order.LossRemark + "，订单状态变更为:已完成", Identity.CMSUser.ID, Identity.CMSUser.Name);
            await LeaseBusiness.LossItemAsync(order);
            //更新租借数量表 - 释放之前锁定的租借数量
            await LeaseBusiness.RevertStockByBookStatistics(config, order);
            return Json(new { success = true });
        }

        /// <summary>
        /// 手动退款
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.LeaseOrderEdit)]
        [HttpPost]
        public async Task<ActionResult> Refund(long mallId, string orderNo)
        {
            var entity = await LeaseBusiness.GetOrderAsync(mallId, orderNo);
            if (entity == null)
            {
                return Json(new { success = false, msg = "订单不存在" });
            }

            switch (entity.Status)
            {
                case LeaseOrderStatus.RefundFailed: 
                    break;
                case LeaseOrderStatus.Refunding:
                    return Json(new { m = 0, e = "退款中，无法重复申请" });
                default:
                    return Json(new { m = 0, e = "该笔订单无法退款" });
            }

            //if (!string.IsNullOrEmpty(entity.refundOrderID))
            //{
            //    //查询 退款状态
            //    var refundStatusRes = await Mc.PayCenter.Client.PayService.Instance.RefundQueryAsync(new OrderQueryRequest
            //    {
            //        MallId = entity.MallID,
            //        OrderNo = entity.PayOrderID,
            //    });

            //    entity.Log("后台操作", $"手动退款，查询退款单状态，租借单号：{entity.OrderNo}", Identity.CMSUser.ID, Identity.CMSUser.Name);
            //    if (refundStatusRes.Code == 1)
            //    {
            //        if (refundStatusRes.Data.RefundState.Equals("Refunded"))
            //        {
            //            entity.Log("后台操作", $"手动退款，查询退款单状态成功，订单已完成退款", Identity.CMSUser.ID, Identity.CMSUser.Name);

            //            await LeaseBusiness.OrderRefundSuccess(entity);

            //            return Json(new { success = true });
            //        }
            //        else if (refundStatusRes.Data.RefundState.Equals("Refunding"))
            //        {
            //            entity.Log("后台操作", $"手动退款，查询退款单状态成功，订单退款中", Identity.CMSUser.ID, Identity.CMSUser.Name);

            //            await LeaseBusiness.OrderRefund(entity);

            //            return Json(new { success = true });

            //        }
            //    }
            //}

            //退款
            entity.Status = LeaseOrderStatus.Refunding;

            ///退款单号结构 "ZJ_refund_" + LeaseOrder.OrderNo
            ///重试的退款单号结构 "ZJ_refund_" + LeaseOrder.OrderNo + "_" + 增量
            //旧退款单号
            var oldRefundOrderID = entity.refundOrderID;

            //重试的退款单号
            var newRefundOrderID = "";
            var refundOrderID_temp = oldRefundOrderID.Split('_');
            if (refundOrderID_temp.Length < 4)
            {
                newRefundOrderID = oldRefundOrderID + "_1";
            }
            else
            {
                var _intParse = 0;
                int.TryParse(refundOrderID_temp[3], out _intParse);
                refundOrderID_temp[3] = ++_intParse + "";
                newRefundOrderID = string.Join("_", refundOrderID_temp);
            }
            entity.refundOrderID = newRefundOrderID;
            var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
            {
                Amount = (decimal)entity.Amount,
                OperatorName = Identity.CMSUser.Name,
                OperatorUserId = Identity.CMSUser.ID,
                OrderNo = entity.PayOrderID,
                RefundDes = "退款失败，手动退款",
                RefundNo = newRefundOrderID
            });

            entity.Log("后台操作", $"手动退款，订单状态变更为:退款中，旧退款单号：{oldRefundOrderID}", Identity.CMSUser.ID, Identity.CMSUser.Name);
            if (refundRes.Code == 1)
            {
                await LeaseBusiness.OrderRefund(entity);
                return Json(new { success = true });
            }
            else
            {
                entity.Status = LeaseOrderStatus.RefundFailed;
                entity.Log("后台操作", $"手动退款失败，订单状态变更为:退款失败，{refundRes.Code}:{refundRes.Message}", Identity.CMSUser.ID, Identity.CMSUser.Name);
                await LeaseBusiness.OrderRefundFaild(entity);
                return Json(new { success = false, msg = refundRes.Message, data = refundRes });
            }
            //退款回调需单独处理归还时的退款，默认为取消订单的退款
        }


        [CheckPermission(PermissionList.LeaseOrderList)]
        public async Task<ActionResult> ExportOrderList(long mallId, int pageIndex, int pageSize, string jsFunc, DateTime? leaseTimeStart, DateTime? leaseTimeEnd, DateTime? payTimeStart, DateTime? payTimeEnd, DateTime? remandTimeStart, DateTime? remandTimeEnd, DateTime? reservationTimeStart, DateTime? reservationTimeEnd, LeaseOrderStatus? status, string cardNo, string lName, string mobile, string orderNo, Mc.Mall.Enum.PayType? payType, string receivekAddress, string remandAddress)
        {
            #region 下载通过服务器端任务

            //var taskID = RunExportAccountFinalData(search);
            //return Json(new { taskID = taskID });

            #endregion

            #region 直接下载
            try
            {

                var tuple = await LeaseBusiness.GetOrderListAsync(mallId, leaseTimeStart, leaseTimeEnd, payTimeStart, payTimeEnd, remandTimeStart, remandTimeEnd, reservationTimeStart, reservationTimeEnd, status, cardNo, lName, mobile, orderNo, payType, receivekAddress, remandAddress, pageIndex, pageSize);

                using (var stream = new ExportUtil().Export(GetExchangeRecordDataTable(tuple.Item1)))
                {
                    var fileName = string.Format("物品租借订单 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }
        /// <summary>
        /// 导出信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private static DataTable GetExchangeRecordDataTable(List<LeaseOrder> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("订单号", typeof(string));
            dt.Columns.Add("租借物品名称", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("租借数量", typeof(string));
            dt.Columns.Add("押金金额", typeof(string));
            dt.Columns.Add("预约时间", typeof(string));
            dt.Columns.Add("押金支付时间", typeof(string));
            dt.Columns.Add("押金支付方式", typeof(string));
            dt.Columns.Add("租借时间", typeof(string));
            dt.Columns.Add("领取点", typeof(string));
            dt.Columns.Add("归还时间", typeof(string));
            dt.Columns.Add("退款时间", typeof(string));
            dt.Columns.Add("归还点", typeof(string));
            dt.Columns.Add("服务费", typeof(string));
            dt.Columns.Add("服务费支付方式", typeof(string));
            dt.Columns.Add("订单状态", typeof(string));

            if (list != null)
            {
                foreach (var item in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单号"] = item.OrderNo;
                    dr["租借物品名称"] = item.LName;
                    dr["手机号"] = item.Mobile;
                    dr["会员卡号"] = item.CardNo;
                    dr["租借数量"] = item.Num;
                    dr["押金金额"] = item.Amount;
                    dr["预约时间"] = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["押金支付时间"] = item.PayTime.HasValue ? item.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["押金支付方式"] = item.PayType == Mall.Enum.PayType.NoSelect ? "——" : item.PayType.GetDesc();
                    dr["租借时间"] = item.LeaseTime.HasValue ? item.LeaseTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["领取点"] = item.ReceivekAddress != null ? item.ReceivekAddress.Address : "";
                    if (item.Status == Mc.Custom.Enum.Lease.LeaseOrderStatus.Success && !item.LeaseTime.HasValue && item.RemandTime.HasValue)
                    {
                        dr["归还时间"] = item.RemandTime.HasValue ? item.RemandTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                        dr["退款时间"] = item.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else if (item.Status == Mc.Custom.Enum.Lease.LeaseOrderStatus.Close && !item.LeaseTime.HasValue && item.RemandTime.HasValue)//提货超时，刷完数据，历史数据就是这个
                    {
                        dr["归还时间"] = item.RemandTime.HasValue ? item.RemandTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                        dr["退款时间"] = item.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else//新如表数据
                    {
                        dr["归还时间"] = item.RemandTime.HasValue ? item.RemandTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                        dr["退款时间"] = item.RefundTime.HasValue ? item.RefundTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    }
                    dr["归还点"] = item.RemandAddress != null ? item.RemandAddress.Address : "";
                    dr["服务费"] = item.UFAmount;
                    dr["服务费支付方式"] = item.UFPayType == Mall.Enum.PayType.NoSelect ? "——" : item.UFPayType.GetDesc();
                    dr["订单状态"] = item.Status.GetDesc();

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }


        /// <summary>
        /// 物品租借订单完结 消息通知
        /// </summary>
        /// <param name="leaseOrder"></param>
        /// <returns></returns>
        private static void LeaseOrderSuccessNotification(LeaseOrder leaseOrder)
        {
            var message = new
            {
                MallID = leaseOrder.MallID,
                UserId = leaseOrder.UID,
                LeaseType = 1,
                OrderNo = leaseOrder.OrderNo,//订单编号
                Status = 1, //完成
                ItemTitle = leaseOrder.LName,//物品名称
                ItemID = leaseOrder.LID//物品ID
            };

            CustomRabbitClient.MQClient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(message),
                        CustomRabbitClient.LeaseOrderSuccessRouteKey, CustomRabbitClient.EXCHANGE_LEASE);

        }


        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="leaseConfig"></param>
        /// <param name="order"></param>
        /// <param name="type">0预约成功，1预约即将到期10分钟提醒,2预约延长,3进场,4离场,5过期</param>
        /// <returns></returns>
        public static void SendMessage(LeaseConfig leaseConfig, LeaseOrder order, LeaseRemindType type)
        {
            string businessModuleId = "LeaseItem";
            string businessNodeId;
            bool sendSMS = false;
            switch (type)
            {
                case LeaseRemindType.WaitLend:
                    //待出借
                    businessNodeId = "LeaseWaitLend";
                    break;
                case LeaseRemindType.WaitRemand:
                    //待归还
                    businessNodeId = "LeaseWaitRemand";
                    break;
                case LeaseRemindType.Remand:
                    //已归还
                    businessNodeId = "LeaseRemand";
                    break;
                default:
                    return;
            }

            //需支付押金时，预约时间同步为支付时间
            if (leaseConfig.IsOnlyReservation == false)
            {
                order.ReservationTime = order.PayTime;
            }

            //基础参数字典
            var parameters = new Dictionary<string, string>
            {
                { "LName",order.LName},
                { "Address",leaseConfig.Address},
                { "OrderNo",order.OrderNo},
                { "OrderTime",order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")},
                { "ReservationTime",order.ReservationTime.Value.ToString("yyyy-MM-dd HH:mm:ss")},
                //提货截止时间
                { "LeaseLimitTime",order.ReservationTime.Value.AddHours(leaseConfig.DeliveryDeadline).ToString("yyyy-MM-dd HH:mm:ss")},
            };
            if (order.LeaseTime.HasValue)
            {
                parameters.Add("LeaseTime", order.LeaseTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            if (order.RemandLimitTime.HasValue)
            {
                parameters.Add("RemandLimitTime", order.RemandLimitTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            //归还时间
            if (order.RemandTime.HasValue)
            {
                parameters.Add("RemandTime", order.RemandTime.Value.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            try
            {
                var wxRes = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                {
                    MallId = (int)order.MallID,
                    UserId = order.UID,
                    Channel = MessageCenter.Protocol.MessageChannel.Wechat,
                    // 业务模块编号
                    BusinessModuleId = businessModuleId,
                    // 节点编号
                    BusinessNodeId = businessNodeId,
                    // 参数
                    Parameters = parameters,
                });
                if (sendSMS == true)
                {
                    var smsRes = Mc.MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                    {
                        MallId = (int)order.MallID,
                        Mobile = order.Mobile,
                        Channel = MessageCenter.Protocol.MessageChannel.Mobile,
                        // 业务模块编号
                        BusinessModuleId = businessModuleId,
                        // 节点编号
                        BusinessNodeId = businessNodeId,
                        // 参数
                        Parameters = parameters,
                    });
                }
            }
            catch (Exception)
            {

            }

            try
            {

                _ = Task.Run(async () =>
                                await Mc.MessageCenter2.Client.MessageService.Instance.SendMessage(new MessageCenter2.Client.contract.SendMessageRequest()
                                {
                                    MallId = order.MallID,
                                    Module = businessModuleId,
                                    Event = businessNodeId,
                                    UserAuth = new MessageCenter2.Client.contract.UserAuth()
                                    {
                                        UserId = order.UID,
                                        Mobile = order.Mobile
                                    },
                                    Order = new MessageCenter2.Client.contract.OrderCollection()
                                    {
                                        BusinessId = order.OrderNo,
                                        //AuthApplyId = authApplyRes.AuthApplyId,
                                        RelationId = order.ID.ToString()
                                    },
                                    Parameters = parameters
                                })
                );
            }
            catch (Exception)
            {

            }
        






        }
        #region 2.0 新功能
        [HttpPost]
        public async Task<ActionResult> GetResult(long mallid)
        {
            var cardList = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = mallid
            });
            if (cardList.Code == 1)
                return Json(new { success = true, data = cardList });
            return Json(new { });
        }
        /// <summary>
        /// 2.0 刷数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> RefreshData(long mallId)
        {
            //TODO:全局配置增加  租借物品领取点，没有的 增加 ，有的不管
            //租借物品增加库存点  
            var result = await LeaseBusiness.RefreshData(mallId);
            return Json(new { success=result.Item1,m=result.Item2});
        }

        /// <summary>
        /// 2.0 刷数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> RefreshBookStatistics(long mallId, long uid, int num, long lid = 0)
        {
            //TODO:全局配置增加  租借物品领取点，没有的 增加 ，有的不管
            //租借物品增加库存点  
            await LeaseBusiness.RefreshBookStatistics(mallId, uid, num, lid);
            return Json(new { success = true, m = 1 });
        }

        [CheckPermission(PermissionList.LeaseItemEdit)]
        [HttpPost]
        public async Task<ActionResult> BookStatisticsChangeCount(long mallId, string id, int count)
        {
            try
            {
                if (mallId == 0 || string.IsNullOrWhiteSpace(id))
                {
                    return JsonResult(new { success = false, msg = "参数错误" });
                }
                var result = await LeaseBusiness.BookStatisticsChangeCountAsync(mallId, id, count);
                if (result == true)
                {
                    return JsonResult(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
            return JsonResult(new { success = false });
        }
        #endregion


        #region 查询当前地址 是否有未完结订单
        [HttpPost]
        public async Task<ActionResult> CheckItemAddress(long mallID, long lid, string addressID)
        {
            try
            {
                if (mallID == 0 || lid == 0 || string.IsNullOrWhiteSpace(addressID))
                {
                    return JsonResult(new { success = false, msg = "参数错误" });
                }
                //查询lid 已下架
                var item = await LeaseBusiness.GetLeaseItemAsync(mallID, lid);
                if (item == null)
                {
                    return JsonResult(new { success = false});
                }
                if (item.Status != LeaseItemStatus.OutShelves)
                {
                    return JsonResult(new { success = true, msg = "当前物品状态异常" });
                }
                var result =   await LeaseBusiness.CheckItemAddress(mallID, lid, addressID);

                return JsonResult(new { success = result });

            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
        }
        #endregion
    }
}