using Mallcoo.Lib.Enum;
using Mc.ClientUser.Service.ContractModel;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.General.Custom;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 酒鬼酒定制业务
    /// </summary>
    public class CustomBusiness
    {
        #region GetInstance
        private static Lazy<CustomBusiness> _instance = new Lazy<CustomBusiness>(() => new CustomBusiness());

        public static CustomBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private CustomBusiness()
        { }

        #region 仓储

        /// <summary>
        /// 商品定制活动 -  仓储
        /// </summary>

        CustomActivityRepository CustomActRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        /// <summary>
        /// 商品定制活动规则配置表 -  仓储
        /// </summary>
        CustomConfigRepository CustomConfRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        /// <summary>
        /// 寄存方式配置
        /// </summary>
        DepositConfigRepository depositConfigRep => RepositoryContainer.Resolve<DepositConfigRepository>();

        /// <summary>
        /// 寄语文案库
        /// </summary>
        CustomWishConfigRepository customWishConfigRep => RepositoryContainer.Resolve<CustomWishConfigRepository>();

        /// <summary>
        /// 酒窖定制信息保存
        /// </summary>
        CellarCustomizeDetailRepository cellarCustomizeDetailRep => RepositoryContainer.Resolve<CellarCustomizeDetailRepository>();
        #endregion


        /// <summary>
        /// 获取默认的定制活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public CustomActivity getDefaultActivity(long mallID, ActTypeEnum actType = ActTypeEnum.Normal, long productId = 0)
        {
            var filter = CustomActivityRepository.Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal && x.IsOnline);
            if (productId > 0)
            {
                filter &= CustomActivityRepository.Filter.Where(x => x.ProductID == productId);
            }
            if (actType != 0) {
                filter &= CustomActivityRepository.Filter.Where(x => x.ActType == actType);
            }
            var sort = CustomActivityRepository.Sort.Ascending(x => x.ID);
            return CustomActRep.Get(filter: filter, sort: sort);

        }

        /// <summary>
        /// 获取默认的定制活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<CustomActivity> GetActivities(long mallID, ActTypeEnum actType = ActTypeEnum.Normal)
        {
            return CustomActRep.GetList(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsOnline && actType == x.ActType, sortExp: s => s.ID, sortType: MongoDB.Repository.SortType.Descending);

        } 
        /// <summary>
        /// 获取默认的定制活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<CustomActivity> GetActivities(long mallID, List<ActTypeEnum> actTypes)
        {
            return CustomActRep.GetList(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsOnline && actTypes.Contains( x.ActType), sortExp: s => s.ID, sortType: MongoDB.Repository.SortType.Descending);

        }

        /// <summary>
        /// 根据商品Id获取定制活动集合
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<CustomActivity> GetActivityByProductIDs(long mallId, List<long> productIds)
        {
            return CustomActRep.GetList(x => x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsOnline && productIds.Contains(x.ProductID), sortExp: s => s.ID, sortType: MongoDB.Repository.SortType.Descending);
        }

        /// <summary>
        /// 通过ID获取
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public CustomActivity getActivityByID(long id)
        {
            return CustomActRep.Get(id);

        }
        /// <summary>
        /// 通过ProductID获取
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public CustomActivity GetActivityByProductID(long productID)
        {
            return CustomActRep.Get(x => x.ProductID == productID && x.Status == Mallcoo.Lib.Enum.Status.Normal);

        }

        /// <summary>
        /// 获取定制活动下的配置
        /// </summary>
        /// <param name="actId"></param>
        /// <returns></returns>
        public List<CustomConfig> GetConfigs(long actId, List<long> configIds)
        {
            return CustomConfRep.GetList(x => x.ActID == actId && configIds.Contains(x.ID));
        }



        /// <summary>
        /// 获取定制活动下的配置
        /// </summary>
        /// <param name="actId"></param>
        /// <returns></returns>
        public List<CustomConfig> GetConfigByActID(long actId)
        {
            return CustomConfRep.GetList(x => x.ActID == actId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }

        /// <summary>
        /// 获取某定制活动下某类型的配置
        /// </summary>
        /// <param name="actId"></param>
        /// <param name="types"></param>
        /// <returns></returns>
        public List<CustomConfig> getConfigByType(long actId, List<CustomConfigType> types)
        {
            return CustomConfRep.GetList(x => x.ActID == actId && types.Contains(x.Type) && x.Status == Mallcoo.Lib.Enum.Status.Normal, sortExp: x => x.Sort, sortType: MongoDB.Repository.SortType.Descending);
        }



        /// <summary>
        /// 获取某定制活动下某类型的配置
        /// </summary>
        /// <param name="actId"></param>
        /// <param name="types"></param>
        /// <returns></returns>
        public List<CustomConfig> GetConfigByType(List<long> actIds, List<CustomConfigType> types)
        {
            return CustomConfRep.GetList(x => actIds.Contains(x.ActID) && types.Contains(x.Type) && x.Status == Mallcoo.Lib.Enum.Status.Normal, sortExp: x => x.ID, sortType: MongoDB.Repository.SortType.Ascending);
        }

        /// <summary>
        /// 计算会员优惠
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="wineBodySModels"></param>
        /// <param name="smConfig"></param>
        public void ProductPriceRate(long mallID, long userID, List<WineBodySModel> wineBodySModels, ShopMarketingConfig smConfig)
        {
            if (smConfig == null || userID == 0)
            {
                return;
            }

            //获取用户对应的 商场会员等级 和 付费会员等级
            UserCardLevelBModel uclModel = OrderBusiness.GetInstance.GetUserCardLevel(mallID, userID);

            //获取商户是否需要做卡级折扣优惠，如果做，则返回符合要求的最佳折扣率
            Result<decimal, CardLevelDRConfig> getDiscountRateResult = OrderBusiness.GetInstance.GetDiscountRateByCardLevel(uclModel, smConfig);
            if (getDiscountRateResult.Code != ShoppingMall.ClientApp.Code.CodeEnum.Success)
            {
                return;
            }

            foreach (var wineBody in wineBodySModels)
            {
                //先计算商品总的价格
                wineBody.Price2 = wineBody.Price;

                //1. 如果商品自身没有开启会员等级折扣，则无需处理商品价格
                if (!wineBody.IsOpenCLDiscount)
                {
                    continue;
                }

                //2. 用户本身没有任何卡级，则也不需要做折扣处理
                if (string.IsNullOrEmpty(uclModel.MallCardLevelID) && string.IsNullOrEmpty(uclModel.VipCardLevelID))
                {
                    continue;
                }


                #region 3. 开始计算商品折扣优惠

                //计算商品售卖金额
                if (wineBody.Price > 0)
                {

                    //计算出该商品折扣后的售卖金额
                    wineBody.Price2 = wineBody.Price * getDiscountRateResult.Data;
                    //保留两位小数，舍弃第三位及之后的小数
                    wineBody.Price2 = Math.Floor((wineBody.Price2 * 100)) / 100;
                    //保证最小值必须是0.01
                    if (wineBody.Price2 < 0.01m)
                    {
                        wineBody.Price2 = 0.01m;
                    }
                    //计算出该商品实际优惠的金额
                    wineBody.DiscountPrice = wineBody.Price - wineBody.Price2;
                }
                #endregion

                wineBody.CurrentDRCardLevel = ModelConverter.ConvertObject<CardLevelDRConfig, CardLevelDRConfigModel>(getDiscountRateResult.Data2);

            }
        }


        /// <summary>
        /// 获取寄存配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetDepositConfigModel> GetDepositConfig(GetDepositConfigRequest request)
        {
            var result = new Result<GetDepositConfigModel>();
            result.Data = new GetDepositConfigModel();
            var depositConfig = depositConfigRep.GetConfigByShopID(request.MallID, request.ShopID);
            if (depositConfig == null)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "未找到储存配置";
                return result;
            }
            result.Data.ID = depositConfig.ID;
            result.Data.RuleDesc = depositConfig.Desc;
            result.Data.Items = ModelConverter.ConvertObject<List<DepositItem>, List<DepositModel>>(depositConfig.Items.OrderBy(x => x.Sort).ToList());
            foreach (var item in result.Data.Items)
            {
                item.HaveFree = item.FreeDuration > 0;
            }
            return result;
        }

        /// <summary>
        /// 获取商品预览信息
        /// </summary>
        /// <param name="request"></param>
        public async Task<Result<GetCProductPreDataModel>> GetProductPreData(GetCProductPreDataRequest request, long uid)
        {
            var res = new Result<GetCProductPreDataModel>();
            if (request.CheckParam())
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数有误";
                return res;
            }
            var data = new GetCProductPreDataModel();
            var act = CustomBusiness.GetInstance.GetActivityByProductID(request.ProductID);
            if (act == null || !act.IsOnline)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "未找到商品配置";
                return res;
            }
            data.ActID = act.ID;
            data.Tips = act.Tips;

            var configs = GetConfigs(request.ActID, new List<long> { request.WineLabelId, request.WineLabelBackId });
            configs.AddRange(getConfigByType(request.ActID, new List<CustomConfigType>() { CustomConfigType.WineBody, CustomConfigType.Relish, CustomConfigType.Wishes }));
            configs.AddRange(CustomOrderBusiness.GetInstance.GetCustomConfigsByTitleIds(request.MallID, new List<long> { request.TitleConfigID }, request.IsEdit));
            configs = configs.Distinct(x => x.ID).ToList();
            Product product = null;
            List<ProductProperty> productProperties = null;
            List<ProductPropertyValue> productPropertyValues = null;
            List<ProductSpec> productSpecs = null;
            List<ProductSpecExpenses> productSpecExpenseList = null;
            Result result = GetProductInfo(act.ProductID, out product, out productProperties, out productPropertyValues, out productSpecs, out productSpecExpenseList);
            if (result.Code != Code.CodeEnum.Success)
            {
                res.Code = result.Code;
                res.Message = result.Message;
                return res;
            }
            data.AfterSalePolicy = act.AfterSalePolicy;
            data.WineBody = GetWineBody(act, data, productSpecExpenseList, productSpecs, productProperties, productPropertyValues, configs.FirstOrDefault(x => x.ProductID == request.ProductID && x.PropertyValueID == request.Property1ValueID && x.Type == CustomConfigType.WineBody));
            data.Relish = GetRelish(productPropertyValues, configs.FirstOrDefault(x => x.ProductID == request.ProductID && x.PropertyValueID == request.Property2ValueID && x.Type == CustomConfigType.Relish));
            data.WineLabel = GetWineLabel(configs.FirstOrDefault(x => x.ID == request.WineLabelId && x.Type == CustomConfigType.WineLabel));
            data.WinLabelBack = GetWineLabel(configs.FirstOrDefault(x => x.ID == request.WineLabelBackId && x.Type == CustomConfigType.WineLabelBack));
            //前端显示酒标背景文案 
            data.WineLabel.Name = data.WinLabelBack.Name;
            data.Wishes = GetWishs(configs.FirstOrDefault(x => x.ProductID == request.ProductID && x.Type == CustomConfigType.Wishes));
            if (uid > 0) { GetDiscount(data, act, uid, product); }
            data.IsDeposit = act.IsDeposit;
            if (request.SelfBuy)
            {
                var resPlateformRateRes = await YODBusiness.GetInstance.GetPlateformRate(request.MallID, uid);
                if (resPlateformRateRes.Code != Code.CodeEnum.Success)
                {
                    res.Code = res.Code;
                    res.Message = res.Message;
                    return res;
                }
                data.SumPrice = data.Price = data.Price2 = Math.Floor(data.SumPrice * resPlateformRateRes.Data.BkgeRate) + Math.Floor(data.SumPrice * resPlateformRateRes.Data.PkgSvcRate) + Math.Floor(data.SumPrice * resPlateformRateRes.Data.GetReBkgeRate());
            }
            data.BottleType = configs.FirstOrDefault(x => x.Type == CustomConfigType.WineBody && x.PropertyValueID== request.Property1ValueID)?.Property4 ?? BottleType.liquor.ToString();
            res.Data = data;
            return res;
        }


        /// <summary>
        /// 获取折扣信息
        /// </summary>
        /// <param name="data"></param>
        /// <param name="act"></param>
        /// <param name="uid"></param>
        /// <param name="product"></param>
        public void GetDiscount(GetCProductPreDataModel data, CustomActivity act, long uid, Product product)
        {
            if (uid == 0) { return; }
            //获取商户配置的商品折扣信息
            ShopMarketingConfig smConfig = ShopMarketingConfigBusiness.GetInstance.GetByShopID(act.MallID, act.ShopID);
            if (smConfig == null) { return; }
            //只有商品自己和对应商户的会员折扣开关都打开了，才算开启了折扣
            data.IsOpenCLDiscount = smConfig.IsOpenCLDiscount && product.IsOpenCLDiscount;
            if (!data.IsOpenCLDiscount) { return; }
            //获取用户对应的 商场会员等级 和 付费会员等级
            UserCardLevelBModel uclModel = OrderBusiness.GetInstance.GetUserCardLevel(act.MallID, uid);

            //获取商户是否需要做卡级折扣优惠，如果做，则返回符合要求的最佳折扣率
            Result<decimal, CardLevelDRConfig> getDiscountRateResult = OrderBusiness.GetInstance.GetDiscountRateByCardLevel(uclModel, smConfig);
            if (getDiscountRateResult.Code != ShoppingMall.ClientApp.Code.CodeEnum.Success)
            {
                return;
            }
            //2. 用户本身没有任何卡级，则也不需要做折扣处理
            if (string.IsNullOrEmpty(uclModel.MallCardLevelID) && string.IsNullOrEmpty(uclModel.VipCardLevelID))
            {
                return;
            }
            if (data.Price <= 0) { return; }

            //计算出该商品折扣后的售卖金额
            data.Price2 = data.Price * getDiscountRateResult.Data;
            //保留两位小数，舍弃第三位及之后的小数
            data.Price2 = Math.Floor((data.Price2 * 100)) / 100;
            //保证最小值必须是0.01
            if (data.Price2 < 0.01m)
            {
                data.Price2 = 0.01m;
            }
            data.DiscountPrice = data.Price - data.Price2;
            data.Discount = getDiscountRateResult.Data * 10;
            data.DiscountDesc = GetDiccountDesc(data.Discount, getDiscountRateResult.Data2.CardLevelDesc);
        }

        /// <summary>
        /// 折扣优惠说明
        /// </summary>
        /// <param name="discount"></param>
        /// <param name="cardLevelDesc"></param>
        /// <returns></returns>
        public string GetDiccountDesc(decimal discount, string cardLevelDesc)
        {
            string desc = string.Empty;
            if (discount > 0 && !string.IsNullOrWhiteSpace(cardLevelDesc))
            {
                string str = (discount * 10).ToString().TrimEnd('0').TrimEnd('.');
                if (discount == Math.Floor(discount))
                {
                    str = (discount).ToString().TrimEnd('0').TrimEnd('.');
                }
                desc = $"已享{cardLevelDesc}{str}折优惠";
            }
            return desc;
        }

        /// <summary>
        /// 获取商品相关信息
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="product"></param>
        /// <param name="productProperties"></param>
        /// <param name="productPropertyValues"></param>
        /// <param name="productSpecs"></param>
        /// <param name="productSpecExpenseList"></param>
        /// <returns></returns>
        public Result GetProductInfo(long productID, out Product product, out List<ProductProperty> productProperties, out List<ProductPropertyValue> productPropertyValues, out List<ProductSpec> productSpecs, out List<ProductSpecExpenses> productSpecExpenseList)
        {
            var res = new Result();
            product = null;
            productProperties = null;
            productPropertyValues = null;
            productSpecs = null;
            productSpecExpenseList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                product = ProductBusiness.GetInstance.GetProductById(productID);
                if (product == null)
                {
                    res.Code = Code.CodeEnum.ParameterError;
                    res.Message = "未找到商品";
                    return res;
                }
                //获取商品对应的属性
                productProperties = ProductBusiness.GetInstance.GetProductPropertyList(work, productID).ToList();
                //获取商品对应的属性值
                productPropertyValues = ProductBusiness.GetInstance.GetProductPropertyValueList(work, productID).ToList();
                //获取商品对应的规格
                productSpecs = ProductBusiness.GetInstance.GetProductSpecList(work, productID).ToList();
                //获取商品对应的售价体系
                productSpecExpenseList = ProductBusiness.GetInstance.GetProductSpecExpensesList(work, productID).ToList();
            }
            if (productProperties == null || productProperties.Count != 2)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "商品配置异常，需要包含酒体和风味两个属性";
                return res;
            }
            return res;
        }


        /// <summary>
        /// 获取商品相关信息
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="product"></param>
        /// <param name="productProperties"></param>
        /// <param name="productPropertyValues"></param>
        /// <param name="productSpecs"></param>
        /// <param name="productSpecExpenseList"></param>
        /// <returns></returns>
        public Result GetProductInfo(List<long> productIDs, out List<Product> products, out List<ProductProperty> productProperties, out List<ProductPropertyValue> productPropertyValues, out List<ProductSpec> productSpecs, out List<ProductSpecExpenses> productSpecExpenseList)
        {
            var res = new Result();
            products = null;
            productProperties = null;
            productPropertyValues = null;
            productSpecs = null;
            productSpecExpenseList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                products = ProductBusiness.GetInstance.GetProductByIds(work, productIDs);
                if (products == null || products.Count == 0)
                {
                    res.Code = Code.CodeEnum.ParameterError;
                    res.Message = "未找到商品";
                    return res;
                }
                //获取商品对应的属性
                productProperties = ProductBusiness.GetInstance.GetProductPropertyList(work, productIDs).ToList();
                //获取商品对应的属性值
                productPropertyValues = ProductBusiness.GetInstance.GetProductPropertyValueList(work, productIDs).ToList();
                //获取商品对应的规格
                productSpecs = ProductBusiness.GetInstance.GetProductSpecList(work, productIDs).ToList();
                //获取商品对应的售价体系
                productSpecExpenseList = ProductBusiness.GetInstance.GetProductSpecExpensesList(work, productIDs).ToList();
            }
            //if (productProperties == null || productProperties.Count != 2)
            //{
            //    res.Code = Code.CodeEnum.ParameterError;
            //    res.Message = "商品配置异常，需要包含酒体和风味两个属性";
            //    return res;
            //}
            return res;
        }


        /// <summary>
        /// 获取寄语相关配置
        /// </summary>
        /// <param name="customConfig"></param>
        /// <returns></returns>
        public WishesSModel GetWishs(CustomConfig wishesConfig)
        {
            return new WishesSModel()
            {
                ID = wishesConfig.ID,
                MainTitleExample = wishesConfig.Property1,
                SubTitleExample = wishesConfig.Property2,
                FrontEffectPhoto = wishesConfig.Photo1,
                BackEffectPhoto = wishesConfig.Photo2,
                SizeAttr = ModelConverter.ConvertObject<List<SizeAttribute>, List<SizeAttributeSModel>>(wishesConfig.SizeAttr),
                ColorAttr = ModelConverter.ConvertObject<List<ColorAttribute>, List<ColorAttributeSModel>>(wishesConfig.ColorAttr)
            };
        }

        /// <summary>
        /// 酒标与背景
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public WineLabelAndBackSModel GetWineLabel(CustomConfig item)
        {
            WineLabelAndBackSModel _item = new WineLabelAndBackSModel();
            _item.ID = item?.ID ?? 0;
            _item.Code = item?.Property1 ?? "";
            _item.Name = item?.Property2 ?? "";
            _item.Photo = item?.Photo1 ?? "";
            return _item;
        }

        /// <summary>
        /// 获取风味信息
        /// </summary>
        /// <param name="productPropertyValues"></param>
        /// <param name="relish"></param>
        /// <returns></returns>
        public RelishSModel GetRelish(List<ProductPropertyValue> productPropertyValues, CustomConfig relish)
        {
            ProductPropertyValue productPropertyValue = productPropertyValues.Where(x => x.ID == relish.PropertyValueID).FirstOrDefault();

            RelishSModel relishSModel = new RelishSModel();
            relishSModel.PropertyValueID = productPropertyValue.ID;
            relishSModel.PropertyValueName = productPropertyValue.Name;
            relishSModel.Flavor = relish.Property1;
            relishSModel.Desc = relish.Property2;
            relishSModel.Photo = relish.Photo1;
            return relishSModel;
        }

        /// <summary>
        /// 获取酒体以及 商品价格信息
        /// </summary>
        /// <param name="data"></param>
        /// <param name="productSpecExpenseList"></param>
        /// <param name="productSpecs"></param>
        /// <param name="productProperties"></param>
        /// <param name="productPropertyValues"></param>
        /// <param name="wineBody"></param>
        /// <returns></returns>
        public WineBodyModel GetWineBody(CustomActivity act, GetCProductPreDataModel data, List<ProductSpecExpenses> productSpecExpenseList, List<ProductSpec> productSpecs, List<ProductProperty> productProperties, List<ProductPropertyValue> productPropertyValues, CustomConfig wineBody)
        {
            WineBodyModel wineBodySModel = new WineBodyModel();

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
            wineBodySModel.Year = act.ActType == ActTypeEnum.Creation ? productProperty.Name : wineBody.Property2;
            wineBodySModel.Photo = wineBody.Photo1;

            data.Price = productSpecExpenses.Price;
            data.SumPrice = productSpecExpenses.SumPrice;
            data.MarketPrice = productSpecExpenses.MarketPrice;
            data.Price2 = productSpecExpenses.Price;
            data.DiscountPrice = data.Price - data.Price2;
            return wineBodySModel;
        }

        /// <summary>
        /// 根据商品ID获取商品所在活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public CustomActivity GetActivityByProductID(long mallID, long productID)
        {
            return CustomActRep.Get(x => x.MallID == mallID && x.ProductID == productID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }

        /// <summary>
        /// 获取寄语配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public List<CustomWishConfig> GetWishConfig(long mallID, long actID)
        {
            return customWishConfigRep.GetList(x => x.MallID == mallID && x.ActID == actID && x.Status == Mallcoo.Lib.Enum.Status.Normal, sortExp: x => x.ID, sortType: MongoDB.Repository.SortType.Ascending);
        }

        /// <summary>
        /// 获取寄语配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public List<CustomWishConfig> GetWishConfigByLabelBackID(long mallID, long labelBackID, WishesType type = WishesType.WineLabel)
        {
            return customWishConfigRep.GetList(x => x.MallID == mallID && x.LabelBackID == labelBackID && x.Type == type && x.Status == Mallcoo.Lib.Enum.Status.Normal, sortExp: x => x.Sort, sortType: MongoDB.Repository.SortType.Descending);
        }

        /// <summary>
        /// 获取寄语配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actID"></param>
        /// <returns></returns>
        public List<CustomWishConfig> GetWishConfigOfPub(long mallID)
        {
            return customWishConfigRep.GetList(x => x.MallID == mallID && x.Type == WishesType.Common && x.Status == Mallcoo.Lib.Enum.Status.Normal, sortExp: x => x.Sort, sortType: MongoDB.Repository.SortType.Descending);
        }

        /// <summary>
        /// 获取某定制活动下某类型的配置
        /// </summary>
        /// <param name="actId"></param>
        /// <param name="types"></param>
        /// <returns></returns>
        public List<CustomConfig> GetConfigByIds(List<long> ids, bool wishConfig = false)
        {
            return CustomConfRep.GetList(x => (ids.Contains(x.ID) || (wishConfig && x.Type == CustomConfigType.Wishes)) && x.Status == Mallcoo.Lib.Enum.Status.Normal, sortExp: x => x.ID, sortType: MongoDB.Repository.SortType.Ascending);
        }

        /// <summary>
        /// 获取酒窖单定制信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cellarId"></param>
        /// <returns></returns>
        public List<CellarCustomizeDetail> GetCellarCustomizeList(long mallId, long cellarId)
        {
            return cellarCustomizeDetailRep.GetList(x => x.MallID == mallId && x.CellarID == cellarId && x.DetailType == CustomizeDetailTypeEnum.Cellar && x.Status == Status.Normal);
        }


        /// <summary>
        /// 获取分销用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ServiceModel.ResponseModel<GetAgentInfoModel>> GetAgentInfo(GetAgentInfoRequest request)
        {
            var result = new ServiceModel.ResponseModel<GetAgentInfoModel>();
            var res=await  GetUserInfoService.GetInstance.Execute(new ThirdParty.Service.Impl.ShoppingDistribute.Request.GetUserInfoRequest  {ProjectID = request.MallID, Mobile = request.Mobile,UserId=request.UserID}, request.MallID, string.IsNullOrWhiteSpace(request.Mobile)? request.UserID.ToString():request.Mobile);
            if (res.BizCode != 1) {
                result.Code = Code.CodeEnum.Error;
                result.Message = res.Msg;
                return result;
            }
            result.Data = new GetAgentInfoModel();
            result.Data.AgentName = res.Data?.Company??"";
            result.Data.Contacts = res.Data?.RealName??"";
            result.Data.Type = res.Data?.Type ?? 0;
            result.Data.UID = res.Data?.UserID ?? 0;
            return result;
        }

        /// <summary>
        /// 判断用户是否加入企微
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="qyWXUserId">企业微信userID</param>
        /// <returns></returns>
        public async Task<ServiceModel.ResponseModel> CheckCorpCustomer(long mallId, long uid, long qyWxConfigId)
        {
            var res = await CheckMcUserIsFollowerService.GetInstance.Execute(new ThirdParty.Service.Impl.EnterpriseWX.Request.CheckMcUserIsFollowerRequest
            {
                BusinessConfigId = qyWxConfigId,
                MallID = mallId,
                MCUserID = uid,
            }, mallId, qyWxConfigId.ToString());
            if (res.BizCode != 1)
            {
                return ServiceModel.ResponseModel.Error(Code.CodeEnum.Error, "获取用户企微信息接口失败：" + res.Msg);
            }
            if (res.BizCode == 1 && res.Data != null)
            {
                return ServiceModel.ResponseModel.Success("用户已加入企微");
            }
            return ServiceModel.ResponseModel.Error(Code.CodeEnum.NoCorpCustomer, "用户没有加入企微");
        }

        /// <summary>
        /// 获取品鉴活动申请编号
        /// </summary>
        /// <returns></returns>
        public string GetWineTasteActID() {
            return TastingActHelper.GetWineTasteActNo();
        }
    }
}
