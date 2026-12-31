using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.SCActivityItem
{
    /// <summary>
    /// 补差 活动关联的 勋章 活动
    /// </summary>
    public class SCMedalService : ISCActivityItem
    {
        /// <summary>
        /// 勋章仓储
        /// </summary>
        MemberActivityRepository memberActivityRep=> RepositoryContainer.Resolve<MemberActivityRepository>();

        public void GetItemList(SCActivityRequest request, List<SCActivity> list, List<SCActivityModel> scActivityModels)
        {
            if (request.RefType != Enum.SCActivity.RefType.Medal)
            {
                return;
            }
            var medalsIds = list.Select(x => x.RefID).ToList();

            var medalActivities = memberActivityRep.GetListBase(o => o.MallID == request.MallID && medalsIds.Contains(o.ID) && o.ActivityType == Enum.MemberActivityType.Medal);

            var scMedalModels = JsonConvert.DeserializeObject<List<SCMedalModel>>(JsonConvert.SerializeObject(medalActivities));

            foreach (var scActivityModel in scActivityModels)
            {
                var scMedalModel = scMedalModels.FirstOrDefault(x => x.ID == scActivityModel.RefID);

                scActivityModel.SCMedalModel = scMedalModel;
            }
        }

        public void GetSelectData(SCRefListRequest request, List<SCRefListModel> dataList)
        {
            if (request.RefType != Enum.SCActivity.RefType.Medal)
            {
                return;
            }

            //获取当前生效中、即将上线的拼团活动（上下线的都需要获取）
            var memberList = memberActivityRep.GetListBase(x => x.Status != Mc.Mall.Enum.Status.Deleted
            && x.MallID == request.MallID && x.EndTime > DateTime.Now && x.ActivityType == Enum.MemberActivityType.Medal).ToList().OrderByDescending(x => x.ID).ToList();

            #region 拼接结果集

            foreach (var item in memberList)
            {
                dataList.Add(new SCRefListModel()
                {
                    RefID = item.ID,
                    RefName = (item.IsOnline ? "[上线中]" : "[未上线]") + item.Name
                });
            }

            #endregion
        }

        public void GetRefItemList(SCRefShopRequest request, Dictionary<long, SCShopRate> scShopRateDic, Dictionary<string, SCSkuRate> scSkuRateDic, List<SCRefShopMobel> scRefShopList, List<SCRefSkuModel> scRefSkuList)
        {

            if (request.RefType != Enum.SCActivity.RefType.Medal)
            {
                return;
            }

            var medal = memberActivityRep.Get(x=>x.ID==request.RefID && x.ActivityType == Enum.MemberActivityType.Medal);

            if (medal.JoinType == Enum.MedalJoinType.Shop)
            {
                #region 参与商户类型：按业态/商户选择
                var partShopItems = medal.JoinItems;
                var shops = ShopShowConfigBusiness.GetInstance.GetShopListByIds(request.MallID, partShopItems.Select(x => x.ShopId).ToList());
                #region 拼接结果集

                foreach (var shop in partShopItems)
                {
                    var rate = request.DefaultRate;
                    var isNew = true;
                    if (scShopRateDic.ContainsKey(shop.ShopId))
                    {
                        rate = scShopRateDic[shop.ShopId].Rate;
                        isNew = false;
                    }

                    scRefShopList.Add(new SCRefShopMobel()
                    {
                        ID = shop.ShopId,
                        Name = shops.FirstOrDefault(x => x.ShopID == shop.ShopId)?.ShopName ?? "",
                        Rate = rate,
                        IsNew = isNew
                    });
                }

                #endregion

                #endregion
            }
            else if (medal.JoinType == Enum.MedalJoinType.Product) {
                #region 参与商品，按sku选择
                var applyProductItems = medal.JoinItems; ;

                var propertyValueIdsList = applyProductItems.Select(x => x.SkuId).ToList();
                var productIdList = applyProductItems.Select(x => x.ProductId).ToList();
                #region 获取商品规格、商户基础信息

                List<ShopInfoModel> shopList = new List<ShopInfoModel>();
                List<ProductPropertyValue> productPropertyValues = new List<ProductPropertyValue>();
                List<Product> productList = new List<Product>();
                List<ProductSpec> specList = new List<ProductSpec>();
                List<ProductSpecExpenses> specExpList = new List<ProductSpecExpenses>();
                List<Photo> photoUrls = new List<Photo>();

                using (Repository.UnitOfWork work = new Repository.UnitOfWork())
                {
                    //商品
                    productList = work.ProductRep.GetList(x => x.MallID == request.MallID && productIdList.Contains(x.ID)).ToList();

                    //规格
                    specList = work.ProductSpec.GetList(x => x.MallID == request.MallID
                    && propertyValueIdsList.Contains(x.PropertyValueIds) && x.Status == Mc.Mall.Enum.Status.Normal).ToList();

                    //规格价格
                    var specIds = specList.Select(x => x.ID).Distinct().ToList();
                    specExpList = work.ProductSpecExpenses.GetListBySpecIDs(request.MallID,specIds).ToList();

                    //商品属性
                    var productIds = specList.Select(x => x.ProductID).Distinct().ToList();
                    productPropertyValues = work.PropertyValueRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Mc.Mall.Enum.Status.Normal).ToList();

                    //商户信息
                    var shopIds = specList.Select(x => x.ShopID).Distinct().ToList();
                    Dictionary<long, List<long>> mallShopIdDic = new Dictionary<long, List<long>>();
                    mallShopIdDic.Add(request.MallID, shopIds);
                    shopList = MallShopBusiness.GetInstance.GetShopByIDsFromLocal(mallShopIdDic);

                    // 获取商品图片
                    photoUrls = ProductBusiness.GetInstance.GetPhotoByPIDList(productIds, true, ShoppingMall.Enum.PhotoType.ProductPhoto);
                }

                #endregion

                #region 拼接结果集

                foreach (var item in applyProductItems)
                {
                    var rate = request.DefaultRate;
                    var isNew = true;
                    #region 基础数据获取和校验

                    var product = productList.FirstOrDefault(x => x.ID == item.ProductId);
                    if (product == null)
                    {
                        continue;
                    }

                    var spec = specList.FirstOrDefault(x => x.PropertyValueIds == item.SkuId);
                    if (spec == null)
                    {
                        continue;
                    }

                    var specExp = specExpList.FirstOrDefault(x => x.ProductID == spec.ProductID && x.ProductSpecID == spec.ID);
                    if (specExp == null)
                    {
                        continue;
                    }

                    var shop = shopList.FirstOrDefault(x => x.ShopID == spec.ShopID);
                    if (shop == null || shop.ShopID == BusinessConfig.VirtulShopID)
                    {
                        continue;//公共商品库商品不参与补差
                    }

                    //图片
                    string photoUrl = "";
                    var firstPropertyId = Convert.ToInt64(spec.PropertyValueIds.Split(',').FirstOrDefault());
                    var mappedPropertyValue = productPropertyValues.FirstOrDefault(x => x.ID == firstPropertyId);
                    if (mappedPropertyValue != null && string.IsNullOrEmpty(mappedPropertyValue.ImgUrl) == false)
                    {
                        photoUrl = mappedPropertyValue.ImgUrl;
                    }
                    else
                    {
                        var photo = photoUrls.FirstOrDefault(t => t.RID == spec.ProductID);
                        photoUrl = photo?.Url;
                    }
                    string photoFullUrl = string.IsNullOrEmpty(photoUrl) ? "" : ImageUtility.GetPhotoByUrl(photoUrl, 0, 0, PhotoResizeTypeEnum.Scaling);

                    if (scSkuRateDic.ContainsKey(item.SkuId))
                    {
                        rate = scSkuRateDic[item.SkuId].Rate;
                        isNew = false;
                    }

                    #endregion

                    SCRefSkuModel scRefSkuModel = new SCRefSkuModel()
                    {
                        ShopID = shop.ShopID,
                        ShopName = shop.ShopName,
                        ProductName = product.Name,
                        ProductID = spec.ProductID,
                        PropertyValueIds = item.SkuId,
                        PropertyValueNames = spec.PropertyValueNames,
                        Rate = rate,
                        SumPrice = specExp.SumPrice,
                        Photo = photoFullUrl,
                        IsNew = isNew,
                    };

                    scRefSkuList.Add(scRefSkuModel);
                }

                #endregion
                #endregion
            }

        }
    }
}
