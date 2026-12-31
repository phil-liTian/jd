using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using ShoppingMall.Code;
using ShoppingMall.ContractModel.Product;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Model;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    /// <summary>
    /// 优惠券
    /// </summary>
    public class ProductPriceByCouponService : ProductPriceAbstract,IProductPriceService
    {


        #region 仓储
        private DiscountCouponRepository discountCouponRep => RepositoryContainer.Resolve<DiscountCouponRepository>();
        private DiscountCouponReceiveRepository discountCouponReceiveRep => RepositoryContainer.Resolve<DiscountCouponReceiveRepository>();


        #endregion
        public override PromotionCatetory CAGETORY => PromotionCatetory.Promotion;

        public override List<ProductPriceDTO> GetPriceList(long productId, PromotionCatetory catetory, Dictionary<long, List<ProductPriceDTO>> promotionDict)
        {
            return new List<ProductPriceDTO>();
        }
        public Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>> GetProductPrice(List<ProductRepModel> products, long mallId, List<long> productIds)
        {
            var dtos = new Dictionary<long, List<ProductPriceDTO>>();
            List<ProductSpec> productSpecs = new List<ProductSpec>();

            var couponListForShopIds = GetCouponByShopId(mallId);
            foreach (var tup in couponListForShopIds)
            {
                foreach (var item in products)
                {
                    if (dtos.ContainsKey(item.ID)) continue;

                    if (!ProductCommonBusiness.GetInstance.CheckCouponPromotion(tup.Item1, item.ShopID, item.ID, tup.Item3, tup.Item4))
                    {
                        continue;
                    }
                    dtos.Add(item.ID, new List<ProductPriceDTO>());
                    dtos[item.ID].Add(new ProductPriceDTO
                    {
                        Type = PromotionCatetory.Promotion,
                        RefId = tup.Item2
                    });
                }
            }
            return new Tuple<PromotionCatetory, Dictionary<long, List<ProductPriceDTO>>>(PromotionCatetory.Promotion, dtos);
        }

        /// <summary>
        /// 获取券 可使用商户
        /// item1 券类型
        /// item2 活动Id
        /// item3 适用商户
        /// item4 适用商品
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public List<Tuple<CouponVerificationType, long, List<long>, List<long>>> GetCouponByShopId(long mallID)
        {
            var list = new List<Tuple<CouponVerificationType, long, List<long>, List<long>>>();
            // 领取券的条件是：活动已经上线 并且确认投放
            var DiscountCouponList = discountCouponRep.GetList(o => o.MallID == mallID && o.DiscountCouponStatus == DiscountCouponStatus.Online);

            var couponActIds = DiscountCouponList.Select(x => x.ID).ToList();

            var discountCouponReceiveList = discountCouponReceiveRep.GetList(x => couponActIds.Contains(x.DiscountCouponID) && x.MallID == mallID && x.ReceiveStatus == DiscountCouponReceiveStatus.Available);
            couponActIds = discountCouponReceiveList.Select(x => x.DiscountCouponID).ToList();

            DiscountCouponList = DiscountCouponList.Where(x => couponActIds.Contains(x.ID)).ToList();
            if (DiscountCouponList.Count == 0)
            {
                return list;
            }
            var cvrSearchList = DiscountCouponList.Select(o => new GetCouponRuleList_In
            {
                CVRID = o.CouponID
            }).ToList();
            if (cvrSearchList != null && cvrSearchList.Count > 0)
            {
                var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList(new GetCouponRuleListParam { GetCouponRuleInList = cvrSearchList });
                if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    foreach (var item in couponResponse.Data.GetCouponRuleOutList)
                    {
                        var discountCoupon = DiscountCouponList.FirstOrDefault(x => x.CouponID == item.ID);
                        CouponVerificationType type = 0;
                        switch (item.Verification)
                        {
                            case Mc.CouponCenter.Enum.VerificationType.None:
                            case Mc.CouponCenter.Enum.VerificationType.NotVerification:
                                type = 0;
                                break;
                            case Mc.CouponCenter.Enum.VerificationType.MallVerification:
                                type = CouponVerificationType.MallVerification;
                                break;
                            case Mc.CouponCenter.Enum.VerificationType.ShopVerification:
                                type = CouponVerificationType.ShopVerification;
                                break;
                            default:
                                type = 0;
                                break;
                        }
                        if (type == 0)
                        {
                            continue;
                        }
                        list.Add(new Tuple<CouponVerificationType, long, List<long>, List<long>>(type
                            , discountCoupon.ID
                            , item.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification ? item.JoinShopList.Select(o => o.ID).ToList() : new List<long>()
                            , discountCoupon.SupportProduct ? discountCoupon.SkuList.Select(x => x.ProductID).Distinct().ToList() : new List<long>()
                            ));
                    }
                }

            }

            return list;
        }


    
    }
}
