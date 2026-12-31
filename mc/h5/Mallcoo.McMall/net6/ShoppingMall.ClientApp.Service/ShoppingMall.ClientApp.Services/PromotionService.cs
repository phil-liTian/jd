using Mc.Park.DiscountService.ContractModel;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 优惠
    /// </summary>
    public class PromotionService
    {
        #region 券优惠查询
        /// <summary>
        /// 获取券优惠列表(可叠加)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderRecord">优惠记录字段</param>
        /// <param name="needPayAmount">订单金额</param>
        /// <param name="discountName">优惠名称</param>
        /// <param name="extend">扩展字段json</param>
        /// <returns></returns>
        public GetStandardRightsResponse GetFoldCouponList(long mallID, long uid, string orderRecord, double needPayAmount, string discountName, string extend)
        {
            var result = PromotionBusiness.Instance.GetCouponList(mallID, uid, orderRecord, needPayAmount, discountName, extend, true);
            result.Data.ShowType = 2;

            return result;
        }

        /// <summary>
        /// 获取券优惠列表(不可叠加)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderRecord">优惠记录字段</param>
        /// <param name="needPayAmount">订单金额</param>
        /// <param name="discountName">优惠名称</param>
        /// <param name="extend">扩展字段json</param>
        /// <returns></returns>
        public GetStandardRightsResponse GetNoFoldCouponList(long mallID, long uid, string orderRecord, double needPayAmount, string discountName, string extend)
        {
            var result = PromotionBusiness.Instance.GetCouponList(mallID, uid, orderRecord, needPayAmount, discountName, extend, false);
            result.Data.ShowType = 1;

            return result;
        }


        #endregion

        #region 券优惠核销
        /// <summary>
        /// 券优惠列表核销(可叠加)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="businessID">交易id</param>
        /// <param name="uid"></param>
        /// <param name="orderRecord">优惠记录字段</param>
        /// <param name="rightsID">券码（多个以逗号隔开）</param>
        /// <param name="extend">扩展字段json</param>
        /// <returns></returns>
        public DeductStandardRightsResponse DeduFoldCouponList(long mallID, string businessID, long uid, string orderRecord, string rightsID, string extend)
        {
            return PromotionBusiness.Instance.DeduCouponList(mallID, businessID, uid, orderRecord, rightsID, extend, true);
        }

        /// <summary>
        /// 券优惠列表核销(不可叠加)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="businessID">交易id</param>
        /// <param name="uid"></param>
        /// <param name="orderRecord">优惠记录字段</param>
        /// <param name="rightsID">券码（多个以逗号隔开）</param>
        /// <param name="extend">扩展字段json</param>
        /// <returns></returns>
        public DeductStandardRightsResponse DeduNoFoldCouponList(long mallID, string businessID, long uid, string orderRecord, string rightsID, string extend)
        {
            return PromotionBusiness.Instance.DeduCouponList(mallID, businessID, uid, orderRecord, rightsID, extend, false);
        }

        #endregion

        #region 券优惠回滚
        /// <summary>
        /// 券优惠列表回滚(可叠加)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="businessID">交易id</param>
        /// <param name="uid"></param>
        /// <param name="orderRecord">优惠记录字段</param>
        /// <returns></returns>
        public RollbackStandardRightsResponse RollbackFoldCouponList(long mallID, string rightsID, long uid, string orderRecord)
        {
            return PromotionBusiness.Instance.RollbackCouponList(mallID, rightsID, uid, orderRecord);
        }

        /// <summary>
        /// 券优惠列表回滚(不可叠加)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="businessID">交易id</param>
        /// <param name="uid"></param>
        /// <param name="orderRecord">优惠记录字段</param>
        /// <returns></returns>
        public RollbackStandardRightsResponse RollbackNoFoldCouponList(long mallID, string rightsID, long uid, string orderRecord)
        {
            return PromotionBusiness.Instance.RollbackCouponList(mallID, rightsID, uid, orderRecord);
        }

        #endregion

        #region 领券
        /// <summary>
        /// 用户领券
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="platform"></param>
        /// <param name="openID"></param>
        /// <returns></returns>
        public bool UserReceiveCoupon(long userId, long mallId, long id, int platform = 1, string openID = "")
        {
            return PromotionBusiness.Instance.UserReceiveCoupon(userId, mallId, id, platform, openID);
        }
        #endregion

        #region  获取领券列表
        /// <summary>
        /// 获取用户领券列表
        /// </summary>
        /// <param name="shopIds"></param>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public ServiceModel.ResponseModel<List<GetReceiveCouponResponse>> GetReceiveCouponList(List<long> shopIds, List<long> productIds, long mallID, long userId)
        {
            var result = new ServiceModel.ResponseModel<List<GetReceiveCouponResponse>>();
            result.Code = Code.CodeEnum.Success;
            try
            {
                result.Data = GetCouponList(shopIds, productIds, mallID, userId);
            }
            catch (Exception e)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;
        }

        /// <summary>
        /// 获取商品优惠券列表
        /// </summary>
        /// <param name="shopIds"></param>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private List<GetReceiveCouponResponse> GetCouponList(List<long> shopIds, List<long> productIds, long mallID, long userId)
        {
            return PromotionBusiness.Instance.GetReceiveCouponList(userId, mallID, shopIds, productIds);
        }

        /// <summary>
        /// 获取商品的满减信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        private List<MoneyOffInfo> GetMoneyOffList(long mallID, long shopId)
        {
            var list = MoneyOffBusiness.GetInstance.GetCurrent(mallID) ?? new List<MoneyOff>();
            List<MoneyOffInfo> strList = new List<MoneyOffInfo>();
            foreach (var item in list)
            {
                foreach (var it in item.MoneyOffDiscountList)
                {
                    if (it.JoinType == MoneyOffJoinType.AllShop || (it.JoinType == MoneyOffJoinType.PartShop && it.Items.Select(o => o.ShopId).Contains(shopId)))
                    {
                        strList.AddRange(it.DiscountRuleList.Select(o =>
                           new MoneyOffInfo
                           {
                               MoneyOff = o.DiscountType == Enum.DiscountType.DiscountAmount ? $"{(it.DiscountRuleType == Enum.DiscountRuleType.DiscountRate ? "每" : "")}满{(item.MoneyOffType == MoneyOffType.FullQuantity ? (int)o.SatisfyAmount : o.SatisfyAmount)}{(item.MoneyOffType == Enum.MoneyOffType.FullQuantity ? "件" : item.MoneyOffType == Enum.MoneyOffType.FullQuantity ? "元" : "")}减{o.Discount}元；" :
                            o.DiscountType == Enum.DiscountType.DiscountRate ? $"满{(item.MoneyOffType == MoneyOffType.FullQuantity ? (int)o.SatisfyAmount : o.SatisfyAmount)}{(item.MoneyOffType == Enum.MoneyOffType.FullQuantity ? "件" : item.MoneyOffType == Enum.MoneyOffType.FullQuantity ? "元" : "")}打{o.Discount * 10}折；" : "",
                               ShopIds = it.JoinType == MoneyOffJoinType.AllShop ? new List<long>() : it.Items.Select(x => x.ShopId).ToList()
                           }
                         ));

                    }
                    else if (it.JoinType == MoneyOffJoinType.ApplyProduct && it.Items.Select(o => o.ShopId).Contains(shopId))
                    {
                        strList.AddRange(it.DiscountRuleList.Select(o =>
                               new MoneyOffInfo
                               {
                                   MoneyOff = o.DiscountType == Enum.DiscountType.DiscountAmount ? $"{(it.DiscountRuleType == Enum.DiscountRuleType.DiscountRate ? "每" : "")}满{(item.MoneyOffType == MoneyOffType.FullQuantity ? (int)o.SatisfyAmount : o.SatisfyAmount)}{(item.MoneyOffType == Enum.MoneyOffType.FullQuantity ? "件" : item.MoneyOffType == Enum.MoneyOffType.FullQuantity ? "元" : "")}减{o.Discount}元；" :
                                o.DiscountType == Enum.DiscountType.DiscountRate ? $"满{(item.MoneyOffType == MoneyOffType.FullQuantity ? (int)o.SatisfyAmount : o.SatisfyAmount)}{(item.MoneyOffType == Enum.MoneyOffType.FullQuantity ? "件" : item.MoneyOffType == Enum.MoneyOffType.FullQuantity ? "元" : "")}打{o.Discount * 10}折；" : "",
                                   ShopIds = it.Items.Select(x => x.ShopId).ToList()
                               }
                             ));
                    }
                }
            }

            return strList.ToList();
        }

        /// <summary>
        /// 新领券接口 
        /// </summary>
        /// <param name="param"></param>
        /// <param name="mallID"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public GetPromotionResponse GetPrmotionList(ReceiveCouponRequest param, long mallID, long UID)
        {
            var data = new GetPromotionResponse();
            data.CouponList = GetCouponList(param.shopIds,param.productIds, mallID, UID);
            data.MoneyOffList = GetMoneyOffList(mallID, UID);
            return data;
        }
        #endregion

        #region 满减 满件
        public GetStandardRightsResponse GetMoneyOffDiscountList(long mallID, long uid, string orderRecord, double needPayAmount, string discountName, string extend)
        {
            return PromotionBusiness.Instance.GetMoneyOffDiscount(mallID, uid, orderRecord, needPayAmount, discountName, extend);
        }

        public GetStandardRightsResponse GetQuantityOffDiscountList(long mallID, long uid, string orderRecord, double needPayAmount, string discountName, string extend)
        {
            return PromotionBusiness.Instance.GetQuantityOffDiscountList(mallID, uid, orderRecord, needPayAmount, discountName, extend);
        }

        public DeductStandardRightsResponse DeduMoneyOffDiscountList(long mallID, string businessID, long uid, string orderRecord, string rightsID, string extend)
        {
            return PromotionBusiness.Instance.DeduMoneyOffDiscountList(mallID, businessID, uid, orderRecord, rightsID, extend);
        }

        public DeductStandardRightsResponse DeduQuantityOffDiscountList(long mallID, string businessID, long uid, string orderRecord, string rightsID, string extend)
        {
            return PromotionBusiness.Instance.DeduQuantityOffDiscountList(mallID, businessID, uid, orderRecord, rightsID, extend);
        }

        public RollbackStandardRightsResponse RollbackMoneyOffDiscountList(long mallID, string businessID, long uid, string orderRecord)
        {
            return PromotionBusiness.Instance.RollbackMoneyOffDiscountList(mallID, businessID, uid, orderRecord);
        }

        public RollbackStandardRightsResponse RollbackQuantityOffDiscountList(long mallID, string businessID, long uid, string orderRecord)
        {
            return PromotionBusiness.Instance.RollbackQuantityOffDiscountList(mallID, businessID, uid, orderRecord);
        }
        #endregion

        #region 积分动态抵扣
        /// <summary>
        /// 获取积分动态抵扣列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderRecord"></param>
        /// <param name="needPayAmount"></param>
        /// <param name="discountName"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        public GetStandardRightsResponse GetPointDeductionList(long mallID, decimal userPoints, string orderRecord, double needPayAmount, string discountName, string extend)
        {
            return PromotionBusiness.Instance.GetPointDeductionList(mallID, userPoints, orderRecord, needPayAmount, discountName, extend);
        }
        /// <summary>
        /// 积分动态抵扣核销
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="businessID"></param>
        /// <param name="uid"></param>
        /// <param name="orderRecord"></param>
        /// <param name="rightsID"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        public DeductStandardRightsResponse DeduPointDeductionList(long mallID, string businessID, long uid, string orderRecord, string rightsID, string extend)
        {
            return PromotionBusiness.Instance.DeduPointDeductionList(mallID, businessID, uid, orderRecord, rightsID, extend);
        }

        /// <summary>
        /// 积分动态抵扣回滚
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="businessID"></param>
        /// <param name="uid"></param>
        /// <param name="orderRecord"></param>
        /// <returns></returns>
        public RollbackStandardRightsResponse RollbackPointDeductionList(long mallID, string businessID, long uid, string orderRecord)
        {
            return PromotionBusiness.Instance.RollbackPointDeductionList(mallID, businessID, uid, orderRecord);
        }
        #endregion

        #region 勋章优惠

        /// <summary>
        ///  勋章优惠 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetMedalList(GetStandardRightsRequest request)
        {
            return await PromotionBusiness.Instance.GetMedalList(request.MallID, request.UID, request.OrderRecord, request.DiscountName, request.ExtendFields);
        }

        /// <summary>
        /// 勋章优惠 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public DeductStandardRightsResponse DeduMedalList(DeductStandardRightsRequest request) {
            return  PromotionBusiness.Instance.DeduMedalList(request.MallID,request.BusinessID, request.UID, request.OrderRecord, request.RightID, request.ExtendFields);
        }

        /// <summary>
        /// 勋章优惠 回滚
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="businessID"></param>
        /// <param name="uid"></param>
        /// <param name="orderRecord"></param>
        /// <returns></returns>
        public RollbackStandardRightsResponse RollbackMedalList(RollbackStandardRightsRequest request)
        {
            return new RollbackStandardRightsResponse() { Code=1} ;
        }
        #endregion
    }
}
