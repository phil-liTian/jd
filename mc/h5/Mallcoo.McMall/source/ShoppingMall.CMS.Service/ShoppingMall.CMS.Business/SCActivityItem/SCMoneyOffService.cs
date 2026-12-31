using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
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
    /// 补差 活动关联的 满减 活动
    /// </summary>
    public class SCMoneyOffService : ISCActivityItem
    {

        /// <summary>
        /// 满减活动 仓储
        /// </summary>
        MoneyOffRepository MoneyOffRep => RepositoryContainer.Resolve<MoneyOffRepository>();

        public void GetItemList(SCActivityRequest request, List<SCActivity> list, List<SCActivityModel> scActivityModels)
        {
            if (request.RefType != Enum.SCActivity.RefType.MoneyOff)
            {
                return;
            }
            var moneyOffIds = list.Select(x => x.RefID).ToList();

            var moneyOffList = MoneyOffRep.GetList(o => o.MallID == request.MallID && moneyOffIds.Contains(o.ID));

            var scMoneyOffModels = JsonConvert.DeserializeObject<List<SCMoneyOffModel>>(JsonConvert.SerializeObject(moneyOffList));

            foreach (var scActivityModel in scActivityModels)
            {
                var scMoneyOffModel = scMoneyOffModels.FirstOrDefault(x => x.ID == scActivityModel.RefID);

                scActivityModel.SCMoneyOffModel = scMoneyOffModel;
            }
        }

        public void GetSelectData(SCRefListRequest request, List<SCRefListModel> dataList)
        {
            if (request.RefType != Enum.SCActivity.RefType.MoneyOff)
            {
                return;
            }

            //获取当前生效中、即将上线的拼团活动（上下线的都需要获取）
            var moneyOffList = MoneyOffRep.GetList(x => x.Status != Mallcoo.Lib.Enum.Status.Deleted
            && x.MallID == request.MallID && x.EndTime > DateTime.Now).OrderByDescending(x => x.ID);

            #region 拼接结果集

            foreach (var item in moneyOffList)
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
            if (request.RefType != Enum.SCActivity.RefType.MoneyOff)
            {
                return;
            }
            var moneyOff = MoneyOffRep.Get(request.RefID);

            var isAllShop = moneyOff.MoneyOffDiscountList.Exists(x => x.JoinType == MoneyOffJoinType.AllShop);
            var partShop = moneyOff.MoneyOffDiscountList.Where(x => x.JoinType == MoneyOffJoinType.PartShop).ToList();
            var applyProduct = moneyOff.MoneyOffDiscountList.Where(x => x.JoinType == MoneyOffJoinType.ApplyProduct).ToList();

            if (isAllShop)
            {
                #region 参与商户类型：全部

                var allShops = MallShopBusiness.GetInstance.GetShopByMallID(request.MallID);

                #region 拼接结果集

                foreach (var shop in allShops)
                {
                    var rate = request.DefaultRate;
                    var isNew = true;
                    if (shop.ShopID == BusinessConfig.VirtulShopID)
                    {
                        continue;//公共商品库商品不参与补差
                    }

                    if (scShopRateDic.ContainsKey(shop.ShopID))
                    {
                        rate = scShopRateDic[shop.ShopID].Rate;
                        isNew = false;
                    }

                    scRefShopList.Add(new SCRefShopMobel()
                    {
                        ID = shop.ShopID,
                        Name = shop.ShopName,
                        Rate = rate,
                        IsNew = isNew
                    });
                }

                #endregion

                #endregion
            }
            if (partShop.Count > 0)
            {
                #region 参与商户类型：按业态/商户选择
                var partShopItems = new List<MoneyOffDiscountItem>();
                partShop.ForEach(x => partShopItems.AddRange(x.Items));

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
                        Name = shop.ShopName,
                        Rate = rate,
                        IsNew = isNew
                    });
                }

                #endregion

                #endregion
            }
            if (applyProduct.Count > 0)
            {
                #region 参与商品，按sku选择
                var applyProductItems = new List<MoneyOffDiscountItem>();
                applyProduct.ForEach(x => applyProductItems.AddRange(x.Items));

                var propertyValueIdsList = applyProductItems.Select(x => x.PropertyValueIds).ToList();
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
                    && propertyValueIdsList.Contains(x.PropertyValueIds) && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();

                    //规格价格
                    var specIds = specList.Select(x => x.ID).Distinct().ToList();
                    specExpList = work.ProductSpecExpenses.GetListBySpecIDs(request.MallID,specIds).ToList();

                    //商品属性
                    var productIds = specList.Select(x => x.ProductID).Distinct().ToList();
                    productPropertyValues = work.PropertyValueRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();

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

                    var spec = specList.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds);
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

                    if (scSkuRateDic.ContainsKey(item.PropertyValueIds))
                    {
                        rate = scSkuRateDic[item.PropertyValueIds].Rate;
                        isNew = false;
                    }

                    #endregion

                    SCRefSkuModel scRefSkuModel = new SCRefSkuModel()
                    {
                        ShopID = shop.ShopID,
                        ShopName = shop.ShopName,
                        ProductName = product.Name,
                        ProductID = spec.ProductID,
                        PropertyValueIds = item.PropertyValueIds,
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
