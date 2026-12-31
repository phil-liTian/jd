using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.SCActivityItem
{
    /// <summary>
    /// 补差 活动关联的 优惠券 活动
    /// </summary>
    public class SCCouponService : ISCActivityItem
    {

        /// <summary>
        /// 优惠券 活动仓储
        /// </summary>
        PromotionCouponRepository PromotionCouponRep => RepositoryContainer.Resolve<PromotionCouponRepository>();

        public void GetItemList(SCActivityRequest request, List<SCActivity> list, List<SCActivityModel> scActivityModels)
        {
            if (request.RefType != Enum.SCActivity.RefType.DiscountCoupon)
            {
                return;
            }

            var disCouponIds = list.Select(x => x.RefID).ToList();

            var disCouponList = PromotionCouponRep.GetListAllByIds(request.MallID, disCouponIds);

            var disCouponModels = JsonConvert.DeserializeObject<List<SCDiscountCouponModel>>(JsonConvert.SerializeObject(disCouponList));

            foreach (var scActivityModel in scActivityModels)
            {
                var disCouponModel = disCouponModels.FirstOrDefault(x => x.ID == scActivityModel.RefID);

                scActivityModel.SCDiscountCouponModel = disCouponModel;
            }
        }

        public void GetSelectData(SCRefListRequest request, List<SCRefListModel> dataList)
        {

            if (request.RefType != Enum.SCActivity.RefType.DiscountCoupon)
            {
                return;
            }

            //获取所有未删除的优惠券活动
            var coupons = PromotionCouponRep.GetList(x => x.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted && x.MallID == request.MallID).OrderByDescending(x => x.ID);

            #region 拼接结果集

            foreach (var item in coupons)
            {
                dataList.Add(new SCRefListModel()
                {
                    RefID = item.ID,
                    RefName = "[" + item.CouponCode + "]" + item.CouponName
                });
            }

            #endregion
        }


        public void GetRefItemList(SCRefShopRequest request, Dictionary<long, SCShopRate> scShopRateDic, Dictionary<string, SCSkuRate> scSkuRateDic, List<SCRefShopMobel> scRefShopList, List<SCRefSkuModel> scRefSkuList)
        {
            if (request.RefType != Enum.SCActivity.RefType.DiscountCoupon)
            {
                return;
            }
            var coupon = PromotionCouponRep.Get(x => x.MallID == request.MallID && x.ID == request.RefID);

            #region 获取该优惠券支持的所有商户

            var getCouponRuleInList = new List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In>();
            getCouponRuleInList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In
            {
                CVRID = coupon.CouponID
            });
            var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListParam { GetCouponRuleInList = getCouponRuleInList });
            if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                if (couponResponse.Data.GetCouponRuleOutList != null && couponResponse.Data.GetCouponRuleOutList.Count > 0)
                {
                    var m = couponResponse.Data.GetCouponRuleOutList.FirstOrDefault(x => x.ID == coupon.CouponID);

                    if (m.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification)
                    {
                        //商场券TODO
                        var shops = MallShopBusiness.GetInstance.GetShops(request.MallID);

                        #region 拼接结果集

                        foreach (var shop in shops.Data)
                        {
                            var rate = request.DefaultRate;
                            if (shop.ID == BusinessConfig.VirtulShopID)
                            {
                                continue;//公共商品库商品不参与补差
                            }

                            if (scShopRateDic.ContainsKey(shop.ID))
                            {
                                rate = scShopRateDic[shop.ID].Rate;
                            }

                            scRefShopList.Add(new SCRefShopMobel()
                            {
                                ID = shop.ID,
                                Name = shop.Name,
                                Rate = rate
                            });
                        }

                        #endregion

                    }
                    else
                    {
                        #region 拼接结果集

                        foreach (var shop in m.JoinShopList)
                        {
                            var rate = request.DefaultRate;
                            if (scShopRateDic.ContainsKey(shop.ID))
                            {
                                rate = scShopRateDic[shop.ID].Rate;
                            }
                            scRefShopList.Add(new SCRefShopMobel()
                            {
                                ID = shop.ID,
                                Name = shop.Name,
                                Rate = rate
                            });
                        }

                        #endregion
                    }
                }
            }

            #endregion
        }
    }
}