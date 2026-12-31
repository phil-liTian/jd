using Mc.CouponCenter.Enum;
using Mc.Tuan.Config;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using Mc.Tuan.MP.Business;
using Mc.Tuan.MP.WebSite.Filter;
using Mc.Tuan.MP.WebSite.Models;
using Mc.Tuan.MP.WebSite.Models.Params.TuanAI;
using Mc.Tuan.MP.WebSite.Util;
using Mc.Tuan.TaskLib;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using static ICSharpCode.SharpZipLib.Zip.ExtendedUnixData;

namespace Mc.Tuan.MP.WebSite.Controllers
{
    /// <summary>
    /// 订单
    /// </summary>
    public class OrderController : BaseController
    {
        static TaskCenter _taskCenter=new TaskCenter();

        private readonly IHttpContextAccessor httpContextAccessor;
        public OrderController(IHttpContextAccessor _httpContextAccessor)
        {
            this.httpContextAccessor = _httpContextAccessor;
        }

        #region 订单
        /// <summary>
        /// 订单列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.order_List)]
        public async Task<ActionResult> OrderList(string orderId="", string activityId = "",string gId="",string oTime="")
        {
            ViewBag.ActivityId = activityId;
            ViewBag.GroupOrderId = gId;
            ViewBag.OrderId = orderId;
            ViewBag.TuanList=await TuanBusiness.GetTuanByMallId(MallID);

            if (!string.IsNullOrEmpty(gId)&&!string.IsNullOrEmpty(oTime))
            {
                DateTime startTime = DateTime.Now;
                if (DateTime.TryParse(oTime, out startTime))
                {
                    ViewBag.CreateTimeStart = oTime;
                } 
            }           
            return View();
        }

        /// <summary>
        /// 订单列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.order_List)]
        public async Task<ActionResult> OrderListView(string beginCreateTime, string endCreateTime, string beginPayTime, string endPayTime, string id, string tuanId, string orderStatus, string payType, string keyword, string orderName, string tuanType, string sf, string sd, string jsFunc, string groupStatus, string scoreStatus, string activityId,string gId,string userId, string sendCouponStatus, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                var tuple = await OrderBusiness.GetList(MallID, beginCreateTime, endCreateTime, beginPayTime, endPayTime, id, tuanId, orderStatus, payType, keyword, orderName, tuanType, pageIndex, pageSize,groupStatus,scoreStatus,activityId, gId,userId,sendCouponStatus);
                //Order order = new Order();
                //order.ID = "a10000001";
                //order.MallId = 10008;
                //order.CreateTime = DateTime.Parse("2016-09-01 15:00:00");
                //order.PayTime = DateTime.Parse("2016-09-01 16:00:00");
                //order.TuanId = 10;
                //order.TuanName = "abc";
                //order.TotalPrice = 99;
                //order.UserName = "mc_zh";
                //order.UserMobile = "15901996270";
                //order.BuyCount = 1;
                //order.PayChannel = Mall.Enum.PayType.AliPay;
                //order.OrderStatus = Enum.OrderStatus.Payed;
                //List<Order> orderList = new List<Order>();
                //orderList.Add(order);
                var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
                ViewBag.OrderList = tuple.Item1;
                ViewBag.pager = pager;


                var desensitizationModel = IsHasOperatePermission();
                ViewBag.DesensitizationModelView = desensitizationModel;

            }
            catch (Exception ex)
            {
            }
            return View();
        }
        /// <summary>
        /// 团购订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [CheckPermission(TuanPermissionList.order_List)]
        public async Task<JsonResult> GetOrderListByAI([FromBody] GetOrderListByAIRequest request)
        {
            var tuple = await OrderBusiness.GetList(request.MallID, request.BeginCreateTime, request.EndCreateTime, request.BeginPayTime, request.EndPayTime, request.Id, request.TuanId, request.OrderStatus, request.PayType, request.UserMobile, "", request.TuanType, request.PageIndex, request.PageSize, request.GroupStatus, request.ScoreStatus, "","", request.UserId, request.SendCouponStatus);

            return Json(new { Code = 1, data = tuple.Item1 });
        }


        /// <summary>
        /// 订单导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.order_List)]
        public async Task<JsonResult> OrderExport(OrderQueryModel model)
        {
            try
            {
                var task = new ExportTask
                {
                    Creator = Identity.CMSUser.NickName,
                    ExportType = ExportEnum.Order,
                    Status = TaskState.Watting,
                    QueryModel = JsonConvert.SerializeObject(model),
                    CreateTime = DateTime.Now,
                    NextExeTime = DateTime.Now,
                    MallId = model.MallId,
                    CreatorId = Identity.CMSUser.ID
                };
                await OrderBusiness.SaveTask(task);
                return Json(new {Code = 1,Message="ok"});
                //var tuple = await OrderBusiness.GetList(model.MallId, model.BeginCreateTime, model.EndCreateTime, model.BeginPayTime, model.EndPayTime, model.Id,
                //    model.TuanId, model.OrderStatus, model.PayType, model.Keyword, model.OrderName, model.TuanType, 1, 50000);
                //if (tuple.Item1.Count() > 0)
                //{
                //    var title = "团购订单列表";

                //    //导出Excel文件
                //    string fileName = string.Format("{0}({1}).xls", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                //    //ExcelUtil.ExportCsv(DownExcelBLL.GetOrderDataTable(tuple.Item1), fileName);
                //   NpoiHelper.RenderToBrowser(DownExcelBLL.GetOrderDataTable(tuple.Item1), System.Web.HttpContext.Current, fileName);
                //}
                //else
                //{
                //    Response.Write("<script>alert('没有可以导出的数据')</script>");
                //    Response.End();
                //}
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, ex.Message});
            }
        }

        /// <summary>
        /// 订单导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.order_List)]
        public async Task<JsonResult> OrderItemExport(OrderQueryModel model)
        {
            try
            {
                var task = new ExportTask
                {
                    Creator = Identity.CMSUser.NickName,
                    ExportType = ExportEnum.OrderItem,
                    Status = TaskState.Watting,
                    QueryModel = JsonConvert.SerializeObject(model),
                    CreateTime = DateTime.Now,
                    NextExeTime = DateTime.Now,
                    MallId = model.MallId,
                    CreatorId = Identity.CMSUser.ID
                };
                await OrderBusiness.SaveTask(task);
                return Json(new {Code = 1,Message="ok"});
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, ex.Message});
            }
        }
        #endregion

        #region 退款订单
        /// <summary>
        /// 退款订单列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.refundOrder_List)]
        public async Task<ActionResult> RefundOrderList(string orderId = "",long mallID = 0)
        {
            ViewBag.OrderId = orderId;
            if (mallID == 0)
            {
                ViewBag.TuanList = await TuanBusiness.GetTuanByMallId(MallID);
            }
            else
            {
                ViewBag.TuanList = await TuanBusiness.GetTuanByMallId(mallID);
            }
            return View();
        }

        /// <summary>
        /// 退款订单列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.refundOrder_List)]
        public async Task<ActionResult> RefundOrderListView(string beginCreateTime, string endCreateTime, string beginRefundTime, string endRefundTime, string id, string tuanId, string orderRefundStatus, string payType, string keyword, string orderName, string tuanType, string orderId, string sf, string sd, string jsFunc, string scoreRefundStatus,int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                var tuple = await OrderBusiness.GetRefundOrderList(Identity.MallID, beginCreateTime, endCreateTime, beginRefundTime, endRefundTime, id, tuanId, orderRefundStatus, payType, keyword, orderName, tuanType, orderId, pageIndex, pageSize,scoreRefundStatus);
                //RefundOrder order = new RefundOrder();
                //order.ID = "a10000001";
                //order.MallId = 10008;
                //order.CreateTime = DateTime.Parse("2016-09-01 15:00:00");
                //order.RefundTime = DateTime.Parse("2016-09-01 16:00:00");
                //order.TuanId = 10;
                ////order.TuanName = "abc";
                ////order.TotalPrice = 99;
                //order.UserName = "mc_zh";
                //order.UserMobile = "15901996270";
                //order.RefundReason = "啊啊啊啊啊啊啊 啊啊啊 啊啊啊啊啊啊 啊啊啊啊啊啊啊 啊啊啊啊啊 啊啊啊啊";
                //order.PayChannel = Mall.Enum.PayType.AliPay;
                //order.RefundStatus = Enum.OrderRefundStatus.WaitRefund;
                //List<RefundOrder> orderList = new List<RefundOrder>();
                //orderList.Add(order);
                var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
                ViewBag.RefundOrderList = tuple.Item1;
                ViewBag.pager = pager;

                var desensitizationModel = IsHasOperatePermission();
                ViewBag.DesensitizationModelView = desensitizationModel;
            }
            catch (Exception ex)
            {
            }
            return View();
        }

        /// <summary>
        /// 退款订单商品列表视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.refundOrder_List)]
        public async Task<ActionResult> RefundOrderItemListView(string orderId)
        {
            var orderItemList = await OrderBusiness.GetRefundOrderItemList(orderId);
            ViewBag.RefundOrderItemList = orderItemList;
            return View();
        }

        /// <summary>
        /// 修改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.refundOrder_Edit, "json")]
        public async Task<ActionResult> DoRefundAudit(string id, OrderRefundStatus status,long mallId)
        {
            var flag = false;

            try
            {
                if (!IsCanOperate(mallId))
                {
                    return Json(new { success = false, err = "用户没有操作商场的权限" });
                }
                var mallHasOrder = await OrderBusiness.DeclareMallHasRefundOrder(id:id,mallId:mallId);
                if(!mallHasOrder)
                {
                    return Json(new { success = false, err = "商场与数据不匹配" });
                }
                flag = await OrderBusiness.DoRefundAudit(id, status, Identity.CMSUser.ID, Identity.CMSUser.Name);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        /// <summary>
        /// 批量审核通过
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(TuanPermissionList.refundOrder_Edit, "json")]
        public async Task<JsonResult> BatchRefundAudit(string[] ids)
        {
            try
            {
                if (ids == null || !ids.Any())
                    return Json(new { m = -1, e = "请传入需要批量退款的单号" });
                var result = await OrderBusiness.BatchRefund(ids, Identity.CMSUser.ID, Identity.CMSUser.Name);
                var sb = new StringBuilder();
                foreach (var r in result)
                {
                    sb.Append($"<p>{r.Key}:{r.Value}</p>");
                }
                return Json(new { Code = 1, Data = sb.ToString() });
            }
            catch (Exception ex)
            {
                return Json(new { Code = -500, Message = ex.Message });
            }
        }

        /// <summary>
        /// 退款订单导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.refundOrder_List, "json")]
        public async Task<JsonResult> RefundOrderExport(RefundOrderQueryModel model)
        {
            try
            {
                var task = new ExportTask
                {
                    Creator = Identity.CMSUser.NickName,
                    ExportType = ExportEnum.RefundOrder,
                    Status = TaskState.Watting,
                    QueryModel = JsonConvert.SerializeObject(model),
                    CreateTime = DateTime.Now,
                    NextExeTime = DateTime.Now,
                    MallId = model.MallId,
                    CreatorId = Identity.CMSUser.ID
                };
                await OrderBusiness.SaveTask(task);
                return Json(new { Code = 1, Message="ok" });
                ////todo save task
                //var tuple = await OrderBusiness.GetRefundOrderList(model.MallId, model.BeginCreateTime, model.EndCreateTime, 
                //    model.BeginRefundTime, model.EndRefundTime, model.Id, model.TuanId, model.OrderRefundStatus, model.PayType, model.Keyword,
                //    model.OrderName, model.TuanType, model.OrderId, 1, 50000);
                //if (tuple.Item1.Count() > 0)
                //{
                //    var title = "团购退款订单列表";

                //    //导出Excel文件
                //    string fileName = string.Format("{0}({1}).xls", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                //    //ExcelUtil.ExportCsv(DownExcelBLL.GetRefundOrderDataTable(tuple.Item1), fileName);
                //    NpoiHelper.RenderToBrowser(DownExcelBLL.GetRefundOrderDataTable(tuple.Item1), System.Web.HttpContext.Current, fileName);
                //}
                //else
                //{
                //    Response.Write("<script>alert('没有可以导出的数据')</script>");
                //    Response.End();
                //}
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, ex.Message });
            }
        }
        #endregion



        #region   券业务


        /// <summary>
        /// 订单商品列表视图
        /// </summary>
        /// <returns></returns>
        //[CheckPermission(TuanPermissionList.category_List)]
        public async Task<ActionResult> CouponsView(string orderId, string orderItemId, string refundOrderId)
        {
            try
            {

                

                var orderItemList = await OrderBusiness.GetOrderItemList(orderId);
                if (string.IsNullOrEmpty(orderItemId))
                {
                    orderItemId = orderItemList.OrderBy(x => x.ID).First().ID;
                }

                var order = await OrderBusiness.GetOrder(orderId);

                //是否可以重试发券
                ViewBag.IsCanReDelivery = orderItemList.Any(p => p.OrderStatus == OrderStatus.DeliveryFailed) && order!=null && string.IsNullOrEmpty(order.SystemRefundOrderId) && (order.SendCouponStatus == SendCouponStatus.Fail || order.SendCouponStatus == SendCouponStatus.Partial);

                var orderItem = orderItemList.FirstOrDefault(o => o.ID == orderItemId);
                var coupons = await OrderBusiness.GetCoupons(orderId, orderItem, refundOrderId);
                ViewBag.OrderItemList = orderItemList.OrderBy(x => x.ID, new StringNumberComparer()).ToList();
                ViewBag.Coupons = coupons;
                ViewBag.CurrentOrderItemID = orderItemId;
                ViewBag.OrderAmount = orderItemList.FirstOrDefault(o => o.ID == orderItemId)?.ItemCash;
                if (orderItem == null)
                    ViewBag.RefundAble = false;
                else
                {
                    ViewBag.RefundAble = orderItem.CanRefund && orderItem.RefundStatus == OrderRefundStatus.None
                        && coupons.Count > 0 && coupons.All(c => c.Extended.CouponState == UseCouponState.Expire);
                    var status = "";
                    if (!ViewBag.RefundAble && coupons.Any())
                    {
                        if (orderItem.RefundStatus != OrderRefundStatus.None)
                        {
                            status = orderItem.RefundStatus.Description();
                        }
                        else if (!orderItem.CanRefund)
                            status = "不可退款";
                    }
                    //if (!ViewBag.RefundAble && coupons.Any() && orderItem.RefundStatus != OrderRefundStatus.None)
                    //    ViewBag.ReundStatus = orderItem.RefundStatus.Description();
                    ViewBag.ReundStatus = status;
                }

                ViewBag.groupCouponTxt = "";
                if (coupons.Count <= 0)
                {
                    if (order != null && order.TuanType == TuanType.Group)
                    {
                        if (order.GroupStatus == GroupStatus.SpellFailed)
                        {
                            ViewBag.groupCouponTxt = "拼单失败";
                        }
                        else if (order.GroupStatus == GroupStatus.Spelling)
                        {
                            ViewBag.groupCouponTxt = "拼单中,未发券";
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return View();
        }

        /// <summary>
        /// 重试发券
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderItemId"></param>
        /// <param name="refundReason"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.order_List)]
        [HttpPost]
        public async Task<JsonResult> ReDeliveryCoupon(string orderId, long mallId)
        {
            try
            {
                var result = await OrderBusiness.DoReDeliveryCouponAsync(orderId,mallId);
                if (result)
                    return Json(new { Code = 1, Message = "重试发券成功，请稍后查看发券结果。" });
                return Json(new { Code = -1, Message = "重试发券失败。" });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, ex.Message });
            }
        }

        #endregion




        [CheckPermission(TuanPermissionList.order_List, "json")]
        [HttpPost]
        public async Task<JsonResult> Refund(string orderId, string orderItemId, string refundReason, long mallId)
        {
            try
            {
                var result = await OrderBusiness.ApplyRefundOrderItemAsync(mallId, Identity.CMSUser.ID, orderId, orderItemId, refundReason, Identity.CMSUser.NickName);
                if (string.IsNullOrEmpty(result))
                    return Json(new { Code = 1, Message = "ok" });
                return Json(new { Code = -1, Message = result });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, ex.Message });
            }
        }
        /// <summary>
        /// 重试退积分
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.order_List, "json")]
        [HttpPost]
        public async Task<JsonResult> ReTryReturnScore(string Id)
        {
            var flag = false;
            try
            {
                flag = await OrderBusiness.ReTryReturnScore(Id);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        /// <summary>
        /// 标记退款成功
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.order_List, "json")]
        [HttpPost]
        public async Task<JsonResult> doSignReturnResult(string Id)
        {
            var flag = false;
            try
            {
                flag = await OrderBusiness.SignReturnResult(Id);
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        #region 导出任务
        [CheckPermission(TuanPermissionList.order_List)]
        public ActionResult TaskList(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="searchModel">查询实体</param>
        /// <param name="jsFunc">方法名</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.order_List)]
        public async Task<ActionResult> TaskListView(SearchExportTaskModel searchModel, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!IsCanOperate(searchModel.MallID))
            {
                ViewBag.list = new List<ExportTask>();
                ViewBag.pager = new Pager().GetJumperForAjax(1, pageSize, 0, jsFunc + "({0})");
                return View();
            }
            var turpItem = await OrderBusiness.GetExportList( searchModel.MallID,  Identity.CMSUser.ID,  searchModel.Type,  searchModel.Status,  searchModel.StartExportTime,  searchModel.EndExportTime,  pageIndex ,  pageSize);
            ViewBag.list = turpItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, turpItem.Item2, jsFunc + "({0})");

            
            return View();
        }


        [HttpGet]
        public async Task OssDownload(string url,long mallID)
        {
            if (!IsCanOperate(mallID))
            {
                //return Json(new { success = false, err = "用户没有操作商场的权限" });
                RedirectErrorV2("用户没有操作商场的权限");
            }
            else
            {
                Mc.MultiMedia.OSS.Client.Core.PubUtil.AddHttpContextAccessor(httpContextAccessor);
                await Mc.MultiMedia.OSS.Client.Core.PubUtil.DownLoad(url);
            }
        }
        #endregion



        #region 拼团列表

        /// <summary>
        /// 订单列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.order_List)]
        public ActionResult GroupOrderList()
        {
            return View();
        }

        /// <summary>
        /// 拼单导出
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.order_List, "json")]
        public async Task<JsonResult> GroupOrderExport(GroupOrderQueryModel model)
        {
            try
            {
                var task = new ExportTask
                {
                    Creator = Identity.CMSUser.NickName,
                    ExportType = ExportEnum.GroupOrder,
                    Status = TaskState.Watting,
                    QueryModel = JsonConvert.SerializeObject(model),
                    CreateTime = DateTime.Now,
                    NextExeTime = DateTime.Now,
                    MallId = model.MallID,
                    CreatorId = Identity.CMSUser.ID
                };
                await OrderBusiness.SaveTask(task);
                return Json(new { Code = 1, Message = "ok" });

            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, ex.Message });
            }
        }


        #endregion

        #region 刷数据
        [HttpPost]
        [CheckPermission(TuanPermissionList.RefreshGoods)]
        public async Task<JsonResult> doRefresh(string id)
        {
            var startTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            await OrderBusiness.RefreshRefundOrder();

            var mess = $"时间{startTime}--{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}";

            return Json(new { mess = mess });
        }

        [HttpPost]
        [CheckPermission(TuanPermissionList.RefreshGoods)]
        public async Task<JsonResult> doRefreshInfo(string id)
        {
            var startTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            await OrderBusiness.RefreshOrderInfo();

            var mess = $"时间{startTime}--{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}";

            return Json(new { mess = mess });
        }
        #endregion
    }
}