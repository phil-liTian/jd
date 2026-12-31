using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filter;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Lease;
using Mc.Custom.MP.WebSite.Util;
using Mc.PayCenter.Protocol;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 已废弃，相关方法移至 custom.service.mallcoo.cn（MallCoo.CustomAPI 项目）
    /// </summary>
    [CheckPermission(PermissionList.LeaseOrderOA)]
    [Cors("http[s]?://oam[1]?\\.mp[-]?[t]?.mallcoo.cn")]
    public class LeaseOAController : BaseController
    {
        #region JsonResult
        private new ActionResult Json(object o)
        {
            var jsonSetting = new JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            };
            return Content(JsonConvert.SerializeObject(o, jsonSetting), "application/json", Encoding.UTF8);
        }
        #endregion
        #region 猫官家接口
        //{ m = code, d = data, e = massage }
        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="query"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetOrderList(Models.Lease.OAGetOrderListRequest request)
        {
            if (request.MallID == 0)
            {
                return Json(new { m = 0, e = "参数错误", ed = request });
            }
            string mobile = "";
            string orderNo = "";
            if (!string.IsNullOrEmpty(request.Query))
            {
                if (request.Query.StartsWith("ZJ"))
                {
                    orderNo = request.Query;
                }
                else
                {
                    mobile = request.Query;
                }
            }
            var status = new List<LeaseOrderStatus>();
            //不传状态时，仅查询需要显示的
            if (string.IsNullOrEmpty(request.Status))
            {
                status = new List<LeaseOrderStatus>()
                {
                    LeaseOrderStatus.Reservation,
                    LeaseOrderStatus.WaitLend,
                    LeaseOrderStatus.WaitRemand,
                    LeaseOrderStatus.Refunding,
                    LeaseOrderStatus.RefundFailed,
                    LeaseOrderStatus.TimeOutWaitRemand
                };
            }
            else
            {
                try
                {
                    status = request.Status.Split(',').Select(o => (LeaseOrderStatus)int.Parse(o)).ToList();
                }
                catch
                {
                    return Json(new { m = 0, e = "订单状态不正确" });
                }
            }
            var list = await LeaseBusiness.GetOrderList(request.MallID, status, orderNo, mobile, request.PageIndex, request.PageSize);
            return Json(new { m = 1, d = list });
        }

        [HttpPost]
        public async Task<ActionResult> GetPayLeaseItemInfo(GetPayLeaseItemInfoRequest request)
        {
            var entity = await LeaseBusiness.GetPayLeaseItemInfo(request.MallID, request.OrderNo);
            return Json(new { m = 1, d = entity });
        }


        //[HttpPost]
        //public async Task<ActionResult> Test(string MallID)
        //{
        //    return Json(new { a = MallID });
        //}


        /// <summary>
        /// 确认出借
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> LeaseItem(Models.Lease.OALeaseRemandItemRequest request)
        {
            var entity = await LeaseBusiness.GetOrderAsync(request.MallID, request.OrderNo);
            if (entity == null)
            {
                return Json(new { m = 0, e = "订单不存在" });
            }
            var config = await LeaseBusiness.GetConfigAsync(entity.MallID);//获取配置
            if (config == null)
            {
                return Json(new { m = 0, e = "配置不存在" });
            }
            //判断时间
            var tagTime = DateTime.Now.AddHours(-config.DeliveryDeadline);
            switch (entity.Status)
            {
                case LeaseOrderStatus.Reservation:
                    if (entity.CreateTime < tagTime)
                    {
                        return Json(new { m = 0, e = "租借到期,不再出借" });
                    }
                    break;
                case LeaseOrderStatus.WaitLend:
                    if (entity.PayTime < tagTime)
                    {
                        return Json(new { m = 0, e = "租借到期,不再出借" });
                    }
                    break;
                default:
                    return Json(new { m = 0, e = "该订单不支持出借" });
                    //break;
            }
            ////判断是否可租借
            //var item = await LeaseBusiness.GetLeaseItemAsync(request.MallID, entity.LID);
            //if (item.LeaseDateLimit == LeaseDateLimit.today)
            //{
            //    if (DateTime.Now.TimeOfDay > item.LeaseTimeLimit)
            //    {
            //        return Json(new { m = 0, e = $"租借到期,不再出借" });
            //    }
            //}

            //TODO::::::AddressId,扣减对应库存
            //var reduceResult = await LeaseBusiness.ReduceStockCount(request.MallID, entity.LID, request.AddressId);
            //if (reduceResult.Item1 != 1)
            //    return Json(new { m = reduceResult.Item1, e = reduceResult.Item2 });
            entity.Status = LeaseOrderStatus.WaitRemand;
            entity.Log("猫管家", "确认出借，订单状态变更为:待归还", Identity.CMSUser.UpdatorID, Identity.CMSUser.Updator);
            await LeaseBusiness.LeaseByOrderNoAsync(entity);
            return Json(new { m = 1 });
        }
        /// <summary>
        /// 验证出借
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> CheckLeaseItem(Models.Lease.OALeaseRemandItemRequest request)
        {
            var config = await LeaseBusiness.GetConfigAsync(request.MallID);//获取配置
            if (config == null)
            {
                return Json(new { m = 0, e = "配置不存在" });
            }
            var entity = await LeaseBusiness.GetOrderAsync(request.MallID, request.OrderNo);
            if (entity == null)
            {
                return Json(new { m = 0, e = "订单不存在" });
            }
            //判断时间
            var tagTime = DateTime.Now.AddHours(-config.DeliveryDeadline);
            switch (entity.Status)
            {
                case LeaseOrderStatus.Reservation:
                    if (entity.CreateTime < tagTime)
                    {
                        return Json(new { m = 0, e = "租借到期,不再出借" });
                    }
                    break;
                case LeaseOrderStatus.WaitLend:
                    if (entity.PayTime < tagTime)
                    {
                        return Json(new { m = 0, e = "租借到期,不再出借" });
                    }
                    break;
                default:
                    return Json(new { m = 0, e = "该订单不支持出借" });
                    //break;
            }
            DateTime? remandTime = null;
            var now = DateTime.Now;
            var stock = await LeaseBusiness.GetStockCount(request.MallID, entity.LID);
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
                return Json(new { m = 1, d = new { isSoonRemand = true, stock = stock } });
            }

            return Json(new { m = 1, d = new { isSoonRemand = false, stock = stock } });
        }
        /// <summary>
        /// 确认归还
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<ActionResult> RemandItem(Models.Lease.OALeaseRemandItemRequest request)
        {
            if (string.IsNullOrEmpty(request.OrderNo))
                return Json(new { m = 0, e = "OrderNo为空" });
            if (string.IsNullOrEmpty(request.AddressId))
                return Json(new { m = 0, e = "AddressId为空" });
            var config = await LeaseBusiness.GetConfigAsync(request.MallID);
            var order = await LeaseBusiness.GetOrderAsync(request.MallID, request.OrderNo);
            if (order == null)
            {
                return Json(new { m = 0, e = "订单不存在" });
            }
            //判断状态
            if (order.Status != LeaseOrderStatus.TimeOutWaitRemand && order.Status != LeaseOrderStatus.WaitRemand)
            {
                return Json(new { m = 2, e = "该订单不支持做归还操作" });
            }

            ////判断时间
            //var tagTime = order.LeaseTime.Value.Date + order.LeaseTimeLimit;
            //if (DateTime.Now > tagTime)
            //{
            //    return Json(new { m = 2, e = "订单已逾期" });
            //}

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
                    OperatorName = Identity.CMSUser.Updator,
                    OperatorUserId = Identity.CMSUser.UpdatorID,
                    OrderNo = order.PayOrderID,
                    RefundDes = "订单完成,退还押金",
                    RefundNo = refundOrderID
                });

                order.Log("猫管家", "确认归还，订单状态变更为:退款中", Identity.CMSUser.UpdatorID, Identity.CMSUser.Updator);

                if (refundRes.Code == 1)
                {
                    await LeaseBusiness.OrderRefund(order);
                    //return Json(new { m = 1 });
                }
                else
                {
                    order.Status = LeaseOrderStatus.RefundFailed;
                    order.Log("猫管家", $"退款失败，订单状态变更为:退款失败，{refundRes.Code}:{refundRes.Message}", Identity.CMSUser.UpdatorID, Identity.CMSUser.Updator);
                    await LeaseBusiness.OrderRefundFaild(order);

                    //恢复库存
                    await LeaseBusiness.RevertStock(config, order, request.AddressId);
                    //归还物品
                    await LeaseBusiness.RemandByOrderNoAsync(order);
                    //发送归还退押金通知
                    if (!string.IsNullOrWhiteSpace(order.PayOrderID))
                    {
                        LeaseController.SendMessage(config, order, LeaseRemindType.Remand);
                    }

                    return Json(new { m = 0, e = refundRes.Message });
                }

                //退款回调需单独处理归还时的退款，默认为取消订单的退款

            }
            else
            {
                order.Status = LeaseOrderStatus.Success;
                order.Log("猫管家", "确认归还，订单状态变更为:已完成", Identity.CMSUser.UpdatorID, Identity.CMSUser.Updator);
                //更新库存
            }

            //恢复库存
            await LeaseBusiness.RevertStock(config, order, request.AddressId);
            //归还物品
            await LeaseBusiness.RemandByOrderNoAsync(order);
            //发送归还退押金通知
            if (!string.IsNullOrWhiteSpace(order.PayOrderID))
            {
                LeaseController.SendMessage(config, order, LeaseRemindType.Remand);
            }
            return Json(new { m = 1 });
        }

        /// <summary>
        /// 退款-重试
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<ActionResult> RetryRemand(Models.Lease.OARetryRefundRequest request)
        {
            var result = new { m = 0, e = "" };
            var entity = await LeaseBusiness.GetOrderAsync(request.MallID, request.OrderNo);
            if (entity == null)
            {
                return Json(new { m = 0, e = "订单不存在" });
            }
            switch (entity.Status)
            {
                case LeaseOrderStatus.RefundFailed: break;
                case LeaseOrderStatus.Refunding:
                    return Json(new { m = 0, e = "退款中，无法重复申请" });
                default:
                    return Json(new { m = 0, e = "该笔订单无法退款" });
            }

            //存在支付信息
            if (!string.IsNullOrEmpty(entity.PayOrderID))
            {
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
                    OperatorName = Identity.CMSUser.Updator,
                    OperatorUserId = Identity.CMSUser.UpdatorID,
                    OrderNo = entity.PayOrderID,
                    RefundDes = "退款失败，",
                    RefundNo = newRefundOrderID
                });
                entity.Log("猫管家", $"重新退款，订单状态变更为:退款中，旧退款单号：{oldRefundOrderID}", Identity.CMSUser.UpdatorID, Identity.CMSUser.Updator);
                if (refundRes.Code == 1)
                {
                    await LeaseBusiness.OrderRefund(entity);
                    return Json(new { m = 1 });
                }
                else
                {
                    entity.Status = LeaseOrderStatus.RefundFailed;
                    entity.Log("猫管家", $"重新退款失败，订单状态变更为:退款失败，{refundRes.Code}:{refundRes.Message}", Identity.CMSUser.UpdatorID, Identity.CMSUser.Updator);
                    await LeaseBusiness.OrderRefundFaild(entity);
                    return Json(new { m = 0, e = refundRes.Message });
                }
                //退款回调需单独处理归还时的退款，默认为取消订单的退款
            }
            else
            {
                return Json(new { m = 0, e = "无支付信息" });
            }
        }
        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> LeaseConfig(long mallId)
        {
            var model = await LeaseBusiness.GetConfigAsync(mallId);
            if (model == null)
            {
                return Json(new { m = 0, e = "未配置物品租借" });
            }
            return Json(new { m = 1, d = model });
        }
        #endregion
        #region  2.0 改版
        /// <summary>
        /// 获取租借地点
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> GetStockAddresses(long mallId)
        {
            var model = await LeaseBusiness.GetStockAddresses(mallId);
            if (model == null || model.AddressList == null)
            {
                return Json(new { m = 0, e = "未配置租借地点" });
            }
            return Json(new { m = 1, d = new { StockAddress = model, IsSameAddress = model.IsSameAddress } });
        }

        public async Task<ActionResult> GetStockCount(long mallId, long id)
        {
            var model = await LeaseBusiness.GetStockCount(mallId, id);
            if (model == null)
            {
                return Json(new { m = 0, e = "无库存地点" });
            }
            return Json(new { m = 1, d = model });
        }

        #endregion
    }
}