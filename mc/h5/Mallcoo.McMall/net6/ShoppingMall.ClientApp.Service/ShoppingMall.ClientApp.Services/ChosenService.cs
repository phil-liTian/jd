using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


namespace ShoppingMall.ClientApp.Service
{
    public class ChosenService
    {
        #region GetInstance

        private static Lazy<ChosenService> _instance = new Lazy<ChosenService>(() => new ChosenService());
        public static ChosenService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 商品分类 -  仓储
        /// </summary>
        CategoryCustomerRepository CategoryCustomerRep => RepositoryContainer.Resolve<CategoryCustomerRepository>();

        /// <summary>
        /// 首页精选商品
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public ResponseModel<ChosenList> GetList(long mid, long? cid)
        {
            ResponseModel<ChosenList> response = new ResponseModel<ChosenList>();

            //精选分类
            List<CustomerCategory> chosenCateList = ChosenBusiness.GetInstance.GetHomeChosenList(mid);
            //精选商品的分类
            List<ProductChosenCategory> productCateList = ChosenBusiness.GetInstance.GetChosenProductCategoryList(mid);
            //精选商品
            List<ProductChosen> productList = null;

            response.Data = new ChosenList() { ChosenCategoryList = new List<CustomerCategoryChosenItemSModel>() };

            if (cid.HasValue && cid > 0)
            {
                productCateList = productCateList.Where(x => x.ID == cid).ToList();
            }

            //获取商场相关信息
            response.Data.MallName = MallBusiness.GetInstance.GetMallName(mid);
            var mallconfig = MallConfigBusiness.GetInstance.GetByMallID(mid) ?? new MallConfig();
            #region 精选分类
            if (chosenCateList != null && chosenCateList.Count > 0)
            {
                #region 跳转组件 打开内容处理
                Mc.Mall.Service.ContractModel.GetSysfunctionUrlListResponse sysUrlResponse = null;
                var sysUrlRequest = new Mc.Mall.Service.ContractModel.GetSysfunctionUrlListRequest()
                {
                    MallID = mid,
                    SysfunctionResIDList = chosenCateList.Select(x => x.SysfunctionResID).ToList()
                };
                try
                {
                    sysUrlResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(sysUrlRequest);
                }
                catch (Exception)
                {

                }
                #endregion
                foreach (var chosenCate in chosenCateList)
                {
                    //跳转Url
                    Mc.Mall.Service.ContractModel.SysfunctionModel sysUrl = null;
                    if (sysUrlResponse != null && sysUrlResponse.Code == (int)Code.CodeEnum.Success && sysUrlResponse.Data != null)
                    {
                        sysUrl = sysUrlResponse.Data.FirstOrDefault(x => x.SysfunctionResID == chosenCate.SysfunctionResID);
                    }

                    response.Data.ChosenCategoryList.Add(new CustomerCategoryChosenItemSModel()
                    {
                        CustomerCategoryID = chosenCate.ID,
                        Name = chosenCate.Name,
                        Photo = (chosenCate.Picture == null ? "mc/6a/bd/nb/15-a7c1-4725-a5c7-13266ce4c729.png" : chosenCate.Picture),
                        IsSupportJumpOtherUrl = chosenCate.IsSupportJumpOtherUrl,
                        SysfunctionResUrl = sysUrl?.Url
                    });
                }
            }
            #endregion

            response.Data.ProductCategoryList = productCateList.Select(x => ModelConverter.ConvertObject<ProductChosenCategory, ChosenSModel>(x)).ToList();

            //精选商品（点击more按钮，不管首页展示打开还是关闭，都会显示）       
            var couponListForShopIds = PromotionBusiness.Instance.GetCouponByShopId(mid);

            #region 获取禁用商户
            //获取禁用商户列表
            var bannedShopIds = ShopBusiness.GetInstance.GetForbiddenShopIdByMallId(mid);
            #endregion

            //精选商品（点击more按钮，不管首页展示打开还是关闭，都会显示）       
            if (cid.HasValue && cid > 0)
            {
                productList = ChosenBusiness.GetInstance.GetChosenProductList(mid, cid.Value, true);

                response.Data.ProductList = productList.Select(x => ModelConverter.ConvertObject<ProductChosen, ProductChosenSModel>(x)).ToList();

                #region 获取销量

                var productIDList = response.Data.ProductList.Select(x => x.ItemID).Distinct().ToList();
                var tuple = ProductBusiness.GetInstance.GetSaleAndStoreCount(productIDList, bannedShopIds);
                var saleCountDic = tuple.Item1;
                if (tuple.Item2 != null && tuple.Item2.Count() > 0)
                {
                    response.Data.ProductList = response.Data.ProductList.Where(o => !tuple.Item2.Contains(o.ItemID)).ToList();
                }
                response.Data.ProductList.ForEach(x =>
                {
                    x.SaleCount = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item1 : 0;
                    x.StoreCount = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item2 : 0;
                    x.ShopID = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item3 : 0;
                    x.OnSaleStatus = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item4 : OnSaleStatus.OnSale;
                    if (mallconfig.HideMarkPrice)
                    {
                        x.MarketPrice = 0;
                    }
                });

                #endregion

                #region 推荐位 打开内容处理
                var sysUrlRequest2 = new Mc.Mall.Service.ContractModel.GetSysfunctionUrlListRequest()
                {
                    MallID = mid,
                    SysfunctionResIDList = response.Data.ProductList.Select(x => x.SysfunctionResID).Distinct().ToList()
                };

                Mc.Mall.Service.ContractModel.GetSysfunctionUrlListResponse sysUrlResponse2 = null;

                try
                {
                    sysUrlResponse2 = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(sysUrlRequest2);
                }
                catch (Exception)
                {
                }

                if (sysUrlResponse2.Code == (int)Code.CodeEnum.Success && sysUrlResponse2.Data != null)
                {
                    foreach (var product in response.Data.ProductList)
                    {
                        var sysUrl = sysUrlResponse2.Data.FirstOrDefault(x => x.SysfunctionResID == product.SysfunctionResID);
                        if (sysUrl == null) { continue; }
                        product.SysfunctionResUrl = sysUrl.Url;
                    }

                }
                GetProductPromotionCategory(mid, couponListForShopIds ?? new List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>>(), response.Data.ProductList ?? new List<ProductChosenSModel>());
                #endregion
            }
            else
            {
                productList = ChosenBusiness.GetInstance.GetChosenProductList(mid, response.Data.ProductCategoryList.Select(x => x.ID), false);

                #region 获取销量
                var productIDList = productList.Select(x => x.ItemID).Distinct().ToList();
                var tuple = ProductBusiness.GetInstance.GetSaleAndStoreCount(productIDList, bannedShopIds);
                var saleCountDic = tuple.Item1;

                #endregion

                if (productList != null)
                {
                    #region 获取推荐位

                    Mc.Mall.Service.ContractModel.GetSysfunctionUrlListResponse sysUrlResponse2 = null;

                    try
                    {
                        List<long> SysfunctionResIDList = productList.Select(x => x.SysfunctionResID).Distinct().ToList();
                        var sysUrlRequest2 = new Mc.Mall.Service.ContractModel.GetSysfunctionUrlListRequest()
                        {
                            MallID = mid,
                            SysfunctionResIDList = SysfunctionResIDList
                        };

                        sysUrlResponse2 = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(sysUrlRequest2);
                    }
                    catch (Exception ex)
                    {
                    }

                    #endregion

                    foreach (var productCategory in response.Data.ProductCategoryList)
                    {
                        //productCategory.DisplayOnIndexCount：精选商品 首页展示 数量 限制
                        productCategory.ProductChosenList = productList.Where(x => x.CategoryID == productCategory.ID).Take(productCategory.DisplayOnIndexCount).Select(x => ModelConverter.ConvertObject<ProductChosen, ProductChosenSModel>(x)).ToList();
                        //过滤被禁用商户得商品
                        if (tuple.Item2 != null && tuple.Item2.Count() > 0)
                        {
                            productCategory.ProductChosenList = productCategory.ProductChosenList.Where(o => !tuple.Item2.Contains(o.ItemID)).ToList();
                        }
                        productCategory.ProductChosenList.ForEach(x =>
                        {
                            x.SaleCount = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item1 : 0;
                            x.StoreCount = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item2 : 0;
                            x.ShopID = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item3 : 0;
                            x.OnSaleStatus = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item4 : OnSaleStatus.OnSale;
                            if (mallconfig.HideMarkPrice)
                            {
                                x.MarketPrice = 0;
                            }
                        });

                        #region 推荐位 打开内容处理

                        if (sysUrlResponse2 != null && sysUrlResponse2.Code == (int)Code.CodeEnum.Success && sysUrlResponse2.Data != null)
                        {
                            foreach (var product in productCategory.ProductChosenList)
                            {
                                var sysUrl = sysUrlResponse2.Data.FirstOrDefault(x => x.SysfunctionResID == product.SysfunctionResID);
                                if (sysUrl == null) { continue; }
                                product.SysfunctionResUrl = sysUrl.Url;
                            }
                        }
                        #endregion
                    }
                    #region 获取商品所有优惠种类
                    GetProductPromotion(mid, response, couponListForShopIds);
                    #endregion
                }
            }



            return response;
        }
        /// <summary>
        ///判断商品是否有优惠券
        /// </summary>
        /// <param name="Tuples"></param>
        /// <param name="shoppingCartSModels"></param>
        private void GetProductPromotionCategory(long mid, List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>> Tuples, List<ProductChosenSModel> sModels)
        {
            foreach (var item in Tuples)
            {
                foreach (var sModel in sModels)
                {
                    if (sModel.Type == ItemType.Product)
                    {
                        continue;
                    }
                    if (sModel.PromotionTypeList == null)
                    {
                        sModel.PromotionTypeList = new List<PromotionInfo>();
                    }
                    if (sModel.PromotionTypeList.Exists(o => o.PromotionType == PromotionCatetory.Promotion))
                    {
                        continue;
                    }
                    if (!ProductService.GetInstance.CheckCouponPromotion(item.Item1, sModel.ShopID, sModel.ItemID, item.Item2, item.Item3))
                    {
                        continue;
                    }
                    sModel.PromotionTypeList.Add(new PromotionInfo
                    {
                        PromotionType = PromotionCatetory.Promotion,
                        PromotionName = PromotionCatetory.Promotion.GetDescription()
                    });
                }
            }
            if (sModels != null && sModels.Count > 0)
            {
                GetProductMoneyOff(mid, sModels);

                GetProductGroupInfo(sModels);

                GetProductDisInfo(sModels);
            }
        }

        public ResponseModel<List<CustomerCategoryChosenItemSModel>> GetChosenCategoryList(long mallID, DeliveryChannelType platform)
        {
            ResponseModel<List<CustomerCategoryChosenItemSModel>> response = new ResponseModel<List<CustomerCategoryChosenItemSModel>>();

            #region 基础参数校验
            if (mallID <= 0)
            {
                response.Code = Code.CodeEnum.ParameterError;
                response.Message = "参数错误";
                return response;
            }
            #endregion

            List<CustomerCategory> chosenList = CategoryCustomerRep.GetChosenList(mallID, platform, 1, 999).ToList();
            if (chosenList == null || chosenList.Count == 0) { return response; }

            #region 跳转组件 打开内容处理
            Mc.Mall.Service.ContractModel.GetSysfunctionUrlListResponse sysUrlResponse = null;
            var sysUrlRequest = new Mc.Mall.Service.ContractModel.GetSysfunctionUrlListRequest()
            {
                MallID = mallID,
                SysfunctionResIDList = chosenList.Select(x => x.SysfunctionResID).ToList()
            };
            sysUrlResponse = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(sysUrlRequest);
            #endregion

            response.Data = new List<CustomerCategoryChosenItemSModel>();
            foreach (var chosen in chosenList)
            {
                //跳转Url
                Mc.Mall.Service.ContractModel.SysfunctionModel sysUrl = null;
                if (sysUrlResponse != null && sysUrlResponse.Code == (int)Code.CodeEnum.Success && sysUrlResponse.Data != null)
                {
                    sysUrl = sysUrlResponse.Data.FirstOrDefault(x => x.SysfunctionResID == chosen.SysfunctionResID);
                }

                response.Data.Add(new CustomerCategoryChosenItemSModel() { CustomerCategoryID = chosen.ID, Name = chosen.Name, Photo = chosen.Picture, IsSupportJumpOtherUrl = chosen.IsSupportJumpOtherUrl, SysfunctionResUrl = sysUrl?.Url });
            }

            return response;
        }

        /// <summary>
        /// 获取商品的所有优惠
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="response"></param>
        /// <param name="couponListForShopIds"></param>
        private void GetProductPromotion(long mid, ResponseModel<ChosenList> response, List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>> couponListForShopIds)
        {
            var _productChosenSModelList = new List<ProductChosenSModel>();

            //获取券优惠 满减优惠
            _productChosenSModelList = response.Data.ProductCategoryList.SelectMany(o => o.ProductChosenList).ToList();
            GetProductPromotionCategory(mid, couponListForShopIds ?? new List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>>(), _productChosenSModelList ?? new List<ProductChosenSModel>());

            foreach (var item in response.Data.ProductCategoryList)
            {
                if (item.ProductChosenList == null || item.ProductChosenList.Count == 0)
                {
                    continue;
                }
                foreach (var it in item.ProductChosenList)
                {
                    var info = _productChosenSModelList.FirstOrDefault(o => o.ID == it.ID);
                    it.PromotionTypeList = info.PromotionTypeList;
                }
            }
        }

        /// <summary>
        /// 获取满减优惠
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shoppingCartSModels"></param>
        private void GetProductMoneyOff(long mallID, List<ProductChosenSModel> shoppingCartSModels)
        {
            var list = MoneyOffBusiness.GetInstance.GetCurrent(mallID);
            if (list == null || list.Count == 0)
                return;
            var moneyOffDiscountList = list.SelectMany(o => o.MoneyOffDiscountList);
            shoppingCartSModels.ForEach(item =>
            {
                item.PromotionTypeList = item.PromotionTypeList ?? new List<PromotionInfo>();
                foreach (var x in moneyOffDiscountList)
                {
                    if (item.ShopID == RepositoryConfig.VirtulShopID)
                    {
                        continue;
                    }

                    if (x.JoinType == MoneyOffJoinType.AllShop)
                    {
                        item.PromotionTypeList.Add(new PromotionInfo
                        {
                            PromotionType = PromotionCatetory.MoneyOff,
                            PromotionName = PromotionCatetory.MoneyOff.GetDescription()
                        });
                        break;

                    }
                    else if (x.JoinType == MoneyOffJoinType.PartShop && x.Items.Select(o => o.ShopId).Contains(item.ShopID))
                    {
                        item.PromotionTypeList.Add(new PromotionInfo
                        {
                            PromotionType = PromotionCatetory.MoneyOff,
                            PromotionName = PromotionCatetory.MoneyOff.GetDescription()
                        });
                    }
                    else if (x.JoinType == MoneyOffJoinType.ApplyProduct && x.Items.Select(o => o.ProductId).Contains(item.ID))
                    {
                        item.PromotionTypeList.Add(new PromotionInfo
                        {
                            PromotionType = PromotionCatetory.MoneyOff,
                            PromotionName = PromotionCatetory.MoneyOff.GetDescription()
                        });
                        break;
                    }
                }
                //去重
                item.PromotionTypeList = item.PromotionTypeList.Distinct().ToList();
            });
        }

        /// <summary>
        /// 判断商品是否有拼团
        /// </summary>
        /// <param name="shoppingCartSModels"></param>
        private void GetProductGroupInfo(List<ProductChosenSModel> shoppingCartSModels)
        {
            var pids = shoppingCartSModels.Select(x => x.ItemID).ToList();

            var gItems = GroupBusiness.GetInstance.GetValidGItemsByPIDs(pids);
            if (gItems == null || gItems.Count == 0)
                return;

            var gItemDic = gItems.GroupBy(x => x.ItemID).ToDictionary(x => x.Key);

            foreach (var item in gItemDic)
            {
                ProductChosenSModel pSModel = shoppingCartSModels.FirstOrDefault(x => x.ItemID == item.Key);

                if (pSModel != null)
                {
                    PromotionInfo promotionInfo = new PromotionInfo()
                    {
                        PromotionType = PromotionCatetory.Group,
                        RefId = item.Value.FirstOrDefault().GAID,
                        PromotionName = "拼团"
                    };
                    pSModel.PromotionTypeList = pSModel.PromotionTypeList ?? new List<PromotionInfo>();

                    pSModel.PromotionTypeList.Add(promotionInfo);
                }
            }
        }

        /// <summary>
        /// 判断商品是否有分销推广
        /// </summary>
        /// <param name="shoppingCartSModels"></param>
        private void GetProductDisInfo(List<ProductChosenSModel> shoppingCartSModels)
        {
            var pids = shoppingCartSModels.Select(x => x.ItemID).ToList();

            var disItems = DistributionBusiness.GetInstance.GetValidDisItemsByPIDs(pids);
            if (disItems == null || disItems.Count == 0)
                return;

            var gItemDic = disItems.GroupBy(x => x.ProductID).ToDictionary(x => x.Key);

            foreach (var item in gItemDic)
            {
                ProductChosenSModel pSModel = shoppingCartSModels.FirstOrDefault(x => x.ItemID == item.Key);

                if (pSModel != null)
                {
                    PromotionInfo promotionInfo = new PromotionInfo()
                    {
                        PromotionType = PromotionCatetory.None,
                        RefId = item.Value.FirstOrDefault().DAID,
                        PromotionName = "推广"
                    };
                    pSModel.PromotionTypeList = pSModel.PromotionTypeList ?? new List<PromotionInfo>();

                    pSModel.PromotionTypeList.Add(promotionInfo);
                }
            }
        }



        #region 页面管理  组件接口

        /// <summary>
        /// 获取指定聚合分类下的商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<ChosenModel> GetChosenProducts(GetChosenProductsRequest request)
        {

            ResponseModel<ChosenModel> response = new ResponseModel<ChosenModel>();
            response.Data = new ChosenModel();
            response.Data.ProductList = new List<ProductChosenSModel>();
            if (request.PageIndex <= 0) {
                request.PageIndex = 1;
            }
            var chosenTuple = ChosenBusiness.GetInstance.GetChosenProducts(request.MallId, request.CId, request.PageSize, request.PageIndex);
            if (chosenTuple.Item1 == null)
            {
                return response;
            }
            response.Data.CategoryName = chosenTuple.Item1.Name;
            response.Data.DecoratePhoto = chosenTuple.Item1.Photo_Decorate;
            if (chosenTuple.Item2 == null || chosenTuple.Item2.Count == 0)
            {
                return response;
            }
            var mallconfig = MallConfigBusiness.GetInstance.GetByMallID(request.MallId) ?? new MallConfig();
            var productList = chosenTuple.Item2;
            response.Data.ProductList = productList.Select(x => ModelConverter.ConvertObject<ProductChosen, ProductChosenSModel>(x)).ToList();

            #region 获取销量
            var productIDList = response.Data.ProductList.Select(x => x.ItemID).Distinct().ToList();
            //获取禁用商户列表
            var bannedShopIds = ShopBusiness.GetInstance.GetForbiddenShopIdByMallId(request.MallId);
            var tuple = ProductBusiness.GetInstance.GetSaleAndStoreCount(productIDList, bannedShopIds);
            var saleCountDic = tuple.Item1;
            if (tuple.Item2 != null && tuple.Item2.Count() > 0)
            {
                response.Data.ProductList = response.Data.ProductList.Where(o => !tuple.Item2.Contains(o.ItemID)).ToList();
            }
            response.Data.ProductList.ForEach(x =>
            {
                x.SaleCount = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item1 : 0;
                x.StoreCount = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item2 : 0;
                x.ShopID = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item3 : 0;
                x.OnSaleStatus = saleCountDic.ContainsKey(x.ItemID) ? saleCountDic[x.ItemID].Item4 : OnSaleStatus.OnSale;
                x.PhotoDefault = ImageUtility.GetPhotoUrl(x.Photo);
                x.MarketPrice = mallconfig.HideMarkPrice ? 0 : x.MarketPrice;
            });

            #endregion

            #region 推荐位 打开内容处理
            var sysResIDs = response.Data.ProductList.Where(x => x.SysfunctionResID != 0).Select(x => x.SysfunctionResID).Distinct().ToList();
            if (sysResIDs.Count > 0)
            {
                Mc.Mall.Service.ContractModel.GetSysfunctionUrlListResponse sysUrlResponse2 = null;
                sysUrlResponse2 = GetSysUrlResponse(request.MallId, sysResIDs);
                if (sysUrlResponse2 != null && sysUrlResponse2.Code == (int)Code.CodeEnum.Success && sysUrlResponse2.Data != null)
                {
                    foreach (var product in response.Data.ProductList)
                    {
                        var sysUrl = sysUrlResponse2.Data.FirstOrDefault(x => x.SysfunctionResID == product.SysfunctionResID);
                        if (sysUrl == null) { continue; }
                        product.SysfunctionResUrl = sysUrl.Url;
                    }

                }
            }
            #endregion

            #region 获取营销活动信息
            var couponListForShopIds = PromotionBusiness.Instance.GetCouponByShopId(request.MallId);
            GetProductPromotionCategory(request.MallId, couponListForShopIds ?? new List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>>(), response.Data.ProductList ?? new List<ProductChosenSModel>());
            #endregion

            return response;
        }

        /// <summary>
        /// 获取SysfunctionUrlListResponse
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="sysResIDs"></param>
        /// <returns></returns>
        private Mc.Mall.Service.ContractModel.GetSysfunctionUrlListResponse GetSysUrlResponse(long mallId, List<long> sysResIDs)
        {
            try
            {
                var sysUrlRequest2 = new Mc.Mall.Service.ContractModel.GetSysfunctionUrlListRequest()
                {
                    MallID = mallId,
                    SysfunctionResIDList = sysResIDs
                };
                return Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(sysUrlRequest2);
            }
            catch (Exception)
            {

                return null;
            }

        }
        #endregion
    }
}
