using Mc.Mall.Entity;
using Mc.Mall.Enum;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 购物车
    /// </summary>
    public class DShoppingCartService
    {

        private ShoppingCartService shoppingCartService;

        public DShoppingCartService()
        {
            shoppingCartService = new ShoppingCartService();
        }

        #region 获取购物车中列表Model
        /// <summary>
        /// 获取购物车中列表Model
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public DShoppingCartResponse GetShoppingCartModelList(long uid, long mallId, bool isTitleVersion = false)
        {
            //购物车列表
            var shopCartList = DShoppingCartBusiness.GetInstance.GetList(uid, mallId, Status.Normal).ToList();
            if (shopCartList.Count == 0) { return new DShoppingCartResponse(); }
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
            //获取对应的商户信息
            var shopList = ShopBusiness.GetInstance.GetListByIds(shopIds, mallId);
            //获取商品封面图片
            var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);

            //购物车对象转换
            DShoppingCartResponse shoppingCartResponse = new DShoppingCartResponse
            {
                ShoppingCartList = shopCartList.Select(x => ModelConverter.ConvertObject<DShoppingCart, DShoppingCartSModel>(x)).ToList()
            };

            //#region 获取商品折扣信息
            ////获取所有商户对应的营销活动配置
            //List<ShopMarketingConfig> smConfigList = ShopMarketingConfigBusiness.GetInstance.GetListByShopIDs(mallId, shopIds);
            //if (smConfigList == null) { smConfigList = new List<ShopMarketingConfig>(); }
            //#endregion

            //获取用户对应的 商场会员等级 和 付费会员等级
            UserCardLevelBModel uclModel = OrderBusiness.GetInstance.GetUserCardLevel(mallId, uid);
            List<CustomActivity> acts = CustomBusiness.GetInstance.GetActivityByProductIDs(mallId, productIds);

            var actsOfCreation = acts.Where(x => x.ActType == ActTypeEnum.Creation).ToList();

            //是否已享会员优惠
            bool hasCardLevelPromotion = false;

            //var configs = CustomBusiness.GetInstance.getConfigByType(act.ID, new List<Enum.Custom.CustomConfigType> {
            //CustomConfigType.WineLabelBack,
            //});

            var customConfigs = CustomBusiness.GetInstance.GetConfigByType(acts.Select(x => x.ID).ToList(), new List<CustomConfigType>
                {
                    CustomConfigType.WineLabel,
                    CustomConfigType.WineLabelBack,
                    CustomConfigType.Relish
                });
            foreach (var shopCartModel in shoppingCartResponse.ShoppingCartList)
            {
                GetCartModel(shopCartModel, customConfigs);
            }
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(mallId, shoppingCartResponse.ShoppingCartList.Select(x => x.WineLabelID).ToList(), shoppingCartResponse.ShoppingCartList.Select(x => x.WineLabelBackID).ToList());

            //获取所有的主题、主题下的徽标和酒标
            var titleConfigIds = shoppingCartResponse.ShoppingCartList.Where(x => x.TitleConfigID > 0).Select(x => x.TitleConfigID).Distinct().ToList();
            var titleConfigs = CustomTitleBusiness.GetInstance.GetTitleConfigByIds(mallId, titleConfigIds);
            var titleLables = CustomTitleBusiness.GetInstance.GetTitleLableConfigsByIds(mallId, titleConfigIds);
            if (isTitleVersion)
            {
                customConfigs.AddRange(CustomBusiness.GetInstance.GetConfigByIds(titleLables.Select(x => x.LabelID).ToList()));
                customConfigs = customConfigs.Distinct(x => x.ID).ToList();
            }
            foreach (var shopCartModel in shoppingCartResponse.ShoppingCartList)
            {
                var act = acts.FirstOrDefault(x => x.ProductID == shopCartModel.ProductID) ?? new CustomActivity();
                #region 实卖价及剩余库存处理
                var productSpecSModel_S = productSpecSModelList.Where(x => x.PropertyValueIds == shopCartModel.PropertyValueIds && x.ProductID == shopCartModel.ProductID).FirstOrDefault();
                if (productSpecSModel_S != null)
                {
                    shopCartModel.Price = productSpecSModel_S.Price;
                    shopCartModel.Price2 = productSpecSModel_S.Price;
                    shopCartModel.DiscountPrice = shopCartModel.Price - shopCartModel.Price2;
                    shopCartModel.Bonus = productSpecSModel_S.Points;
                    shopCartModel.StoreCount = productSpecSModel_S.StoreCount;
                }
                #endregion

                //#region 会员折扣计算
                //if (shopCartModel.Price > 0)
                //{
                //    ShopMarketingConfig smConfig = smConfigList.FirstOrDefault(x => x.ShopID == shopCartModel.ShopID);
                //    //获取商户是否需要做卡级折扣优惠，如果做，则返回符合要求的最佳折扣率
                //    Result<decimal, CardLevelDRConfig> getDiscountRateResult = OrderBusiness.GetInstance.GetDiscountRateByCardLevel(uclModel, smConfig);
                //    if (getDiscountRateResult.Code == ShoppingMall.ClientApp.Code.CodeEnum.Success)
                //    {
                //        hasCardLevelPromotion = true;
                //        //计算出该商品折扣后的售卖金额
                //        shopCartModel.Price2 = shopCartModel.Price * getDiscountRateResult.Data;
                //        //保留两位小数，舍弃第三位及之后的小数
                //        shopCartModel.Price2 = Math.Floor((shopCartModel.Price2 * 100)) / 100;
                //        //保证最小值必须是0.01
                //        if (shopCartModel.Price2 < 0.01m)
                //        {
                //            shopCartModel.Price2 = 0.01m;
                //        }
                //        //计算出该商品实际优惠的金额
                //        shopCartModel.DiscountPrice = shopCartModel.Price - shopCartModel.Price2;
                //    }
                //}
                //#endregion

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

                    //是否有效
                    shopCartModel.IsValid = (product_S.Status == Status.Normal && ((bannedShopIds.Contains(product_S.ShopID) ? OnSaleStatus.Offline : ProductHelper.GetSaleStatus(product_S.OnSaleStatus, product_S.PutawayStartTime, product_S.PutawayEndTime)) == OnSaleStatus.OnSale));

                }
                if (act.ID != shopCartModel.ActID && shopCartModel.IsValid)
                {
                    shopCartModel.IsValid = false;
                }
                #endregion

                //商户名
                var shop_S = shopList.FirstOrDefault(x => x.ID == shopCartModel.ShopID);
                if (shop_S != null) { shopCartModel.ShopName = shop_S.Name; }

                #region 商品封面图片
                if (prePhotos.ContainsKey(shopCartModel.WineLabelID + "_" + shopCartModel.WineLabelBackID))
                {
                    var wineBodyConfigs = CustomBusiness.GetInstance.GetConfigByType(acts.Select(x => x.ID).ToList(), new List<CustomConfigType>
                {
                    CustomConfigType.WineBody,
                });
                    string bottleType = wineBodyConfigs.FirstOrDefault(x =>x.PropertyValueID== shopCartModel.Property1ValueID && x.Type == CustomConfigType.WineBody)?.Property4 ?? BottleType.liquor.ToString();
                    shopCartModel.Photo = ImageUtility.GetPhotoUrl(CustomOrderBusiness.GetInstance.GetPrePhoto(prePhotos[shopCartModel.WineLabelID + "_" + shopCartModel.WineLabelBackID],bottleType, shopCartModel.Photo));
                }
                if (string.IsNullOrWhiteSpace(shopCartModel.Photo))
                {
                    shopCartModel.Photo = ImageUtility.GetPhotoUrl(photoList.Where(x => x.RID == shopCartModel.ProductID).FirstOrDefault()?.Url ?? "");
                }
                #endregion

                #region 无规格值特殊处理
                shopCartModel.PropertyValueIds = shopCartModel.PropertyValueIds ?? "";
                shopCartModel.PropertyValueNames = shopCartModel.PropertyValueNames ?? "";
                #endregion

                CheckValid(isTitleVersion, customConfigs, titleConfigs, titleLables, shopCartModel);

            }

            shoppingCartResponse.HasCardLevelPromotion = hasCardLevelPromotion;

            #region 获取商品优惠种类
            var couponListForShopIds = PromotionBusiness.Instance.GetCouponByShopId(mallId);
            GetProductPromotionCategory(couponListForShopIds, shoppingCartResponse.ShoppingCartList ?? new List<DShoppingCartSModel>());
            #endregion

            return shoppingCartResponse;
        }

        /// <summary>
        /// 检查是否有效
        /// </summary>
        /// <param name="isTitleVersion"></param>
        /// <param name="customConfigs"></param>
        /// <param name="titleConfigs"></param>
        /// <param name="titleLables"></param>
        /// <param name="shopCartModel"></param>
        private static void CheckValid(bool isTitleVersion, List<CustomConfig> customConfigs, List<CustomTitleConfig> titleConfigs, List<CustomTitleLabelConfig> titleLables, DShoppingCartSModel shopCartModel)
        {
            if (isTitleVersion && shopCartModel.ActType == ActTypeEnum.Normal)
            {
                var labelIds = titleLables.Where(x => x.TitleConfigID == shopCartModel.TitleConfigID).Select(x => x.LabelID).ToList();
                var _customConfigs = customConfigs.Where(x => labelIds.Contains(x.ID)).ToList();
                shopCartModel.WineLabelName = _customConfigs.FirstOrDefault(x => x.ID == shopCartModel.WineLabelBackID)?.Property2 ?? "";
                if (shopCartModel.IsValid && (string.IsNullOrWhiteSpace(shopCartModel.WineLabelName) || !_customConfigs.Exists(x => x.ID == shopCartModel.WineLabelID)))
                {
                    shopCartModel.IsValid = false;
                }
            }
            else
            {
                shopCartModel.WineLabelName = customConfigs.FirstOrDefault(x => x.ID == shopCartModel.WineLabelBackID)?.Property2 ?? "";
                if (shopCartModel.IsValid && (string.IsNullOrWhiteSpace(shopCartModel.WineLabelName) || !customConfigs.Exists(x => x.ID == shopCartModel.WineLabelID)))
                {
                    shopCartModel.IsValid = false;
                }
            }


            ///若是新版本，则严格校验
            if (isTitleVersion && shopCartModel.ActType == ActTypeEnum.Normal && (shopCartModel.TitleConfigID <= 0 || shopCartModel.TitleTemplateID <= 0))
            {
                shopCartModel.IsValid = false;
            }
            #region 主题、徽标、酒标校验
            if (shopCartModel.TitleConfigID > 0 && shopCartModel.IsValid)
            {
                var customTitleConfig = titleConfigs.FirstOrDefault(x => x.ID.Equals(shopCartModel.TitleConfigID));
                if (customTitleConfig == null || customTitleConfig.ConfigStatus != CustomTitleConfigStatus.OnLine)
                {
                    shopCartModel.IsValid = false;
                }
                var titleLabelExist = titleLables.Count(x => x.LabelID.Equals(shopCartModel.WineLabelID) || x.LabelID.Equals(shopCartModel.WineLabelBackID)) >= 2;
                if (!titleLabelExist)
                {
                    shopCartModel.IsValid = false;
                }
            }
            #endregion
        }

        /// <summary>
        /// 创世版商品返回购物车信息调整
        /// </summary>
        /// <param name="shopCartModel"></param>
        /// <param name="customConfigs"></param>
        private void GetCartModel(DShoppingCartSModel shopCartModel, List<CustomConfig> customConfigs)
        {
            if (shopCartModel.ActType != ActTypeEnum.Creation) { return; }
            var wish = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.Wishes && x.SkuID == shopCartModel.PropertyValueIds) ?? new CustomConfig();
            shopCartModel.WineWishID = wish.ID;
            var mainTitle = wish.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle);
            shopCartModel.WCFont = mainTitle?.Font ?? "";
            shopCartModel.WishTitle = wish.Property1;
            var wishes = wish.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
            shopCartModel.WTFont = wishes?.Font ?? "";
            shopCartModel.WishContent = wish.Property2;
            shopCartModel.WineLabelBackID = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack && x.SkuID == shopCartModel.PropertyValueIds)?.ID ?? 0;
            shopCartModel.WineLabelID = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel && x.SkuID == shopCartModel.PropertyValueIds)?.ID ?? 0;
        }


        /// <summary>
        ///判断商品是否有优惠券
        /// </summary>
        /// <param name="Tuples"></param>
        /// <param name="shoppingCartSModels"></param>
        private void GetProductPromotionCategory(List<Tuple<CouponVerificationType, List<long>,List<long>,List<string>>> Tuples, List<DShoppingCartSModel> shoppingCartSModels)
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

        #endregion

        #region 更新数量

        /// <summary>
        /// 更新数量
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="id"></param>
        /// <param name="increment"></param>
        /// <returns></returns>
        public ResponseModel<int> UpdateQuantity(long mallID, long uid, long id, int quantity, long actID)
        {
            ResponseModel<int> response = new ResponseModel<int>();

            if (mallID > 0)
            {
                ResponseModel checkResponse = CheckQuantity(mallID, uid, id, quantity, actID);

                //做修改检查
                if (checkResponse.Code != CodeEnum.Success)
                {
                    response.Code = checkResponse.Code;
                    response.Message = checkResponse.Message;
                    return response;
                }
            }
            //更新当前操作购物车的购买数量
            Result result = DShoppingCartBusiness.GetInstance.UpdateQuantity(uid, id, quantity);

            response.Code = result.Code;
            response.Message = result.Message;
            response.Data = quantity;
            return response;
        }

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
        private ResponseModel CheckQuantity(long mallId, long uid, long id, int quantity, long actID)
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
            var shoppingCart = DShoppingCartBusiness.GetInstance.Get(mallId, uid, id);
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

            #region 活动
            var activity = CustomBusiness.GetInstance.getActivityByID(actID);
            if (activity == null || activity.IsOnline == false)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "活动已经下架，或者删除";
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
                    var ownCount = DShoppingCartBusiness.GetInstance.CountByUserOfProductId(uid, mallId, shoppingCart.ProductID);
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
            var result = DShoppingCartBusiness.GetInstance.UpdateStatus(uid, idList);
            response.Code = result.Code;
            response.Message = result.Message;
            return response;
        }
        #endregion

        #region 添加指定商品的规格到购物车 done
        /// <summary>
        /// 添加指定商品的规格到购物车
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="shopId"></param>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="quantity"></param>
        /// <param name="mallId"></param>
        /// <param name="wineLabelID"></param>
        /// <param name="wineLabelBackID"></param>
        /// <param name="wineWishID"></param>
        /// <param name="wishTitle"></param>
        /// <param name="wTFont"></param>
        /// <param name="wishContent"></param>
        /// <param name="wCFont"></param>
        /// <param name="actID"></param>
        /// <param name="isFromOrder"></param>
        /// <returns></returns>
        public ResponseModel Add(long uid, long shopId, long productId, string propertyValueIds, int quantity, long mallId,
            long wineLabelID, long wineLabelBackID, long wineWishID, string wishTitle, string wTFont, string wishContent, string wCFont
            , string wCFontSize
            , string titleImg, string contentImg, long actID,
            string distributCode, bool isFromOrder = false, long titleCongfigID = 0, long titleTemplateID = 0
            , string wCTextAlign = null, string wCVerticalAlign = null, bool isWordHand = false)
        {
            ResponseModel response = new ResponseModel();
            //因有H5的页面需要校验一下
            var info = UserBusiness.GetInstance.GetByUID(uid, mallId);
            if (info == null)
            {
                response.Code = CodeEnum.UserTokenError;
                response.Message = "登录信息有误";
                return response;
            }
            #region 活动
            var activity = CustomBusiness.GetInstance.GetActivityByProductID(productId);
            if (activity == null || activity.IsOnline == false)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "活动已经下架，或者删除";
                return response;
            }
            if (activity.ActType != ActTypeEnum.Creation && activity.ActType != ActTypeEnum.Normal) {
                response.Code = CodeEnum.Error;
                response.Message = "该商品不可加入购物车";
                return response;
            }
            actID = activity.ID;
            if (shopId <= 0)
            {
                shopId = activity.ShopID;
            };
            #endregion

            #region 主题与酒标关系的校验
            //做添加检查
            ResponseModel checkTitleResponse = CheckTitleConfig(mallId, titleCongfigID, wineLabelID, wineLabelBackID);
            if (checkTitleResponse.Code != CodeEnum.Success)
            {
                response.Code = checkTitleResponse.Code;
                response.Message = checkTitleResponse.Message;
                return response;
            }

            #endregion

            if (activity.ActType == ActTypeEnum.Normal &&
                (string.IsNullOrWhiteSpace(titleImg) || string.IsNullOrWhiteSpace(contentImg)
                || string.IsNullOrWhiteSpace(wishTitle)
                || string.IsNullOrWhiteSpace(wishContent)
                || string.IsNullOrWhiteSpace(wCFont)
                || string.IsNullOrWhiteSpace(wTFont)
                || string.IsNullOrWhiteSpace(wCFontSize)))
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "参数错误";
                return response;
            }
            //做添加检查
            ResponseModel<Tuple<Product, ProductSpec>> checkResponse = shoppingCartService.Check(mallId, uid, shopId, productId, propertyValueIds, quantity, isFromOrder: isFromOrder);
            if (checkResponse.Code != CodeEnum.Success)
            {
                response.Code = checkResponse.Code;
                response.Message = checkResponse.Message;
                return response;
            }


            Product product = checkResponse.Data.Item1;
            ProductSpec productSpecModel = checkResponse.Data.Item2;


            //注意：因为除了支持用户选择酒体、风味(即sku)之外,还需要支持定制酒标和寄语，所以不能仅仅根据sku来判断商品是否相同
            //新增购物商品
            //获取属性和属性名称，并冗余到购物车中
            var propertyValueIdList = new List<long>();
            propertyValueIds.Split(',').ToList().ForEach(x => { long.TryParse(x, out long res); propertyValueIdList.Add(res); });
            if (propertyValueIdList == null || propertyValueIdList.Count != 2)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "酒体或者风味，请同时选择";
                return response;
            }
            long propertyValueId1 = propertyValueIdList[0];
            long propertyValueId2 = propertyValueIdList[1];
            List<PropertyValueBModel> properyList = ProductBusiness.GetInstance.GetPropertyAndValueList(productId, propertyValueIdList);
            PropertyValueBModel value1 = properyList.FirstOrDefault(x => x.ID == propertyValueId1);
            PropertyValueBModel value2 = properyList.FirstOrDefault(x => x.ID == propertyValueId2);
            DateTime? distributTime = null;
            if (!string.IsNullOrEmpty(distributCode)) { distributTime = DateTime.Now; }

            DShoppingCart shoppingCart = new DShoppingCart()
            {
                CreateTime = DateTime.Now,
                MallID = mallId,
                ShopID = product.ShopID,
                ProductID = product.ID,
                ProductName = product.Name,
                PropertyIds = productSpecModel.PropertyIds,
                PropertyNames = productSpecModel.PropertyNames,
                PropertyValueIds = productSpecModel.PropertyValueIds,
                PropertyValueNames = productSpecModel.PropertyValueNames,
                Quantity = quantity,
                WineLabelID = wineLabelID,
                WineLabelBackID = wineLabelBackID,
                WineWishID = wineWishID,
                WishTitle = wishTitle,
                WTFont = wTFont,
                WishContent = wishContent,
                WCFont = wCFont,
                WCFontSize = wCFontSize,
                ActID = actID,

                Property1ValueID = value1.ID,
                PropertyValueName = value1.PropertyValue,
                Property2ValueID = value2.ID,
                Property2ValueName = value2.PropertyValue,

                Status = Status.Normal,
                UID = uid,
                UpdateTime = DateTime.Now,
                CreatorID = uid,
                Creator = info.NickName,
                Updator = info.NickName,
                UpdatorID = uid,
                DistributCode = distributCode,
                DistributTime = distributTime,
                ActType = activity.ActType,

                TitleConfigID = titleCongfigID,
                TitleTemplateID = titleTemplateID,
                WCTextAlign = wCTextAlign,
                WCVerticalAlign = wCVerticalAlign,
                IsWordHand = isWordHand,
            };

            DShoppingCartBusiness.GetInstance.AddShoppingCart(shoppingCart);
            if (activity.ActType == ActTypeEnum.Normal)
            {
                SaveImg(titleImg, contentImg, shoppingCart);
            }
            return response;
        }

        /// <summary>
        /// 校验主题上下架、酒标/徽标与主题的绑定关系
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="titleConfigID"></param>
        /// <param name="wineLabelID"></param>
        /// <param name="wineLabelBackID"></param>
        /// <returns></returns>
        private ResponseModel CheckTitleConfig(long mid, long titleConfigID, long wineLabelID, long wineLabelBackID)
        {
            ResponseModel response = new ResponseModel();
            if (titleConfigID == 0)
            {
                //为兼容老数据，主题配置ID未传入的不做校验
                return response;
            }

            var titleConfig = CustomTitleBusiness.GetInstance.GetTitleConfigById(titleConfigID);
            if (titleConfig == null)
            {
                response.Code = CodeEnum.ConfigOrDataError;
                response.Message = "主题不存在或已经删除";
                return response;
            }
            if (titleConfig.ConfigStatus != CustomTitleConfigStatus.OnLine)
            {
                response.Code = CodeEnum.ItemNotExist;
                response.Message = "主题已下架";
                return response;
            }

            var titleLabels = CustomTitleBusiness.GetInstance.GetTitleLableConfigs(mid, titleConfigID);

            if (wineLabelID > 0 && titleLabels.Exists(x => x.LabelID.Equals(wineLabelID)) == false)
            {
                response.Code = CodeEnum.ItemNotExist;
                response.Message = "主题未包括该徽标";
                return response;
            }
            if (wineLabelBackID > 0 && titleLabels.Exists(x => x.LabelID.Equals(wineLabelBackID)) == false)
            {
                response.Code = CodeEnum.ItemNotExist;
                response.Message = "主题未包括该酒标";
                return response;
            }

            return response;
        }

        /// <summary>
        /// 保存相关图片
        /// </summary>
        /// <param name="titleImg"></param>
        /// <param name="contentImg"></param>
        /// <param name="shoppingCart"></param>
        private void SaveImg(string titleImg, string contentImg, DShoppingCart shoppingCart, bool isAdd = true)
        {
            if (!isAdd)
            {
                CustomPhotoBusiness.GetInstance.UpdatePhoto(shoppingCart.ID, titleImg, CustomPhotoType.Cart_WishTitle);
                CustomPhotoBusiness.GetInstance.UpdatePhoto(shoppingCart.ID, contentImg, CustomPhotoType.Cart_WishContent);
                return;
            }
            var title_photo = new CustomPhoto(shoppingCart.MallID, shoppingCart.ID, CustomPhotoType.Cart_WishTitle, titleImg);
            var content_photo = new CustomPhoto(shoppingCart.MallID, shoppingCart.ID, CustomPhotoType.Cart_WishContent, contentImg);
            CustomPhotoBusiness.GetInstance.InsertBatch(new List<CustomPhoto> {
            title_photo,
            content_photo
            });
        }
        #endregion


        /// <summary>
        /// 获取购物车明细 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<GetDCartPreDataModel> GetCartDetail(long id, long mallID, long uid)
        {
            var result = new ResponseModel<GetDCartPreDataModel>();
            var info = UserBusiness.GetInstance.GetByUID(uid, mallID);
            if (info == null)
            {
                result.Code = CodeEnum.UserTokenError;
                result.Message = "登录信息有误";
                return result;
            }
            var cartInfo = DShoppingCartBusiness.GetInstance.GetById(id, uid);
            if (cartInfo == null || cartInfo.MallID != mallID)
            {
                result.Message = "参数错误";
                result.Code = CodeEnum.Error;
                return result;
            }
            ResponseModel<bool> checkVipRightsResponse = OrderBusiness.GetInstance.CheckVipRights(uid, cartInfo.ProductID, cartInfo.MallID);
            if (checkVipRightsResponse.Code != Code.CodeEnum.Success)
            {

                result.Message = checkVipRightsResponse.Message;
                result.Code = checkVipRightsResponse.Code;
                return result;
            }
            var user = UserBusiness.GetInstance.GetByUID(uid, cartInfo.MallID);
            if (user == null)
            {
                result.Code = Code.CodeEnum.UserTokenError;
                result.Message = "用户未登录或身份失效";
                return result;
            }
            var res = DShoppingCartBusiness.GetInstance.GetCartDetailData(cartInfo);
            result.Code = res.Code;
            result.Message = res.Message;
            if (result.Code != CodeEnum.Success) { return result; }


            result.Data = ModelConverter.ConvertObject<GetCProductPreDataModel, GetDCartPreDataModel>(res.Data);
            result.Data.ProductID = cartInfo.ProductID;
            result.Data.ShopID = cartInfo.ShopID;
            if (cartInfo.ActType == ActTypeEnum.Creation)
            {
                result.Data.WTFont = res.Data.Wishes.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle)?.Font ?? "";
                result.Data.WCFont = res.Data.Wishes.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.Font ?? "";
                result.Data.WCFontSize = res.Data.Wishes.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.Size ?? "";
                result.Data.TitleImg = res.Data.Wishes.FrontEffectPhoto;
                result.Data.ContentImg = res.Data.Wishes.BackEffectPhoto;
            }
            else
            {
                Get3DImg(result.Data, id, mallID);
                result.Data.WTFont = cartInfo.WTFont;
                result.Data.WCFont = cartInfo.WCFont;
                result.Data.WCFontSize = cartInfo.WCFontSize;
                result.Data.WCTextAlign = cartInfo.WCTextAlign;
                result.Data.WCVerticalAlign = cartInfo.WCVerticalAlign;
            }
            result.Data.IsWordHand = cartInfo.IsWordHand;
            GetPreDataService.GetInstance.SaveCookie(result.Data, cartInfo.IsWordHand);
            return result;

        }

        /// <summary>
        /// 获取3D效果图
        /// </summary>
        /// <param name="data"></param>
        /// <param name="cartId"></param>
        /// <param name="mallID"></param>
        private void Get3DImg(GetDCartPreDataModel data, long cartId, long mallID)
        {
            var customPhotos = CustomPhotoBusiness.GetInstance.GetPhotos(mallID, cartId, new List<CustomPhotoType> {
            CustomPhotoType.Cart_WishContent,
            CustomPhotoType.Cart_WishTitle
            });
            data.TitleImg = customPhotos.FirstOrDefault(x => x.Type == CustomPhotoType.Cart_WishTitle)?.Url ?? "";
            data.ContentImg = customPhotos.FirstOrDefault(x => x.Type == CustomPhotoType.Cart_WishContent)?.Url ?? "";
        }

        public ResponseModel Update(long uid, long mallID, UpdShoppingCartRequest request)
        {
            ResponseModel response = new ResponseModel();
            //因有H5的页面需要校验一下
            var info = UserBusiness.GetInstance.GetByUID(uid, mallID);
            if (info == null)
            {
                response.Code = CodeEnum.UserTokenError;
                response.Message = "登录信息有误";
                return response;
            }
            response = CheckData(request);
            if (response.Code != CodeEnum.Success)
            {
                return response;
            }
            var cart = DShoppingCartBusiness.GetInstance.GetById(request.ID, uid);
            if (cart == null)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "参数错误";
                return response;
            }
            #region 活动
            var activity = CustomBusiness.GetInstance.getActivityByID(cart.ActID);
            if (activity == null || activity.IsOnline == false)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "活动已经下架，或者删除";
                return response;
            }

            #endregion

            #region 主题与酒标关系的校验
            //做添加检查
            ResponseModel checkTitleResponse = CheckTitleConfig(mallID, request.TitleConfigID, request.WineLabelID, request.WineLabelBackID);
            if (checkTitleResponse.Code != CodeEnum.Success)
            {
                response.Code = checkTitleResponse.Code;
                response.Message = checkTitleResponse.Message;
                return response;
            }

            #endregion

            if (activity.ActType == ActTypeEnum.Normal && (string.IsNullOrWhiteSpace(request.TitleImg) || string.IsNullOrWhiteSpace(request.ContentImg) || string.IsNullOrWhiteSpace(request.WCFontSize)))
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "参数错误";
                return response;
            }
            //做添加检查
            ResponseModel<Tuple<Product, ProductSpec>> checkResponse = shoppingCartService.Check(mallID, uid, cart.ShopID, request.ProductId, request.PropertyValueIds, cart.Quantity, isFromOrder: true);
            if (checkResponse.Code != CodeEnum.Success)
            {
                response.Code = checkResponse.Code;
                response.Message = checkResponse.Message;
                return response;
            }


            Product product = checkResponse.Data.Item1;
            ProductSpec productSpecModel = checkResponse.Data.Item2;

            var propertyValueIdList = new List<long>();
            request.PropertyValueIds.Split(',').ToList().ForEach(x => { long.TryParse(x, out long res); propertyValueIdList.Add(res); });
            if (propertyValueIdList == null || propertyValueIdList.Count != 2)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "酒体或者风味，请同时选择";
                return response;
            }
            long propertyValueId1 = propertyValueIdList[0];
            long propertyValueId2 = propertyValueIdList[1];
            List<PropertyValueBModel> properyList = ProductBusiness.GetInstance.GetPropertyAndValueList(cart.ProductID, propertyValueIdList);
            PropertyValueBModel value1 = properyList.FirstOrDefault(x => x.ID == propertyValueId1);
            PropertyValueBModel value2 = properyList.FirstOrDefault(x => x.ID == propertyValueId2);
            DShoppingCart shoppingCart = new DShoppingCart()
            {
                ID = request.ID,
                ProductID = request.ProductId,
                PropertyValueIds = request.PropertyValueIds,

                ProductName = product.Name,
                PropertyIds = productSpecModel.PropertyIds,
                PropertyNames = productSpecModel.PropertyNames,
                PropertyValueNames = productSpecModel.PropertyValueNames,

                Property1ValueID = value1.ID,
                PropertyValueName = value1.PropertyValue,
                Property2ValueID = value2.ID,
                Property2ValueName = value2.PropertyValue,

                WineLabelID = request.WineLabelID,
                WineLabelBackID = request.WineLabelBackID,
                WineWishID = request.WineWishID,
                WishTitle = request.WishTitle,
                WTFont = request.WTFont,
                WishContent = request.WishContent,
                WCFont = request.WCFont,
                WCFontSize = request.WCFontSize,
                Updator = info.NickName,
                UpdatorID = uid,

                TitleConfigID = request.TitleConfigID,
                TitleTemplateID = request.TitleTemplateID,
                WCTextAlign = request.WCTextAlign,
                WCVerticalAlign = request.WCVerticalAlign,
                IsWordHand = request.IsWordHand
            };
            DShoppingCartBusiness.GetInstance.UpdShoppingCart(shoppingCart);
            if (activity.ActType == ActTypeEnum.Normal)
            {
                SaveImg(request.TitleImg, request.ContentImg, shoppingCart, false);
            }
            return response;
        }

        private ResponseModel CheckData(UpdShoppingCartRequest request)
        {
            ResponseModel res = new ResponseModel();
            if (request.WineLabelID <= 0)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "请选择logo";
                return res;
            }
            if (request.WineLabelBackID <= 0)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "请选择酒标背景";
                return res;
            }
            if (string.IsNullOrWhiteSpace(request.WishTitle) || string.IsNullOrWhiteSpace(request.WTFont))
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "私定姓名相关信息不全";
                return res;
            }
            if (string.IsNullOrWhiteSpace(request.WishContent) || string.IsNullOrWhiteSpace(request.WCFont) || string.IsNullOrWhiteSpace(request.WCFontSize))
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "寄语相关信息不全";
                return res;
            }
            return res;
        }


        /// <summary>
        /// 实时获取勾选购物车商品价格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="cartIds"></param>
        /// <returns></returns>
        public ResponseModel<GetCartProductPriceModel> GetCartProductPrice(long mallID, long uid, List<long> cartIds)
        {
            var result = new ResponseModel<GetCartProductPriceModel>();
            result.Data = new GetCartProductPriceModel();
            if (mallID < 1000)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            if (cartIds == null || cartIds.Count == 0)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var list = DShoppingCartBusiness.GetInstance.GetList(uid, mallID, cartIds);
            if (list.Count == 0) { return result; }

            List<Product> products = null;
            List<ProductProperty> productProperties = null;
            List<ProductPropertyValue> productPropertyValues = null;
            List<ProductSpec> productSpecs = null;
            List<ProductSpecExpenses> productSpecExpenseList = null;
            Result res = CustomBusiness.GetInstance.GetProductInfo(list.Select(x => x.ProductID).Distinct().ToList(), out products, out productProperties, out productPropertyValues, out productSpecs, out productSpecExpenseList);
            if (res.Code != Code.CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }
            #region 获取商品折扣信息
            //获取商户配置的商品折扣信息
            ShopMarketingConfig smConfig = ShopMarketingConfigBusiness.GetInstance.GetByShopID(mallID, products.FirstOrDefault().ShopID);
            List<WineBodySModel> wineBodyList = new List<WineBodySModel>();
            Dictionary<long, int> dict = new Dictionary<long, int>();
            foreach (var cart in list)
            {
                var product = products.FirstOrDefault(x => x.ID == cart.ProductID);
                if (wineBodyList.Exists(x => x.PropertyValueID == cart.Property1ValueID)) { continue; }
                WineBodySModel wineBodySModel = new WineBodySModel();


                //获取规格
                ProductSpec productSpec = productSpecs.Where(x => x.PropertyValueIds == cart.PropertyValueIds).FirstOrDefault();

                //获取规格价格
                ProductSpecExpenses productSpecExpenses = productSpecExpenseList.Where(x => x.ProductSpecID == productSpec.ID && x.MallID == cart.MallID).FirstOrDefault();
                wineBodySModel.PropertyValueID = cart.Property1ValueID;
                wineBodySModel.Price = productSpecExpenses.Price;
                wineBodySModel.SumPrice = productSpecExpenses.SumPrice;
                wineBodySModel.MarketPrice = productSpecExpenses.MarketPrice;
                wineBodySModel.IsOpenCLDiscount = smConfig.IsOpenCLDiscount && product.IsOpenCLDiscount;
                wineBodySModel.Price2 = productSpecExpenses.Price;

                wineBodyList.Add(wineBodySModel);
            }
            CustomBusiness.GetInstance.ProductPriceRate(mallID, uid, wineBodyList, smConfig);
            #endregion
            foreach (var item in list)
            {
                WineBodySModel wineBodySModel = wineBodyList.FirstOrDefault(x => x.PropertyValueID == item.Property1ValueID);
                result.Data.Amount += wineBodySModel.Price2 * item.Quantity;
            }
            result.Data.IsOpenCLDiscount = wineBodyList.FirstOrDefault().IsOpenCLDiscount;
            var discount = Convert.ToDecimal(wineBodyList.FirstOrDefault().CurrentDRCardLevel?.DiscountRate * 10 ?? 0);
            result.Data.Discount = discount;
            result.Data.DiscountDesc = CustomBusiness.GetInstance.GetDiccountDesc(discount, wineBodyList.FirstOrDefault().CurrentDRCardLevel?.CardLevelDesc ?? "");
            return result;
        }

        /// <summary>
        /// 新购物车保存接口
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallID"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateSave(long uid, long mallID, UpdShoppingCartRequest request)
        {
            var cart = DShoppingCartBusiness.GetInstance.GetById(request.ID, uid) ?? new DShoppingCart();
            if (cart.ActType == ActTypeEnum.Normal && (request.TitleConfigID <= 0 || request.TitleTemplateID <= 0))
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "请选择主题相关信息");
            }
            return Update(uid, mallID, request);
        }

        /// <summary>
        /// 新购物车 新增接口
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="sid"></param>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="quantity"></param>
        /// <param name="mallID"></param>
        /// <param name="wineLabelID"></param>
        /// <param name="wineLabelBackID"></param>
        /// <param name="wineWishID"></param>
        /// <param name="wishTitle"></param>
        /// <param name="wTFont"></param>
        /// <param name="wishContent"></param>
        /// <param name="wCFont"></param>
        /// <param name="wCFontSize"></param>
        /// <param name="titleImg"></param>
        /// <param name="contentImg"></param>
        /// <param name="actID"></param>
        /// <param name="distributCode"></param>
        /// <param name="isFromOrder"></param>
        /// <param name="titleConfigID"></param>
        /// <param name="titleTemplateID"></param>
        /// <returns></returns>
        public ResponseModel Save(long uid, long sid, long productId, string propertyValueIds, int quantity, long mallID, long wineLabelID, long wineLabelBackID
            , long wineWishID, string wishTitle, string wTFont, string wishContent, string wCFont, string wCFontSize, string titleImg, string contentImg, long actID
            , string distributCode, bool isFromOrder, long titleConfigID, long titleTemplateID, string wCTextAlign, string wCVerticalAlign, bool isWordHand)
        {
            var act = CustomBusiness.GetInstance.GetActivityByProductID(productId) ?? new CustomActivity();

            if (act.ActType == ActTypeEnum.Normal && (titleConfigID <= 0 || titleTemplateID <= 0))
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "请选择主题相关信息");
            }
            return Add(uid, sid, productId, propertyValueIds, quantity, mallID, wineLabelID, wineLabelBackID, wineWishID, wishTitle, wTFont, wishContent
                , wCFont, wCFontSize, titleImg, contentImg, actID, distributCode, isFromOrder: isFromOrder, titleCongfigID: titleConfigID, titleTemplateID: titleTemplateID, wCTextAlign, wCVerticalAlign, isWordHand: isWordHand);
        }

    }
}
