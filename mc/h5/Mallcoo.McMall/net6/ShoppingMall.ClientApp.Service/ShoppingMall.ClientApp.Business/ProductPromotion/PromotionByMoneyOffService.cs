using Mc.ClientUser.Service.ContractModel;
using ShoppingMall.ClientApp.Business.ProductPromotion.Model;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;

namespace ShoppingMall.ClientApp.Business.ProductPromotion
{
    /// <summary>
    /// 满减
    /// </summary>
    [PromotionOrder(Order = 2)]
    public class PromotionByMoneyOffService : ProductPromotionAbstract, IProductPromotionService
    {

        #region 仓储

        private MoneyOffRepository moneyOffRep => RepositoryContainer.Resolve<MoneyOffRepository>();

        #endregion

        public void GetPromotion(long mallId, List<ProductSModel> sModels, int version)
        {
            if (version < 1)
            {
                return;
            }
            var promotionList = new List<PromotionInfo>();
            var list = MoneyOffBusiness.GetInstance.GetCurrent(mallId);
            if (list == null || list.Count == 0)
            {
                return;
            }

            bool isCategory = false;
            foreach (var item in sModels)
            {
                item.PromotionTypeList = item.PromotionTypeList ?? new List<PromotionInfo>();
                item.BudgetList = new List<BudgetSModel>();
                foreach (var m in list)
                {
                    foreach (var x in m.MoneyOffDiscountList)
                    {

                        var extent = new PromotionExtent();
                        if (x.JoinType == MoneyOffJoinType.AllShop)
                        {
                            if (item.ShopID == RepositoryConfig.VirtulShopID) { continue; }
                            extent.IsAll = true;
                            item.PromotionTypeList.Add(new PromotionInfo
                            {
                                PromotionType = PromotionCatetory.MoneyOff,
                                PromotionName = isCategory ? PromotionCatetory.MoneyOff.GetDescription() : PromotionRuleDescHelper.MoneyOffRuleDesc(m.MoneyOffType, x),
                                RefId = m.ID,
                                Extent = extent
                            });
                        }
                        else if (x.JoinType == MoneyOffJoinType.PartShop && x.Items.Select(o => o.ShopId).Contains(item.ShopID))
                        {
                            if (item.ShopID == RepositoryConfig.VirtulShopID) { continue; }
                            extent.IsAll = true;
                            item.PromotionTypeList.Add(new PromotionInfo
                            {
                                PromotionType = PromotionCatetory.MoneyOff,
                                PromotionName = isCategory ? PromotionCatetory.MoneyOff.GetDescription() : PromotionRuleDescHelper.MoneyOffRuleDesc(m.MoneyOffType, x),
                                RefId = m.ID,
                                Extent = extent
                            });
                        }
                        else if (x.JoinType == MoneyOffJoinType.ApplyProduct && x.Items.Select(o => o.ProductId).Contains(item.ID))
                        {
                            extent.PropertyValueIds = x.Items.Where(t => t.ProductId == item.ID).Select(o => o.PropertyValueIds).ToList();
                            item.PromotionTypeList.Add(new PromotionInfo
                            {
                                PromotionType = PromotionCatetory.MoneyOff,
                                PromotionName = isCategory ? PromotionCatetory.MoneyOff.GetDescription() : PromotionRuleDescHelper.MoneyOffRuleDesc(m.MoneyOffType, x),
                                RefId = m.ID,
                                Extent = extent
                            });
                        }
                    }

                    if (!m.OpenBudget) { continue; }
                    item.BudgetList.Add(new BudgetSModel
                    {
                        Desc = m.BudgetDesc,
                        Type = (int)m.MoneyOffType
                    });
                }
                //去重
                if (isCategory)
                {
                    item.PromotionTypeList = item.PromotionTypeList.GroupBy(o => o.PromotionType).Select(x => new PromotionInfo
                    {
                        PromotionType = x.Key,
                        PromotionName = x.FirstOrDefault().PromotionName,
                        RefId = x.FirstOrDefault().RefId,
                        Extent = x.FirstOrDefault().Extent
                    }).ToList();
                }
                else
                {
                    item.PromotionTypeList = item.PromotionTypeList.Distinct().ToList();
                }

            }

        }


        public override RefType REF_TYPE => RefType.MoneyOff;

        public override Tuple<bool, List<long>, List<long>> GetShopIdsByRefIds(List<long> refIds, RefType refType)
        {
            if (refType != REF_TYPE)
            {
                return null;
            }
            List<long> shopIds = new List<long>();
            List<long> productIds = new List<long>();
            bool isMoneyOff = IsPromotion(refIds, refType);
            if (isMoneyOff)
            {
                var _list = moneyOffRep.GetDiscountListByIDs(refIds);
                bool isAll = false;
                foreach (var item in _list)
                {
                    foreach (var it in item.MoneyOffDiscountList)
                    {
                        if (it.JoinType == MoneyOffJoinType.AllShop)
                        {
                            isAll = true;
                        }
                        else if (it.JoinType == MoneyOffJoinType.PartShop)
                        {
                            shopIds.AddRange(it.Items.Select(o => o.ShopId));
                        }
                        else if (it.JoinType == MoneyOffJoinType.ApplyProduct)
                        {
                            productIds.AddRange(it.Items.Select(o => o.ProductId));
                        }
                    }
                }
                shopIds = isAll ? null : shopIds;
            }

            return new Tuple<bool,List<long>, List<long>>(!isMoneyOff, shopIds, productIds);
        }


        public void GetExtendOutResult(GetExtendOutResultRequest request, List<ExtendOut> outList)
        {
            if (outList.Count != 0 || request.DiscountInData.Where(o => o.OrderRecord == DataDict.MoneyOff_FullMoney || o.OrderRecord == DataDict.MoneyOff_FullQuantity).Count() == 0)
            {
                return;
            }
            foreach (var item in request.DiscountInData)
            {
                var extentOutItem = PromotionBusiness.Instance.GetExtendOutMoneyOff(request.MallID, request.ExtendIn, (MoneyOffType)(item.OrderRecord == 3 ? (int)MoneyOffType.FullMoney : (int)MoneyOffType.FullQuantity));
                outList.Add(new ExtendOut
                {
                    ExtendOut_MoneyOffItems = extentOutItem
                });
            }
        }
    }
}
