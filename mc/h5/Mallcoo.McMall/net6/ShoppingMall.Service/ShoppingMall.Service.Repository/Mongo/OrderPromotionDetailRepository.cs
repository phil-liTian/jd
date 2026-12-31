using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class OrderPromotionDetailRepository : ShoppingMallBaseRepository_Mongo<OrderPromotionDetail, long>
    {

        /// <summary>
        /// 判断某种优惠是否存在
        /// </summary>
        /// <param name="orderIds"></param>
        /// <param name="promotionType"></param>
        /// <returns></returns>
        public bool IsHaveProdmotion(long orderId,long orderDetailId, List<PromotionType> promotionTypes) {
            var filter = Filter.Eq(o => o.OrderID, orderId);
            filter = Filter.And(filter,Filter.ElemMatch(o => o.PromotionItems, t=> promotionTypes.Contains(t.Type)));
            filter = Filter.And(filter,Filter.Eq(o => o.OrderDetailId, orderDetailId));
            return this.Count(filter) > 0;
        }

        /// <summary>
        /// 获取订单明细使用优惠券情况
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderDetailId"></param>
        /// <param name="promotionTypes"></param>
        /// <returns></returns>
        public OrderPromotionDetail GetOrderDetailPromotion(long orderId, long orderDetailId, List<PromotionType> promotionTypes) {
            var filter = Filter.Eq(o => o.OrderID, orderId);
            filter = Filter.And(filter,Filter.ElemMatch(o => o.PromotionItems, t => promotionTypes.Contains(t.Type)));
            filter = Filter.And(filter, Filter.Eq(o => o.OrderDetailId, orderDetailId));
            filter = Filter.And(filter, Filter.Eq(o => o.Type, OrderPromotionDetailType.Order));
            return this.Get(filter);
        }

        /// <summary>
        /// 查找使用相同优惠券的记录
        /// </summary>
        /// <param name="orderIds"></param>
        /// <param name="orderDetailIds"></param>
        /// <param name="couponID"></param>
        /// <param name="vcode"></param>
        /// <param name="couponCode"></param>
        /// <returns></returns>
        public bool IsExistCouponPromotionByVCode(List<long> orderIds,List<long>orderDetailIds, long couponID,string couponCode, string vcode) {
            var filter = Filter.In(o => o.OrderID, orderIds);
            filter = Filter.And(filter,Filter.In(o => o.OrderDetailId, orderDetailIds));
            filter = Filter.And(filter, Filter.ElemMatch(o => o.PromotionItems, t => t.VCode == vcode && t.CouponID == couponID && t.CouponCode == couponCode));
            filter = Filter.And(filter, Filter.Eq(o => o.Type, OrderPromotionDetailType.Order));
            var count = this.Count(filter);
            return count>0;
        }
    }
}
