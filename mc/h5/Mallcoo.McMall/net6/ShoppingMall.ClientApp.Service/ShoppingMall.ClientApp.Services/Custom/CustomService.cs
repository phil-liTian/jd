using EntityFramework.Repository;
using Mc.Mall.Entity;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.BatchCustom;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Coupon;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.BusinessModel.Response;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar.Request;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 酒鬼酒定制Service
    /// </summary>
    public class CustomService
    {
        #region GetInstance

        private static Lazy<CustomService> _instance = new Lazy<CustomService>(() => new CustomService());
        public static CustomService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        #region 仓储
        private ShoppingRepository_Redis shoppingRep_Redis => RepositoryContainer.Resolve<ShoppingRepository_Redis>();
        #endregion

        /// <summary>
        /// 获取酒体
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetWineBodyResponse>> GetWineBody(GetWineInfoRequest requset, long userID)
        {
            var res = new ResponseModel<GetWineBodyResponse>();
            if (requset.MallID == 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            if (!string.IsNullOrWhiteSpace(requset.DistributCode) && userID == 0)
            {
                res.Code = Code.CodeEnum.UserTokenError;
                res.Message = "请先登录";
                return res;
            }

            var act = CustomBusiness.GetInstance.getDefaultActivity(requset.MallID);
            if (act == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "请先配置活动";
                return res;
            }

            var wineBodyConfigs = CustomBusiness.GetInstance.getConfigByType(act.ID, new List<CustomConfigType>() { CustomConfigType.WineBody });
            if (wineBodyConfigs == null || wineBodyConfigs.Count == 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "请先配置酒体";
                return res;
            }


            Product product = null;
            List<ProductProperty> productProperties = null;
            List<ProductPropertyValue> productPropertyValues = null;
            List<ProductSpec> productSpecs = null;
            List<ProductSpecExpenses> productSpecExpenseList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.Get(act.ProductID);
                if (product == null)
                {
                    return res;
                }
                //获取商品对应的属性
                productProperties = ProductBusiness.GetInstance.GetProductPropertyList(work, act.ProductID).ToList();
                //获取商品对应的属性值
                productPropertyValues = ProductBusiness.GetInstance.GetProductPropertyValueList(work, act.ProductID).ToList();
                //获取商品对应的规格
                productSpecs = ProductBusiness.GetInstance.GetProductSpecList(work, act.ProductID).ToList();
                //获取商品对应的售价体系
                productSpecExpenseList = ProductBusiness.GetInstance.GetProductSpecExpensesList(work, act.ProductID).ToList();
                var skuIDs = productSpecs.Select(x => x.PropertyValueIds).ToList();

                if (productProperties == null || productProperties.Count != 2)
                {
                    res.Code = Code.CodeEnum.ParameterError;
                    res.Message = "商品配置异常，需要包含酒体和风味两个属性";
                    return res;
                }

                #region 拼接数据返回
                GetWineBodyResponse data = new GetWineBodyResponse()
                {
                    ID = act.ID,
                    ProductID = act.ProductID,
                    MallID = act.MallID,
                    ShopID = act.ShopID
                };

                #region 获取商品折扣信息
                //获取商户配置的商品折扣信息
                ShopMarketingConfig smConfig = ShopMarketingConfigBusiness.GetInstance.GetByShopID(act.MallID, act.ShopID);
                data.ProductDiscountRateModel = new ProductDiscountRateModel()
                {
                    //只有商品自己和对应商户的会员折扣开关都打开了，才算开启了折扣
                    IsOpenCLDiscount = smConfig.IsOpenCLDiscount && product.IsOpenCLDiscount,
                    CardLevelDRConfigModelList = ModelConverter.ConvertObject<List<CardLevelDRConfig>, List<CardLevelDRConfigModel>>(smConfig.CardLevelDRConfigList)
                };
                //按照折扣率顺序排列
                if (data.ProductDiscountRateModel.CardLevelDRConfigModelList != null)
                {
                    data.ProductDiscountRateModel.CardLevelDRConfigModelList = data.ProductDiscountRateModel.CardLevelDRConfigModelList.OrderBy(x => x.DiscountRate).ToList();
                }
                #endregion

                List<WineBodySModel> wineBodyList = new List<WineBodySModel>();
                List<string> skuList = new List<string>();
                var wineBodyIds = wineBodyConfigs.Select(x => x.PropertyValueID).Distinct().ToList();
                var query = (from a in work.CustomProductBatchRep.GetReadOnlyDbSet().AsNoTracking()
                             join b in work.ProductSaleTotalRep.GetReadOnlyDbSet().AsNoTracking()
                                    on new { a.SkuID, a.Batch } equals new { b.SkuID, b.Batch } into c
                             from d in c.DefaultIfEmpty()
                             where wineBodyIds.Contains(a.WineBodyID)
                             group new { a, d } by new { a.WineBodyID, a.Batch } into gp
                             select new
                             {
                                 Batch = gp.Key.Batch,
                                 WineBodyID = gp.Key.WineBodyID,
                                 Total = gp.Sum(t => t.a.Total),
                                 SaleQty = gp.Where(x => x.d != null).Count() == 0 ? 0 : gp.Where(x => x.d != null).Sum(t => t.d.SaleQty),
                             }).Where(t => t.Total > t.SaleQty).ToList();

                var batchRecords = (from a in query
                                    group a by a.WineBodyID into gp
                                    select new
                                    {
                                        WineBodyID = gp.Key,
                                        Batch = gp.OrderBy(x => x.Batch).FirstOrDefault().Batch,
                                        Total = gp.OrderBy(x => x.Batch).FirstOrDefault().Total,
                                        SaleQty = gp.OrderBy(x => x.Batch).FirstOrDefault().SaleQty,
                                    }).ToList();

                foreach (CustomConfig wineBody in wineBodyConfigs)
                {
                    WineBodySModel wineBodySModel = new WineBodySModel();

                    //当前酒体的属性值，如2021年制(窖藏)
                    ProductPropertyValue productPropertyValue = productPropertyValues.Where(x => x.ID == wineBody.PropertyValueID).FirstOrDefault();

                    //酒体属性
                    ProductProperty productProperty = productProperties.Where(x => x.ID == productPropertyValue.ProductPropertyID).FirstOrDefault();

                    //风味属性
                    List<long> relishPropertyIds = productProperties.Where(x => x.ID != productProperty.ID).Select(x => x.ID).ToList();


                    //获取风味下的第一个属性值，如果藏
                    List<ProductPropertyValue> relishProductPropertyValues = productPropertyValues.Where(x => relishPropertyIds.Contains(x.ProductPropertyID)).ToList();
                    ProductPropertyValue relishProductPropertyValue = relishProductPropertyValues.FirstOrDefault();

                    //酒体属性值+风味下第一个属性值拼接城propertyValueIds
                    string properyValueIds = wineBody.PropertyValueID + "," + relishProductPropertyValue.ID;
                    List<string> skuIds = new List<string>();
                    foreach (var item in relishProductPropertyValues)
                    {
                        skuIds.Add(wineBody.PropertyValueID + "," + item.ID);
                    }

                    var allProductSpecs = productSpecs.Where(x => skuIds.Contains(x.PropertyValueIds));
                    //若没有开启销售 则不展示
                    if (allProductSpecs.All(x => !x.IsSale)) { continue; }

                    //获取规格
                    ProductSpec productSpec = productSpecs.Where(x => x.PropertyValueIds == properyValueIds).FirstOrDefault();

                    //获取规格价格
                    ProductSpecExpenses productSpecExpenses = productSpecExpenseList.Where(x => x.ProductSpecID == productSpec.ID && x.MallID == act.MallID).FirstOrDefault();

                    wineBodySModel.PropertyValueID = wineBody.PropertyValueID;
                    wineBodySModel.PropertyValueName = productPropertyValue.Name;
                    wineBodySModel.Desc = wineBody.Property1;
                    wineBodySModel.Photo = wineBody.Photo1;
                    wineBodySModel.IsDefault = false;
                    wineBodySModel.Price = productSpecExpenses.Price;
                    wineBodySModel.SumPrice = productSpecExpenses.SumPrice;
                    wineBodySModel.MarketPrice = productSpecExpenses.MarketPrice;
                    wineBodySModel.IsOpenCLDiscount = data.ProductDiscountRateModel.IsOpenCLDiscount;
                    wineBodySModel.Price2 = wineBodySModel.Price;
                    wineBodySModel.DiscountPrice = wineBodySModel.Price - wineBodySModel.Price2;
                    wineBodySModel.Year = wineBody.Property2;
                    wineBodySModel.ShowSellOut = productSpecs.Where(x => skuIds.Contains(x.PropertyValueIds)).Sum(x => x.StoreCount) == 0;
                    var batchRecord = batchRecords.Where(x => x.WineBodyID == wineBody.PropertyValueID).FirstOrDefault();
                    if (batchRecord != null)
                    {
                        wineBodySModel.TotalStock = batchRecord.Total.ToString();
                        wineBodySModel.CurrentStock = batchRecord.Total - batchRecord.SaleQty;
                        wineBodySModel.Batch = batchRecord.Batch;
                        wineBodySModel.SkuBatch = BatchHelper.GetBatch(productSpec.Code, batchRecord.Batch) + "批";
                    }

                    if (wineBodySModel.ShowSellOut)
                    {
                        skuList.AddRange(skuIds);
                    }
                    wineBodyList.Add(wineBodySModel);
                }


                #region 计算会员优惠的折扣
                CustomBusiness.GetInstance.ProductPriceRate(act.MallID, userID, wineBodyList, smConfig);
                #endregion

                data.WineBodyList = wineBodyList.OrderBy(x => x.PropertyValueID).ToList();
                #endregion

                await GetAgencyStock(data.WineBodyList, requset.MallID, act.ProductID, skuList, requset.DistributCode, userID);

                data.AfterSalePolicy = act.AfterSalePolicy;
                data.BatchDesc = act.BatchDesc;
                data.WineBodyImg = act.WineBodyImg;
                res.Data = data;
                return res;
            }
        }






        /// <summary>
        /// 查找库存
        /// </summary>
        /// <param name="wineBodyList"></param>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <param name="skuList"></param>
        /// <param name="DistributCode"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        private async Task GetAgencyStock(List<WineBodySModel> wineBodyList, long mallID, long productID, List<string> skuList, string distributCode, long userID)
        {
            if (wineBodyList.Count == 0 || wineBodyList.All(x => !x.ShowSellOut)) { return; }
            await YODBusiness.GetInstance.GetAgencyStock(wineBodyList, mallID, productID, skuList, distributCode, userID);
        }

        /// <summary>
        /// 获取风味
        /// </summary>
        /// <param name="requset"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetRelishResponse>> GetRelish(GetWineInfoRequest requset, long uid)
        {
            var res = new ResponseModel<GetRelishResponse>();
            if (requset.MallID == 0 || requset.CustomActivityId.HasValue == false || requset.CustomActivityId == 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }

            var act = CustomBusiness.GetInstance.getActivityByID(requset.CustomActivityId.Value);
            if (act == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "请先配置活动";
                return res;
            }

            Product product = null;
            List<ProductProperty> productProperties = null;
            List<ProductPropertyValue> productPropertyValues = null;
            List<ProductSpec> productSpecs = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                product = ProductBusiness.GetInstance.GetProductById(act.ProductID);
                if (product == null)
                {
                    return res;
                }
                //获取商品对应的属性
                productProperties = ProductBusiness.GetInstance.GetProductPropertyList(work, act.ProductID).ToList();
                //获取商品对应的属性值
                productPropertyValues = ProductBusiness.GetInstance.GetProductPropertyValueList(work, act.ProductID).ToList();
                //获取商品对应的规格
                productSpecs = ProductBusiness.GetInstance.GetProductSpecList(work, act.ProductID).ToList();
            }

            var relishConfigs = CustomBusiness.GetInstance.getConfigByType(act.ID, new List<CustomConfigType>() { CustomConfigType.Relish });

            //List<ProductPropertyValue> productPropertyValues = ProductBusiness.GetInstance.GetProductPropertyValueList(act.ProductID);

            GetRelishResponse data = new GetRelishResponse()
            {
                ID = act.ID,
                ProductID = act.ProductID,
                EstimateTime = act.EstimateTime,
                RelishImg = act.RelishImg,
                RelishList = new List<RelishSModel>()
            };
            List<string> skuList = new List<string>();
            foreach (CustomConfig relish in relishConfigs)
            {
                ProductPropertyValue productPropertyValue = productPropertyValues.Where(x => x.ID == relish.PropertyValueID).FirstOrDefault();

                List<long> wineBodyPropertyIds = productProperties.Where(x => x.ID != productPropertyValue.ProductPropertyID).Select(x => x.ID).ToList();


                List<ProductPropertyValue> wineBodyProductPropertyValues = productPropertyValues.Where(x => wineBodyPropertyIds.Contains(x.ProductPropertyID)).ToList();
                ProductPropertyValue wineBodyProductPropertyValue = wineBodyProductPropertyValues.FirstOrDefault();

                //酒体属性值+风味下第一个属性值拼接城propertyValueIds
                List<string> skuIds = new List<string>();
                foreach (var item in wineBodyProductPropertyValues)
                {
                    skuIds.Add(item.ID + "," + relish.PropertyValueID);
                }
                if (!string.IsNullOrEmpty(requset.WineBodyID))
                {
                    skuIds = new List<string> { requset.WineBodyID + "," + relish.PropertyValueID };
                }
                var allProductSpecs = productSpecs.Where(x => skuIds.Contains(x.PropertyValueIds));
                //若没有开启销售 则不展示
                if (allProductSpecs.All(x => !x.IsSale))
                {
                    continue;
                }

                RelishSModel relishSModel = new RelishSModel();
                relishSModel.PropertyValueID = relish.PropertyValueID;
                relishSModel.PropertyValueName = productPropertyValue.Name;
                relishSModel.Flavor = relish.Property1;
                relishSModel.Desc = relish.Property2;
                relishSModel.Photo = relish.Photo1;
                relishSModel.ShowSellOut = productSpecs.Where(x => skuIds.Contains(x.PropertyValueIds)).Sum(x => x.StoreCount) == 0;
                if (relishSModel.ShowSellOut)
                {
                    skuList.AddRange(skuIds);
                }
                data.RelishList.Add(relishSModel);
            }
            data.RelishList = data.RelishList.OrderBy(x => x.PropertyValueID).ToList();
            await GetAgencyStock(data.RelishList, requset.MallID, act.ProductID, skuList, requset.DistributCode, uid);
            res.Data = data;
            return res;
        }

        private async Task GetAgencyStock(List<RelishSModel> relishList, long mallID, long productID, List<string> skuList, string distributCode, long userID)
        {
            if (relishList.Count == 0 || relishList.All(x => !x.ShowSellOut)) { return; }
            await YODBusiness.GetInstance.GetAgencyStock(relishList, mallID, productID, skuList, distributCode, userID);
        }

        /// <summary>
        /// 获取酒标
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public ResponseModel<GetWineLabelResponse> GetWineLabel(GetWineInfoRequest requset)
        {
            var res = new ResponseModel<GetWineLabelResponse>();
            if (requset.MallID == 0 || requset.CustomActivityId.HasValue == false || requset.CustomActivityId == 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }

            var act = CustomBusiness.GetInstance.getActivityByID(requset.CustomActivityId.Value);
            if (act == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "请先配置活动";
                return res;
            }

            var wineLabelConfigs = CustomBusiness.GetInstance.getConfigByType(act.ID, new List<CustomConfigType>() { CustomConfigType.WineLabel, CustomConfigType.WineLabelBack });

            GetWineLabelResponse data = new GetWineLabelResponse()
            {
                ID = act.ID,
                ProductID = act.ProductID,
                WineLabelList = new List<WineLabelAndBackSModel>(),
                WineLabelBackList = new List<WineLabelAndBackSModel>()
            };

            foreach (CustomConfig item in wineLabelConfigs)
            {
                WineLabelAndBackSModel _item = new WineLabelAndBackSModel();
                _item.ID = item.ID;
                _item.Code = item.Property1;
                _item.Name = item.Property2;
                _item.Photo = item.Photo1;
                _item.Sort = item.Sort;

                if (item.Type == CustomConfigType.WineLabel)
                {
                    data.WineLabelList.Add(_item);
                }
                else if (item.Type == CustomConfigType.WineLabelBack)
                {
                    data.WineLabelBackList.Add(_item);
                }
            }

            res.Data = data;
            return res;
        }

        /// <summary>
        /// 获取寄语
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public ResponseModel<GetWishesResponse> GetWishes(GetWineInfoRequest requset)
        {
            var res = new ResponseModel<GetWishesResponse>();
            if (requset.MallID == 0 || requset.CustomActivityId.HasValue == false || requset.CustomActivityId == 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }

            var act = CustomBusiness.GetInstance.getActivityByID(requset.CustomActivityId.Value);
            if (act == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "请先配置活动";
                return res;
            }

            var wishesConfig = CustomBusiness.GetInstance.getConfigByType(act.ID, new List<CustomConfigType>() { CustomConfigType.Wishes }).FirstOrDefault();

            GetWishesResponse data = new GetWishesResponse()
            {
                ID = act.ID,
                ProductID = act.ProductID,
                Wishes = new WishesSModel()
                {
                    ID = wishesConfig.ID,
                    MainTitleExample = wishesConfig.Property1,
                    SubTitleExample = wishesConfig.Property2, //wishesConfig.Property2, 不展示
                    FrontEffectPhoto = wishesConfig.Photo1,
                    BackEffectPhoto = wishesConfig.Photo2,
                    SizeAttr = ModelConverter.ConvertObject<List<SizeAttribute>, List<SizeAttributeSModel>>(wishesConfig.SizeAttr),
                    ColorAttr = ModelConverter.ConvertObject<List<ColorAttribute>, List<ColorAttributeSModel>>(wishesConfig.ColorAttr)
                }
            };

            res.Data = data;
            return res;
        }

        /// <summary>
        /// 获取寄存配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetDepositConfigModel> GetDepositConfig(GetDepositConfigRequest request)
        {
            var res = new ResponseModel<GetDepositConfigModel>();
            if (request.MallID == 0 || request.ShopID == 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            var result = CustomBusiness.GetInstance.GetDepositConfig(request);
            if (result.Code != Code.CodeEnum.Success)
            {
                res.Code = result.Code;
                res.Message = result.Message;
                return res;
            }
            res.Data = result.Data;
            return res;
        }

        /// <summary>
        /// 获取商品预览信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetCProductPreDataModel>> GetProductPreData(GetCProductPreDataRequest request, long uid)
        {
            var res = new ResponseModel<GetCProductPreDataModel>();
            ResponseModel<bool> checkVipRightsResponse = OrderBusiness.GetInstance.CheckVipRights(uid, request.ProductID, request.MallID);
            if (checkVipRightsResponse.Code != Code.CodeEnum.Success)
            {

                res.Message = checkVipRightsResponse.Message;
                res.Code = checkVipRightsResponse.Code;
                return res;
            }
            // 涉及到h5，防止uid与mallId不匹配，需要验证
            if (uid > 0)
            {
                var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
                if (user == null)
                {
                    res.Code = Code.CodeEnum.UserTokenError;
                    res.Message = "用户未登录或身份失效";
                    return res;
                }
            }

            var result = await CustomBusiness.GetInstance.GetProductPreData(request, uid);
            res.Code = result.Code;
            res.Message = result.Message;
            res.Data = result.Data;
            return res;
        }

        /// <summary>
        /// 获取酒窖最早寄存时间以及商户客服电话
        /// 仅寄存中状态 目的提醒用户酒窖还有酒以及最早的时间
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public ResponseModel<GetHomePageConfigModel> GetHomePageConfig(GetHomePageConfigRequest request, long uid)
        {
            var res = new ResponseModel<GetHomePageConfigModel>();
            if (request.MallID < 1000)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            res.Data = new GetHomePageConfigModel();
            Mc.Mall.Service.ContractModel.GetMallInfoResponse response = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mc.Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = request.MallID
            });
            if (response.Code == 1)
            {
                res.Data.ServiceMobile = response.Data?.Telphone;
            }

            if (uid == 0) { return res; }
            res.Data.EarliestDate = WineCellarBusiness.GetInstance.GetEarliestDate(request.MallID, uid);
            return res;
        }


        /// <summary>
        /// 获取商品的合成图
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        public string GetProductImg(long OrderId, long orderDetailId)
        {
            var costomOrderDetail = CustomOrderBusiness.GetInstance.GetCustomOrderDetail(OrderId, orderDetailId);
            List<OrderCustomizeDetail> customizeList = CustomOrderBusiness.GetInstance.GetListByOrderIds(costomOrderDetail.COrderID, costomOrderDetail.ID);
            var wineBody = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody) ?? new OrderCustomizeDetail();
            return CustomPrePhotoBusiness.GetInstance.GetPhoto(costomOrderDetail.MallID, customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0, customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0, wineBody.Property4);
        }

        /// <summary>
        /// 根据 酒标以及酒标背景Id 获取 合成图
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="wineLabelID"></param>
        /// <param name="wineLabelBackID"></param>
        /// <returns></returns>
        public ResponseModel<GetPrePhotoModel> GetPrePhoto(long mallID, long wineLabelID, long wineLabelBackID,string bottleType)
        {
            var result = new ResponseModel<GetPrePhotoModel>();
            if (mallID <= 1000 || wineLabelID < 0 || wineLabelBackID < 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            result.Data = new GetPrePhotoModel();
            result.Data.Url = CustomPrePhotoBusiness.GetInstance.GetPhoto(mallID, wineLabelID, wineLabelBackID, bottleType);
            return result;
        }


        /// <summary>
        /// 获取经销商商品价格相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetAgentProductModel>> GetAgentProductInfo(GetAgentProductRequest request, long uid)
        {
            var result = new ResponseModel<GetAgentProductModel>();
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.SkuID))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            result.Data = new GetAgentProductModel();
            using (UnitOfWork work = new UnitOfWork())
            {
                var productSpec = work.ProductSpecRep.Get(x => x.PropertyValueIds == request.SkuID && x.Status == Mc.Mall.Enum.Status.Normal);
                if (productSpec == null)
                {
                    result.Code = Code.CodeEnum.ParameterError;
                    result.Message = "参数错误";
                    return result;
                }
                var productSpecExpenses = work.ProductSpecExpensesRep.Get(x => x.ProductSpecID == productSpec.ID && x.Status == Mc.Mall.Enum.Status.Normal);
                result.Data.ProductID = productSpec.ProductID;
                result.Data.ShopID = productSpec.ShopID;
                result.Data.Property1ValueID = request.SkuID.Split(',')[0];
                result.Data.Property2ValueID = request.SkuID.Split(',')[1];
                result.Data.Price = productSpecExpenses.SumPrice;
            }
            var act = CustomBusiness.GetInstance.getDefaultActivity(request.MallID);
            if (act == null)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前无活动";
                return result;
            }
            if (act.ProductID != result.Data.ProductID)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前商品未参与活动";
                return result;
            }
            result.Data.ActID = act.ID;
            var resPlateformRateRes = await YODBusiness.GetInstance.GetPlateformRate(request.MallID, uid);
            if (resPlateformRateRes.Code != Code.CodeEnum.Success)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "获取信息错误";
                return result;
            }
            var res = await YODBusiness.GetInstance.GetAgentStock(request.MallID, uid, request.SkuID, request.UserCode);
            if (res.Code != Code.CodeEnum.Success)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = res.Message;
                return result;
            }
            result.Data.Price = CalculatePrice(res.Data.Item2, resPlateformRateRes.Data.BkgeRate)
                + CalculatePrice(res.Data.Item2, resPlateformRateRes.Data.PkgSvcRate) + CalculatePrice(res.Data.Item2, resPlateformRateRes.Data.ReBkgeRate);
            return result;
        }

        public decimal CalculatePrice(decimal price, decimal rate)
        {
            return Math.Floor(price * rate) / 100;
        }

        #region 创世版

        /// <summary>
        /// 创世版 获取商品详情
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<CustomProductSModel>> GetCreationProduct(long mallId, long productId, ActTypeEnum actType, long uid)
        {
            var res = new ResponseModel<CustomProductSModel>();
            if (mallId <= 1000)
            {
                res.Message = "参数错误";
                res.Code = Code.CodeEnum.ParameterError;
                return res;
            }
            if (actType == 0 && productId <= 0)
            {
                res.Message = "参数错误";
                res.Code = Code.CodeEnum.ParameterError;
                return res;
            }
            if (productId <= 0 && actType != ActTypeEnum.TastWineBoxDeposit)
            {
                res.Message = "参数错误";
                res.Code = Code.CodeEnum.ParameterError;
                return res;
            }
            var act = CustomBusiness.GetInstance.getDefaultActivity(mallId, actType, productId);
            if (act == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "暂无活动商品";
                return res;
            }
            //私定商品与品鉴酒不走商品详情接口
            if (act.ActType == ActTypeEnum.Normal || act.ActType == ActTypeEnum.TasteWine)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "暂无活动商品";
                return res;
            }
            var result = ProductService.GetInstance.GetDetailExt(mallId, act.ProductID, 0, "", false, uid, 0, false, 0, 0);
            if (result.Code == Code.CodeEnum.Success && result.Data != null)
            {
                res.Data = ModelConverter.ConvertObject<ProductSModel, CustomProductSModel>(result.Data);
                res.Data.CanShoppingCart = true;
                res.Data.ActType = (int)act.ActType;
                res.Data.CanShare = true;
                if (act.ActType != ActTypeEnum.Creation)
                {
                    res.Data.CanShoppingCart = false;
                }
                if (act.ActType == ActTypeEnum.TastWineBoxDeposit)
                {
                    res.Data.CanShare = false;
                }
                if (act.ActType == ActTypeEnum.TastWineBoxDeposit && uid > 0)
                {
                    ResponseModel checkRes = await CheckEligibility(mallId, uid);
                    if (checkRes.Code != Code.CodeEnum.Success)
                    {
                        res.Code = checkRes.Code;
                        res.Message = checkRes.Message;
                        return res;
                    }
                }
            }
            else
            {
                res.Code = result.Code;
                res.Message = result.Message;
            }
            return res;
        }

        /// <summary>
        /// 品鉴酒押金 用户购买资格
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CheckEligibility(long mallId, long uid)
        {
            var res = await CustomBusiness.GetInstance.GetAgentInfo(new GetAgentInfoRequest { MallID = mallId, UserID = uid });
            if (res.Code != Code.CodeEnum.Success)
            {
                return ResponseModel.Error(Code.CodeEnum.Error, "身份验证失败");
            }
            if (res.Data.Type == (int)DrpUserType.Agency)
            {
                return ResponseModel.Success("");
            }
            return ResponseModel.Error(Code.CodeEnum.Error, "抱歉，此商品仅支持特定人群购买");
        }



        #endregion

        /// <summary>
        /// 获取线下打款页数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<PayConfigModel> GetPayConfig(PayConfigRequest request, long uid)
        {
            var result = new ResponseModel<PayConfigModel>();
            var data = PayConfigBusiness.GetInstance.GetPayConfig(request.MallID);
            if (data == null)
            {
                result.Code = Code.CodeEnum.ConfigOrDataError;
                result.Message = "无相关配置";
                return result;
            }
            result.Data = ModelConverter.ConvertObject<PayConfig, PayConfigModel>(data);

            if (request.IsBatchOrder)
            {
                var batchCustomOrders = BatchCustomOrderBusiness.GetInstance.GetListByTradeId(request.OrderTradeID, uid);
                if (batchCustomOrders == null || batchCustomOrders.Count == 0)
                {
                    result.Code = Code.CodeEnum.ParameterError;
                    result.Message = "参数错误未找到相关订单";
                    return result;
                }
                var batchCustomOrder = batchCustomOrders.FirstOrDefault();
                result.Data.OrderNo = string.Join(",", batchCustomOrders.Select(x => x.BCOrderNo).ToList());
                result.Data.RemitStatus = (int)batchCustomOrder.RemitStatus;
            }
            else
            {
                var customOrders = CustomOrderBusiness.GetInstance.GetCustomOrderByTradeID(request.OrderTradeID, uid);
                if (customOrders == null || customOrders.Count == 0)
                {
                    result.Code = Code.CodeEnum.ParameterError;
                    result.Message = "参数错误未找到相关订单";
                    return result;
                }
                var customOrder = customOrders.FirstOrDefault();
                result.Data.OrderNo = string.Join(",", customOrders.Select(x => x.OrderNo).ToList());
                result.Data.RemitStatus = (int)customOrder.RemitStatus;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var orderTrade = work.OrderTradeRep.Get(x => x.ID == request.OrderTradeID);
                if (orderTrade == null)
                {
                    result.Code = Code.CodeEnum.ParameterError;
                    result.Message = "参数错误未找到相关订单";
                    return result;
                }
                result.Data.TotalAmount = orderTrade.TotalAmount;
            }
            return result;
        }

        /// <summary>
        /// 确认线下打款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel ConfirmRemit(PayConfigRequest request, long uid)
        {
            var result = new ResponseModel();

            if (request.MallID < 1000 || request.OrderTradeID <= 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var customOrder = CustomOrderBusiness.GetInstance.GetCustomOrderByTradeID(request.OrderTradeID, uid)?.FirstOrDefault() ?? null; ;
            if (customOrder == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误未找到相关订单";
                return result;
            }
            if (customOrder.PayType != Mc.Mall.Enum.PayType.OfflineRemit)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "当前订单不可操作";
                return result;
            }
            if (customOrder.RemitStatus != RemitStatusEnum.UpPay)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "当前订单已确认完成转账";
                return result;
            }
            CustomOrderBusiness.GetInstance.ConfirmRemit(request.MallID, request.OrderTradeID, uid);
            return result;
        }



        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<List<GetCustomProductListModel>, long> GetProductList(GetCustomProductListRequest request, long uid)
        {
            ResponseModel<List<GetCustomProductListModel>, long> res = new ResponseModel<List<GetCustomProductListModel>, long>();
            var acts = CustomBusiness.GetInstance.GetActivities(request.MallID, new List<ActTypeEnum> { ActTypeEnum.Creation, ActTypeEnum.TastWineBox });
            if (acts.Count == 0) { return res; }
            var productIds = acts.Select(x => x.ProductID).ToList();
            long total = 0;
            var nowTime = DateTime.Now;
            using (UnitOfWork work = new UnitOfWork())
            {
                var productQuery = work.ProductRep.GetList(x => productIds.Contains(x.ID) && x.Status == Mc.Mall.Enum.Status.Normal && x.OnSaleStatus == OnSaleStatus.OnSale
                  && (x.PutawayStartTime == null || x.PutawayStartTime <= nowTime || (x.PutawayStartTime > nowTime && !x.BeforeStartTimeHide))
                  && (x.PutawayEndTime == null || x.PutawayEndTime >= nowTime || (x.PutawayEndTime < nowTime && !x.OverEndTimeHide))
                );
                total = productQuery.Count();
                if (total == 0) { return res; }

                var productSpecQuery = work.ProductSpecRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Mc.Mall.Enum.Status.Normal && x.IsSale).OrderByDescending(x => x.IsDefault);
                var skuIds = productSpecQuery.Select(x => x.PropertyValueIds).ToList();
                var specIds = productSpecQuery.Select(x => x.ID).ToList();

                var productSpecExpenseQuery = work.ProductSpecExpensesRep.GetList(x => productIds.Contains(x.ProductID) && specIds.Contains(x.ProductSpecID) && x.Status == Mc.Mall.Enum.Status.Normal);

                var query = (from a in productQuery.AsNoTracking()
                             join b in productSpecQuery.AsNoTracking()
                             on a.ID equals b.ProductID
                             join c in productSpecExpenseQuery.AsNoTracking()
                             on b.ID equals c.ProductSpecID
                             group new { a, b, c } by a.ID into gp
                             select new
                             {
                                 ProductID = gp.Key,
                                 Batch = gp.FirstOrDefault().b.Code,
                                 ProductName = gp.FirstOrDefault().a.Name,
                                 Price = gp.FirstOrDefault().c.Price,
                                 SkuID = gp.FirstOrDefault().b.PropertyValueIds,
                                 Sku = gp.FirstOrDefault().b.PropertyValueNames
                             }).ToList();

                var customConfigs = CustomBusiness.GetInstance.GetConfigByType(acts.Select(x => x.ID).ToList(), new List<CustomConfigType>
                {
                    CustomConfigType.WineLabel,
                    CustomConfigType.WineLabelBack
                });

                Dictionary<string, Tuple<string,string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(request.MallID
                    , customConfigs.Where(x => x.Type == CustomConfigType.WineLabel).Select(x => x.ID).ToList()
                    , customConfigs.Where(x => x.Type == CustomConfigType.WineLabelBack).Select(x => x.ID).ToList());
                //获取订单对应商品默认图片
                List<ShoppingMall.Entity.Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, PhotoType.ProductPhoto);
                res.Data = new List<GetCustomProductListModel>();
                res.Data2 = total;


                foreach (var item in query)
                {
                    //var batchRecord = batchRecords.Where(x => x.SkuID == item.SkuID).FirstOrDefault();
                    var labelConfig = customConfigs.FirstOrDefault(x => x.SkuID == item.SkuID && x.Type == CustomConfigType.WineLabel);
                    var model = new GetCustomProductListModel();
                    var act = acts.FirstOrDefault(x => x.ProductID == item.ProductID) ?? new CustomActivity();

                    model.Logo = labelConfig?.Photo1 ?? "";
                    model.SkuID = item.SkuID;
                    if (act.ActType == ActTypeEnum.Creation)
                    {
                        model.Batch = BatchHelper.GetBatch(item.Batch, "000") + "批";
                        model.Relich = item.Sku.Split(',')[1];
                    }
                    model.SkuName = item.Sku;
                    model.ProductID = item.ProductID;
                    model.ProductName = item.ProductName;
                    model.Price = item.Price;
                    model.Photo = photoList.FirstOrDefault(x => x.RID == item.ProductID)?.Url;
                    model.ActType = (int)act.ActType;
                    var key = $"{customConfigs.FirstOrDefault(x => x.SkuID == item.SkuID && x.Type == CustomConfigType.WineLabel)?.ID ?? 0}_{customConfigs.FirstOrDefault(x => x.SkuID == item.SkuID && x.Type == CustomConfigType.WineLabelBack)?.ID ?? 0}";
                    if (prePhotos.ContainsKey(key))
                    {
                        var wineBody = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.WineBody) ?? new CustomConfig();
                        model.Photo =CustomOrderBusiness.GetInstance.GetPrePhoto(prePhotos[key], wineBody.Property4, model.Photo);
                    }
                    res.Data.Add(model);
                }
                return res;

            }
        }


        /// <summary>
        /// 获取寄语词库
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<CustomWishConfigModel>> GetWishConfigs(CustomWishConfigRequest request)
        {
            var result = new ResponseModel<List<CustomWishConfigModel>>();
            if (request.MallID <= 0 || request.ActID <= 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var list = CustomBusiness.GetInstance.GetWishConfig(request.MallID, request.ActID);
            if (list.Count == 0)
            {
                var act = CustomBusiness.GetInstance.getDefaultActivity(request.MallID);
                list = CustomBusiness.GetInstance.GetWishConfig(request.MallID, act?.ID ?? 0);
            }
            result.Data = list.Select(x => new CustomWishConfigModel { Content = x.Content }).ToList();
            return result;
        }

        /// <summary>
        /// 获取寄语词库 - 新版， 支持公共寄语库
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<CustomWishConfigModel>> GetWishConfigsNew(CustomWishConfigNewRequest request)
        {
            var result = new ResponseModel<List<CustomWishConfigModel>>();
            if (request.MallID <= 0 || request.LabelBackID <= 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var list_temp = CustomBusiness.GetInstance.GetWishConfigByLabelBackID(request.MallID, request.TemplateID, WishesType.Template);
            var list_title = CustomBusiness.GetInstance.GetWishConfigByLabelBackID(request.MallID, request.TitleID, WishesType.Title);
            var list_label = CustomBusiness.GetInstance.GetWishConfigByLabelBackID(request.MallID, request.LabelBackID);
            var list_pub = CustomBusiness.GetInstance.GetWishConfigOfPub(request.MallID);
            var list = list_temp.Concat(list_title).Concat(list_label);
            result.Data = list.Select(x => new CustomWishConfigModel { Content = x.Content }).ToList();
            result.Data.AddRange(list_pub.Select(x => new CustomWishConfigModel
            {
                Content = x.Content,
                IsPublic = true
            }).ToList());
            return result;
        }

        #region 短链转换

        /// <summary>
        /// 获取保存数据key值
        /// </summary>
        /// <returns></returns>
        public ResponseModel<string> GetDataKey()
        {
            return ResponseModel<string>.Success(Guid.NewGuid().ToString("n"));
        }

        /// <summary>
        /// 保存C端页面参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel SaveArguments(SaveArgumentsRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.UniqueCode))
            {
                return ResponseModel.Error(Code.CodeEnum.ParameterError, "保存key值不能为空");
            }
            var model = ModelConverter.ConvertObject<SaveArgumentsRequest, GetArgumentsModel>(request);
            //保留半天时间
            bool isOK = shoppingRep_Redis.SaveData(request.UniqueCode, model, new TimeSpan(12, 0, 0));
            if (!isOK)
            {
                return ResponseModel.Error(Code.CodeEnum.Invalid_Key, "保存失败");
            }
            return ResponseModel.Success("保存成功");
        }

        /// <summary>
        /// 获取C端页面参数
        /// </summary>
        /// <param name="uniqueCode"></param>
        /// <returns></returns>
        public ResponseModel<GetArgumentsModel> GetArguments(string uniqueCode)
        {
            if (string.IsNullOrWhiteSpace(uniqueCode))
            {
                return ResponseModel<GetArgumentsModel>.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            var model = shoppingRep_Redis.GetData<GetArgumentsModel>(uniqueCode);
            if (model == null)
            {
                return ResponseModel<GetArgumentsModel>.Error(Code.CodeEnum.Invalid_Key, "参数已失效");
            }
            return ResponseModel<GetArgumentsModel>.Success(model);
        }

        #endregion

        /// <summary>
        /// 新获取预览信息接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetCProductPreDataModel>> GetPreData(GetPreDataRequest request, long uid)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.UniqueCode) || request.MallID <= 0)
            {
                return ResponseModel<GetCProductPreDataModel>.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            var model = shoppingRep_Redis.GetData<GetArgumentsModel>(request.UniqueCode);
            if (model == null)
            {
                return ResponseModel<GetCProductPreDataModel>.Error(Code.CodeEnum.Invalid_Key, "参数已失效");
            }
            var res = new ResponseModel<GetCProductPreDataModel>();
            ResponseModel<bool> checkVipRightsResponse = OrderBusiness.GetInstance.CheckVipRights(uid, model.ProductID, request.MallID);
            if (checkVipRightsResponse.Code != Code.CodeEnum.Success)
            {

                res.Message = checkVipRightsResponse.Message;
                res.Code = checkVipRightsResponse.Code;
                return res;
            }
            // 涉及到h5，防止uid与mallId不匹配，需要验证
            if (uid > 0)
            {
                var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
                if (user == null)
                {
                    res.Code = Code.CodeEnum.UserTokenError;
                    res.Message = "用户未登录或身份失效";
                    return res;
                }
            }
            //编辑的情况主题不做校验
            if (!request.IsEdit)
            {
                var title = CustomTitleBusiness.GetInstance.GetTitleConfigById(model.TitleID);
                if (title == null || title.ConfigStatus != CustomTitleConfigStatus.OnLine)
                {
                    return ResponseModel<GetCProductPreDataModel>.Error(Code.CodeEnum.ParameterError, "主题已失效，请重新选择");
                }
            }
            var result = await CustomBusiness.GetInstance.GetProductPreData(new GetCProductPreDataRequest
            {
                ActID = model.ActID,
                MallID = request.MallID,
                ProductID = model.ProductID,
                Property1ValueID = model.Property1ValueID,
                Property2ValueID = model.Property2ValueID,
                SelfBuy = model.SelfBuy,
                WineLabelBackId = model.WineLabelBackId,
                WineLabelId = model.WineLabelId,
                WineWishId = 0,
                TitleConfigID = model.TitleID,
                IsEdit = request.IsEdit
            }, uid);

            res.Code = result.Code;
            res.Message = result.Message;
            res.Data = result.Data;
            res.Data.ArgModel = new GetArgumentsModel();
            res.Data.ArgModel = model;
            return res;
        }


        /// <summary>
        /// 判断用户是否加入企微
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<long>> CheckCorpCustomer(long mallId, long uid)
        {

            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallId) ?? new ShoppingMall.Entity.MallConfig();
            if (mallConfig.QyWxConfigID == 0)
            {
                return ResponseModel<long>.Success(0, "企业微信专属客服未配置");
            }
            var res = await CustomBusiness.GetInstance.CheckCorpCustomer(mallId, uid, mallConfig.QyWxConfigID);
            var result = new ResponseModel<long>(res.Code, res.Message);
            result.Data = mallConfig.QyWxConfigID;
            //if (res.Code == Code.CodeEnum.NoCorpCustomer)
            //{
            //    result.Data = mallConfig.QyWxConfigID;
            //}
            return result;
        }
    }
}
