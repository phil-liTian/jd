using Mc.ClientUser.Service.ContractModel;
using ShoppingMall.ClientApp.Business.ProductPromotion.Model;
using ShoppingMall.ClientApp.BusinessModel.Coupon;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;

namespace ShoppingMall.ClientApp.Business.ProductPromotion
{

    [PromotionOrder(Order =1)]
    public class PromotionByCouponService : ProductPromotionAbstract, IProductPromotionService
    {

        public void GetExtendOutResult(GetExtendOutResultRequest request, List<ExtendOut> outList)
        {
            if (request.DiscountInData.Where(o => o.OrderRecord == DataDict.CouponFold || o.OrderRecord == DataDict.CouponNoFold).Count() == 0)
            {
                return;
            }
            var discountCouponList = PromotionBusiness.Instance.GetDiscountCouponList(request.MallID);
            var myCouponListRes = PromotionBusiness.Instance.GetMyCouponListResult(request.MallID, request.UID,request.VCodes??new List<string>());
            if (myCouponListRes?.Data == null)
            {
                return;
            }
            //筛选 我的券列表的数据
            var usableMyList = myCouponListRes.Data.Where(x => request.VCodes.Contains(x.VCode)).ToList();
            //筛选 优惠券配置列表
            var usableList = discountCouponList
                .Where(x => usableMyList
                .Exists(y => (y.RuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Mall)
                || (x.CouponCode == y.GroupRuleNo && x.CouponCategory == CouponCategoryEnum.Group)))
            .ToList();

            Dictionary<string, double> rulePriceDic = PromotionBusiness.Instance.VerifyPrice(request.MallID, request.UID, request.ExtendIn, usableList, ref usableMyList);
            ExtendOut extendOut = PromotionBusiness.Instance.GetCouponExtendOutResult(request.MallID, request.UID, request.ExtendIn, usableList, usableMyList, rulePriceDic);
            outList.Add(extendOut);
        }

        public void GetPromotion(long mallId, List<ProductSModel> sModels, int version)
        {
            List<Tuple<CouponVerificationType, CouponTemplateBModel>> couponList = PromotionBusiness.Instance.GetCouponByMallId(mallId);
            var couponIds = new List<long>();
            foreach (var item in couponList)
            {
                foreach (var sModel in sModels)
                {
                    if (couponIds.Contains(item.Item2.CouponId))
                    {
                        continue;
                    }
                    if (!ProductBusiness.GetInstance.CheckCouponPromotion(item.Item1, sModel.ShopID, sModel.ID, item.Item2.ShopIds, item.Item2.ProductIds))
                    {
                        continue;
                    }
                    if (sModel.PromotionTypeList == null)
                    {
                        sModel.PromotionTypeList = new List<PromotionInfo>();
                    }
                    couponIds.Add(item.Item2.CouponId);
                    sModel.PromotionTypeList.Add(new PromotionInfo
                    {
                        PromotionType = PromotionCatetory.Promotion,
                        PromotionName = item.Item2.DeductibleDesc
                    });
                }
            }
        }
    }
}
