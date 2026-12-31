using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.MP.Order;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Repository.OtherSys;
using Mc.MemberPro.MP.Service;
using Mc.MemberPro.MP.WebSite.Core;
using Mc.MemberPro.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.WebSite.Controllers
{
    /// <summary>
    /// 付费会员订单
    /// </summary>
    public class MemberPlusOrderController : BaseController
    {
        #region 初始化
        private readonly OrderRepo orderRepo;
        private readonly OrderFlowLogRepo orderFlowLogRepo;
        private readonly CardLevelRepo cardLevelRepo;

        private readonly ConfigService configService;

        private readonly OrderService orderService;

        private readonly OrderExportService orderExportService;

        public MemberPlusOrderController(OrderRepo orderRepo, OrderFlowLogRepo orderFlowLogRepo, CardLevelRepo cardLevelRepo
            , ConfigService configService, OrderService orderService, OrderExportService orderExportService)
        {
            this.orderRepo = orderRepo;
            this.orderFlowLogRepo = orderFlowLogRepo;
            this.cardLevelRepo = cardLevelRepo;
            this.configService = configService;
            this.orderService = orderService;
            this.orderExportService = orderExportService;
        }
        #endregion

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusOrderList)]
        public async Task<ActionResult> List()
        {
            ViewBag.IsRefundAudit = await configService.IsRefundAudit(MallID);
            return View();
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusOrderList)]
        public async Task<ActionResult> ListView(long mallID, string cardNo, string mobile, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime
            , DateTime? startCreateTime, DateTime? endCreateTime, OrderStatus? orderStatus, BuyTheWayType? buyTheWayType, MemberPlusOperateType? memberPlusOperateType
            , RefundState refundState, AuditState auditState, int? status, string sf, string sd, string jsFunc, string orderNo, long skuID, long cardLevelID, int pageIndex = 1, int pageSize = 10)
        {
            ResponseModel<OrderPageModel> response = await orderService.GetList(mallID, base.CurrentUser, cardNo, mobile, userID, keyword, startExpireTime, endExpireTime, startCreateTime, endCreateTime, orderStatus, buyTheWayType, memberPlusOperateType, refundState, auditState, status, sf, sd, orderNo, skuID, cardLevelID, pageIndex, pageSize);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)response.Data.TotalCount, jsFunc + "({0})");
            ViewBag.list = response.Data.OrderList;
            ViewBag.IsRefundAudit = await configService.IsRefundAudit(mallID);

            return View();
        }

        /// <summary>
        /// 订单列表导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardNo"></param>
        /// <param name="keyword"></param>
        /// <param name="startExpireTime"></param>
        /// <param name="endExpireTime"></param>
        /// <param name="startCreateTime"></param>
        /// <param name="endCreateTime"></param>
        /// <param name="orderStatus"></param>
        /// <param name="buyTheWayType"></param>
        /// <param name="status"></param>
        /// <param name="sf"></param>
        /// <param name="sd"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MemberPlusOrderList)]
        public async Task<JsonResult> Export(long mallID, string cardNo, string mobile, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime
            , DateTime? startCreateTime, DateTime? endCreateTime, OrderStatus? orderStatus, BuyTheWayType? buyTheWayType, MemberPlusOperateType? memberPlusOperateType
            , RefundState refundState, AuditState auditState, int? status, string sf, string sd, string orderNo, long skuID, long cardLevelID)
        {
            var response = await orderExportService.OrderExport(mallID, base.CurrentUser, cardNo, mobile, userID, keyword, startExpireTime, endExpireTime, startCreateTime
                , endCreateTime, orderStatus, buyTheWayType, memberPlusOperateType, refundState, auditState, status, sf, sd, orderNo, skuID, cardLevelID, WebConfig.Export_MaxCount);
            return Json(response);
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusList)]
        public async Task<ActionResult> SomeOneListView(long mallID, long userID)
        {
            var list = await orderRepo.GetPaydAndInvalidListByUserID(mallID, userID);

            var cardLevelIDs = list.Select(A => A.CardLevelID).Distinct().ToList();
            var cardLevels = await cardLevelRepo.GetListAsync(A => cardLevelIDs.Contains(A.ID) && A.MallID == mallID);

            ViewBag.cardLevels = cardLevels;
            ViewBag.list = list;
            return View();
        }

        public async Task<ActionResult> LogView(long mallID, long orderID)
        {
            var order = await orderRepo.GetByID(orderID, mallID);

            var list = await orderFlowLogRepo.GetListAsync(t => t.MallID == mallID && (t.OrderID == order.ID || t.OrderNo == order.OrderNo));
            ViewBag.list = list;
            return View();
        }
    }
}