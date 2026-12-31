using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.PayCenter.Enum.Std;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class PromotionRefundOrderRepo : MallSPBaseRepository_Mongo<PromotionRefundOrder, long>
    {
        /// <summary>
        /// 增加退单日志
        /// </summary>
        /// <param name="promotion">活动</param>
        /// <param name="order">订单</param>
        /// <returns></returns>
        public async Task InsertRefundOrder(Promotion promotion, PromotionOrder order)
        {
            PromotionRefundOrder refundOrder = new PromotionRefundOrder();
            refundOrder.MallID = promotion.MallID;
            refundOrder.OrderID = order.ID;
            refundOrder.RefundOrderNo = Mc.Util.GUDIHelper.GetBy32();
            refundOrder.PromotionID = promotion.ID;
            refundOrder.PromotionName = promotion.Name;
            refundOrder.SessionID = order.SessionID;
            refundOrder.UserID = order.UserID;
            refundOrder.UserName = order.UserName;
            refundOrder.Mobile = order.Mobile;
            refundOrder.Bonus = order.Bonus;
            refundOrder.Amount = order.Amount;
            refundOrder.PayType = order.PayType;
            refundOrder.RefundOrderStatus = PromotionRefundOrderStatus.Refunding;
            if (order.PayType == PromotionPayType.AllBonus || order.PayType == PromotionPayType.Mixed)
            {
                refundOrder.BonusStatus = PromotionBonusStatus.None;
            }
            if (order.PayType == PromotionPayType.AllMoney || order.PayType == PromotionPayType.Mixed)
            {
                refundOrder.RefundStatus = PromotionPayState.Refunding;
            }
            await InsertAsync(refundOrder);

        }


        public async Task<List<PromotionRefundOrder>> GetList(long? mallID, DateTime? startTime, DateTime? endTime, string refundOrderNo = "", string mobile = "",
         PayChannel? promotionPayChanel = null, PromotionRefundOrderStatus? promotionRefundOrderStatus = null, PromotionSignStatus? promotionSignStatus = null, long? promotionID = null, string promotionName = "",
         string orderNo = "",string selType="", string jsFunc = "", int pageIndex = 1, int pageSize = 10, int organizer = 0, string organizerName = "")
        {
            var filter = GetFilter(mallID, startTime, endTime, refundOrderNo, mobile, promotionPayChanel, promotionRefundOrderStatus, promotionSignStatus, promotionID, promotionName,orderNo:orderNo,selType:selType,organizer:organizer,organizerName:organizerName);
            var list = await GetListAsync(filter: filter, sort: Sort.Descending(x => x.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);

            return list;
        }

        
        public async Task<long> GetCount(long? mallID, DateTime? startTime, DateTime? endTime, string refundOrderNo = "", string mobile = "",
         PayChannel? promotionPayChanel = null, PromotionRefundOrderStatus? promotionRefundOrderStatus = null, PromotionSignStatus? promotionSignStatus = null, 
         long? promotionID = null, string promotionName = "", string orderNo = "", string selType="", int organizer = 0, string organizerName = "")

        {
            var filter = GetFilter(mallID, startTime, endTime, refundOrderNo, mobile, promotionPayChanel, promotionRefundOrderStatus, promotionSignStatus, promotionID, promotionName,orderNo:orderNo,selType: selType, organizer: organizer, organizerName: organizerName);
            long count = await CountAsync(filter);

            return count;
        }


       
        public FilterDefinition<PromotionRefundOrder> GetFilter(long? mallID, DateTime? startTime, DateTime? endTime, string refundOrderNo = "", string mobile = "",
         PayChannel? promotionPayChanel = null, PromotionRefundOrderStatus? promotionRefundOrderStatus = null, PromotionSignStatus? promotionSignStatus = null, 
         long? promotionID =null , string promotionName = "",string orderNo="",string selType="", int organizer = 0, string organizerName = "")

        {
            List<FilterDefinition<PromotionRefundOrder>> filterList = new List<FilterDefinition<PromotionRefundOrder>>();

            filterList.Add(Filter.Where(x => x.IsRefundStock != true));

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.MallID==mallID.Value));
            }
            if (promotionID.HasValue)
            {
                filterList.Add(Filter.Where(x => x.PromotionID == promotionID.Value));
            }
            if (!string.IsNullOrEmpty(refundOrderNo))
            {
                filterList.Add(Filter.Where(x => x.RefundOrderNo == refundOrderNo));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                filterList.Add(Filter.Where(x => x.OrderNo == orderNo));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= endTime.Value.AddDays(1)));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile == mobile));
            }
            if (promotionRefundOrderStatus.HasValue)
            {
                filterList.Add(Filter.Where(x => x.RefundOrderStatus == promotionRefundOrderStatus.Value));
            }
            if (!string.IsNullOrEmpty(promotionName))
            {
                filterList.Add(Filter.Where(x => x.PromotionName == promotionName));
            }
            if (promotionRefundOrderStatus.HasValue && promotionRefundOrderStatus.Value== PromotionRefundOrderStatus.RefundFaile)
            {
                if (selType == "1")
                {
                    //查金额退还失败
                    filterList.Add(Filter.Where(x => x.RefundStatus == PromotionPayState.RefundFaile));
                }
                else if (selType == "2")
                {
                    //查积分退还失败
                    filterList.Add(Filter.Where(x => x.BonusStatus == PromotionBonusStatus.ReturnFaile));
                }
            }
            if (organizer > 0)
            {
                if (organizer == 1)
                {
                    // 商场
                    filterList.Add(Filter.Ne(x => x.IsMerchantCreation, true));
                }
                else if (organizer == 2)
                {
                    //商户
                    filterList.Add(Filter.Eq(x => x.IsMerchantCreation, true));
                }
            }
            if (!string.IsNullOrEmpty(organizerName))
            {
                filterList.Add(Filter.Where(x => x.ShopName.Contains(organizerName) || x.MallName.Contains(organizerName)));
            }

            return Filter.And(filterList);
        }


        public async Task<PromotionRefundOrder> GetByOrderID(long mallID, long orderID)
        {
            var filter = Filter.Eq(nameof(PromotionRefundOrder.MallID), mallID) & Filter.Eq(nameof(PromotionRefundOrder.OrderID), orderID);
            return await base.GetAsync(filter: filter, sort: Sort.Descending(nameof(PromotionRefundOrder.ID)));
        }

        public async Task ModifyRefundOrderBonusOrAmountStatus(long refundOrderId, int type)
        {
            var filter = Filter.Eq(nameof(PromotionRefundOrder.ID), refundOrderId);
            if (type == 1)
            {
                var update = Update.Set(nameof(PromotionRefundOrder.RefundStatus), PromotionPayState.Refunding);
                await base.FindOneAndUpdateAsync(filter: filter, update: update);
            }
            else
            {
                //type==2
                var update = Update.Set(nameof(PromotionRefundOrder.BonusStatus), PromotionBonusStatus.Returning);
                await base.FindOneAndUpdateAsync(filter: filter, update: update);
            }
        }

        #region 审核不通过 -- 待审核改为退款审核驳回
        /// <summary>
        /// 审核不通过 -- 待审核改为退款审核驳回
        /// </summary>
        /// <param name="refundId">退单ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<PromotionRefundOrder> ModifyAuditStatus(long refundId,long mallID,string reason)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, refundId),
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.RefundOrderStatus, PromotionRefundOrderStatus.RefundAudit)
                );
            var update = Update.Set(x => x.RefundOrderStatus, PromotionRefundOrderStatus.RefundAuditReject)
                               .Set(x => x.Desc, reason);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 审核通过 -- 待审核改为待退款
        /// <summary>
        /// 审核通过 -- 待审核改为待退款
        /// </summary>
        /// <param name="refundId">退单ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<PromotionRefundOrder> AuditSuccess(long refundId, long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, refundId),
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.RefundOrderStatus, PromotionRefundOrderStatus.RefundAudit)
                );
            var update = Update.Set(x => x.RefundOrderStatus, PromotionRefundOrderStatus.RefundAuditing)
                               .Set(x => x.RefundAuditPassTime,DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 把可以重试改为不可以重试
        public async Task UpdateIsRepeat(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.IsRepeat, true)
                );
            var update = Update.Set(x => x.IsRepeat,false);
            await UpdateOneAsync(filter: filter, update: update);
        }
        #endregion
    }
}
