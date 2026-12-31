using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Util
{
    public class GroupActivityUtil
    {
        public static List<GroupItemsDetailModel> ConvertToProductAndSpecModels(BusinessModel.ProductAndSpecDomain businessModel)
        {
            var result = new List<GroupItemsDetailModel>();

            var products = businessModel.Products;
            var specs = businessModel.ProductSpecs;
            var specExpenses = businessModel.ProductSpecExpenses;
            var photos = businessModel.PhotoUrls;
            var shops = businessModel.Shops;

            // 默认图片
            var defaultSrc = Core.WebConfig.DynamicImagePath + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_50x50_3_0_0.jpg";

            foreach (var product in products)
            {
                // 获取商户名称
                var shopName = shops.FirstOrDefault(t => t.ShopID == product.ShopID)?.ShopName;


                // 获取图片
                var photoFullUrl = "";
                var photo = photos.FirstOrDefault(t => t.RID == product.ID);
                var photoUrl = photo?.Url;
                if (photo != null)
                {
                    photoFullUrl = ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling);
                }
                photoFullUrl = string.IsNullOrEmpty(photoFullUrl) ? defaultSrc : photoFullUrl;


                // 获取指定商品的所有规格
                var tSpecs = specs.Where(t => t.ProductID == product.ID);
                foreach (var spec in tSpecs)
                {
                    var specExpense = specExpenses.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == spec.ID);
                    if (specExpense == null)
                    {
                        continue;
                    }

                    // 组装model
                    var model = new GroupItemsDetailModel
                    {
                        ShopName = shopName,
                        ShopStatus= (businessModel.ForbiddenShopIds?.Contains(product.ShopID)??false)?Mallcoo.Lib.Enum.Status.Deleted:Mallcoo.Lib.Enum.Status.Normal,
                        ProductID = product.ID,
                        ProductCode = product.Code,
                        ProductName = product.Name,
                        PhotoUrl = photoUrl,
                        PhotoFullUrl = photoFullUrl,

                        StoreCount = spec.StoreCount,
                        PropertyValueIds = spec.PropertyValueIds,
                        PropertyValueNames = spec.PropertyValueNames,
                        SpecID = spec.ID,
                        //MarketPrice = specExpense.MarketPrice //specExpense.MarketPrice 是划线价
                        MarketPrice = specExpense.SumPrice, // SumPrice才是销售价
                    };
                    result.Add(model);
                }
            }

            return result;
        }


        public static List<GroupItemModel> ConvertToGroupProductAndSpecModels(BusinessModel.GroupProductAndSpecDomain businessModel)
        {
            var result = new List<GroupItemModel>();

            var products = businessModel.Products;
            var specs = businessModel.ProductSpecs;
            var specExpenses = businessModel.ProductSpecExpenses;
            var photos = businessModel.PhotoUrls;
            var shops = businessModel.Shops;

            // 默认图片
            var defaultSrc = Core.WebConfig.DynamicImagePath + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_50x50_3_0_0.jpg";

            foreach (var product in products)
            {
                // 获取商户名称
                var shopName = shops.FirstOrDefault(t => t.ShopID == product.ShopID)?.ShopName;


                // 获取图片
                var photoFullUrl = "";
                var photo = photos.FirstOrDefault(t => t.RID == product.ID);
                var photoUrl = photo?.Url;
                if (photo != null)
                {
                    photoFullUrl = ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling);
                }
                photoFullUrl = string.IsNullOrEmpty(photoFullUrl) ? defaultSrc : photoFullUrl;


                // 获取指定商品的所有规格
                var tSpecs = specs.Where(t => t.ProductID == product.ID);
                foreach (var spec in tSpecs)
                {
                    var specExpense = specExpenses.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == spec.ID);
                    if (specExpense == null)
                    {
                        continue;
                    }

                    // 组装model
                    var model = new GroupItemModel
                    {
                        ShopName = shopName,

                        ProductID = product.ID,
                        ProductCode = product.Code,
                        ProductName = product.Name,
                        PhotoUrl = photoUrl,
                        PhotoFullUrl = photoFullUrl,

                        StoreCount = spec.StoreCount,
                        PropertyValueIds = spec.PropertyValueIds,
                        PropertyValueNames = spec.PropertyValueNames,
                        SpecID = spec.ID,
                        //MarketPrice = specExpense.MarketPrice //specExpense.MarketPrice 是划线价
                        MarketPrice = specExpense.SumPrice, // SumPrice才是销售价
                        IsJoin = spec.IsJoin
                    };
                    result.Add(model);
                }
            }

            return result;
        }
    }
}