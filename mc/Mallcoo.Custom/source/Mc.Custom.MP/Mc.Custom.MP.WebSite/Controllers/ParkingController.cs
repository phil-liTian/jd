using Mc.Custom.Entity.Parking;
using Mc.Custom.Enum.Parking;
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

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ParkingController : BaseController
    {
        //[CheckPermission(PermissionList.LeaseConfigEdit)]
        // GET: Lease
        //public async Task<ActionResult> Config(long mallId)
        //{
        //    var model = await LeaseBusiness.GetConfigAsync(mallId);
        //    if (model == null)
        //    {
        //        model = new Entity.Lease.LeaseConfig() { MallID = mallId };
        //        //debug
        //        //#if DEBUG
        //        //                model.IsInventoryReminder = true;
        //        //                model.IsOnlyReservation = true;
        //        //#endif
        //    }
        //    return View(model);
        //}
        //[CheckPermission(PermissionList.LeaseConfigEdit)]
        //[ValidateInput(false)]
        //public async Task<ActionResult> ConfigSave(string postData)
        //{
        //    var config = JsonConvert.DeserializeObject<LeaseConfig>(postData);
        //    config.UpdatorID = Identity.CMSUser.UpdatorID;
        //    config.Updator = Identity.CMSUser.Updator;

        //    var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
        //    {
        //        MallID = config.MallID
        //    });
        //    config.MallName = mall.Data.MallName;
        //    try
        //    {
        //        if (!await LeaseBusiness.ConfigExists(config.MallID))
        //        {
        //            config.CreatorID = Identity.CMSUser.CreatorID;
        //            config.Creator = Identity.CMSUser.Creator;
        //            await LeaseBusiness.AddConfigAsync(config);
        //        }
        //        else
        //        {
        //            await LeaseBusiness.UpdateConfigAsync(config);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return JsonResult(new { success = false, msg = ex.Message });
        //    }
        //    return JsonResult(new { success = true });
        //}

        //[CheckPermission(PermissionList.LeaseItemList)]
        public ActionResult AreaList()
        {
            //暂时更改为单一区域配置
            return View();
        }
        public async Task<ActionResult> AreaListView(long mallId, int pageIndex, int pageSize, string jsFunc, long? id, ParkingReservationDateLimit? leaseDateLimit)
        {
            var tuple = await ParkingBusiness.GetParkingAreaListAsync(mallId, pageIndex, pageSize, null, id, leaseDateLimit);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.DataList = tuple.Item1;
            ViewBag.pager = pager;
            //ViewBag.sortType = (int)sortType;
            return View();
        }
        //[CheckPermission(PermissionList.LeaseItemList)]
        //public async Task<ActionResult> ItemDetail(long mallId, long? id)
        //{
        //    var entity = new LeaseItemInfo();
        //    if (id.HasValue)
        //    {
        //        entity = await LeaseBusiness.GetLeaseItemAsync(mallId, id.Value);
        //    }
        //    return View(entity);
        //}

        [CheckPermission(PermissionList.ParkingAreaEdit)]
        public async Task<ActionResult> AreaEdit(long mallId, long? id)
        {
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallId
            });
            if (res.Code == 1)
            {
                ViewBag.MallCardTypes = res.Data.ToDictionary(o => o.ID, p => p.Title);
            }

            var res2 = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
            {
                MallID = mallId,
            });
            if (res2.Code == 1)
            {
                ViewBag.IsGranted = res2.Data.IsGranted;
            }
            else
            {
                ViewBag.IsGranted = false;
            }

            ParkingArea entity;
            if (id.HasValue)
            {
                entity = await ParkingBusiness.GetParkingAreaAsync(mallId, id.Value);
            }
            else
            {
                entity = await ParkingBusiness.GetParkingAreaFirstAsync(mallId);
            }
            if (entity != null)
            {
                return View(entity);
            }
            else
            {
                return View(new ParkingArea()
                {
                    RenewConfig = new ReservationTimeConfigModel(),
                    ReservationTimeConfig = new List<ReservationTimeConfigModel>()
                });
            }

        }
        [CheckPermission(PermissionList.ParkingAreaEdit)]
        [ValidateInput(false)]
        public async Task<ActionResult> AreaSave(ParkingArea request)
        {
            //request.enterTimeLimit = new TimeSpan((int)itemInfo.LeaseDateLimit, itemInfo.enterTimeLimit.Hours, itemInfo.enterTimeLimit.Minutes, 0);
            request.UpdatorID = Identity.CMSUser.ID;
            request.Updator = Identity.CMSUser.Name;
            try
            {
                if (request.ID == 0)
                {
                    request.Inventory = request.InventoryCount;
                    request.CreatorID = Identity.CMSUser.ID;
                    request.Creator = Identity.CMSUser.Name;
                    await ParkingBusiness.AddParkingAreaAsync(request);
                }
                else
                {
                    await ParkingBusiness.UpdateParkingAreaAsync(request);
                }
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, msg = ex.Message });
            }
            return JsonResult(new { success = true });
        }

        #region 步步高星城天地
        [CheckPermission(PermissionList.ParkingAreaEditLiteBBG)]
        public async Task<ActionResult> AreaEditLiteBBG(long mallId, long? id)
        {
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallId
            });
            if (res.Code == 1)
            {
                ViewBag.MallCardTypes = res.Data.ToDictionary(o => o.ID, p => p.Title);
            }

            var res2 = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
            {
                MallID = mallId,
            });
            if (res2.Code == 1)
            {
                ViewBag.IsGranted = res2.Data.IsGranted;
            }
            else
            {
                ViewBag.IsGranted = false;
            }

            ParkingArea entity;
            if (id.HasValue)
            {
                entity = await ParkingBusiness.GetParkingAreaAsync(mallId, id.Value);
            }
            else
            {
                entity = await ParkingBusiness.GetParkingAreaFirstAsync(mallId);
            }
            if (entity != null)
            {
                return View(entity);
            }
            else
            {
                return View(new ParkingArea()
                {
                    RenewConfig = new ReservationTimeConfigModel(),
                    ReservationTimeConfig = new List<ReservationTimeConfigModel>()
                });
            }

        }
        [CheckPermission(PermissionList.ParkingReservationOrderLiteBBG)]
        public async Task<ActionResult> ReservationOrderListLiteBBG(long mallId)
        {
            //var orders = await LeaseBusiness.GetOrderListAsync(mallId, null, "", "");
            return View();
        }
        //[CheckPermission(PermissionList.ReservationOrderList)]
        public async Task<ActionResult> ReservationOrderListLiteBBGView(long mallId, int pageIndex, int pageSize, string jsFunc, DateTime? enterTimeStart, DateTime? enterTimeEnd, DateTime? payTimeStart, DateTime? payTimeEnd, DateTime? leaveTimeStart, DateTime? leaveTimeEnd, DateTime? reservationTimeStart, DateTime? reservationTimeEnd, ParkingReservationOrderStatus? status, string cardNo, string areaName, string mobile, string orderNo, string plateNo, Enum.Parking.ParkingReservationPayMethod? payMethod)
        {
            var tuple = await ParkingBusiness.GetOrderListAsync(mallId, enterTimeStart, enterTimeEnd, payTimeStart, payTimeEnd, leaveTimeStart, leaveTimeEnd, reservationTimeStart, reservationTimeEnd, status, cardNo, areaName, mobile, orderNo, plateNo, payMethod, pageIndex, pageSize, isReservation: true);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.DataList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }
        #endregion

        [CheckPermission(PermissionList.ParkingAreaEdit)]
        [HttpPost]
        public async Task<ActionResult> AreaChangeInventory(long mallId, long id, int? num)
        {
            try
            {
                if (mallId == 0 || id == 0 || !num.HasValue)
                {
                    return JsonResult(new { success = false, msg = "参数错误" });
                }
                var result = await ParkingBusiness.ParkingAreaChangeInventoryAsync(new ParkingArea()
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

        [CheckPermission(PermissionList.ParkingReservationOrderList)]
        public async Task<ActionResult> ReservationOrderList(long mallId)
        {
            //var orders = await LeaseBusiness.GetOrderListAsync(mallId, null, "", "");
            return View();
        }
        //[CheckPermission(PermissionList.ReservationOrderList)]
        public async Task<ActionResult> ReservationOrderListView(long mallId, int pageIndex, int pageSize, string jsFunc, DateTime? enterTimeStart, DateTime? enterTimeEnd, DateTime? payTimeStart, DateTime? payTimeEnd, DateTime? leaveTimeStart, DateTime? leaveTimeEnd, DateTime? reservationTimeStart, DateTime? reservationTimeEnd, ParkingReservationOrderStatus? status, string cardNo, string areaName, string mobile, string orderNo, string plateNo, Enum.Parking.ParkingReservationPayMethod? payMethod)
        {
            var tuple = await ParkingBusiness.GetOrderListAsync(mallId, enterTimeStart, enterTimeEnd, payTimeStart, payTimeEnd, leaveTimeStart, leaveTimeEnd, reservationTimeStart, reservationTimeEnd, status, cardNo, areaName, mobile, orderNo, plateNo, payMethod, pageIndex, pageSize, isReservation: true);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");

            ViewBag.DataList = tuple.Item1;
            ViewBag.pager = pager;
            return View();
        }
        [CheckPermission(PermissionList.ParkingReservationOrderList)]
        [HttpPost]
        public async Task<ActionResult> ReservationOrderLog(long mallId, string orderNo)
        {
            var order = await ParkingBusiness.GetOrderAsync(mallId, orderNo);
            var result = JsonConvert.SerializeObject(new { success = true, data = order.Logs }, new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            });
            return Content(result, "application/json", System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// 后台强制车辆离场
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ParkingReservationOrderEdit)]
        [HttpPost]
        public async Task<ActionResult> AdminCarLeave(long mallId, string orderNo)
        {
            var entity = await ParkingBusiness.GetOrderAsync(mallId, orderNo);
            if (entity == null)
            {
                return Json(new { success = false, msg = "订单不存在" });
            }
            if (entity.Status != ParkingReservationOrderStatus.Enter)
            {
                return Json(new { success = false, msg = "订单状态不正确，无法强制更改为离场" });
            }
            entity.Status = ParkingReservationOrderStatus.Leave;
            entity.Log("后台操作", "手动操作离场，订单状态变更为:已离场", Identity.CMSUser.UpdatorID, Identity.CMSUser.Updator);
            await ParkingBusiness.ChangeOrderStatusAsync(entity);
            return Json(new { success = true });
        }

        /// <summary>
        /// 后台强制取消订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ParkingReservationOrderEdit)]
        [HttpPost]
        public async Task<ActionResult> AdminReservationOrderCancel(long mallId, string orderNo, string msg)
        {
            var result = new Models.ResponseModel();
            if (string.IsNullOrWhiteSpace(msg))
            {

                result.Code = 0;
                result.Message = "取消原因不能为空";
                return Json(result);
            }
            var order = await ParkingBusiness.GetOrderAsync(mallId, orderNo);
            var parkingArea = await ParkingBusiness.GetParkingAreaAsync(mallId, order.AreaID);
            if (order == null)
            {
                result.Code = 0;
                result.Message = "订单不存在";
                return Json(result);
            }
            if (order.Status != ParkingReservationOrderStatus.Reservation)
            {
                result.Code = 0;
                result.Message = "订单状态不正确，无法强制取消订单";
                return Json(result);
            }
            //order.Status = ParkingReservationOrderStatus.CanceledMP;
            order.IsCancel = true;
            order.MPOperationMessage = msg;
            order.Log("后台操作", $"手动取消订单，订单状态变更为:{ParkingReservationOrderStatus.CanceledMP.GetDesc()}", Identity.CMSUser.ID, Identity.CMSUser.Name);
            order.Log("取消原因", msg, Identity.CMSUser.ID, Identity.CMSUser.Name);

            //是否延长
            if (order.IsRenew)
            {
                //延长退款
                var _refundOrderNo = "PR_refund_" + order.OrderNo + "-r";
                order.RenewRefundOrderNo = _refundOrderNo;
                //金额
                if (order.RenewPayMethod == ParkingReservationPayMethod.Amount)
                {
                    var _refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                    {
                        Amount = (decimal)order.RenewAmount,
                        OperatorName = Identity.CMSUser.Name,
                        OperatorUserId = Identity.CMSUser.ID,
                        OrderNo = order.RenewPayOrderID,
                        RefundDes = "取消订单",
                        RefundNo = _refundOrderNo
                    });
                    if (_refundRes.Code == 1)
                    {
                        order.Status = ParkingReservationOrderStatus.Refunding;
                        order.RenewPayStatus = Mall.Enum.PayOrderStatus.Refunding;
                        order.UpdateTime = DateTime.Now;
                        order.Logs.Add(new ParkingReservationOrderLog()
                        {
                            Operation = "业务系统 ---> 用户创建预约延长退款单成功",
                            UpdateTime = DateTime.Now,
                            Updator = Identity.CMSUser.Name,
                            UpdatorID = Identity.CMSUser.ID
                        });
                        await ParkingBusiness.UpdateReservationOrder(order);
                    }
                    else
                    {
                        order.Logs.Add(new ParkingReservationOrderLog()
                        {
                            Operation = $"业务系统--->用户创建预约延长退款单失败,{_refundRes.Message}",
                            UpdateTime = DateTime.Now,
                            Updator = Identity.CMSUser.Name,
                            UpdatorID = Identity.CMSUser.ID
                        });
                        await ParkingBusiness.UpdateReservationOrder(order);
                        result.Code = 0;
                        result.Message = "预约延长退款单创建失败-" + _refundRes.Message;
                        return Json(result);
                    }
                }
                else
                {
                    //积分
                    var bonusRes = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        MallID = order.MallID,
                        UserID = order.UID,
                        RefID = order.RenewRefundOrderNo,
                        BonusAction = ClientUser.Enum.BonusAction.BookParkingExtend_Return,
                        TradeSerialNo = order.RenewRefundOrderNo,
                        Bonus = order.RenewBonus,
                        Reason = "车位预约延长取消",
                        BonusTime = DateTime.Now,
                    });
                    if (bonusRes.Code != 1)
                    {
                        order.Logs.Add(new ParkingReservationOrderLog
                        {
                            Operation = $"业务系统 ---> 预约延长退积分失败，{bonusRes.Message}",
                            UpdateTime = DateTime.Now,
                            Updator = Identity.CMSUser.Name,
                            UpdatorID = Identity.CMSUser.ID
                        });
                    }
                    else
                    {
                        order.Logs.Add(new ParkingReservationOrderLog
                        {
                            Operation = "业务系统 ---> 预约延长退积分成功",
                            UpdateTime = DateTime.Now,
                            Updator = Identity.CMSUser.Name,
                            UpdatorID = Identity.CMSUser.ID
                        });
                        order.RenewPayStatus = Mall.Enum.PayOrderStatus.RefundSuccess;
                    }
                }
            }

            //普通退款
            var refundOrderNo = "PR_refund_" + order.OrderNo;
            order.RefundOrderNo = refundOrderNo;
            if (order.PayMethod == ParkingReservationPayMethod.Amount && order.Status != ParkingReservationOrderStatus.WaitPay)
            {
                var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                {
                    Amount = (decimal)order.Amount,
                    OperatorName = Identity.CMSUser.Name,
                    OperatorUserId = Identity.CMSUser.ID,
                    OrderNo = order.PayOrderID,
                    RefundDes = "取消订单",
                    RefundNo = refundOrderNo
                });
                if (refundRes.Code == 1)
                {
                    order.Status = ParkingReservationOrderStatus.Refunding;
                    order.PayStatus = Mall.Enum.PayOrderStatus.Refunding;
                    order.UpdateTime = DateTime.Now;
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = "业务系统 ---> 用户创建退款单成功",
                        UpdateTime = DateTime.Now,
                        Updator = Identity.CMSUser.Name,
                        UpdatorID = Identity.CMSUser.ID
                    });
                    await ParkingBusiness.UpdateReservationOrder(order);
                    result.Code = 1;
                    result.Message = "退款单创建成功";
                }
                else
                {
                    order.Logs.Add(new ParkingReservationOrderLog()
                    {
                        Operation = $"业务系统--->用户创建退款单失败,{refundRes.Message}",
                        UpdateTime = DateTime.Now,
                        Updator = Identity.CMSUser.Name,
                        UpdatorID = Identity.CMSUser.ID
                    });
                    await ParkingBusiness.UpdateReservationOrder(order);
                    result.Code = 0;
                    result.Message = "退款单创建失败-" + refundRes.Message;
                    return Json(result);
                }
            }
            if (order.PayMethod == ParkingReservationPayMethod.Bonus)
            {
                //积分
                var bonusRes = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    MallID = order.MallID,
                    UserID = order.UID,
                    RefID = order.RefundOrderNo,
                    TradeSerialNo = order.RefundOrderNo,
                    BonusAction = ClientUser.Enum.BonusAction.BookParking_Return,
                    Bonus = order.Bonus,
                    Reason = "车位预约取消",
                    BonusTime = DateTime.Now,
                });
                if (bonusRes.Code != 1)
                {
                    result.Code = bonusRes.Code;
                    result.Message = bonusRes.Message;
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = $"业务系统 ---> 预约退积分失败，{bonusRes.Message}",
                        UpdateTime = DateTime.Now,
                        Updator = Identity.CMSUser.Name,
                        UpdatorID = Identity.CMSUser.ID
                    });
                }
                else
                {
                    order.Logs.Add(new ParkingReservationOrderLog
                    {
                        Operation = "业务系统 ---> 预约退积分成功",
                        UpdateTime = DateTime.Now,
                        Updator = Identity.CMSUser.Name,
                        UpdatorID = Identity.CMSUser.ID
                    });
                    order.RenewPayStatus = Mall.Enum.PayOrderStatus.RefundSuccess;
                    order.Status = ParkingReservationOrderStatus.CanceledMP;
                }
            }

            //待支付订单取消
            if (order.Status == ParkingReservationOrderStatus.WaitPay)
            {
                order.Status = ParkingReservationOrderStatus.CanceledMP;
                await ParkingBusiness.ChangeInventory(order.MallID, order.AreaID, order.UID, 1, parkingArea.IsTrdInventory);
                order.Logs.Add(new ParkingReservationOrderLog()
                {
                    Operation = $"用户操作 ---> 用户取消订单",
                    UpdateTime = DateTime.Now,
                    Updator = Identity.CMSUser.Name,
                    UpdatorID = Identity.CMSUser.ID
                });
            }
            //保存订单信息
            await ParkingBusiness.UpdateReservationOrder(order);
            
            if (order.Status == ParkingReservationOrderStatus.CanceledMP)
            {
                //处理库存
                await ParkingBusiness.ChangeInventory(order.MallID, order.AreaID, order.UID, 1, parkingArea.IsTrdInventory);
                //通知车场
                await Mc.Custom.Client.APIClient.GetInstance.ParkingReservationOrderNotify(new ClientApp.Service.ContractModel.Parking.ParkingReservationOrderNotifyRequest()
                {
                    MallID = order.MallID,
                    OrderNo = order.OrderNo,
                    NotifyType = ParkingReservationNotifyType.Cancel,
                });
            }


            return Json(new { success = true });
        }

        ///// <summary>
        ///// 出场
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <param name="orderNo"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.LeaseOrderEdit)]
        //public async Task<ActionResult> ExitInfo(long mallId, string orderNo)
        //{
        //    var config = await LeaseBusiness.GetConfigAsync(mallId);
        //    var order = await LeaseBusiness.GetOrderAsync(mallId, orderNo);
        //    if (order == null)
        //    {
        //        return Json(new { success = false, msg = "订单不存在" });
        //    }

        //    //判断时间
        //    var tagTime = order.enterTime.Value.Date + order.enterTimeLimit;
        //    if (DateTime.Now > tagTime)
        //    {
        //        return Json(new { success = false, msg = "订单已逾期" });
        //    }

        //    //存在支付信息
        //    if (!string.IsNullOrEmpty(order.PayOrderID))
        //    {
        //        //退款
        //        order.Status = LeaseOrderStatus.Refunding;
        //        var refundOrderID = "ZJ_refund_" + order.OrderNo;
        //        order.refundOrderID = refundOrderID;
        //        var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
        //        {
        //            Amount = (decimal)order.Amount,
        //            OperatorName = Identity.CMSUser.Updator,
        //            OperatorUserId = Identity.CMSUser.UpdatorID,
        //            OrderNo = order.PayOrderID,
        //            RefundDes = "订单完成,退还押金",
        //            RefundNo = refundOrderID
        //        });
        //        order.Log("后台操作", "确认归还，订单状态变更为:退款中", Identity.CMSUser.UpdatorID, Identity.CMSUser.Updator);
        //        if (refundRes.Code == 1)
        //        {
        //            await LeaseBusiness.OrderRefund(order);
        //            return Json(new { success = true });
        //        }
        //        else
        //        {
        //            order.Status = LeaseOrderStatus.RefundFailed;
        //            order.Log("后台操作", $"退款失败，订单状态变更为:退款失败，{refundRes.Code}:{refundRes.Message}", Identity.CMSUser.UpdatorID, Identity.CMSUser.Updator);
        //            await LeaseBusiness.OrderRefundFaild(order);
        //            return Json(new { success = false, msg = refundRes.Message, data = refundRes });
        //        }
        //        //退款回调需处理归还时的退款
        //    }
        //    else
        //    {
        //        order.Status = LeaseOrderStatus.Success;
        //        order.Log("后台操作", "确认归还，订单状态变更为:已完成", Identity.CMSUser.UpdatorID, Identity.CMSUser.Updator);
        //    }
        //    //更新库存
        //    await LeaseBusiness.RevertStock(config, order);
        //    await LeaseBusiness.RemandByOrderNoAsync(order);
        //    return Json(new { success = true });
        //}



        public async Task<ActionResult> ExportOrderList(long mallId, string jsFunc, DateTime? enterTimeStart, DateTime? enterTimeEnd, DateTime? payTimeStart, DateTime? payTimeEnd, DateTime? leaveTimeStart, DateTime? leaveTimeEnd, DateTime? reservationTimeStart, DateTime? reservationTimeEnd, ParkingReservationOrderStatus? status, string cardNo, string areaName, string mobile, string orderNo, string plateNo, Enum.Parking.ParkingReservationPayMethod? payMethod)
        {
            #region 下载通过服务器端任务

            //var taskID = RunExportAccountFinalData(search);
            //return Json(new { taskID = taskID });

            #endregion

            #region 直接下载
            try
            {

                var tuple = await ParkingBusiness.GetOrderListAsync(mallId, enterTimeStart, enterTimeEnd, payTimeStart, payTimeEnd, leaveTimeStart, leaveTimeEnd, reservationTimeStart, reservationTimeEnd, status, cardNo, areaName, mobile, orderNo, plateNo, payMethod, 1, 0, isReservation: true);

                using (var stream = new ExportUtil().Export(GetExchangeRecordDataTable(tuple.Item1)))
                {
                    var fileName = string.Format("车位预约订单 {0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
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
        private static DataTable GetExchangeRecordDataTable(List<ParkingReservationOrder> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("订单号", typeof(string));
            dt.Columns.Add("预约区域", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("预约支付类型", typeof(string));
            dt.Columns.Add("预约支付方式", typeof(string));
            dt.Columns.Add("预约时长(分钟)", typeof(string));
            dt.Columns.Add("支付积分", typeof(string));
            dt.Columns.Add("支付金额", typeof(string));
            dt.Columns.Add("是否延长", typeof(string));
            dt.Columns.Add("延长时长(分钟)", typeof(string));
            dt.Columns.Add("延长预约支付类型", typeof(string));
            dt.Columns.Add("延长预约支付方式", typeof(string));
            dt.Columns.Add("延长预约支付积分", typeof(string));
            dt.Columns.Add("延长预约支付金额", typeof(string));
            dt.Columns.Add("订单创建时间", typeof(string));
            dt.Columns.Add("预约支付时间", typeof(string));
            dt.Columns.Add("入场时间", typeof(string));
            dt.Columns.Add("离场时间", typeof(string));
            dt.Columns.Add("延长预约提交时间", typeof(string));
            dt.Columns.Add("延长预约支付时间", typeof(string));
            dt.Columns.Add("订单状态", typeof(string));

            if (list != null)
            {
                foreach (var item in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["订单号"] = item.OrderNo;
                    dr["预约区域"] = item.AreaName;
                    dr["手机号"] = item.Mobile;
                    dr["会员卡号"] = item.CardNo;
                    dr["车牌号"] = item.PlateNo;

                    dr["预约支付类型"] = item.PayMethod.GetDesc();
                    dr["预约支付方式"] = item.PayType == Mall.Enum.PayType.NoSelect ? "" : item.PayType.GetDesc();
                    dr["预约时长(分钟)"] = item.ReservationMinute;
                    dr["支付积分"] = item.Bonus > 0 ? item.Bonus.ToString() : "";
                    dr["支付金额"] = item.Amount > 0 ? item.Amount.ToString() : "";
                    dr["是否延长"] = item.IsRenew ? "是" : "";
                    dr["延长时长(分钟)"] = item.RenewMinute > 0 ? item.RenewMinute.ToString() : "";
                    dr["延长预约支付类型"] = item.RenewPayMethod == ParkingReservationPayMethod.none ? "" : item.RenewPayMethod.GetDesc();
                    dr["延长预约支付方式"] = item.RenewPayType == Mall.Enum.PayType.NoSelect ? "" : item.RenewPayType.GetDesc();
                    dr["延长预约支付积分"] = item.RenewBonus > 0 ? item.RenewBonus.ToString() : "";
                    dr["延长预约支付金额"] = item.RenewAmount > 0 ? item.RenewAmount.ToString() : "";
                    dr["订单创建时间"] = item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["预约支付时间"] = item.PayTime.HasValue ? item.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["入场时间"] = item.EnterTime.HasValue ? item.EnterTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["离场时间"] = item.LeaveTime.HasValue ? item.LeaveTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["延长预约提交时间"] = item.RenewCreateTime.HasValue ? item.RenewCreateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["延长预约支付时间"] = item.RenewPayTime.HasValue ? item.RenewPayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                    dr["订单状态"] = item.Status.GetDesc();

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

    }
}