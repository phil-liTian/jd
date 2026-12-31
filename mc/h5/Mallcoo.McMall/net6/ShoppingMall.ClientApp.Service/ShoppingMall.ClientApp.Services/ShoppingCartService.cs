using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI;
using Repository.IEntity;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.ThirdProduct;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Product;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Model.GIS;
using ShoppingMall.Web.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 购物车
    /// </summary>
    public class ShoppingCartService
    {
        #region GetInstance
        private static Lazy<ShoppingCartService> _instance = new Lazy<ShoppingCartService>(() => new ShoppingCartService());

        public static ShoppingCartService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        UserAddressRepository userAddressRep => RepositoryContainer.Resolve<UserAddressRepository>();
        PlatformBrokerageConfigRepository platformBrokerageConfigRep=> RepositoryContainer.Resolve<PlatformBrokerageConfigRepository>();
        #endregion


        #region 一键清理购物车中失效的商品
        /// <summary>
        /// 一键清理购物车中失效的商品
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public ResponseModel OneClearFail(long mallID, long userID)
        {
            ResponseModel response = new ResponseModel();

            #region 基础参数校验
            if (mallID <= 0 || userID <= 0)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = response.Code.GetDescription();
                return response;
            }
            #endregion

            //购物车列表
            var shopCartList = ShoppingCartBusiness.GetInstance.GetList(userID, mallID, Status.Normal, sourceType: CartSourceType.Normal).ToList();
            if (shopCartList.Count == 0) { return response; }

            #region 购物车中相关 ids 处理
            var productIds = shopCartList.Select(x => x.ProductID).ToList();
            var propertyValueIds = shopCartList.Select(x => x.PropertyValueIds).ToList();
            #endregion

            //获取对应的商品信息
            var productList = ProductBusiness.GetInstance.GetListByIds(productIds);
            //获取对应规格数据
            List<ProductSpec> productSpecList = ProductBusiness.GetInstance.GetListByPropertyValueIds(propertyValueIds, productIds);

            //需要删除的购物车实体集合
            List<long> shopCartIDList = new List<long>();

            //获取禁用商户列表
            var bannedShopIds = ShopBusiness.GetInstance.GetForbiddenShopId(mallID, productList.Select(o => o.ShopID).ToList());
            foreach (var shopCart in shopCartList)
            {
                #region 商品可购买状态验证
                Product product = productList.FirstOrDefault(x => x.ID == shopCart.ProductID);
                if (product == null || product.Status != Status.Normal || ProductHelper.GetSaleStatus(product.OnSaleStatus, product.PutawayStartTime, product.PutawayEndTime) != OnSaleStatus.OnSale || bannedShopIds.Contains(product.ShopID))
                {
                    shopCartIDList.Add(shopCart.ID);
                    continue;
                }
                #endregion

                if (product.MallID != mallID && product.GroupID == 0) {
                    shopCartIDList.Add(shopCart.ID);
                    continue;
                }

                #region 规格相关验证
                ProductSpec spec = productSpecList.FirstOrDefault(x => x.ProductID == shopCart.ProductID && x.PropertyValueIds == shopCart.PropertyValueIds);
                if (spec == null || !spec.IsSale || spec.StoreCount <= 0)
                {
                    shopCartIDList.Add(shopCart.ID);
                    continue;
                }
                #endregion
            }
            if (productList.Exists(x => x.GroupID > 0 && x.MallID != mallID))
            {
                var mallconfig = MallConfigBusiness.GetInstance.GetByCache(mallID) ?? new Entity.MallConfig();
                if (!mallconfig.IsUseGroup)
                {
                    ShoppingCartBusiness.GetInstance.DeleteByGroupID(mallID, userID, mallconfig.GroupID);
                }
                else
                {
                    var channelIds = platformBrokerageConfigRep.GetChannelByGroupID(mallconfig.GroupID, mallID);
                    if (channelIds.Count > 0 && productList.Exists(x => x.MallID != mallID && channelIds.Contains(x.ChannelID)))
                    {
                        productIds = productList.Where(x => x.MallID != mallID && channelIds.Contains(x.ChannelID)).Select(x => x.ID).ToList();
                        shopCartIDList.AddRange(shopCartList.Where(x => productIds.Contains(x.ProductID)).Select(x => x.ID).ToList());
                    }
                }
            }
            #region 删除失效商品的购物车数据
            if (shopCartIDList.Count > 0)
            {
                ShoppingCartBusiness.GetInstance.UpdateStatus(userID, shopCartIDList);
            }
            #endregion
            
            return response;
        }
        #endregion

        #region 获取购物车中列表Model
        /// <summary>
        /// 获取购物车中列表Model
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="supportSeckill">兼容旧版本小程序及h5处理</param>
        /// <returns></returns>
        public ShoppingCartResponse GetShoppingCartModelList(long uid, long mallId, bool supportSeckill = false, CartSourceType sourceType = CartSourceType.Normal)
        {
            //购物车列表
            var shopCartList = ShoppingCartBusiness.GetInstance.GetList(uid, mallId, Status.Normal, sourceType).ToList();

            if (shopCartList.Count == 0) { return new ShoppingCartResponse(); }
            #region 购物车中相关 ids 处理
            var temp = shopCartList.Select(x => new { x.PropertyValueIds, x.ProductID, x.ShopID }).ToList();
            var productIds = new List<long>(temp.Count);
            var propertyValueIds = new List<string>(temp.Count);
            var shopIds = new List<long>(temp.Count);
            foreach (var i in temp)
            {
                productIds.Add(i.ProductID);
                propertyValueIds.Add(i.PropertyValueIds);
                shopIds.Add(i.ShopID);
            }
            shopIds = shopIds.Distinct().ToList();
            #endregion


            //获取购物车中对应的商品规格和实卖价
            List<ProductSpec> productSpecList = ProductBusiness.GetInstance.GetListByPropertyValueIds(propertyValueIds, productIds);
            List<long> productSpecIDList = productSpecList.Select(x => x.ID).ToList();
            //获取规格对应的实卖价
            List<ProductSpecExpenses> productSpecExpensesList = ProductBusiness.GetInstance.GetListByIdsAndExpensesType(mallId, productSpecIDList);
            //商品规格对象转换
            List<ProductSpecSModel> productSpecSModelList = productSpecList.Select(x => ModelConverter.ConvertObject<ProductSpec, ProductSpecSModel>(x)).ToList();
            foreach (var productSpec in productSpecSModelList)
            {
                ProductSpecExpenses specExpenses = productSpecExpensesList.FirstOrDefault(x => x.ProductSpecID == productSpec.ID);
                if (specExpenses != null)
                {
                    productSpec.Price = specExpenses.Price;
                    productSpec.Points = specExpenses.Points;
                }
            }

            //获取对应的商品信息
            var productList = ProductBusiness.GetInstance.GetListByIds(productIds);
            var skuPhotos = ProductBusiness.GetInstance.GetSkuPhoto(productIds);
            //获取对应的商户信息
            var shopList = ShopBusiness.GetInstance.GetListByIds(shopIds, mallId);
            //获取商品封面图片
            var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);

            //购物车对象转换
            ShoppingCartResponse shoppingCartResponse = new ShoppingCartResponse
            {
                ShoppingCartList = shopCartList.Select(x => ModelConverter.ConvertObject<ShoppingCart, ShoppingCartSModel>(x)).ToList()
            };

            #region 秒杀库存相关
            List<string> propertyValueIdsList = new List<string>();
            List<long> specIDs = new List<long>();
            List<SeckillPricesSModel> seckillPrices = new List<SeckillPricesSModel>();
            List<ProductSpecExpenses> specExps = new List<ProductSpecExpenses>();

            // 兼容旧版本小程序及h5处理
            if (supportSeckill)
            {
                // 自动获取最新可用秒杀价
                propertyValueIdsList = shoppingCartResponse.ShoppingCartList.Select(t => t.PropertyValueIds).ToList();
                seckillPrices = SeckillBusiness.GetInstance.GetCurSeckillPrices(mallId, propertyValueIdsList);
                specIDs = seckillPrices.Select(t => t.SpecID).ToList();
                //获取规格对应的实卖价
                specExps = ProductBusiness.GetInstance.GetListByIdsAndExpensesType(mallId, specIDs);
            }
            #endregion

            var shopBaseConfigList = ShopBaseConfigBusiness.GetInstance.GetListByShopIds(mallId, shopIds);

            foreach (var shopCartModel in shoppingCartResponse.ShoppingCartList)
            {
                #region 实卖价及剩余库存处理
                var productSpecSModel_S = productSpecSModelList.Where(x => x.PropertyValueIds == shopCartModel.PropertyValueIds && x.ProductID == shopCartModel.ProductID).FirstOrDefault();
                if (productSpecSModel_S != null)
                {
                    shopCartModel.Price = productSpecSModel_S.Price;
                    shopCartModel.Bonus = productSpecSModel_S.Points;
                    shopCartModel.StoreCount = productSpecSModel_S.StoreCount;
                    shopCartModel.SkuCode = productSpecSModel_S.Code;
                }
                #endregion

                #region 商品 基本信息处理
                //获取禁用商户列表
                var bannedShopIds = ShopBusiness.GetInstance.GetForbiddenShopId(mallId, shopIds);

                var product_S = productList.FirstOrDefault(x => x.ID == shopCartModel.ProductID);


                if (product_S != null)
                {
                    //商品名称
                    shopCartModel.ProductName = product_S.Name;
                    //商品市场价
                    shopCartModel.MarketPrice = product_S.MarketPrice;
                    //商品是否限购
                    shopCartModel.HasQtyLimit = product_S.HasQtyLimit;
                    //商品限购数量
                    shopCartModel.QtyLimit = ProductBusiness.GetInstance.GetQtyLimit(product_S.HasQtyLimit, product_S.QtyLimit, product_S.QtyLimitType, product_S.PeriodLimitType, product_S.StoreCount, mallId, uid, product_S.ID);
                    //商品计费方式
                    shopCartModel.ExpensesType = product_S.ExpensesType;
                    //上架状态
                    shopCartModel.OnSaleStatus = bannedShopIds.Contains(product_S.ShopID) ? OnSaleStatus.Offline : ProductHelper.GetSaleStatus(product_S.OnSaleStatus, product_S.PutawayStartTime, product_S.PutawayEndTime);
                    //启用状态
                    shopCartModel.Status = product_S.Status;
                    //集团公共库
                    //if (product_S.MallID != mallId && product_S.GroupID == 0 && product_S.ShopID> RepositoryConfig.VirtulShopID) {
                    //    shopCartModel.Status = Status.Deleted;
                    //}
                    //商品类型
                    shopCartModel.ProductSource3TP = product_S.ProductSource3TP;
                    //秒杀相关
                    if (supportSeckill)
                    {
                        // 有秒杀价的
                        var seckillSku = seckillPrices.FirstOrDefault(t => t.PropertyValueIds == shopCartModel.PropertyValueIds);
                        if (seckillSku != null)
                        {
                            var specExp = specExps.FirstOrDefault(t => t.ProductSpecID == seckillSku.SpecID);
                            if (specExp != null)
                            {
                                // 标记为当前秒杀
                                SeckillBusiness.GetInstance.SetCurSeckillInfo(shopCartModel, seckillSku);

                                // 设置秒杀价格为sku支付价
                                shopCartModel.Price = seckillSku.SeckillPrice;

                                // 设置秒杀时划线价
                                shopCartModel.MarketPrice = specExp.SumPrice;

                                // 可节省金额
                                shopCartModel.DiscountPrice = shopCartModel.Price - shopCartModel.MarketPrice;

                                // 设置支付积分为0
                                shopCartModel.Bonus = 0;

                                //设置秒杀库存
                                shopCartModel.StoreCount = seckillSku.SeckillStock;

                                //涉及到秒杀库存 商品限购数量需要重新计算
                                shopCartModel.QtyLimit = ProductBusiness.GetInstance.GetQtyLimit(product_S.HasQtyLimit, product_S.QtyLimit, product_S.QtyLimitType, product_S.PeriodLimitType, shopCartModel.StoreCount, mallId, uid, product_S.ID);
                            }
                        }
                    }
                }
                #endregion

                //商户名
                var shop_S = shopList.FirstOrDefault(x => x.ID == shopCartModel.ShopID);
                if (shop_S != null) { shopCartModel.ShopName = shop_S.Name; }

                #region 商品封面图片

                var pvId = shopCartModel.PropertyValueIds?.Split(",")[0] ?? "";
                long.TryParse(pvId, out long longPvId);
                var skuPhoto = skuPhotos.FirstOrDefault(x => x.ProductID == shopCartModel.ProductID && x.ID == longPvId);
                if (!string.IsNullOrWhiteSpace(skuPhoto?.ImgUrl ?? ""))
                {
                    shopCartModel.Photo = ImageUtility.GetPhotoUrl(skuPhoto.ImgUrl);
                }
                else
                {
                    var photo_S = photoList.Where(x => x.RID == shopCartModel.ProductID).FirstOrDefault();
                    if (photo_S != null)
                    {
                        shopCartModel.Photo = ImageUtility.GetPhotoUrl(photo_S.Url);
                    }
                }
                #endregion

                #region 无规格值特殊处理
                if (shopCartModel.PropertyValueIds == null)
                {
                    shopCartModel.PropertyValueIds = "";
                }
                if (shopCartModel.PropertyValueNames == null)
                {
                    shopCartModel.PropertyValueNames = "";
                }
                #endregion

                var shopBaseConfig = shopBaseConfigList.FirstOrDefault(x => x.ShopID == shopCartModel.ShopID) ?? new Entity.Other.ShopBaseConfig();
                var tup = ShopService.GetInstance.GetCloseTimeDes(shopBaseConfig);
                shopCartModel.CloseType = tup.Item1;

            }

            #region 获取商品优惠种类
            var couponListForShopIds = PromotionBusiness.Instance.GetCouponByShopId(mallId);
            GetProductPromotionCategory(couponListForShopIds, shoppingCartResponse.ShoppingCartList ?? new List<ShoppingCartSModel>());
            GetProductMoneyOff(mallId, shoppingCartResponse.ShoppingCartList ?? new List<ShoppingCartSModel>());
            GetProductMedal(mallId, shoppingCartResponse.ShoppingCartList ?? new List<ShoppingCartSModel>());
            #endregion

            #region 获取商城是否开启积分动态抵扣 

            var mallconfig = MallConfigBusiness.GetInstance.GetByMallID(mallId);
            //如果商场开启支持积分动态抵扣 c端不需要校验积分是否足够
            if (mallconfig != null)
            {
                shoppingCartResponse.CheckBonus = !mallconfig.IsSupportPointDeduction;
            }
            #endregion
            return shoppingCartResponse;
        }

        /// <summary>
        ///判断商品是否有优惠券
        /// </summary>
        /// <param name="Tuples"></param>
        /// <param name="shoppingCartSModels"></param>
        private void GetProductPromotionCategory(List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>> Tuples, List<ShoppingCartSModel> shoppingCartSModels)
        {
            foreach (var item in Tuples)
            {
                foreach (var sModel in shoppingCartSModels)
                {
                    if (sModel.PromotionTypeList == null)
                    {
                        sModel.PromotionTypeList = new List<PromotionInfo>();
                    }
                    if (sModel.PromotionTypeList.Exists(o => o.PromotionType == PromotionCatetory.Promotion))
                    {
                        continue;
                    }
                    if (!ProductService.GetInstance.CheckCouponPromotion(item.Item1, sModel.ShopID, sModel.ProductID, item.Item2, item.Item3))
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
        }
        /// <summary>
        /// 判断商品是否有满减优惠
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shoppingCartSModels"></param>
        private void GetProductMoneyOff(long mallID, List<ShoppingCartSModel> shoppingCartSModels)
        {
            var list = MoneyOffBusiness.GetInstance.GetCurrent(mallID);
            if (list == null || list.Count == 0)
                return;
            shoppingCartSModels.ForEach(item =>
            {
                item.PromotionTypeList = item.PromotionTypeList ?? new List<PromotionInfo>();
                foreach (var m in list)
                {
                    foreach (var x in m.MoneyOffDiscountList)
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
                                PromotionName = GetMoneyOffDesc(m.MoneyOffType, x),
                                RefId = m.ID
                            });
                        }
                        else if (x.JoinType == MoneyOffJoinType.PartShop && x.Items.Select(o => o.ShopId).Contains(item.ShopID))
                        {
                            item.PromotionTypeList.Add(new PromotionInfo
                            {
                                PromotionType = PromotionCatetory.MoneyOff,
                                PromotionName = GetMoneyOffDesc(m.MoneyOffType, x),
                                RefId = m.ID
                            });
                        }
                        else if (x.JoinType == MoneyOffJoinType.ApplyProduct && x.Items.Select(o => o.PropertyValueIds).Contains(item.PropertyValueIds))
                        {
                            item.PromotionTypeList.Add(new PromotionInfo
                            {
                                PromotionType = PromotionCatetory.MoneyOff,
                                PromotionName = GetMoneyOffDesc(m.MoneyOffType, x),
                                RefId = m.ID
                            });
                        }
                    }
                }

                //去重
                item.PromotionTypeList = item.PromotionTypeList.Distinct().ToList();

            });
        }

        /// <summary>
        /// 获取满减描述
        /// </summary>
        /// <param name="discount"></param>
        /// <returns></returns>
        private string GetMoneyOffDesc(MoneyOffType moneyOffType, MoneyOffDiscount discount)
        {
            return new ProductService().GetMoneyOffDesc(moneyOffType, discount);
        }

        /// <summary>
        /// 获取勋章优惠
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shoppingCartSModels"></param>
        private void GetProductMedal(long mid, List<ShoppingCartSModel> productSModels)
        {
            var skuIds = productSModels.Select(x => x.PropertyValueIds).ToList();
            var shopIds = productSModels.Select(x => x.ShopID).ToList();
            var activities = PromotionBusiness.Instance.GetMedalActivites(mid, skuIds, shopIds, new List<MedalRuleType> { MedalRuleType.Promotion, MedalRuleType.VipPromotion });
            if (activities.Count == 0)
            {
                return;
            }
            var rules = PromotionBusiness.Instance.GetActivityRules(mid, activities.Select(x => x.ID).ToList());
            foreach (var item in productSModels)
            {
                var act = activities.FirstOrDefault(x => (x.JoinItems.Any(t => t.SkuId == item.PropertyValueIds) && x.JoinType == MedalJoinType.Product) ||
                (x.JoinItems.Any(t => t.ShopId == item.ShopID) && x.JoinType == MedalJoinType.Shop));
                if (act != null)
                {
                    var extent = new PromotionExtent();
                    extent.PropertyValueIds = new List<string> { item.PropertyValueIds };
                    var _rules = rules.Where(x => x.ActivityId == act.ID).ToList();
                    var promotionDescList = new List<string>();
                    foreach (var rule in _rules)
                    {
                        promotionDescList.Add(PromotionBusiness.Instance.GetRuleDescription(rule));
                    }

                    item.PromotionTypeList.Add(new PromotionInfo
                    {
                        PromotionType = PromotionCatetory.Medal,
                        PromotionName = string.Join(";", promotionDescList),
                        RefId = act.ID,
                        Extent = extent
                    });
                }
            }
        }


        /// <summary>
        /// 获取购物车中列表Model
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="supportSeckill">兼容旧版本小程序及h5处理</param>
        /// <returns></returns>
        public ShoppingCartResponse GetShoppingCartModelListExt(long uid, long mallId, bool supportSeckill = false, CartSourceType sourceType = CartSourceType.Normal, DeliveryChannelType platform = 0, ServiceModel.Product.UserLocalModel request = null)
        {
            //抖音小程序平台不展示 购物车数据
            if (platform == DeliveryChannelType.TiktokApplet)
            {
                return new ShoppingCartResponse();
            }
            var list = GetShoppingCartModelList(uid, mallId, supportSeckill, sourceType);

            if (list == null || list.ShoppingCartList == null || list.ShoppingCartList.Count == 0) { return list; }


            // 自动获取最新可用秒杀价
            var propertyValueIdsList = list.ShoppingCartList.Select(t => t.PropertyValueIds).ToList();
            var seckillPrices = SeckillBusiness.GetInstance.GetCurSeckillPrices(mallId, propertyValueIdsList);
            var specIDs = seckillPrices.Select(t => t.SpecID).ToList();

            //获取规格对应的实卖价
            var specExps = ProductBusiness.GetInstance.GetListByIdsAndExpensesType(mallId, specIDs);

            foreach (var skuSModel in list.ShoppingCartList)
            {
                // 有秒杀价的
                var seckillSku = seckillPrices.FirstOrDefault(t => t.PropertyValueIds == skuSModel.PropertyValueIds);
                if (seckillSku == null)
                {
                    continue;
                }
                var specExp = specExps.FirstOrDefault(t => t.ProductSpecID == seckillSku.SpecID);
                if (specExp == null)
                {
                    continue;
                }

                // 标记为当前秒杀
                SeckillBusiness.GetInstance.SetCurSeckillInfo(skuSModel, seckillSku);

                // 设置秒杀价格为sku支付价
                skuSModel.Price = seckillSku.SKPrice;

                // 设置秒杀时划线价
                skuSModel.MarketPrice = specExp.SumPrice;

                // 可节省金额
                skuSModel.DiscountPrice = skuSModel.Price - skuSModel.MarketPrice;

                // 设置支付积分为0
                skuSModel.Bonus = seckillSku.SKPoints;

                //设置秒杀库存
                skuSModel.StoreCount = seckillSku.SeckillStock;
            }

            GetStockByThird(list, uid, request);
            return list;
        }

        /// <summary>
        /// 获取第三方库存
        /// </summary>
        /// <param name="list"></param>
        /// <param name="uid"></param>
        /// <param name="request"></param>
        private void GetStockByThird(ShoppingCartResponse list, long uid, UserLocalModel request)
        {
            if (request == null)
            {
                return;
            }
            var vopProductList = list.ShoppingCartList.Where(x => x.ProductSource3TP == ProductSource3TP.JDVOP && x.StoreCount > 0).ToList();
            if (vopProductList.Count == 0)
            {
                return;
            }
            if (!ThirdProductFactory.GetInstance.HandleDict.ContainsKey(ProductSource3TP.JDVOP))
            {
                return;
            }
            var service = ThirdProductFactory.GetInstance.HandleDict[ProductSource3TP.JDVOP];
            UserAddress userAddress = new UserAddress
            {
                Province = request.Province,
                City = request.City,
                District = request.District,
                Town = request.Town
            };
            if (request.UserAddressID > 0)
            {
                userAddress = userAddressRep.GetByUidAndId(uid, request.UserAddressID);
            }
            var res = service.CheckSkuStock(vopProductList.Select(x => new Business.ThirdProduct.Model.CheckProductStockModel
            {
                SkuCode = x.SkuCode,
                SkuNum = x.Quantity
            }).ToList(), userAddress);
            //报错不处理
            if (res.Code != Code.CodeEnum.Success)
            {
                return;
            }
            foreach (var item in res.Data)
            {
                var sku = vopProductList.FirstOrDefault(x => x.SkuCode == item.SkuCode);
                sku.StoreCount = (long)item.SkuNum;
            }
        }

        #endregion

        /// <summary>
        /// 根据用户、商品ID 及 商品属性 获取该用户在该商品下单的购物车列表
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds">规格属性ids</param>
        /// <param name="s"></param>
        /// <returns></returns>
        public int GetListCount(long uid, long mid, long productId, string propertyValueIds, CartSourceType sourceType = CartSourceType.Normal)
        {
            return ShoppingCartBusiness.GetInstance.GetListCountByWhere(uid, mid, productId, propertyValueIds, Status.Normal, sourceType: sourceType);
        }

        /// <summary>
        /// 获取购物车商品数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public long ItemCount(long mallId, long uid, CartSourceType sourceType = CartSourceType.Normal)
        {
            return ShoppingCartBusiness.GetInstance.ItemCount(uid, mallId, Status.Normal, sourceType);
        }

        /// <summary>
        /// 更新数量
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="id"></param>
        /// <param name="increment"></param>
        /// <returns></returns>
        public ResponseModel<int> UpdateQuantity(long mallID, long uid, long id, int quantity)
        {
            ResponseModel<int> response = new ResponseModel<int>();

            if (mallID > 0)
            {
                ResponseModel checkResponse = CheckQuantity(mallID, uid, id, quantity);

                //做修改检查
                if (checkResponse.Code != CodeEnum.Success)
                {
                    response.Code = checkResponse.Code;
                    response.Message = checkResponse.Message;
                    return response;
                }
            }
            //更新当前操作购物车的购买数量
            Result result = ShoppingCartBusiness.GetInstance.UpdateQuantity(uid, id, quantity);

            response.Code = result.Code;
            response.Message = result.Message;
            response.Data = quantity;
            return response;
        }

        #region 删除购物车中指定的一条商品数据
        /// <summary>
        /// 删除购物车中指定的一条商品数据
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="id">购物车数据ID</param>
        /// <returns></returns>
        public ResponseModel UpdateStatus(long uid, string ids)
        {
            ResponseModel response = new ResponseModel();
            var idList = new List<long>();

            if (!string.IsNullOrWhiteSpace(ids))
            {
                try
                {
                    idList = ids.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                }
                catch { }
            }

            if (idList == null || idList.Count == 0)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "参数错误";
            }
            var result = ShoppingCartBusiness.GetInstance.UpdateStatus(uid, idList);
            response.Code = result.Code;
            response.Message = result.Message;
            return response;
        }
        #endregion

        #region 更新购物车中的商品规格
        /// <summary>
        /// 更新购物车中的商品规格
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <param name="productID">商品ID</param>
        /// <param name="id">购物车中数据主键ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="propertyValueIds">选择规格ID</param>
        /// <param name="quantity">要更改的数量</param>
        /// <returns></returns>
        public ResponseModel UpdateSku(long mallID, long shopID, long productID, long id, long userID, string propertyValueIds, int quantity)
        {
            ResponseModel response = new ResponseModel();

            //查询是否存在相关规格的购物车
            var exsitShoppingCarts = ShoppingCartBusiness.GetInstance.GetExistingShoppingCart(userID, mallID, id, productID, propertyValueIds);

            //保存切换目标规格的分销信息
            var distributerNo = "";
            long daID = 0;
            if (exsitShoppingCarts.Count > 0)
            {
                quantity += exsitShoppingCarts.Sum(x => x.Quantity);//需要合并已经存在购物车的数量
                distributerNo = exsitShoppingCarts.FirstOrDefault().DistributerNo;
                daID = exsitShoppingCarts.FirstOrDefault().DAID;
            }

            ResponseModel<Tuple<Product, ProductSpec>> checkResponse = Check(mallID, userID, shopID, productID, propertyValueIds, quantity, id);
            //做修改检查
            if (checkResponse.Code != CodeEnum.Success)
            {
                response.Code = checkResponse.Code;
                response.Message = checkResponse.Message;
                return response;
            }
            ProductSpec productSpecModel = checkResponse.Data.Item2;

            #region 更新商品规格
            ShoppingCart shoppingCart = new ShoppingCart()
            {
                ID = id,
                MallID = mallID,
                ShopID = shopID,
                ProductID = productID,
                PropertyIds = productSpecModel.PropertyIds,
                PropertyNames = productSpecModel.PropertyNames,
                PropertyValueIds = productSpecModel.PropertyValueIds,
                PropertyValueNames = productSpecModel.PropertyValueNames,
                Quantity = quantity,
                UID = userID,
                DistributerNo = distributerNo,
                DAID = daID
            };

            ShoppingCartBusiness.GetInstance.UpdateProperty(shoppingCart);
            #endregion

            #region 删除掉被合并的购物车
            if (exsitShoppingCarts.Count > 0)
            {
                List<long> idList = exsitShoppingCarts.Select(x => x.ID).ToList();

                ShoppingCartBusiness.GetInstance.UpdateStatus(userID, idList);
            }
            #endregion

            return response;
        }
        #endregion

        #region 添加指定商品的规格到购物车
        //不能添加到购物车的渠道
        private List<ProductSource3TP> cantAddCarTPList = new List<ProductSource3TP>() { ProductSource3TP.XKCUN, ProductSource3TP.ChengQuan,ProductSource3TP.JDJingXuan };
        /// <summary>
        /// 添加指定商品的规格到购物车
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="shopId">商户Id</param>
        /// <param name="productId">商品Id</param>
        /// <param name="propertyValueIds">商品规格值</param>
        /// <param name="quantity">数量</param>
        /// <param name="backupfield1">备用字段1</param>
        /// <param name="backupfield2">备用字段2</param>
        /// <param name="mallId">mallId</param>
        /// <param name="isFromOrder">是否是订单列表页的再次购买，默认为false，表示来自商品详情页的加入购物车</param>
        /// <returns></returns>
        public ResponseModel Add(long uid, long shopId, long productId, string propertyValueIds, int quantity, string backupfield1, string backupfield2,
            long mallId, bool isFromOrder = false, string distributerNo = null, long daid = 0, string channelCode = "")
        {
            ResponseModel response = new ResponseModel();

            //做添加检查
            ResponseModel<Tuple<Product, ProductSpec>> checkResponse = Check(mallId, uid, shopId, productId, propertyValueIds, quantity, isFromOrder: isFromOrder);
            if (checkResponse.Code != CodeEnum.Success)
            {
                response.Code = checkResponse.Code;
                response.Message = checkResponse.Message;
                return response;
            }

            Product product = checkResponse.Data.Item1;
            ProductSpec productSpecModel = checkResponse.Data.Item2;
            //部分渠道不能添加到购物车
            if (cantAddCarTPList.Contains(product.ProductSource3TP))
            {
                return response;
            }
            //虚拟商品 卓悦储值卡不能加入购物车
            if (product.ProductPrepaidType == ProductPrepaidType.Virtual && product.ProductPlatform == ProductPlatformEnum.AllinPay)
            {
                return response;
            }
            //虚拟商品 福禄商品不能加入购物车
            if (product.ProductPrepaidType == ProductPrepaidType.Virtual && product.ProductPlatform == ProductPlatformEnum.Fulu)
            {
                return response;
            }
            //西瓜券不支持添加购物车
            if (product.ProductPrepaidType == ProductPrepaidType.Coupon && product.ProductPlatform == ProductPlatformEnum.XGCoupon)
            {
                return response;
            }
            //勋章专享校验
            var CheckMedalResult = OrderBusiness.GetInstance.CheckProductMedal(mallId, uid, new List<long> { shopId }, new List<string> { propertyValueIds });
            if (CheckMedalResult.Code != CodeEnum.Success)
            {
                response.Code = CheckMedalResult.Code;
                response.Message = CheckMedalResult.Message;
                return response;
            }


            #region 购物车 修改相同商品数量（不存在时新增）
            ShoppingCart shoppingCart = ShoppingCartBusiness.GetInstance.FindAndModifyForUpdateQuantity(uid, productSpecModel.PropertyValueIds, productId, mallId, quantity, backupfield1, backupfield2, distributerNo, daid, channelCode, product.ProductPrepaidType == ProductPrepaidType.TakeOut ? CartSourceType.TakeOut : CartSourceType.Normal);
            //新增购物商品
            if (shoppingCart == null)
            {
                long _shopId = product.ShopID;
                if (product.GroupID > 0 && product.MallID != mallId)
                {
                    var mallconfig = MallConfigBusiness.GetInstance.GetByCache(mallId) ?? new Entity.MallConfig();
                    if (!mallconfig.IsUseGroup)
                    {
                        response.Code = CodeEnum.ConfigOrDataError;
                        response.Message = "商品已下架";
                        return response;
                    }
                    _shopId = ShopBaseConfigBusiness.GetInstance.GetByGroupID(mallconfig.GroupID)?.ShopID ?? 0;
                }
                shoppingCart = new ShoppingCart()
                {
                    CreateTime = DateTime.Now,
                    GroupID = product.GroupID,
                    MallID = mallId,
                    ShopID = _shopId,
                    ProductID = product.ID,
                    ProductName = product.Name,
                    PropertyIds = productSpecModel.PropertyIds,
                    PropertyNames = productSpecModel.PropertyNames,
                    PropertyValueIds = productSpecModel.PropertyValueIds,
                    PropertyValueNames = productSpecModel.PropertyValueNames,
                    Quantity = quantity,
                    BackupField1 = backupfield1,
                    BackupField2 = backupfield2,
                    DistributerNo = distributerNo,
                    DAID = daid,
                    Status = Status.Normal,
                    UID = uid,
                    UpdateTime = DateTime.Now,
                    ChannelCode = channelCode,
                    ChannelType = ChannelTypeEnum.DGP,
                    SourceType = product.ProductPrepaidType == ProductPrepaidType.TakeOut ? CartSourceType.TakeOut : CartSourceType.Normal
                };

                ShoppingCartBusiness.GetInstance.AddShoppingCart(shoppingCart);
            }
            #endregion

            return response;
        }
        #endregion

        #region 添加到购物车前的检查
        /// <summary>
        /// 添加到购物车前的检查
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <param name="shopId">商户ID</param>
        /// <param name="productId">商品ID</param>
        /// <param name="propertyValueIds">规格值ID</param>
        /// <param name="quantity">数量</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="id">购物车数据ID（有表示修改，没有表示新增）</param>
        /// <returns></returns>
        public ResponseModel<Tuple<Product, ProductSpec>> Check(long mallId, long uid, long shopId, long productId, string propertyValueIds, int quantity, long id = 0, bool isFromOrder = false)
        {
            ResponseModel<Tuple<Product, ProductSpec>> response = new ResponseModel<Tuple<Product, ProductSpec>>();

            #region 基础参数校验
            if (mallId <= 0 || uid <= 0 || productId <= 0 || quantity <= 0)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "参数错误";
                return response;
            }
            var shopIsShow = ShopBusiness.GetInstance.ShopIsShow(mallId, shopId);
            if (!shopIsShow)
            {
                response.Code = CodeEnum.ConfigOrDataError;
                response.Message = "商品已下架";
                return response;
            }
            #endregion

            #region 已购买商品的数量做限购验证
            if (isFromOrder == false)
            {
                #region 商品限购验证
                List<QtyLimitBModel> qtyLimitList = new List<QtyLimitBModel>() { new QtyLimitBModel() { ProductID = productId, Quantity = quantity } };
                Result qtcLimitCheckResult = GetProductRecordBusiness.GetInstance.QtyLimitCheck(mallId, uid, qtyLimitList);
                if (qtcLimitCheckResult.Code != CodeEnum.Success)
                {
                    response.Code = qtcLimitCheckResult.Code;
                    response.Message = qtcLimitCheckResult.Message;
                    return response;
                }
                #endregion

                //ResponseModel productQtyResponse = OrderBusiness.GetInstance.QtyProductByUID(uid, productId, quantity);
                //if (productQtyResponse.Code != CodeEnum.Success)
                //{
                //    response.Code = productQtyResponse.Code;
                //    response.Message = productQtyResponse.Message;
                //    return response;
                //}
            }
            #endregion

            DateTime nowTime = DateTime.Now;

            #region 商品
            var product = ProductBusiness.GetInstance.GetProductById(productId);
            if (product == null)
            {
                response.Code = CodeEnum.ItemNotExist;
                response.Message = "商品不存在";
                return response;
            }
            if (isFromOrder == false)
            {
                if (product.Status != Status.Normal || ProductHelper.GetSaleStatus(product.OnSaleStatus, product.PutawayStartTime, product.PutawayEndTime) != OnSaleStatus.OnSale)
                {
                    response.Code = CodeEnum.ItemNotExist;
                    response.Message = "商品已下架";
                    return response;
                }
            }
            //京东国际商品不支持加入购物车
            //if (product.ProductSource3TP == ProductSource3TP.JDInternational)
            //{
            //    response.Code = CodeEnum.Error;
            //    response.Message = "京东国际商品不支持加入购物车";
            //    return response;
            //}
            #endregion


            #region 商户匹配

            if (product.GroupID == 0 && product.ShopID != shopId)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "商户不匹配";
                return response;
            }

            #endregion

            #region 商品规格
            ProductSpec productSpecModel = null;
            if (!string.IsNullOrEmpty(propertyValueIds))
            {
                productSpecModel = ProductBusiness.GetInstance.GetByPropertyValueIds(propertyValueIds, productId);

            }
            else
            {
                productSpecModel = ProductBusiness.GetInstance.GetByProductIdAndDefault(productId);
            }

            //获取商场的当前的秒杀活动
            var seckill = SeckillBusiness.GetInstance.GetCurrentSeckillSku(mallId, productSpecModel.PropertyValueIds);
            IEnumerable<PutInProduct> putInProducts = null;
            if (seckill != null)
            {
                if (seckill.PutInId != 0)
                    putInProducts = PutInProductBusiness.GetInstance.GetPutInProducts(mallId, new List<long> { seckill.PutInId }, PutTypeEnum.Seckill);
            }

            if (isFromOrder == false)
            {

                if (productSpecModel == null)
                {
                    response.Code = CodeEnum.ItemSkuNotExist;
                    response.Message = "商品规格不存在";
                    return response;
                }
                //判断秒杀库存
                if (seckill != null)
                {
                    var seckillStotk = putInProducts?.FirstOrDefault(o => o.ProductID == seckill.ProductID && o.SkuID == productSpecModel.ID && o.ChildItemId == seckill.SeckillItemId + "")?.StoreOverCount ?? 0;
                    if (seckillStotk <= 0)
                    {
                        response.Code = CodeEnum.ItemSkuNotExist;
                        response.Message = "该商品已经卖完了";
                        return response;
                    }
                    else if (seckillStotk < quantity)
                    {
                        response.Code = CodeEnum.ItemSkuNotExist;
                        response.Message = "该商品库存不足，请重新选择购买数量";
                        return response;
                    }
                    //if (putInProducts)
                }
                else if (productSpecModel.StoreCount <= 0)
                {
                    response.Code = CodeEnum.ItemSkuNotExist;
                    response.Message = "该商品已经卖完了";
                    return response;
                }
                else if (productSpecModel.StoreCount < quantity)
                {
                    response.Code = CodeEnum.ItemSkuNotExist;
                    response.Message = "该商品库存不足，请重新选择购买数量";
                    return response;
                }
            }
            #endregion

            #region 购物车中限购判断（注：即使商品没有开启限购，也会默认限制每次最大购买数量）
            if (isFromOrder == false)
            {
                /// 单个sku 加入购物车的数量不能超过库存量
                if (!string.IsNullOrEmpty(propertyValueIds))
                {
                    var SkuCount = ShoppingCartBusiness.GetInstance.GetListCountByWhere(uid, mallId, productId, propertyValueIds);
                    if (seckill != null)
                    {
                        var seckillStotk = putInProducts?.FirstOrDefault(o => o.ProductID == seckill.ProductID && o.SkuID == productSpecModel.ID && o.ChildItemId == seckill.SeckillItemId + "")?.StoreOverCount ?? 0;
                        if (seckillStotk < SkuCount + quantity)
                        {
                            response.Code = CodeEnum.ItemSkuNotExist;
                            response.Message = "该商品库存不足，请重新选择购买数量";
                            return response;
                        }
                    }
                    else if (productSpecModel.StoreCount < SkuCount + quantity)
                    {
                        response.Code = CodeEnum.ItemSkuNotExist;
                        response.Message = "该商品库存不足，请重新选择购买数量";
                        return response;
                    }
                }
                if (product.HasQtyLimit)
                {
                    //获取商品的限购数量
                    int qtyLimit = ProductBusiness.GetInstance.GetQtyLimit(product.HasQtyLimit, product.QtyLimit, product.QtyLimitType, product.PeriodLimitType, productSpecModel.StoreCount, mallId, productId, uid, false, false);


                    //获取已经添加到购物车中的数量
                    var ownCount = ShoppingCartBusiness.GetInstance.GetListCountByPID(uid, mallId, productId);
                    //新增时是已有数量加要新增的数量
                    if (id <= 0)
                    {
                        ownCount += quantity;
                    }
                    else   //编辑时是将已有数量变更为新的数量
                    {
                        ownCount = quantity;
                    }
                    if (ownCount > qtyLimit)
                    {
                        response.Code = CodeEnum.QtyProductIsWrong;
                        response.Message = "请重新选择购买的商品数量，您在购物车中的商品超过可购买数量!";
                        return response;
                    }
                }
            }
            #endregion

            #region 商品配置的会员权限检查

            ResponseModel<bool> checkVipRightsResponse = OrderBusiness.GetInstance.CheckVipRights(uid, productId, mallId);
            if (checkVipRightsResponse.Code != CodeEnum.Success)
            {
                response.Code = checkVipRightsResponse.Code;
                response.Message = checkVipRightsResponse.Message;
                return response;
            }

            #endregion

            response.Data = new Tuple<Product, ProductSpec>(product, productSpecModel);
            return response;
        }
        #endregion

        #region 更新购物车数量时的检查
        /// <summary>
        /// 更新购物车数量时的检查
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="quantity"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private ResponseModel CheckQuantity(long mallId, long uid, long id, int quantity)
        {
            ResponseModel response = new ResponseModel();

            #region 基础参数校验
            if (mallId <= 0 || uid <= 0 || quantity <= 0 || id <= 0)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "参数错误";
                return response;
            }
            #endregion

            #region 购物车
            var shoppingCart = ShoppingCartBusiness.GetInstance.Get(mallId, uid, id);
            if (shoppingCart == null)
            {
                response.Code = CodeEnum.ItemNotExist;
                response.Message = "商品不存在";
                return response;
            }
            #endregion

            #region 判断商品所在的商户是否被禁用
            var shopIsShow = ShopBusiness.GetInstance.ShopIsShow(mallId, shoppingCart.ShopID);
            if (!shopIsShow)
            {
                response.Code = CodeEnum.ConfigOrDataError;
                response.Message = "商品已下架";
                return response;
            }
            #endregion


            #region 商品
            var product = ProductBusiness.GetInstance.GetProductById(shoppingCart.ProductID);
            if (product == null)
            {
                response.Code = CodeEnum.ItemNotExist;
                response.Message = "商品不存在";
                return response;
            }

            if (product.Status != Status.Normal || ProductHelper.GetSaleStatus(product.OnSaleStatus, product.PutawayStartTime, product.PutawayEndTime) != OnSaleStatus.OnSale)
            {
                response.Code = CodeEnum.ItemNotExist;
                response.Message = "商品已下架";
                return response;
            }

            #endregion

            #region 商品规格
            ProductSpec productSpecModel = ProductBusiness.GetInstance.GetByPropertyValueIds(shoppingCart.PropertyValueIds, shoppingCart.ProductID);

            //获取商场的当前的秒杀活动
            var seckill = SeckillBusiness.GetInstance.GetCurrentSeckillSku(mallId, productSpecModel.PropertyValueIds);
            IEnumerable<PutInProduct> putInProducts = null;
            if (seckill != null)
            {
                if (seckill.PutInId != 0)
                    putInProducts = PutInProductBusiness.GetInstance.GetPutInProducts(mallId, new List<long> { seckill.PutInId }, PutTypeEnum.Seckill);
            }
            if (productSpecModel == null)
            {
                response.Code = CodeEnum.ItemSkuNotExist;
                response.Message = "商品规格不存在";
                return response;
            }
            //判断秒杀库存
            if (seckill != null)
            {
                var seckillStotk = putInProducts?.FirstOrDefault(o => o.ProductID == seckill.ProductID && o.SkuID == productSpecModel.ID && o.ChildItemId == seckill.SeckillItemId + "")?.StoreOverCount ?? 0;
                if (seckillStotk <= 0)
                {
                    response.Code = CodeEnum.ItemSkuNotExist;
                    response.Message = "该商品已经卖完了";
                    return response;
                }
                else if (seckillStotk < quantity)
                {
                    response.Code = CodeEnum.ItemSkuNotExist;
                    response.Message = "该商品库存不足，请重新选择购买数量";
                    return response;
                }
                //if (putInProducts)
            }
            else if (productSpecModel.StoreCount <= 0)
            {
                response.Code = CodeEnum.ItemSkuNotExist;
                response.Message = "该商品已经卖完了";
                return response;
            }
            else if (productSpecModel.StoreCount < quantity)
            {
                response.Code = CodeEnum.ItemSkuNotExist;
                response.Message = "该商品库存不足，请重新选择购买数量";
                return response;
            }

            #endregion

            #region 购物车中限购判断（注：即使商品没有开启限购，也会默认限制每次最大购买数量）
            //如果是减操作 不做限购校验 防止超过购买限制时 减不了
            if (shoppingCart.Quantity < quantity)
            {
                if (product.HasQtyLimit)
                {
                    //获取商品的限购数量 - 已剔除掉用户已经购买的数量
                    int qtyLimit = ProductBusiness.GetInstance.GetQtyLimit(product.HasQtyLimit, product.QtyLimit, product.QtyLimitType, product.PeriodLimitType, product.StoreCount, mallId, shoppingCart.ProductID, uid);
                    //获取已经添加到购物车中的数量 -product维度下的所有sku
                    var ownCount = ShoppingCartBusiness.GetInstance.CountByUserOfProductId(uid, mallId, shoppingCart.ProductID);
                    //最终购买数量=已经添加到购物车数量-当前更新的购物车数量+当前操作的数量
                    var finalCount = ownCount - shoppingCart.Quantity + quantity;

                    if (finalCount > qtyLimit)
                    {
                        response.Code = CodeEnum.QtyProductIsWrong;
                        response.Message = "请重新选择购买的商品数量，您在购物车中的商品超过可购买数量!";
                        return response;
                    }
                }
            }

            #endregion

            return response;
        }
        #endregion

        #region 外卖项目

        /// <summary>
        /// 获取用户购物车信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<GetUserCartForTakeOutModel> GetUserCartForTakeOut(GetTakeOutRequest request, long uid)
        {
            var userCarts = ShoppingCartBusiness.GetInstance.GetList(uid, request.MallID, request.ShopID, Status.Normal, sourceType: CartSourceType.TakeOut).ToList();
            if (userCarts.Count == 0) { return ResponseModel<GetUserCartForTakeOutModel>.Success(new GetUserCartForTakeOutModel()); }
            var productIds = userCarts.Select(x => x.ProductID).ToList();
            var now = DateTime.Now;
            var data = new GetUserCartForTakeOutModel();
            using (UnitOfWork work = new UnitOfWork())
            {
                //获取商品信息
                var products = work.ProductRep.GetList(x => productIds.Contains(x.ID) && x.Status == Status.Normal && x.OnSaleStatus == OnSaleStatus.OnSale
                && x.ProductPrepaidType == ProductPrepaidType.TakeOut
                && (!x.PutawayStartTime.HasValue || (x.PutawayStartTime.HasValue && x.PutawayStartTime.Value < now))
                && (!x.PutawayEndTime.HasValue || (x.PutawayEndTime.HasValue && x.PutawayEndTime.Value > now)), readPreference: EntityFramework.Repository.ReadPreference.Secondary)
                    .Select(t => new { t.ID, t.Name, t.ParkingFee, t.HasQtyLimit, t.QtyLimit, t.QtyLimitType, t.PeriodLimitType }).ToList();

                //获取productSpec
                var skuIds = userCarts.Where(x => productIds.Contains(x.ProductID)).Select(x => x.PropertyValueIds).ToList();
                var productSpecs = work.ProductSpecRep.GetList(t => productIds.Contains(t.ProductID) && skuIds.Contains(t.PropertyValueIds) && t.IsSale && t.Status == Status.Normal, readPreference: EntityFramework.Repository.ReadPreference.Secondary)
                    .Select(t => new { t.ID, t.PropertyValueIds, t.PropertyValueNames, t.StoreCount }).ToList();

                //数据重新更新，防止有下架或者不售卖的商品
                skuIds = productSpecs.Select(x => x.PropertyValueIds).ToList();
                userCarts = userCarts.Where(x => productIds.Contains(x.ProductID) && skuIds.Contains(x.PropertyValueIds)).ToList();
                productIds = userCarts.Select(x => x.ProductID).ToList();
                products = products.Where(x => productIds.Contains(x.ID)).ToList();


                data.TotalCount = userCarts.Sum(x => x.Quantity);

                //获取包装费
                var parkingFee = (from a in userCarts
                                  join b in products on a.ProductID equals b.ID
                                  group new { a, b } by a.ProductID into gp
                                  select new { productId = gp.Key, parkingFee = gp.Sum(t => t.a.Quantity * t.b.ParkingFee) }).ToList();
                data.TotalParkingFee = parkingFee.Sum(x => x.parkingFee);

                //获取分类数据
                var productCategories = (from a in work.CategoryRep.GetReadOnlyDbSet().AsNoTracking()
                                         join b in work.ProductCategoryRep.GetReadOnlyDbSet().AsNoTracking()
                                         on a.ID equals b.CategoryID
                                         where a.Status == Status.Normal && productIds.Contains(b.ProductID) && !b.IsDeleted
                                         select new { b.CategoryID, b.ProductID }).ToList();
                data.CategorySummary = (from a in productCategories
                                        join b in userCarts
                                        on a.ProductID equals b.ProductID
                                        group new { a, b } by b.ProductID into gp
                                        select new CategoryForTakeOutModel
                                        { ProductID = gp.Key, Quntity = gp.Sum(t => t.b.Quantity) }).ToList();

                //获取sku相关信息
                var specIds = productSpecs.Select(x => x.ID).ToList();
                var productSpecExpensess = work.ProductSpecExpensesRep.GetList(x => specIds.Contains(x.ProductSpecID) && x.Status == Status.Normal).ToList();
                var photos = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);
                data.TotalPrice += data.TotalParkingFee;
                var productExpands = productExpandRep.GetList(x => x.MallId == request.MallID && productIds.Contains(x.ProductId));
                foreach (var item in userCarts)
                {
                    var product = products.FirstOrDefault(x => x.ID == item.ProductID);
                    if (product == null) { continue; }
                    var spec = productSpecs.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds);
                    var specExp = productSpecExpensess.FirstOrDefault(x => x.ProductSpecID == spec.ID);
                    var photo = photos.FirstOrDefault(x => x.RID == item.ProductID);
                    var model = new SkuForTakeOutModal
                    {
                        CartID = item.ID,
                        ProductID = item.ProductID,
                        ProductName = product.Name,
                        Quantity = item.Quantity,
                        SkuID = item.PropertyValueIds,
                        SkuName = spec.PropertyValueNames,
                        Price = specExp.Price,
                        Points = specExp.Points,
                        MarkPrice = specExp.MarketPrice,
                        Photo = photo?.Url ?? ""
                    };
                    model.StartNum = productExpands.FirstOrDefault(x => x.ProductId == product.ID)?.StartNum ?? 1;
                    if (model.StartNum == 0) { model.StartNum = 1; }
                    model.MaxQuantity = spec.StoreCount;
                    if (product.HasQtyLimit && uid > 0)
                    {
                        //限购数量,如果有限购，需要剔除掉用户已经购买的数量+已经加入购物车的数量
                        //限购数量，如果有限购，需要剔除用户已经购买的数量（不包括已经加入购物车的数量） 2020/07/06
                        int qtyLimit = ProductBusiness.GetInstance.GetQtyLimit(product.HasQtyLimit, product.QtyLimit, product.QtyLimitType, product.PeriodLimitType, spec.StoreCount, request.MallID, product.ID, uid, false);

                        if (qtyLimit < model.MaxQuantity)
                        {
                            model.MaxQuantity = qtyLimit;
                        }

                    }
                    data.SkuList.Add(model);

                    data.TotalPrice += specExp.Price * item.Quantity;
                    data.TotalPoints += specExp.Points * item.Quantity;
                }

                data.TotalCount = data.SkuList.Sum(x => x.Quantity);

            }
            return ResponseModel<GetUserCartForTakeOutModel>.Success(data);
        }

        /// <summary>
        /// 清除购物车
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel ClearShoppingCart(GetTakeOutRequest request, long uid, CartSourceType sourceType = CartSourceType.Normal)
        {
            ShoppingCartBusiness.GetInstance.ClearAll(uid, request.MallID, request.ShopID, sourceType: sourceType);
            return ResponseModel.Success("");
        }

        /// <summary>
        /// 更新购物车
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<int> UpdateQty(UpdateQtyShoppingCartRequest request, long uid)
        {
            var shoppingCart = ShoppingCartBusiness.GetInstance.UpdateQty(request.MallID, uid, request.CartID, request.Quantity);
            if (shoppingCart == null)
            {
                return ResponseModel<int>.Error(CodeEnum.Error, "更细失败");
            }
            if (shoppingCart.Quantity <= 0)
            {
                ShoppingCartBusiness.GetInstance.UpdateStatus(uid, new List<long> { shoppingCart.ID });
            }
            return ResponseModel<int>.Success(shoppingCart.Quantity <= 0 ? 0 : shoppingCart.Quantity);
        }
        #endregion
    }
}
