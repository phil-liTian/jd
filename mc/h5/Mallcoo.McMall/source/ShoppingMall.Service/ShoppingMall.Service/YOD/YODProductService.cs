using Mallcoo.Lib.Enum;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.YOD.Request;
using ShoppingMall.ContractModel.Custom.YOD.VO;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Service.Repository;
using ShoppingMallService.Business;
using ShoppingMallService.Business.Custom;
using ShoppingMallService.Business.Custom.YOD;
using ShoppingMallService.Business.MallShop;
using ShoppingMallService.Business.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace ShoppingMall.Service.YOD
{
    /// <summary>
    /// 酉无忌 分销商品相关
    /// </summary>
    public class YODProductService
    {
        #region GetInstance
        private static Lazy<YODProductService> _lazy = new Lazy<YODProductService>(() => { return new YODProductService(); });
        public static YODProductService GetInstance
        {
            get { return _lazy.Value; }
        }
        private YODProductService() { }
        #endregion



        /// <summary>
        /// 获取私定活动商品列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ResponseModel<List<YODGetProductNewArrivalVO>> GetList(long mallID)
        {
            ResponseModel<List<YODGetProductNewArrivalVO>> result = new ResponseModel<List<YODGetProductNewArrivalVO>>();
            result.Data = YODProductBusiness.GetInstance.GetProductList(mallID);
            var productIds = result.Data.Select(x => x.ProductID).ToList();
            var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);
            foreach (var item in result.Data)
            {
                item.PhotoUrl = photoList.FirstOrDefault(x => x.RID == item.ProductID)?.Url ?? "";
            }
            return result;
        }



        /// <summary>
        /// 获取商品详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public ResponseModel<YODGetProductDetailVO> GetProductDetail(long mallID, long productID)
        {
            var result = new ResponseModel<YODGetProductDetailVO>();
            result.Data = new YODGetProductDetailVO();
            if (mallID < 1000 || productID <= 0)
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            var act = CustomActivityBusiness.GetInstance.GetAct(mallID, productID);
            if (act == null)
            {
                result.Code = -1;
                result.Message = "活动下线或者不存在";
                return result;
            }
            var wineBodyConfigs = CustomActivityBusiness.GetInstance.GetConfigByType(act.ID, new List<CustomConfigType>() { CustomConfigType.WineBody });
            if (wineBodyConfigs == null || wineBodyConfigs.Count == 0)
            {
                result.Code = -1;
                result.Message = "商品配置有误";
                return result;
            }
            Product product = null;
            List<ProductProperty> productProperties = null;
            List<ProductPropertyValue> productPropertyValues = null;
            List<ProductSpec> productSpecs = null;
            List<ProductSpecExpenses> productSpecExpenseList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.Get(x => x.ID == productID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (product == null)
                {
                    result.Code = -1;
                    result.Message = "参数错误";
                    return result;
                }
                //获取商品对应的属性
                productProperties = work.ProductPropertyRep.GetList(x => x.ProductID == act.ProductID && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                //获取商品对应的属性值
                productPropertyValues = work.ProductPropertyValueRep.GetList(x => x.ProductID == act.ProductID && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                //获取商品对应的规格
                productSpecs = work.ProductSpecRep.GetList(x => x.ProductID == act.ProductID && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
                //获取商品对应的售价体系
                productSpecExpenseList = work.ProductSpecExpensesRep.GetList(x => x.ProductID == act.ProductID && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
            }
            result.Data.ShopID = act.ShopID;
            result.Data.ProductID = act.ProductID;
            result.Data.ProductName = product.Name;
            result.Data.WineBodyList = new List<WineBodySModel>();
            result.Data.AfterSalePolicy = act.AfterSalePolicy;
            result.Data.ShopName = MallShopBusiness.GetInstance.GetShop(product.MallID, product.ShopID)?.ShopName ?? "";
            GetData(result.Data, act, wineBodyConfigs, product, productProperties, productPropertyValues, productSpecs, productSpecExpenseList);

            return result;
        }

        /// <summary>
        /// 数据拼接
        /// </summary>
        /// <param name="data"></param>
        /// <param name="act"></param>
        /// <param name="wineBodyConfigs"></param>
        /// <param name="product"></param>
        /// <param name="productProperties"></param>
        /// <param name="productPropertyValues"></param>
        /// <param name="productSpecs"></param>
        /// <param name="productSpecExpenseList"></param>
        private void GetData(YODGetProductDetailVO data, CustomActivity act, List<CustomConfig> wineBodyConfigs, Product product, List<ProductProperty> productProperties, List<ProductPropertyValue> productPropertyValues, List<ProductSpec> productSpecs, List<ProductSpecExpenses> productSpecExpenseList)
        {
            foreach (CustomConfig wineBody in wineBodyConfigs)
            {

                WineBodySModel wineBodySModel = new WineBodySModel();
                //当前酒体的属性值，如2021年制(窖藏)
                ProductPropertyValue productPropertyValue = productPropertyValues.Where(x => x.ID == wineBody.PropertyValueID).FirstOrDefault();

                //酒体属性
                ProductProperty productProperty = productProperties.Where(x => x.ID == productPropertyValue.ProductPropertyID).FirstOrDefault();

                //风味属性
                ProductProperty relishProperty = productProperties.Where(x => x.ID != productProperty.ID).FirstOrDefault();

                //获取风味下的第一个属性值，如果藏
                ProductPropertyValue relishProductPropertyValue = productPropertyValues.Where(x => x.ProductPropertyID == relishProperty.ID).FirstOrDefault();

                //酒体属性值+风味下第一个属性值拼接城propertyValueIds
                string properyValueIds = wineBody.PropertyValueID + "," + relishProductPropertyValue.ID;

                //获取规格
                ProductSpec productSpec = productSpecs.Where(x => x.PropertyValueIds == properyValueIds).FirstOrDefault();

                //获取规格价格
                ProductSpecExpenses productSpecExpenses = productSpecExpenseList.Where(x => x.ProductSpecID == productSpec.ID && x.MallID == act.MallID).FirstOrDefault();

                wineBodySModel.PropertyValueID = wineBody.PropertyValueID;
                wineBodySModel.PropertyValueName = productPropertyValue.Name;
                wineBodySModel.Desc = wineBody.Property1;
                wineBodySModel.Photo = wineBody.Photo1;
                wineBodySModel.Price = productSpecExpenses.Price;
                wineBodySModel.SumPrice = productSpecExpenses.SumPrice;
                wineBodySModel.MarketPrice = productSpecExpenses.MarketPrice;
                wineBodySModel.Year = wineBody.Property2;
                data.WineBodyList.Add(wineBodySModel);
            }
            var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(new List<long>() { act.ProductID }, ShoppingMall.Enum.PhotoType.ProductPhoto);
            data.PhotoUrl = photoList.FirstOrDefault(x => x.RID == act.ProductID)?.Url ?? "";
        }

        /// <summary>
        /// 分页获取定制商品活动sku列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<YODGetSkuListVO> GetSkuList(YODGetSkuListRequest request)
        {
            var result = new ResponseModel<YODGetSkuListVO>();
            result.Data = new YODGetSkuListVO();
            if (request.MallID < 1000 || request.PageIndex <= 0 || request.PageSize <= 0)
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            var acts = CustomActivityBusiness.GetInstance.GetAct(request.MallID);
            if (acts == null || acts.Count == 0) { return result; }
            var productIds = acts.Select(x => x.ProductID).ToList();
            var predicate = GetProductPredicate(request.MallID, request.Keyword, productIds);
            using (UnitOfWork work = new UnitOfWork())
            {
                var product = work.ProductRep.GetList(predicate).OrderByDescending(x => x.Rank).AsExpandable();
                var productSpecs = work.ProductSpecRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal && x.IsSale).AsExpandable();
                var productSpecIDs = productSpecs.Select(x => x.ID).ToList();
                // 商品规格计费
                var productSpecExpenses = work.ProductSpecExpensesRep.GetList(x => x.MallID == request.MallID && productIds.Contains(x.ProductID)
                && productSpecIDs.Contains(x.ProductSpecID) && x.Status == Status.Normal).AsExpandable();
                var query = from a in product
                            join b in productSpecs on a.ID equals b.ProductID
                            join c in productSpecExpenses on b.ID equals c.ProductSpecID
                            select new ProductSkuVO
                            {
                                ProductCode = a.Code,
                                ProductID = a.ID,
                                ProductName = a.Name,
                                PropertyValueIds = b.PropertyValueIds,
                                PropertyValueNames = b.PropertyValueNames,
                                ShopId = a.ShopID,
                                Rank = a.Rank,
                                SkuCode = b.Code,
                                StoreCount = b.StoreCount,
                                SumPrice = c.SumPrice,
                                ProductSource = (int)a.ProductSource
                            };
                result.Data.Total = query.Count();
                result.Data.Products = query.OrderByDescending(x => x.Rank).Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToList();
                GetSpliceData(work, request.MallID, productIds, result.Data.Products, acts);
            }


            return result;
        }

        /// <summary>
        /// 数据拼接
        /// </summary>
        /// <param name="products"></param>
        /// <param name="shops"></param>
        /// <param name="photoList"></param>
        private void GetSpliceData(UnitOfWork work, long mallID, List<long> productIds, List<ProductSkuVO> products, List<CustomActivity> acts)
        {
            var propertyValueIds = products.Select(x => long.Parse(x.PropertyValueIds.Split(',')[0])).Distinct().ToList();

            var propertyValueList = work.ProductPropertyValueRep.GetList(x => propertyValueIds.Contains(x.ID)).Select(x => new
            {
                x.ID,
                x.ImgUrl
            }).ToList();

            // 商户信息
            var shops = MallShopBusiness.GetInstance.GetMallShops(mallID, products.Select(x => x.ShopId).ToList());
            var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);

            var productExpandList = ProductBusiness.GetInstance.GetProductExpandList(productIds);
            foreach (var item in products)
            {
                var act = acts.FirstOrDefault(x => x.ProductID == item.ProductID);
                item.ActType = (int)act.ActType;
                var propertyValueId = long.Parse(item.PropertyValueIds.Split(',')[0]);
                item.PhotoUrl = propertyValueList.FirstOrDefault(x => x.ID == propertyValueId)?.ImgUrl ?? "";
                item.ShopName = shops.FirstOrDefault(x => x.ShopID == item.ShopId)?.ShopName ?? "";
                if (string.IsNullOrWhiteSpace(item.PhotoUrl)) { item.PhotoUrl = photoList.FirstOrDefault(x => x.RID == item.ProductID)?.Url ?? ""; }
                item.TaxProductCode = item.SkuCode;
                var productExpand = productExpandList.FirstOrDefault(x => x.ProductId == item.ProductID);
                if (productExpand == null) continue;
                item.BanTax = productExpand.BanTax;
                if (!string.IsNullOrWhiteSpace(productExpand.TaxProductCode))
                {
                    item.TaxProductCode = productExpand.TaxProductCode;
                }
                item.TaxCategoryCode = productExpand.TaxCategoryCode;
                item.Tax = productExpand.Tax;
            }
        }

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Expression<Func<Product, bool>> GetProductPredicate(long mallID, string keyword, List<long> productIds)
        {
            var predicate = PredicateBuilder.True<Product>();
            // 自建渠道
            predicate = predicate.And(r => r.ProductSource != ProductSource.PublicProduct);
            predicate = predicate.And(r => r.MallID == mallID);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                predicate = predicate.And(r => r.Name.Contains(keyword) || r.Code.Contains(keyword));
            }

            if (productIds.Count > 0)
            {
                predicate = predicate.And(t => productIds.Contains(t.ID));
            }
            predicate = predicate.And(r => r.Status == Mallcoo.Lib.Enum.Status.Normal);
            predicate = predicate.And(r => r.OnSaleStatus == OnSaleStatus.OnSale);
            return predicate;
        }

        /// <summary>
        /// 根据skuId集合获取商品相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<ProductSkuVO>> GetSkuByIds(YODGetProductByIdRequest request)
        {
            var result = new ResponseModel<List<ProductSkuVO>>();
            result.Data = new List<ProductSkuVO>();
            if (request.MallID < 1000 || request.ProductIdList == null || request.ProductIdList.Count <= 0 || request.PropertyValueIdsList == null || request.PropertyValueIdsList.Count <= 0)
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            request.ProductIdList = request.ProductIdList.Distinct().ToList();
            request.PropertyValueIdsList = request.PropertyValueIdsList.Distinct().ToList();
            var predicate = GetProductPredicate(request.MallID, "", request.ProductIdList);
            var acts = CustomActivityBusiness.GetInstance.GetAct(request.MallID, request.ProductIdList);
            using (UnitOfWork work = new UnitOfWork())
            {
                var product = work.ProductRep.GetList(predicate).OrderByDescending(x => x.Rank).AsExpandable();
                var productSpecs = work.ProductSpecRep.GetList(x => request.ProductIdList.Contains(x.ProductID) && x.Status == Status.Normal && x.IsSale && request.PropertyValueIdsList.Contains(x.PropertyValueIds)).AsExpandable();
                var productSpecIDs = productSpecs.Select(x => x.ID).ToList();
                // 商品规格计费
                var productSpecExpenses = work.ProductSpecExpensesRep.GetList(x => x.MallID == request.MallID && request.ProductIdList.Contains(x.ProductID)
                && productSpecIDs.Contains(x.ProductSpecID) && x.Status == Status.Normal).AsExpandable();
                var query = from a in product
                            join b in productSpecs on a.ID equals b.ProductID
                            join c in productSpecExpenses on b.ID equals c.ProductSpecID
                            select new ProductSkuVO
                            {
                                ProductCode = a.Code,
                                ProductID = a.ID,
                                ProductName = a.Name,
                                PropertyValueIds = b.PropertyValueIds,
                                PropertyValueNames = b.PropertyValueNames,
                                ShopId = a.ShopID,
                                Rank = a.Rank,
                                SkuCode = b.Code,
                                StoreCount = b.StoreCount,
                                SumPrice = c.SumPrice,
                                ProductSource = (int)a.ProductSource,
                            };
                result.Data = query.OrderByDescending(x => x.Rank).ToList();
                foreach (var item in result.Data)
                {
                    var act = acts.FirstOrDefault(x => x.ProductID == item.ProductID);
                    item.ActType = (int)(act?.ActType ?? 0);
                }
                GetSpliceData(work, request.MallID, request.ProductIdList, result.Data, acts);
            }

            return result;
        }

        /// <summary>
        /// 订货扣减扣减库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel InventoryDeduct(YODStockDeductRequest request)
        {
            var result = new ResponseModel();
            request.ProductSkus = request.ProductSkus ?? new List<ProductSkuItem>();
            if (request.MallID < 1000 || request.ProductSkus.Count == 0 || string.IsNullOrWhiteSpace(request.PurchaseOrderNo))
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            var productIds = request.ProductSkus.Select(x => x.ProductID).Distinct().ToList();
            var propertyValueIds = request.ProductSkus.Select(x => x.PropertyValueIds).Distinct().ToList();
            var res = ProductBusiness.GetInstance.DeductInventory(request.MallID, request.PurchaseOrderNo, request.ProductSkus, productIds, propertyValueIds, request.OperatorID, request.OperatorName);
            if (res.Code != 1)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }
            return result;
        }

        public ResponseModel InventoryRecovery(YODStockRecoveryRequest request)
        {
            var result = new ResponseModel();
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.PurchaseOrderNo))
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            if (request.SkuList != null && request.SkuList.Count > 0 && request.SkuList.Any(x => !string.IsNullOrWhiteSpace(x.SkuID) && x.Stock <= 0))
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }
            var res = ProductBusiness.GetInstance.InventoryRecovery(request.MallID, request.PurchaseOrderNo, request.SkuList, request.OperatorID, request.OperatorName);
            if (res.Code != 1)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<YODGetProductInfoVO>> GetList(YODGetProductInfoRequest request)
        {
            var result = new ResponseModel<List<YODGetProductInfoVO>>();
            result.Data = new List<YODGetProductInfoVO>();
            if (request.MallID < 1000 || request.ProductIDs == null || request.ProductIDs.Count == 0)
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }

            var products = ProductBusiness.GetInstance.GetProductList(request.MallID, request.ProductIDs);
            var acts = CustomActivityBusiness.GetInstance.GetAct(request.MallID, request.ProductIDs);

            var productIds = products.Select(x => x.ID).ToList();

            var photos = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, PhotoType.ProductPhoto);
            foreach (var item in products)
            {
                var act = acts.FirstOrDefault(x => x.ProductID == item.ID);
                var m = new YODGetProductInfoVO();
                m.ProductID = item.ID;
                m.ProductName = item.Name;
                m.ProductCode = item.Code;
                m.ActType = (int)(act?.ActType ?? 0);
                m.Photo = photos.FirstOrDefault(x => x.RID == item.ID)?.Url ?? "";
                result.Data.Add(m);
            }
            return result;
        }
    }
}
