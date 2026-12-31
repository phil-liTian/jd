using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.ProductPromotion.Model;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.ProductPromotion
{
    /// <summary>
    /// 勋章
    /// </summary>
    [PromotionOrder(Order = 4)]
    public class PromotionByMedalService : ProductPromotionAbstract, IProductPromotionService
    {

        #region 仓储
        /// <summary>
        /// 会员权益活动
        /// </summary>
        private MemberActivityRepository memberActivityRep => RepositoryContainer.Resolve<MemberActivityRepository>();

        #endregion
        public void GetPromotion(long mallId, List<ProductSModel> sModels, int version)
        {
            var productIds = sModels.Select(x => x.ID).ToList();
            var shopIds = sModels.Select(x => x.ShopID).ToList();
            var activities = PromotionBusiness.Instance.GetMedalActivites(mallId, productIds, shopIds, new List<MedalRuleType> { MedalRuleType.Promotion, MedalRuleType.VipPromotion });
            if (activities.Count == 0)
            {
                return;
            }
            var rules = PromotionBusiness.Instance.GetActivityRules(mallId, activities.Select(x => x.ID).ToList());
            foreach (var item in sModels)
            {
                foreach (var act in activities)
                {
                    if ((act.JoinItems.Any(t => t.ProductId == item.ID) && act.JoinType == MedalJoinType.Product) ||
                (act.JoinItems.Any(t => t.ShopId == item.ShopID) && act.JoinType == MedalJoinType.Shop))
                    {
                        var extent = new PromotionExtent();
                        if (act.JoinType == MedalJoinType.Shop)
                        {
                            extent.IsAll = true;
                            //extent.PropertyValueIds = item.SkuList.Select(x => x.PropertyValueIds).ToList();
                        }
                        else if (item.SkuList != null)
                        {
                            extent.PropertyValueIds = act.JoinItems.Select(x => x.SkuId).ToList().Intersect(item.SkuList.Select(x => x.PropertyValueIds).ToList()).ToList();
                        }
                        var _rules = rules.Where(x => x.ActivityId == act.ID).ToList();
                        var promotionDescList = new List<string>();
                        foreach (var rule in _rules)
                        {
                            promotionDescList.Add(PromotionBusiness.Instance.GetRuleDescription(rule));
                        }
                        item.PromotionTypeList = item.PromotionTypeList ?? new List<PromotionInfo>();
                        item.PromotionTypeList.Add(new PromotionInfo
                        {
                            PromotionType = PromotionCatetory.Medal,
                            PromotionName = string.Join(";\\n", promotionDescList),
                            RefId = act.ID,
                            Extent = extent
                        });
                    }
                }
            }
        }


        public override RefType REF_TYPE => RefType.Medal;

        public override Tuple<bool, List<long>, List<long>> GetShopIdsByRefIds(List<long> refIds, RefType refType)
        {
            if (refType != REF_TYPE)
            {
                return null;
            }
            List<long> shopIds = new List<long>();
            List<long> productIds = new List<long>();
            bool isMedal = IsPromotion(refIds, refType);
            if (isMedal)
            {
                var _list = memberActivityRep.GetMedalIds(refIds);
                if (_list.Count == 0)
                {
                    return new Tuple<bool, List<long>, List<long>>(!isMedal, shopIds, productIds);
                }
                shopIds = _list.Where(x => x.JoinType == MedalJoinType.Shop).SelectMany(x => x.JoinItems.Select(t => t.ShopId)).ToList();
                productIds = _list.Where(x => x.JoinType == MedalJoinType.Product).SelectMany(x => x.JoinItems.Select(t => t.ProductId)).ToList();
            }

            return new Tuple<bool, List<long>, List<long>>(!isMedal, shopIds, productIds);
        }

        public void GetExtendoutResult(long mallId, long uid, List<string> vcodes, string extendIn, List<DiscountIn_Items> discountInData, List<ExtendOut> outList, decimal userPoints)
        {
            if (discountInData.Where(o => o.OrderRecord == DataDict.Medal).Count() == 0) {
                return;
            }
            foreach (var item in discountInData)
            {
                outList.Add(new ExtendOut
                {
                    ExtendOut_MedalItems = PromotionBusiness.Instance.GetMedalExtenOut(mallId, item.RightsID, extendIn)
                });
            }
        }

        public void GetExtendOutResult(GetExtendOutResultRequest request, List<ExtendOut> outList)
        {
            if (request.DiscountInData.Where(o => o.OrderRecord == DataDict.Medal).Count() == 0)
            {
                return;
            }
            foreach (var item in request.DiscountInData)
            {
                outList.Add(new ExtendOut
                {
                    ExtendOut_MedalItems = PromotionBusiness.Instance.GetMedalExtenOut(request.MallID, item.RightsID, request.ExtendIn)
                });
            }
        }
    }
}
