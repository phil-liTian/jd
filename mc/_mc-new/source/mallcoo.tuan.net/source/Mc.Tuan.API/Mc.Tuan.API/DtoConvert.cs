using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.Tuan;
using System;

namespace Mc.Tuan.API
{
    public static class DtoConvert
    {
        public static OrderDto ConvertDto(this Order order)
        {
            if (order == null)
                return null;
            OrderDto dto = new OrderDto
            {
                CashPayStatus = order.CashPayStatus,
                Channel = order.PayChannel,
                Count = order.BuyCount,
                CreateTimestamp = order.CreateTimestamp,
                ExpireTimestamp = Tuan.Util.Common.ConvertDateTimeInt(order.ExpireTime),
                Id = order.ID,
                MarketPrice = order.MarketPrice,
                OrderStatus = order.OrderStatus,
                PayCash = order.PayCash,
                TotalPrice = order.TotalPrice,
                TuanBigImage = order.TuanBigImage,
                TuanBuyLimit = order.TuanBuyLimit,
                TuanId = order.TuanId,
                TuanName = order.TuanName,
                TuanPrice = order.TuanPrice,
                TuanSmallImage = order.TuanSmallImage,
                TuanType = order.TuanType,
                TuanVersion = order.TuanVersion,
                PayOrderCreated = order.PayOrderCreated,
                ServiceTimestamp = Tuan.Util.Common.ConvertDateTimeInt(DateTime.Now),
                GroupId=order.GroupId,
                GroupStatus=order.GroupStatus,
                ScorePrice=order.ScorePrice,
                UsedScore=order.UsedScore,
                GroupPrice=order.GroupPrice,
                SystemRefundOrderId = order.SystemRefundOrderId,
                ScoreStatus=order.ScoreStatus,
                IsGroupMaster= order.GroupMasterPrice>0?true:false,
                GroupMasterPrice=order.GroupMasterPrice,
                IsCompatFullScore = false,
                SendCouponStatus=order.SendCouponStatus
            };
            return dto;
        }

        public static OrderItemDto ConvertDto(this OrderItem orderItem)
        {
            if (orderItem == null)
                return null;
            OrderItemDto dto = new OrderItemDto();
            PopulateOrderItemDto(dto, orderItem);
            return dto;
        }

        public static RefundOrderDto ConvertDto(this RefundOrder refundOrder)
        {
            if (refundOrder == null)
                return null;
            RefundOrderDto dto = new RefundOrderDto
            {
                Cash = refundOrder.Cash,
                Score=refundOrder.Score,
                Id = refundOrder.ID,
                RefundReason = refundOrder.RefundReason,
                RefundStatus = refundOrder.RefundStatus,
                Channel = refundOrder.PayChannel,
                ManualRefundChannel = refundOrder.ManualRefundChannel,
                RefundFlow = refundOrder.RefundFlow,
            };
            if (refundOrder.ApplyTime != DateTime.MinValue)
                dto.ApplyTimestamp = Tuan.Util.Common.ConvertDateTimeInt(refundOrder.ApplyTime);
            if (refundOrder.AuditTime != DateTime.MinValue)
                dto.AuditTimestamp = Tuan.Util.Common.ConvertDateTimeInt(refundOrder.AuditTime);
            if (refundOrder.RefundTime != DateTime.MinValue)
                dto.RefundTimestamp = Tuan.Util.Common.ConvertDateTimeInt(refundOrder.RefundTime);
            if (refundOrder.UserCancelTime != DateTime.MinValue)
                dto.UserCancelTimestamp = Tuan.Util.Common.ConvertDateTimeInt(refundOrder.UserCancelTime);
            if (refundOrder.ManualRefundTime != DateTime.MinValue)
                dto.ManualRefundTimestamp = Tuan.Util.Common.ConvertDateTimeInt(refundOrder.ManualRefundTime);
            return dto;
        }

        public static OrderItemDetailDto ConvertToDetailDto(this OrderItem orderItem, Order order, OrderExtend orderExtend)
        {
            if (orderItem == null || order == null)
                return null;
            OrderItemDetailDto dto = new OrderItemDetailDto();
            PopulateOrderItemDto(dto, orderItem);
            dto.TuanBigImage = order.TuanBigImage;
            dto.TuanSmallImage = order.TuanSmallImage;
            dto.TuanName = order.TuanName;
            dto.TuanType = order.TuanType;
            dto.MarketPrice = order.MarketPrice;
            dto.TuanPrice = order.TuanPrice;
            dto.TuanId = order.TuanId;
            dto.TuanVersion = order.TuanVersion;
            dto.OrderItemCount = order.BuyCount;
            dto.OrderTotalPrice = order.TotalPrice;
            dto.GroupPrice = order.GroupPrice;
            dto.ScorePrice = order.ScorePrice;
            dto.UsedScore = order.UsedScore;
            dto.GroupId = order.GroupId;
            dto.GroupMasterPrice = order.GroupMasterPrice;
            if (orderExtend != null)
            {
                dto.MemberDiscountPrice = orderExtend?.MemberDiscountPrice ?? 0;
                dto.PaidMemberDiscountPrice = orderExtend?.PaidMemberDiscountPrice ?? 0;
            }
            return dto;
        }

        private static void PopulateOrderItemDto(OrderItemDto dto, OrderItem orderItem)
        {
            dto.CanRefund = orderItem.CanRefund;
            dto.Id = orderItem.ID;
            dto.OrderId = orderItem.OrderId;
            dto.OrderStatus = orderItem.OrderStatus;
            dto.RefundStatus = orderItem.RefundStatus;
            dto.RefundOrderId = orderItem.RefundOrderId;
        }



        public static OrderDetailDto ConvertOrderDetailDto(this Order order)
        {
            if (order == null)
                return null;
            OrderDetailDto dto = new OrderDetailDto
            {
                CashPayStatus = order.CashPayStatus,
                CreateTimestamp = order.CreateTimestamp,
                ID = order.ID,
                MarketPrice = order.MarketPrice,
                OrderStatus = order.OrderStatus,
                PayCash = order.PayCash,
                TotalPrice = order.TotalPrice,
                TuanBigImage = order.TuanBigImage,
                TuanBuyLimit = order.TuanBuyLimit,
                TuanId = order.TuanId,
                TuanName = order.TuanName,
                TuanPrice = order.TuanPrice,
                TuanSmallImage = order.TuanSmallImage,
                TuanType = order.TuanType,
                TuanVersion = order.TuanVersion,
                PayOrderCreated = order.PayOrderCreated,
                GroupId = order.GroupId,
                GroupStatus = order.GroupStatus,
                ScorePrice = order.ScorePrice,
                UsedScore = order.UsedScore,
                GroupPrice = order.GroupPrice,
                SystemRefundOrderId = order.SystemRefundOrderId,
                ScoreStatus = order.ScoreStatus,
                GroupMasterPrice = order.GroupMasterPrice,
                SendCouponStatus = order.SendCouponStatus
            };
            return dto;
        }
    }
}
