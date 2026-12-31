using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.MemberPro.Business;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.MP.Order;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Entity.Orders;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Repository.Orders;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Service
{
    /// <summary>
    /// 订单service
    /// </summary>
    public class OrderService
    {
        #region Init
        /// <summary>
        /// 订单仓储
        /// </summary>
        private readonly OrderRepo orderRep;

        /// <summary>
        /// 卡级仓储
        /// </summary>
        private readonly CardLevelRepo cardLevelRep;

        /// <summary>
        /// 退单表仓储
        /// </summary>
        private readonly OrderRefundRepository orderRefundRep;

        /// <summary>
        /// 兑换码明细表仓储
        /// </summary>
        private readonly RedeemCodeDetailRepo redeemCodeDetailRep;

        private readonly OrderRefundService orderRefundService;

        private readonly UserService userService;

        public OrderService(OrderRepo orderRepo, CardLevelRepo cardLevelRepo, OrderRefundRepository orderRefundRepository
            , RedeemCodeDetailRepo redeemCodeDetailRepo, OrderRefundService orderRefundService, UserService userService)
        {
            this.orderRep = orderRepo;
            this.cardLevelRep = cardLevelRepo;
            this.orderRefundRep = orderRefundRepository;
            this.redeemCodeDetailRep = redeemCodeDetailRepo;
            this.orderRefundService = orderRefundService;
            this.userService = userService;
        }
        #endregion

        #region 获取订单列表分页
        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardNo"></param>
        /// <param name="userID"></param>
        /// <param name="keyword"></param>
        /// <param name="startExpireTime"></param>
        /// <param name="endExpireTime"></param>
        /// <param name="startCreateTime"></param>
        /// <param name="endCreateTime"></param>
        /// <param name="orderStatus"></param>
        /// <param name="buyTheWayType"></param>
        /// <param name="memberPlusOperateType"></param>
        /// <param name="status"></param>
        /// <param name="refundState"></param>
        /// <param name="auditState"></param>
        /// <param name="sf"></param>
        /// <param name="sd"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ResponseModel<OrderPageModel>> GetList(long mallID, MPUserIdentity.ContractModel.CMSUserSModel cmsUser, string cardNo, string mobile, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime
            , DateTime? startCreateTime, DateTime? endCreateTime, OrderStatus? orderStatus, BuyTheWayType? buyTheWayType, MemberPlusOperateType? memberPlusOperateType
            , RefundState refundState, AuditState auditState, int? status, string sf, string sd, string orderNo, long skuID, long cardLevelID, int pageIndex, int pageSize)
        {
            ResponseModel<OrderPageModel> response = new ResponseModel<OrderPageModel>() { Data = new OrderPageModel() };

            bool closedOrderStatus = orderStatus.HasValue && (orderStatus.Value == OrderStatus.User_Close || orderStatus.Value == OrderStatus.System_Close);
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            long getUserID = await userService.GetUserIDByCardOrMobile(mallID, Convert.ToInt64(userID), mobile, cardNo);
            userID = getUserID == 0 ? "" : getUserID.ToString();
            var list = await orderRep.GetList(mallID, cardNo, mobile, userID, keyword, startExpireTime, endExpireTime, startCreateTime, endCreateTime, orderStatus, buyTheWayType, memberPlusOperateType, refundState, auditState, status, closedOrderStatus, sf, sd, orderNo, skuID, cardLevelID, pageIndex, pageSize);
            long count = await orderRep.GetCount(mallID, cardNo, mobile, userID, keyword, startExpireTime, endExpireTime, startCreateTime, endCreateTime, orderStatus, buyTheWayType, memberPlusOperateType, refundState, auditState, status, closedOrderStatus, orderNo, skuID, cardLevelID);

            //结果集处理
            response.Data.TotalCount = count;
            response.Data.OrderList = await HandleOrderList(mallID, list, cmsUser, DataPermissionType.Query, mobile, keyword);
            return response;
        }

        /// <summary>
        /// 结果集处理
        /// </summary>
        /// <param name="response"></param>
        /// <param name="list"></param>
        /// <param name="count"></param>
        public async Task<List<OrderModel>> HandleOrderList(long mallID, List<Order> list, MPUserIdentity.ContractModel.CMSUserSModel cmsUser, DataPermissionType dataPermissionType
            , string mobile, string keyword)
        {
            await userService.MemberPlusOrderUserInfo(mallID, list);

            List<OrderModel> orderModelList = new List<OrderModel>(list.Count);

            List<CardLevel> cardLevels = await cardLevelRep.GetByIDs(mallID, list.Select(x => x.CardLevelID).Distinct().ToList());
            List<OrderRefund> allRefundList = await orderRefundRep.GetPriceListByOrders(mallID, list.Select(x => x.ID));
            List<RedeemCodeDetail> codeDetailList = await redeemCodeDetailRep.GetListByIDs(mallID, list.Select(x => x.RedeemCodeDetailID));

            foreach (Order order in list)
            {
                OrderModel orderModel = ModelConverter.ConvertObject<Order, OrderModel>(order);
                orderModelList.Add(orderModel);

                //卡级名称
                CardLevel cardLevel = cardLevels.FirstOrDefault(x => x.ID == order.CardLevelID);
                if (cardLevel != null)
                {
                    orderModel.CardLevelName = cardLevel.CardLevelName;
                }

                //有效期描述
                orderModel.ValidDateDesc = MemberProConfigBusiness.GetInstance.GetValidDateDesc(order.IndateType, order.ValidDate, order.FixedDateBegin, order.FixedDateEnd);

                //是否能退款
                orderModel.CanRefund = orderRefundService.CanRefund(order);
                //是否能查看退款单
                orderModel.CanViewRefund = CanViewRefund(order);
                //退款金额
                OrderRefund refund = allRefundList.FirstOrDefault(x => x.OrderID == order.ID);
                if (refund != null)
                {
                    orderModel.RefundPrice = refund.RefundPrice;
                }

                //兑换码
                if (order.BuyTheWayType == BuyTheWayType.CDKey)
                {
                    RedeemCodeDetail codeDetail = codeDetailList.FirstOrDefault(x => x.ID == order.RedeemCodeDetailID);
                    orderModel.RedeemCode = codeDetail?.RedeemCode;
                }

                #region 敏感数据处理
                orderModel.Mobile = PrivacyDataBusiness.ReplaceMobile(cmsUser, orderModel.Mobile, dataPermissionType);
                orderModel.RealName = PrivacyDataBusiness.ReplaceName(cmsUser, orderModel.RealName, dataPermissionType);
                orderModel.IDNumber = PrivacyDataBusiness.ReplaceIdCardNumber(cmsUser, orderModel.IDNumber, dataPermissionType);
                #endregion
            }

            return orderModelList;
        }

        /// <summary>
        /// 是否能查看退款单
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private bool CanViewRefund(Order order)
        {
            if (order.AuditState == AuditState.Waiting || order.AuditState == AuditState.Pass)
            {
                return true;
            }

            return false;
        }
        #endregion
    }
}
