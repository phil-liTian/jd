using Mall.Entity;
using Mc.Mall.Enum;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.BusinessModel.Custom.YOD;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Group;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Newtonsoft.Json;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.Curve;
using System.Data.Entity;
using MySql.Data.MySqlClient;
using ShoppingMall.ClientApp.Repository.Mongo.Task;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.Order;
using System.Security.Cryptography;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.TastingAct;
using Mc.PayCenter.Protocol.Std;
using TransactionOptions = System.Transactions.TransactionOptions;

namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 定制订单
    /// </summary>
    public class CustomOrderBusiness
    {
        #region GetInstance
        private static Lazy<CustomOrderBusiness> _instance = new Lazy<CustomOrderBusiness>(() => new CustomOrderBusiness());

        public static CustomOrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        /// <summary>
        /// 购物车
        /// </summary>
        DShoppingCartRepository dShoppingCartRep => RepositoryContainer.Resolve<DShoppingCartRepository>();
        /// <summary>
        /// 定制商品配置
        /// </summary>
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        /// <summary>
        /// redis 仓储
        /// </summary>
        OrderRepository_Redis OrderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();

        /// <summary>
        /// 商场配置信息
        /// </summary>
        MallConfigRepository MallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        /// 用户收货地址
        /// </summary>
        UserAddressRepository UserAddressRep => RepositoryContainer.Resolve<UserAddressRepository>();

        /// <summary>
        /// 商户基础配置
        /// </summary>
        ShopBaseConfigRepository shopBaseConfigRep => RepositoryContainer.Resolve<ShopBaseConfigRepository>();

        /// <summary>
        /// 订单相关事件任务
        /// </summary>
        OrderEventTaskRepository orderEventTaskRep => RepositoryContainer.Resolve<OrderEventTaskRepository>();

        /// <summary>
        /// 订单优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        /// <summary>
        /// 订阅消息
        /// </summary>
        MsgAuthApplyRecordRepository msgAuthApplyRecordRep => RepositoryContainer.Resolve<MsgAuthApplyRecordRepository>();

        /// <summary>
        /// 寄存配置
        /// </summary>
        DepositConfigRepository depositConfigRep => RepositoryContainer.Resolve<DepositConfigRepository>();

        /// <summary>
        /// 商品定制活动 -  仓储
        /// </summary>

        CustomActivityRepository CustomActRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单 明细
        /// </summary>
        CustomOrderDetailRepository CustomOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 定制明细
        /// </summary>
        OrderCustomizeDetailRepository orderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();


        /// <summary>
        /// 订单寄存历史配置
        /// </summary>
        OrderDepositRepository orderDepositRep => RepositoryContainer.Resolve<OrderDepositRepository>();

        /// <summary>
        /// 定制活动数据添加任务
        /// </summary>
        CustomStatisticsTaskRepository customStatisticsTaskRep => RepositoryContainer.Resolve<CustomStatisticsTaskRepository>();

        /// <summary>
        /// 定制图片
        /// </summary>
        CustomPhotoRepository customPhotoRep => RepositoryContainer.Resolve<CustomPhotoRepository>();

        /// <summary>
        /// 分销订单生成任务
        /// </summary>
        DrpOrderCreateTaskRepository drpOrderCreateTaskRep => RepositoryContainer.Resolve<DrpOrderCreateTaskRepository>();

        /// <summary>
        /// 退还库存任务
        /// </summary>
        DrpReturnStockTaskRepository drpReturnStockTaskRep => RepositoryContainer.Resolve<DrpReturnStockTaskRepository>();

        /// <summary>
        /// 分账支付相关信息
        /// </summary>
        DrpSubAccountRepository drpSubAccountRep => RepositoryContainer.Resolve<DrpSubAccountRepository>();

        /// <summary>
        /// 状态变更任务
        /// </summary>
        DrpOrderStatusTaskRepository drpOrderStatusTaskRep => RepositoryContainer.Resolve<DrpOrderStatusTaskRepository>();

        /// <summary>
        /// 解冻任务
        /// </summary>
        DrpSubAmountTaskRepository drpSubAmountTaskRep => RepositoryContainer.Resolve<DrpSubAmountTaskRepository>();

        /// <summary>
        /// 分销钱包生成任务
        /// </summary>
        DrpVaultCreateTaskRepository drpVaultCreateTaskRep => RepositoryContainer.Resolve<DrpVaultCreateTaskRepository>();

        /// <summary>
        /// 酒窖
        /// </summary>
        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// 续费订单
        /// </summary>
        RenewOrderRepository renewOrderRep => RepositoryContainer.Resolve<RenewOrderRepository>();

        /// <summary>
        /// 订单寄存配置
        /// </summary>
        CustomOrderDepositConfigRepository customOrderDepositConfigRep => RepositoryContainer.Resolve<CustomOrderDepositConfigRepository>();

        /// <summary>
        /// 打印小票任务
        /// </summary>
        PrintTicketTaskRepository printTicketTaskRep => RepositoryContainer.Resolve<PrintTicketTaskRepository>();

        /// <summary>
        /// 定制活动
        /// </summary>
        CustomActivityRepository customActivityRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        /// <summary>
        /// 交易单拓展表
        /// </summary>
        OrderTradeExpandRepository orderTradeExpandRep => RepositoryContainer.Resolve<OrderTradeExpandRepository>();


        DrpAgentOrderTaskRepository drpAgentOrderTaskRep => RepositoryContainer.Resolve<DrpAgentOrderTaskRepository>();

        private ProductSaleTaskRepository productSaleTaskRep => RepositoryContainer.Resolve<ProductSaleTaskRepository>();

        /// <summary>
        /// 商户的短信提醒配置表
        /// </summary>
        ShopMessageConfigRepository shopMessageConfigRep => RepositoryContainer.Resolve<ShopMessageConfigRepository>();
        OrderRefundTaskRepository orderRefundTaskRep => RepositoryContainer.Resolve<OrderRefundTaskRepository>();

        /// <summary>
        /// 退款拓展表
        /// </summary>
        ReturnOrderExpandRepository returnOrderExpandRep => RepositoryContainer.Resolve<ReturnOrderExpandRepository>();

        CustomTitleUsedStatsTaskRepository titleUsedStatsTaskRep => RepositoryContainer.Resolve<CustomTitleUsedStatsTaskRepository>();


        StaffSubmitRollbackTaskRepository staffSubmitRollbackRep => RepositoryContainer.Resolve<StaffSubmitRollbackTaskRepository>();

        TastingActivityRepository tastingActivityRep => RepositoryContainer.Resolve<TastingActivityRepository>();

        CustomOrderSourceTaskRepository customOrderSourceTaskRep=> RepositoryContainer.Resolve<CustomOrderSourceTaskRepository>();
        #endregion

        #region 订单确认

        /// <summary>
        /// 订单确认信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<Result<Tuple<GetOrderConfirmDTO, List<StockDto>, List<LimitDto>>>> OrderConfirm(COrderConfirmRequest request, long mid, long uid)
        {
            List<StockDto> stockList = new List<StockDto>();
            List<LimitDto> limitList = new List<LimitDto>();
            int customDays = 0;

            List<DShoppingCart> shoppingCarts = new List<DShoppingCart>();
            var result = new Result<Tuple<GetOrderConfirmDTO, List<StockDto>, List<LimitDto>>>();
            var confirmDto = new GetOrderConfirmDTO();
            // 验证订单确认来源（商品详情、购物车、订单详情再来一单）及相关数据处理
            var busResult = await GetProductWithSpec(mid, request, uid);
            if (busResult.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = busResult.Message;
                return result;
            }
            List<CustomActivity> acts = busResult.Data.Acts;
            List<CustomConfig> customConfigList = busResult.Data.CustomConfigs;
            customConfigList = customConfigList.Distinct(x => x.ID).ToList();
            CDeliverTypeEnum deliverType = busResult.Data.DeliverType;
            string depositUniqueID = busResult.Data.DepositUniqueID;


            var itemModelSortDict = busResult.Data.ChooseProductDict;
            //获取商品属性值
            var pValuesResult = GetProductPropertyValues(itemModelSortDict.Values.Select(x => x.ProductID).ToList());
            var ProductPropertyValueDict = pValuesResult.Data;

            //验证起售限制与商品限购
            List<QtyLimitBModel> qtyLimitList = new List<QtyLimitBModel>();
            qtyLimitList = (from a in itemModelSortDict.Values
                            group a by a.ProductID into gb
                            select new QtyLimitBModel
                            {
                                ProductID = gb.Key,
                                Quantity = gb.Sum(x => x.BuyQuantity)
                            }).ToList();
            Result<Dictionary<long, Tuple<int, int?>>> checkResult = OrderBusiness.GetInstance.CheckLimit(mid, uid, itemModelSortDict.Select(x => new Tuple<long, int>(x.Value.ProductID, x.Value.BuyQuantity)).ToList(), qtyLimitList, isCheckStartNum: false);
            if (checkResult.Code != CodeEnum.Success)
            {
                result.Code = checkResult.Code;
                result.Message = checkResult.Message;
                return result;
            }
            //获取起购与限购数量
            limitList = GetLimit(checkResult.Data);

            List<long> productIDs = itemModelSortDict.Distinct(x => x.Value.ProductID + x.Value.PropertyValueIds).Select(x => x.Value.ProductID).ToList();
            List<string> propertyValueIdss = itemModelSortDict.Select(x => x.Value.PropertyValueIds).Distinct().ToList();

            // 商品项目（在此处没有管商品运费）
            var _productList = ProductBusiness.GetInstance.GetListByProductIDs(mid, productIDs, propertyValueIdss);
            if (_productList == null)
            {
                result.Code = CodeEnum.ItemNotExist;
                result.Message = "商品已经删除或下架,获取商品信息失败";
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.DistributOrderNo))
            {
                stockList = GetStock(_productList);
            }
            else
            {
                stockList = GetStaffStock(busResult.Data.ChooseProductDict);
            }
            List<COrderConfirmProductBModel> productList = ModelConverter.ConvertObject<List<OrderConfirmProductBModel>, List<COrderConfirmProductBModel>>(_productList);
            // 判断商品所在的商户是否被禁用
            //获取禁用商户列表
            var bannedShopIds = ShopBusiness.GetInstance.GetForbiddenShopId(mid, productList.Select(x => x.Product.ShopID).ToList());
            if (bannedShopIds.Count > 0)
            {
                result.Code = CodeEnum.ItemNotExist;
                result.Message = "商品已经删除或下架,获取商品信息失败";
                return result;
            }
            //用户收货地址
            if (request.AddrId == 0) { request.AddrId = null; }
            var userAddress = OrderBusiness.GetInstance.GetUserAddressByDefault(false, request.AddrId, uid);
            confirmDto.UserAddress = userAddress;

            // 获取物流信息
            var deliverTemplateIDs = productList.Select(x => x.Product.DeliverTemplateID).ToArray();
            List<DeliverTemplateBModel> deliverModelList = null;

            var freightResult = DeliverTemplateBusiness.GetInstance.GetDeliverTemplateForCityID(deliverTemplateIDs, userAddress?.ProvinceID ?? 0, userAddress?.CityID ?? 0, userAddress?.DistrictID ?? 0);
            if (freightResult.Code != CodeEnum.Success)
            {
                result.Code = freightResult.Code;
                result.Message = freightResult.Message;
                return result;
            }
            deliverModelList = freightResult.Data;
            request.ProductId = productList.FirstOrDefault().Product.ID;
            var initResult = InitItemModel(mid, request.ProductId, itemModelSortDict, productList, ProductPropertyValueDict, out List<COrderConfirmProductBModel> newProductList, deliverModelList, acts, customConfigList, out customDays);
            if (initResult.Code != CodeEnum.Success)
            {
                result.Code = initResult.Code;
                result.Message = initResult.Message;
                return result;
            }
            confirmDto.ProductBModels = newProductList;
            var deliverTypeDict = initResult.Data;
            //计算物流价格
            var CalculateFreightRes = DeliverTemplateBusiness.GetInstance.CalculateFreight(deliverTypeDict, userAddress);
            if (CalculateFreightRes.Code != CodeEnum.Success)
            {
                result.Code = CalculateFreightRes.Code;
                result.Message = CalculateFreightRes.Message;
                return result;
            }
            confirmDto.DeliverBModelDict = CalculateFreightRes.Data;
            OrderConfirmJudgeBModel judgeBModel = new OrderConfirmJudgeBModel()
            {
                isAllStorePickup = false,
                isOneExistsLogistics = true,
                HasCustomClear = productList.Select(x => x.Product).FirstOrDefault(x => x.HasCustomClear) != null,
                ServerCurrentTime = DateTime.Now
            };
            confirmDto.OrderConfirmJudgeBModel = judgeBModel;
            confirmDto.ActType = acts?.FirstOrDefault()?.ActType ?? 0;
            confirmDto.DeliverType = deliverType;
            confirmDto.DepositUniqueID = depositUniqueID;
            confirmDto.CustomDays = customDays;
            confirmDto.ShoppingCarts = shoppingCarts;
            result.Data = new Tuple<GetOrderConfirmDTO, List<StockDto>, List<LimitDto>>(confirmDto, stockList, limitList);
            return result;
        }




        /// <summary>
        /// 获取商品SKU库存
        /// </summary>
        /// <param name="productList"></param>
        /// <returns></returns>
        private List<StockDto> GetStock(List<OrderConfirmProductBModel> productList)
        {
            var productSpecs = productList.Select(x => x.ProductSpec.Item1).ToList();
            return (from b in productSpecs
                    group b by b.PropertyValueIds into gp
                    select new StockDto
                    {
                        ProductID = gp.FirstOrDefault().ProductID,
                        PropertyValueIds = gp.Key,
                        Stock = gp.FirstOrDefault().StoreCount
                    }).ToList();
        }

        /// <summary>
        /// 获取商品 起购与限购数量
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private List<LimitDto> GetLimit(Dictionary<long, Tuple<int, int?>> dict)
        {
            var data = new List<LimitDto>();
            foreach (var item in dict)
            {
                data.Add(new LimitDto
                {
                    ProductID = item.Key,
                    StartNum = item.Value.Item1,
                    Limit = item.Value.Item2
                });
            }
            return data;
        }

        /// <summary>
        /// 获取属性值
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        private Result<Dictionary<long, string>> GetProductPropertyValues(List<long> productIds)
        {
            var result = new Result<Dictionary<long, string>>();
            result.Data = new Dictionary<long, string>();
            using (UnitOfWork work = new UnitOfWork())
            {
                result.Data = work.ProductPropertyValueRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal).Select(x => new
                {
                    id = x.ID,
                    name = x.Name
                }).ToList().Distinct().ToDictionary(t => t.id, t => t.name);
            }
            return result;
        }

        /// <summary>
        /// 商品信息初始化
        /// </summary>
        /// <param name="itemModelSortDict"></param>
        /// <param name="productList"></param>
        /// <returns></returns>
        private Result<Dictionary<string, List<OrderConfirmDeliverBModel>>> InitItemModel(long mid, long productId, SortedDictionary<string, ChooseProductBModel> itemModelSortDict, List<COrderConfirmProductBModel> productList, Dictionary<long, string> productPropertyValueDict, out List<COrderConfirmProductBModel> newProductList, List<DeliverTemplateBModel> deliverModelList, List<CustomActivity> acts, List<CustomConfig> customConfigList, out int customDays)
        {
            newProductList = new List<COrderConfirmProductBModel>();
            var result = new Result<Dictionary<string, List<OrderConfirmDeliverBModel>>>();
            string deliverTypeDictKeyFormat = "{0}_{1}_{2}_{3}";
            Dictionary<string, List<OrderConfirmDeliverBModel>> deliverTypeDict = new Dictionary<string, List<OrderConfirmDeliverBModel>>();
            //var itemDict = productList.ToDictionary(x => x.Product.ID + "_" + x.ProductSpec.Item1.PropertyValueIds);
            var wineLabelIds = itemModelSortDict.Values.Select(x => x.WineLabelID).ToList();


            var actIds = acts.Select(x => x.ID).ToList();
            var customConfiDict = customConfigList.ToDictionary(x => x.ID);
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(mid, itemModelSortDict.Select(x => x.Value.WineLabelID).Distinct().ToList(), itemModelSortDict.Select(x => x.Value.WineLabelBackID).Distinct().ToList());
            customDays = 0;
            foreach (var itemModel in itemModelSortDict)
            {
                var act = acts.FirstOrDefault(x => x.ProductID == itemModel.Value.ProductID);


                if (act == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前商品配置不存在";
                    return result;
                }
                if (customDays < (act.EstimateTime))
                {
                    customDays = act.EstimateTime;
                }
                //var item = itemModel.Value;
                COrderConfirmProductBModel _productModel = productList.FirstOrDefault(x => x.Product.ID == itemModel.Value.ProductID && x.ProductSpec.Item1.PropertyValueIds == itemModel.Value.PropertyValueIds);
                COrderConfirmProductBModel productModel = ModelConverter.ConvertObject<COrderConfirmProductBModel, COrderConfirmProductBModel>(_productModel);
                // 运费按照key规则聚合聚合
                List<OrderConfirmDeliverBModel> orderConfirmDeliverModelList;
                string deliverTypeDictKey = string.Format(deliverTypeDictKeyFormat, productModel.Product.ShopID, productModel.Product.ChannelID, productModel.Product.DeliverTemplateID, (int)productModel.Product.DeliverType);
                if (!deliverTypeDict.ContainsKey(deliverTypeDictKey))
                {
                    orderConfirmDeliverModelList = new List<OrderConfirmDeliverBModel>();
                    deliverTypeDict[deliverTypeDictKey] = orderConfirmDeliverModelList;
                }
                else
                {
                    orderConfirmDeliverModelList = deliverTypeDict[deliverTypeDictKey];
                }

                int produceQuantity = itemModel.Value.BuyQuantity;

                //该商品支持物流，则一定会有对应的运费模板（前提是用户已经选择了收货地址）
                if (deliverModelList == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = string.Format("未找到商品运费模板：{0}", productModel.Product.Name);
                    return result;
                }

                var deliverModel = deliverModelList?.FirstOrDefault(x => x.DeliverTemplate.ID == productModel.Product.DeliverTemplateID && productModel.Product.DeliverType != DeliverType.StorePickup);
                //没有找到该商品配置的运费模板且支持物流才 return
                if (deliverModel == null)
                {
                    // 一定有运费模板
                    result.Code = CodeEnum.Error;
                    result.Message = string.Format("{0}缺少运费模板配置", productModel.Product.Name);
                    return result;
                }


                // 商品物流信息聚合
                foreach (var templateModel in deliverModel.DeliverTemplateDetailBModelList)
                {
                    //运费金额情况
                    OrderConfirmDeliverBModel deliverBModel = orderConfirmDeliverModelList.FirstOrDefault(x => x.TransportForm == templateModel.DeliverTemplateDetail.TransportFormType);
                    if (deliverBModel == null)
                    {
                        deliverBModel = new OrderConfirmDeliverBModel();
                        orderConfirmDeliverModelList.Add(deliverBModel);
                    }
                    deliverBModel.DeliverType = productModel.Product.DeliverType;
                    deliverBModel.MallID = productModel.Product.MallID;
                    deliverBModel.ShopID = productModel.Product.ShopID;
                    deliverBModel.ChannelID = productModel.Product.ChannelID;
                    deliverBModel.ShoulderFreightType = templateModel.ShoulderFreightType;
                    deliverBModel.TransportForm = templateModel.DeliverTemplateDetail.TransportFormType;
                    deliverBModel.DeliverTemplateDetail = templateModel.DeliverTemplateDetail;
                    deliverBModel.Quantity += produceQuantity;
                    deliverBModel.SourceType = productModel.Product.ProductSource3TP;
                    //sku总价求和
                    deliverBModel.SumSkuMarketPrice += productModel.ProductSpec.Item2.SumPrice * produceQuantity;
                    //保存所拥有的商品的ID
                    if (deliverBModel.ProductIDList == null)
                    {
                        deliverBModel.ProductIDList = new HashSet<long>();
                    }
                    deliverBModel.ProductIDList.Add(productModel.Product.ID);
                }
                productModel.Quantity = produceQuantity;
                productModel.WCFont = itemModel.Value.WCFont;
                productModel.WineLabelBackID = itemModel.Value.WineLabelBackID;
                productModel.WineLabelID = itemModel.Value.WineLabelID;
                productModel.WineWishID = itemModel.Value.WineWishID;
                productModel.WishTitle = itemModel.Value.WishTitle;
                productModel.WTFont = itemModel.Value.WTFont;
                productModel.WishContent = itemModel.Value.WishContent;
                productModel.Property1ValueID = itemModel.Value.Property1ValueID;
                productModel.Property2ValueID = itemModel.Value.Property2ValueID;
                productModel.TitleImg = itemModel.Value.BackupField1;//保存了图片信息
                productModel.ContentImg = itemModel.Value.BackupField2;
                productModel.WCFontSize = itemModel.Value.WCFontSize;
                productModel.ActType = itemModel.Value.ActType;
                productModel.TitleConfigID = itemModel.Value.TitleConfigID;
                productModel.TitleTemplateID = itemModel.Value.TitleTemplateID;
                productModel.WCTextAlign = itemModel.Value.WCTextAlign;
                productModel.WCVerticalAlign = itemModel.Value.WCVerticalAlign;
                if (!customConfiDict.ContainsKey(itemModel.Value.WineLabelBackID) && (act.ActType == ActTypeEnum.Normal || act.ActType == ActTypeEnum.Creation))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = string.Format("商品酒标背景配置有更新：{0}", productModel.Product.Name);
                    return result;
                }

                if (act.ActType == ActTypeEnum.Normal && (!productPropertyValueDict.ContainsKey(itemModel.Value.Property1ValueID) || !productPropertyValueDict.ContainsKey(itemModel.Value.Property2ValueID)))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = string.Format("商品信息有误：{0}", productModel.Product.Name);
                    return result;
                }
                if (act.ActType == ActTypeEnum.Normal || act.ActType == ActTypeEnum.Creation)
                {
                    productModel.Property1Name = productPropertyValueDict[itemModel.Value.Property1ValueID];
                    productModel.Property2Name = productPropertyValueDict[itemModel.Value.Property2ValueID];
                    productModel.WineLabelName = customConfiDict.ContainsKey(itemModel.Value.WineLabelBackID) ? customConfiDict[itemModel.Value.WineLabelBackID].Property2 : "";
                }

                productModel.PropertyValueNames = itemModel.Value.PropertyValueNames;

                if (!customConfiDict.ContainsKey(itemModel.Value.WineLabelID) && (act.ActType == ActTypeEnum.Normal || act.ActType == ActTypeEnum.Creation))
                {
                    result.Code = CodeEnum.Error;
                    result.Message = string.Format("商品酒标有误：{0}", productModel.Product.Name);
                    return result;
                }
                 var key = $"{itemModel.Value.WineLabelID}_{itemModel.Value.WineLabelBackID}";
                if (prePhotos.ContainsKey(key))
                {
                    productModel.ImgUrl = GetPrePhoto(prePhotos[key], itemModel.Value.BottleType, productModel.ImgUrl);
                }
                newProductList.Add(productModel);
            }
            result.Data = deliverTypeDict;
            return result;
        }


        /// <summary>
        /// 获取用户提交页面所对应的商品及规格信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<Result<GetProductWithSpecDTO>> GetProductWithSpec(long mid, COrderConfirmRequest request, long uid)
        {
            var result = new Result<GetProductWithSpecDTO>();
            result.Data = new GetProductWithSpecDTO();
            result.Data.DeliverType = CDeliverTypeEnum.Logistics;

            List<CustomConfig> customConfigList = new List<CustomConfig>();
            List<CustomActivity> acts = new List<CustomActivity>();
            List<DShoppingCart> shoppingCarts = new List<DShoppingCart>();
            if (request.ShoppingCartIds != null && request.ShoppingCartIds.Count > 0)
            {
                var res = GetDataByCart(mid, request, uid, ref shoppingCarts, ref customConfigList, out acts);
                result.Data.Acts = acts;
                result.Data.ChooseProductDict = res.Data;
                result.Data.ShoppingCarts = shoppingCarts;
                result.Data.CustomConfigs = customConfigList;
                result.Data.DepositUniqueID = res.Data3;
                return result;
            }
            if (!string.IsNullOrWhiteSpace(request.DistributOrderNo))
            {
                var res = await GetStaffOrderData(mid, request, uid);
                result.Data.Acts = res.Data4;
                result.Data.ChooseProductDict = res.Data;
                result.Data.CustomConfigs = res.Data5;
                result.Data.DepositUniqueID = res.Data3;
                return result;
            }
            CustomOrder customOrder = null;
            List<CustomOrderDetail> corderDetails = new List<CustomOrderDetail>();
            if (request.COrderID.HasValue && request.COrderID.Value > 0)
            {
                customOrder = customOrderRep.Get(x => x.ID == request.COrderID);
                corderDetails = CustomOrderDetailRep.GetList(x => x.COrderID == request.COrderID && x.Status == Status.Normal);
                request.ProductId = corderDetails[0].ProductID;
            }
            var _productIds = corderDetails.Select(x => x.ProductID).Distinct().ToList();
            if (_productIds.Count == 0)
            {
                _productIds.Add(request.ProductId);
            }
            CustomActivity act = null;
            acts = customActivityRep.GetList(x => _productIds.Contains(x.ProductID) && x.Status == Status.Normal && x.IsOnline);
            if (acts == null || acts.Count == 0)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "当前活动已下线";
                return result;
            }
            act = acts.FirstOrDefault();
            Result checkRes = CheckParam(request, act);
            if (checkRes.Code != CodeEnum.Success)
            {
                result.Code = checkRes.Code;
                result.Message = checkRes.Message;
                return result;
            }
            if (request.Quantity <= 0) { request.Quantity = 1; }
            //直接购买
            if (!request.COrderID.HasValue || request.COrderID == 0)
            {
                if (request.TitleID > 0)
                {
                    var res = CustomTitleBusiness.GetInstance.CheckTitleData(mid, new List<long> { request.TitleID }, new List<long> { request.WineLabelId }, new List<long> { request.WineLabelBackId });
                    if (res.Code != CodeEnum.Success)
                    {
                        result.Code = res.Code;
                        result.Message = res.Message;
                        if (res.Code == CodeEnum.TitleOffLine)
                        {
                            result.Message = "主题已下架，请重新下单";
                        }
                        return result;
                    }
                }
                string key = $"{request.ProductId}_{request.PropertyValueIds}_{request.WineLabelId}_{request.WineLabelBackId}_{request.WineWishId}_{request.WishTitle}_{request.WTFont}_{request.WishContent}_{request.WCFont}_{request.WCFontSize}";

                customConfigList = customConfigRep.GetList(x => x.ProductID == request.ProductId && x.Status == Status.Normal);
                customConfigList.AddRange(GetCustomConfigsByTitleIds(mid, new List<long> { request.TitleID }));
                customConfigList = customConfigList.Distinct(x => x.ID).ToList();

                if (customConfigList.Count == 0 && (act.ActType == ActTypeEnum.Normal || act.ActType == ActTypeEnum.Creation))
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "未找到相关配置";
                    return result;

                }
                if (act.ActType == ActTypeEnum.Normal)
                {
                    var splitStr = request.PropertyValueIds.Split(',');
                    long wineBodyId = 0;
                    if (splitStr.Count() > 0)
                    {
                        long.TryParse(splitStr[0], out wineBodyId);
                    }
                    result.Data.ChooseProductDict.Add(key, new ChooseProductBModel
                    {
                        ProductID = request.ProductId,
                        PropertyValueIds = request.PropertyValueIds,
                        BuyQuantity = request.Quantity,
                        WCFont = request.WCFont,
                        WCFontSize = request.WCFontSize,
                        WishTitle = request.WishTitle,
                        WineLabelBackID = request.WineLabelBackId,
                        WineLabelID = request.WineLabelId,
                        WineWishID = request.WineWishId,
                        WishContent = request.WishContent,
                        WTFont = request.WTFont,
                        Property1ValueID = request.Property1ValueID,
                        Property2ValueID = request.Property2ValueID,
                        ActType = act.ActType,
                        TitleConfigID = request.TitleID,
                        TitleTemplateID = request.TitleTemplateID,
                        BackupField1 = request.TitleImg,
                        BackupField2 = request.ContentImg,
                        WCTextAlign = request.WCTextAlign,
                        WCVerticalAlign = request.WCVerticalAlign,
                        BottleType = customConfigList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody && x.PropertyValueID == wineBodyId)?.Property4 ?? BottleType.liquor.ToString()
                    });
                }
                else
                {
                    string skuName = "";
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        skuName = work.ProductSpecRep.Get(x => x.PropertyValueIds == request.PropertyValueIds && x.Status == Status.Normal)?.PropertyValueNames;
                    }

                    var configWish = customConfigList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes && x.SkuID == request.PropertyValueIds);
                    if (configWish == null && (act.ActType == ActTypeEnum.Normal || act.ActType == ActTypeEnum.Creation))
                    {
                        result.Code = CodeEnum.ParameterError;
                        result.Message = "参数有误";
                        return result;
                    }
                    configWish = configWish ?? new CustomConfig();
                    result.Data.ChooseProductDict.Add(key, new ChooseProductBModel
                    {
                        ProductID = request.ProductId,
                        PropertyValueIds = request.PropertyValueIds,
                        BuyQuantity = request.Quantity,
                        WCFont = configWish.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.Font ?? "",
                        WCFontSize = configWish.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.Size ?? "",
                        WishTitle = configWish?.Property1 ?? "",
                        WineLabelBackID = customConfigList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack && x.SkuID == request.PropertyValueIds)?.ID ?? 0,
                        WineLabelID = customConfigList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel && x.SkuID == request.PropertyValueIds)?.ID ?? 0,
                        WineWishID = configWish?.ID ?? 0,
                        WishContent = configWish?.Property2 ?? "",
                        WTFont = configWish.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle).Font,
                        Property1ValueID = request.Property1ValueID,
                        Property2ValueID = request.Property2ValueID,
                        PropertyValueNames = skuName,
                        ActType = act.ActType,
                    });
                }
                result.Data.Acts = acts;
                result.Data.CustomConfigs = customConfigList;
                return result;
            }
            //订单详情再来一单
            if (customOrder == null)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            if (request.COrderID.HasValue && request.COrderID.Value > 0 && customOrder.BCOrderID > 0)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "批量定制生成的订单，无法再来一单";
                return result;
            }

            var actIds = acts.Select(x => x.ID).ToList();
            customConfigList = customConfigRep.GetList(x => actIds.Contains(x.ActID) && x.Status == Status.Normal);

            var response = GetChooseProductBModel(request, customOrder, corderDetails, customConfigList, out CDeliverTypeEnum deliverType, out string depositUniqueID);
            if (response.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = "定制信息已失效，请重新下单";
                return result;
            }
            result.Data.ChooseProductDict = response.Data;
            result.Data.DeliverType = deliverType;
            result.Data.DepositUniqueID = depositUniqueID;
            result.Data.Acts = acts;
            result.Data.CustomConfigs = customConfigList;
            return result;
        }


        /// <summary>
        /// 根据购物车 获取相关信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <param name="shoppingCarts"></param>
        /// <param name="customConfigList"></param>
        /// <param name="acts"></param>
        /// <returns></returns>
        private Result<SortedDictionary<string, ChooseProductBModel>, CDeliverTypeEnum, string, List<CustomActivity>, List<CustomConfig>> GetDataByCart(long mid, COrderConfirmRequest request, long uid, ref List<DShoppingCart> shoppingCarts, ref List<CustomConfig> customConfigList, out List<CustomActivity> acts)
        {
            var result = new Result<SortedDictionary<string, ChooseProductBModel>, CDeliverTypeEnum, string, List<CustomActivity>, List<CustomConfig>>();
            Result<List<DShoppingCart>> res = CheckCartData(mid, request.ShoppingCartIds, uid);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                acts = null;
                return result;
            }
            shoppingCarts = res.Data;
            if (request.ProductId == 0)
            {
                request.ProductId = shoppingCarts[0].ProductID;
            }
            var productIds = shoppingCarts.Select(x => x.ProductID).Distinct().ToList();
            acts = customActivityRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal && x.IsOnline);
            var _actIds = acts.Select(x => x.ID).ToList();
            customConfigList = customConfigRep.GetList(x => _actIds.Contains(x.ActID) && x.Status == Status.Normal);
            customConfigList.AddRange(GetCustomConfigsByTitleIds(mid, shoppingCarts.Where(x => x.TitleConfigID > 0).Select(x => x.TitleConfigID).ToList()));
            customConfigList = customConfigList.Distinct(x => x.ID).ToList();
            result.Data = GetCartData(request, res.Data, customConfigList, uid);
            result.Data4 = acts;
            result.Data5 = customConfigList;
            return result;
        }

        /// <summary>
        /// 获取主题绑定的酒标与酒标背景
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="titleIds"></param>
        /// <returns></returns>
        public List<CustomConfig> GetCustomConfigsByTitleIds(long mid, List<long> titleIds, bool isEdit = false)
        {
            if (titleIds.Count == 0) { return new List<CustomConfig>(); }
            var labelConfigs = CustomTitleBusiness.GetInstance.GetTitleLableConfigsByIds(mid, titleIds, isEdit);
            var labelIds = labelConfigs.Select(x => x.LabelID).ToList();
            return customConfigRep.GetListByIds(mid, labelIds);
        }

        /// <summary>
        /// 获取订单商品 ChooseProductBModel
        /// </summary>
        /// <param name="cOrderID"></param>
        /// <returns></returns>
        private Result<SortedDictionary<string, ChooseProductBModel>> GetChooseProductBModel(COrderConfirmRequest request, CustomOrder customOrder, List<CustomOrderDetail> corderDetails, List<CustomConfig> customConfigList, out CDeliverTypeEnum deliverType, out string depositUniqueID)
        {
            var result = new Result<SortedDictionary<string, ChooseProductBModel>>();
            var dict = new SortedDictionary<string, ChooseProductBModel>();
            depositUniqueID = "";
            deliverType = customOrder.DeliverType;
            if (deliverType == CDeliverTypeEnum.Deposit)
            {
                var orderDeposit = orderDepositRep.Get(x => x.COrderID == request.COrderID);
                depositUniqueID = orderDeposit?.DUniqueID ?? "";
            }
            var corderCustomizeDetails = orderCustomizeDetailRep.GetList(x => x.COrderID == request.COrderID && x.Status == Status.Normal);
            var orderDetailIds = corderDetails.Select(x => x.ID).ToList();
            var customPhotos = customPhotoRep.GetList(x => orderDetailIds.Contains(x.RID) && (x.Type == CustomPhotoType.Order_WishContent || x.Type == CustomPhotoType.Order_WishTitle));
            if (customOrder.ActType == ActTypeEnum.Normal)
            {
                var res = CustomTitleBusiness.GetInstance.CheckTitleData(customOrder.MallID
                    , new List<long> { corderCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.TitleConfigID ?? 0 }
                    , new List<long> { corderCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0 }
                    , new List<long> { corderCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0 });
                if (res.Code != CodeEnum.Success)
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                    return result;
                }
            }
            foreach (var item in corderDetails)
            {
                var customizeDetails = corderCustomizeDetails.Where(x => x.COrderDetailID == item.ID).ToList();
                var info = customizeDetails.FirstOrDefault();
                var photos = customPhotos.Where(x => x.RID == item.ID).ToList();
                var wish = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
                var fontAttr = wish.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
                var WCFont = fontAttr.Typeface;
                var WishTitle = wish.Property1;
                var WineLabelBackID = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack).CustomConfigID;
                var WineLabelID = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel).CustomConfigID;
                var WineWishID = wish.CustomConfigID;
                var WishContent = wish.Property2;
                var WTFont = wish.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle).Typeface;
                var WCTextAlign = fontAttr.TextAlign;
                var VerticalAlign = fontAttr.VerticalAlign;
                string key = $"{item.ProductID}_{item.PropertyValueIds}_{WineLabelID}_{WineLabelBackID}_{WineWishID}_{WishTitle}_{WTFont}_{WishContent}_{WCFont}_{fontAttr.Size}_{info.TitleConfigID}_{info.TitleTemplateID}";
                if (dict.ContainsKey(key))
                {
                    continue;
                }
                var propertyValues = item.PropertyValueIds.Split(',');

                long wineBodyId = 0;
                if (propertyValues.Count() > 0)
                {
                    long.TryParse(propertyValues[0], out wineBodyId);
                }
                dict.Add(key, new ChooseProductBModel
                {
                    ProductID = item.ProductID,
                    PropertyValueIds = item.PropertyValueIds,
                    BuyQuantity = item.Quantity,
                    WCFont = WCFont,
                    WishTitle = WishTitle,
                    WineLabelBackID = WineLabelBackID,
                    WineLabelID = WineLabelID,
                    WineWishID = WineWishID,
                    WishContent = WishContent,
                    WTFont = WTFont,
                    WCFontSize = fontAttr.Size,
                    Property1ValueID = Convert.ToInt64(propertyValues[0]),
                    Property2ValueID = Convert.ToInt64(propertyValues[1]),
                    BackupField1 = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishTitle)?.Url ?? "",
                    BackupField2 = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishContent)?.Url ?? "",
                    PropertyValueNames = item.PropertyValueNames,
                    ActType = customOrder.ActType,
                    TitleConfigID = customizeDetails.FirstOrDefault().TitleConfigID,
                    TitleTemplateID = customizeDetails.FirstOrDefault().TitleTemplateID,
                    WCTextAlign = WCTextAlign,
                    WCVerticalAlign = VerticalAlign,
                    BottleType = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineBody && x.PropertyValueID == wineBodyId)?.Property4 ?? BottleType.liquor.ToString()
                });
            }
            result.Data = dict;
            customConfigList.AddRange(GetCustomConfigsByTitleIds(customOrder.MallID, corderCustomizeDetails.Where(x => x.TitleConfigID > 0).Select(x => x.TitleConfigID).Distinct().ToList()));
            customConfigList = customConfigList.Distinct(x => x.ID).ToList();
            return result;
        }

        /// <summary>
        /// 直接购买参数校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckParam(COrderConfirmRequest request, CustomActivity activity)
        {
            Result result = new Result();
            if (request.ProductId <= 0 && (!request.COrderID.HasValue || request.COrderID.Value == 0))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "缺少参数";
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.PropertyValueIds) && !request.COrderID.HasValue)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "缺少商品SkuId";
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.WCFontSize) && !request.COrderID.HasValue && activity.ActType == ActTypeEnum.Normal)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "缺少寄语内容字体大小";
                return result;
            }
            return result;
        }

        /// <summary>
        /// 购物车数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Result<List<DShoppingCart>> CheckCartData(long mid, List<long> shoppingCartIds, long uid)
        {
            var result = new Result<List<DShoppingCart>>();
            //用户购物车列表
            List<DShoppingCart> shoppingCartList = dShoppingCartRep.GetList(x => shoppingCartIds.Contains(x.ID) && x.UID == uid && x.Status == Status.Normal).ToList();
            result.Data = shoppingCartList;
            if (shoppingCartList.Exists(x => string.IsNullOrWhiteSpace(x.PropertyValueIds)))
            {
                result.Code = CodeEnum.ItemSkuNotExist;
                result.Message = "缺少商品规格ID";
                return result;
            }
            if (shoppingCartList.Exists(x => x.ActType == ActTypeEnum.Normal && (x.WineLabelBackID <= 0 || x.WineLabelID <= 0)))
            {
                result.Code = CodeEnum.ItemSkuNotExist;
                result.Message = "商品相关配置有误，请删除购物车重新选择";
                return result;
            }
            var titleIds = shoppingCartList.Where(x => x.ActType == ActTypeEnum.Normal && x.TitleConfigID > 0).Select(x => x.TitleConfigID).Distinct().ToList();
            if (titleIds.Count != 0)
            {
                var labelIds = shoppingCartList.Where(x => x.ActType == ActTypeEnum.Normal && x.TitleConfigID > 0).Select(x => x.WineLabelID).Distinct().ToList();
                var labelBackIds = shoppingCartList.Where(x => x.ActType == ActTypeEnum.Normal && x.TitleConfigID > 0).Select(x => x.WineLabelBackID).Distinct().ToList();
                var res = CustomTitleBusiness.GetInstance.CheckTitleData(mid, titleIds, labelIds, labelBackIds);
                if (res.Code != CodeEnum.Success)
                {
                    result.Code = res.Code;
                    result.Message = res.Message;
                }
            }
            return result;
        }



        /// <summary>
        /// 获取购物车数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="shoppingCartList"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private SortedDictionary<string, ChooseProductBModel> GetCartData(COrderConfirmRequest request, List<DShoppingCart> shoppingCartList, List<CustomConfig> customConfigList, long uid)
        {
            var data = new SortedDictionary<string, ChooseProductBModel>();
            foreach (var shoppingCart in shoppingCartList)
            {
                string key = $"{shoppingCart.ProductID}_{shoppingCart.PropertyValueIds}_{shoppingCart.WineLabelID}_{shoppingCart.WineLabelBackID}_{shoppingCart.WineWishID}_{shoppingCart.WishTitle}_{shoppingCart.WTFont}_{shoppingCart.WishContent}_{shoppingCart.WCFont}_{shoppingCart.WCFontSize}_{shoppingCart.TitleConfigID}_{shoppingCart.TitleTemplateID}";
                if (data.ContainsKey(key))
                {
                    data[key].BuyQuantity += shoppingCart.Quantity;
                    continue;
                }

                var splitStr = shoppingCart.PropertyValueIds.Split(',');
                long wineBodyId = 0;
                if (splitStr.Count() > 0)
                {
                    long.TryParse(splitStr[0], out wineBodyId);
                }
                var model = new ChooseProductBModel
                {
                    ProductID = shoppingCart.ProductID,
                    PropertyValueIds = shoppingCart.PropertyValueIds,
                    BuyQuantity = shoppingCart.Quantity,
                    WCFont = shoppingCart.WCFont,
                    WishTitle = shoppingCart.WishTitle,
                    WineLabelBackID = shoppingCart.WineLabelBackID,
                    WineLabelID = shoppingCart.WineLabelID,
                    WineWishID = shoppingCart.WineWishID,
                    WishContent = shoppingCart.WishContent,
                    WTFont = shoppingCart.WTFont,
                    WCFontSize = shoppingCart.WCFontSize,
                    Property1ValueID = shoppingCart.Property1ValueID,
                    Property2ValueID = shoppingCart.Property2ValueID,
                    PropertyValueNames = shoppingCart.PropertyValueNames,
                    ActType = shoppingCart.ActType,
                    TitleConfigID = shoppingCart.TitleConfigID,
                    TitleTemplateID = shoppingCart.TitleTemplateID,
                    WCTextAlign = shoppingCart.WCTextAlign,
                    WCVerticalAlign = shoppingCart.WCVerticalAlign,
                    BottleType = customConfigList.FirstOrDefault(x => x.PropertyValueID == wineBodyId && x.Type == CustomConfigType.WineBody)?.Property4 ?? ""
                };
                if (shoppingCart.ActType == ActTypeEnum.Creation)
                {
                    model.WineLabelBackID = customConfigList.FirstOrDefault(x => x.ProductID == shoppingCart.ProductID && x.SkuID == shoppingCart.PropertyValueIds && x.Type == CustomConfigType.WineLabelBack)?.ID ?? 0;
                    model.WineLabelID = customConfigList.FirstOrDefault(x => x.ProductID == shoppingCart.ProductID && x.SkuID == shoppingCart.PropertyValueIds && x.Type == CustomConfigType.WineLabel)?.ID ?? 0; ;
                    var wish = customConfigList.FirstOrDefault(x => x.ProductID == shoppingCart.ProductID && x.SkuID == shoppingCart.PropertyValueIds && x.Type == CustomConfigType.Wishes);
                    model.WineWishID = wish?.ID ?? 0;
                    model.WishTitle = wish?.Property1 ?? "";
                    model.WishContent = wish?.Property2 ?? "";
                    model.WTFont = wish.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle)?.Font ?? "";
                    model.WCFont = wish.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.Font ?? "";
                    model.WCFontSize = wish.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.Size ?? "";
                }
                data.Add(key, model);
            }
            return data;
        }

        #endregion

        #region 订单提交

        /// <summary>
        /// 订单提交接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="mallconfig"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result<OrderTrade, Order>> OrderSubmit(COrderSubmitRequest request, long mallId, long uid, ShoppingMall.Entity.MallConfig mallconfig, User user, List<CustomActivity> customActivities, List<CustomConfig> customConfigs, DepositConfig depositConfig,
            List<DShoppingCart> shoppingCarts, string completePay_Url, int pay_ExpireMintues, int cardLevel, string cardTitle, bool isRemit)
        {
            Result<OrderTrade, Order> result = new Result<OrderTrade, Order>();
            List<GetStaffCustomDetailModel> staffCustomModels = null;
            //员工代下单 ProductModelList数据重新组装
            if (!string.IsNullOrWhiteSpace(request.DistributOrderNo))
            {
                ResponseModel<List<GetStaffCustomDetailModel>> response = await YODBusiness.GetInstance.CheckStaffOrderData(mallId, uid, request.DistributCode, request.DistributOrderNo, request.ProductModelList);
                if (response.Code != CodeEnum.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }
                staffCustomModels = response.Data;
            }
            //1秒钟 同一个用户只能下一笔订单 强制锁
            bool lockedForce = OrderRep_Redis.LockeTake(uid, "OS_FORCE", 1);
            if (!lockedForce)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "下单中，请勿重复提交";
                return result;
            }
            DateTime nowTime = DateTime.Now;

            var productIds = request.ProductModelList.Select(x => x.ProductID).ToArray();
            var propertyValueIds = request.ProductModelList.Select(x => x.PropertyValueIds).ToArray();
            // 获取其对应的所有商品信息
            var productsResult = OrderBusiness.GetInstance.GetProductList(productIds, mallId);
            if (productsResult.Code != CodeEnum.Success)
            {
                result.Code = productsResult.Code;
                result.Message = productsResult.Message;
                return result;
            }
            List<Product> productList = productsResult.Data;

            //存在需要物流的商品
            bool existsLogistics = request.ProductModelList.Exists(x => x.DeliverType == Enum.Custom.CDeliverTypeEnum.Logistics);
            /// 获取其选择的收货地址
            Result<UserAddress> userAddrResult = OrderBusiness.GetInstance.GetUserAddress(uid, request.AddrId, existsLogistics);
            if (userAddrResult.Code != CodeEnum.Success)
            {
                result.Code = userAddrResult.Code;
                result.Message = userAddrResult.Message;
                return result;
            }
            UserAddress userAddr = userAddrResult.Data;
            // 获取相关运费信息
            var deliverTemplateIDs = productList.Select(x => x.DeliverTemplateID).ToList();
            Result<List<DeliverTemplateBModel>> deliverTempResult = OrderBusiness.GetInstance.GetDeliverTemplate(userAddr, deliverTemplateIDs);
            if (deliverTempResult.Code != CodeEnum.Success)
            {
                result.Code = deliverTempResult.Code;
                result.Message = deliverTempResult.Message;
                return result;
            }
            List<DeliverTemplateBModel> deliverModelList = deliverTempResult.Data;

            //商品规格
            var specList = ProductBusiness.GetInstance.GetListByPVIds(propertyValueIds, productIds);
            var specDict = specList.ToDictionary(x => string.Format("{0}_{1}", x.ProductID, x.PropertyValueIds));
            var productSpecIds = specDict.Select(x => x.Value.ID).ToList();
            //商品规格对应的售价
            List<ProductSpecExpenses> specExpensesList = null;
            List<ProductSpecExpenses> specExpensesListOnPcl = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                specExpensesList = work.ProductSpecExpensesRep.GetListByIdsAndExpensesType(mallId, productSpecIds).ToList();
                specExpensesListOnPcl = work.ProductSpecExpensesRep.GetListWhenPCL(productSpecIds).ToList();
            }

            //清关信息验证
            Result customClearResult = OrderBusiness.GetInstance.CustomClearCheck(productList, uid, request.IdentityName, request.IdentityNo);
            if (customClearResult.Code != CodeEnum.Success)
            {
                result.Code = customClearResult.Code;
                result.Message = customClearResult.Message;
                return result;
            }

            //起售 限购验证
            List<QtyLimitBModel> qtyLimitList = (from p in productList
                                                 join r in request.ProductModelList
                                                 on p.ID equals r.ProductID
                                                 select new QtyLimitBModel
                                                 {
                                                     ProductID = p.ID,
                                                     HasQtyLimit = p.HasQtyLimit,
                                                     PeriodLimitType = p.PeriodLimitType,
                                                     QtyLimit = p.QtyLimit,
                                                     QtyLimitType = p.QtyLimitType,
                                                     Quantity = r.Quantity
                                                 }).ToList();
            Result checkResult = OrderBusiness.GetInstance.CheckLimit(mallId, uid, request.ProductModelList.Select(x => new Tuple<long, int>(x.ProductID, x.Quantity)).ToList(), qtyLimitList);
            if (checkResult.Code != CodeEnum.Success)
            {
                result.Code = checkResult.Code;
                result.Message = checkResult.Message;
                return result;
            }

            #region 并发锁
            bool locked = OrderRep_Redis.LockeTake(uid, "OS");
            if (!locked)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "订单正在处理中，请勿重复操作";
                return result;
            }
            #endregion 
            //订单交易 酉无忌 不走商场配置 一定是合单支付
            OrderTrade orderTradeModel = OrderBusiness.GetInstance.GetOrderTrade(mallId, uid, nowTime, true);


            //订单列表
            /*
             *orderGroupByKeyFormat的格式化规范为：ShopID_渠道_物流枚举_发货方式_活动类型
             *1：假设是快递则最后的发货方式为具体物流枚举
             *2：假设是自提则中间的物流枚举为空字符串
             *3：商户自建商品的渠道为0 
             */
            var orderGroupByKeyFormat = "{0}_{1}_{2}_{3}_{4}";
            Dictionary<string, Order> orderDictForShopAndTransportFormType = new Dictionary<string, Order>();
            //订单详情列表
            List<OrderDetail> orderDetailList = new List<OrderDetail>();

            var shopIds = productList.Select(x => x.ShopID).ToList();

            //获取商品对应的所有商户
            var shopList = ShopBusiness.GetInstance.GetListByIds(shopIds, mallId);

            //会员验证
            var mallCardResult = OrderBusiness.GetInstance.GetCardNo(uid, mallId);
            string cardNo = mallCardResult.Data?.CardNo ?? "";
            var _requestModel = ModelConverter.ConvertObject<COrderSubmitRequest, OrderSubmitSModel>(request);
            _requestModel.MallID = mallId;
            _requestModel.UserID = uid;
            //库存校验
            Result checkStore = await CheckStore(specList, _requestModel, specExpensesList, request, shoppingCarts, productList, staffCustomModels);
            if (checkStore.Code != CodeEnum.Success)
            {
                //解除并发锁
                OrderRep_Redis.LockRelease(uid, "OS");
                result.Code = checkStore.Code;
                result.Message = checkStore.Message;
                return result;
            }

            //需要更新本地库存的商品ProductSpec列表<购买数量，ProductSpec>
            List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList_Mall = new List<Tuple<int, ProductSpecBModel>>();
            //需要更新本地保存的第三方库存的商品ProductSpec列表<购买数量，ProductSpec>
            //List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList_Third = new List<Tuple<int, ProductSpecBModel>>();


            /*
             * 物流费用计算聚合
             * 因为同一个商户下，不同商品在配置了同一个运费模板时，需要聚合在一起计算运费
             * 所以此处 聚合规格调整为：按照 商户加运费模板加运输方式 进行聚合
             * key：shopID_deliverTemplateID_DeliverType
             * 更新：因为引入JD等第三方商品后，需要按渠道来拆单，所以变更key
             * key: shopID_ChannelID_deliverTemplateID_DeliverType
             * value：运费实体集合
             */
            string deliverTypeDictKeyFormat = "{0}_{1}_{2}_{3}";
            Dictionary<string, OrderConfirmDeliverBModel> deliverTypeDict = new Dictionary<string, OrderConfirmDeliverBModel>();

            //订单关联的商品
            Dictionary<Order, //订单             
                List<long>    //商品ID
                > orderWithItemDict = new Dictionary<Order, List<long>>();

            //当前提交订单时需要的支付方式
            HavePay havePay = new HavePay();

            var shopBaseConfigs = shopBaseConfigRep.GetList(o => o.MallID == mallId && shopIds.Contains(o.ShopID));
            string userName = string.IsNullOrWhiteSpace(user.NickName) ? "" : RepositoryConfig.GetEnCodeParam(user.NickName);
            var requestModel = ConvertToRequestModel(request, uid, mallId, userName, user.Mobile, completePay_Url, pay_ExpireMintues);
            var cOrderProductSModelDict = new Dictionary<COrderProductSModel, OrderDetail>();
            request.ProductModelList = ProductMerge(request.ProductModelList);
            foreach (var productModel in request.ProductModelList)
            {
                var productSpec = specDict.GetValue(string.Format("{0}_{1}", productModel.ProductID, productModel.PropertyValueIds));
                //选购商品信息数据检查
                var product = productList.FirstOrDefault(i => i.ID == productModel.ProductID);
                Result productResult = OrderBusiness.GetInstance.ProductCheck(product, nowTime);
                if (productResult.Code != CodeEnum.Success)
                {
                    result.Code = productResult.Code;
                    result.Message = productResult.Message;
                    return result;
                }
                // 选购商品Spec数据检查
                OrderProductSModel _productModel = ModelConverter.ConvertObject<COrderProductSModel, OrderProductSModel>(productModel);
                _productModel.DeliverType = DeliverType.Logistics;
                Result productSpecResult = OrderBusiness.GetInstance.ProductSpecCheck(product, productSpec, _productModel);
                if (productSpecResult.Code != CodeEnum.Success)
                {
                    result.Code = productSpecResult.Code;
                    result.Message = productSpecResult.Message;
                    return result;
                }

                //获取对应商户
                var shop = shopList.FirstOrDefault(x => x.ID == product.ShopID);
                //获取选购商品售价
                var productSpecExpenses = specExpensesList.Where(x => x.ProductSpecID == productSpec.ID).FirstOrDefault();
                var productSpecExpensesPCL = specExpensesListOnPcl.Where(x => x.ProductSpecID == productSpec.ID).FirstOrDefault();
                Result<DeliverTemplateBModel, DeliverTemplateDetail> deliverResult = new Result<DeliverTemplateBModel, DeliverTemplateDetail>();
                if (existsLogistics)
                {
                    // 获取选择的物流模板
                    deliverResult = OrderBusiness.GetInstance.GetDeliverTemplate(product, deliverModelList, existsLogistics, _productModel);
                    if (deliverResult.Code != CodeEnum.Success)
                    {
                        result.Code = deliverResult.Code;
                        result.Message = deliverResult.Message;
                        return result;
                    }
                }
                DeliverTemplateBModel deliverTemplateModel = deliverResult.Data;
                DeliverTemplateDetail deliverInfoModel = deliverResult.Data2;
                CustomActivity activity = customActivities.FirstOrDefault(x => x.ProductID == product.ID);
                if (activity == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = $"商品定制活动不存在:{product.Name}";
                    return result;
                }
                //生成订单实体
                Order order = GetOrderEntity(activity, product, _productModel, orderGroupByKeyFormat, orderDictForShopAndTransportFormType, userAddr, shop, requestModel, nowTime, cardNo);
                if (isRemit)
                {
                    order.PayType = PayType.OfflineRemit;
                }
                #region 扣库存分类
                order.InventoryThirdType = InventoryThirdType.Mall;
                specToUpdateQuaList_Mall.Add(new Tuple<int, ProductSpecBModel>(productModel.Quantity, productSpec));
                #endregion
                #region 获取订单详情实体
                var orderDetailResult = await GetOrderDetailEntity(product, productSpec, order, productSpecExpenses, _productModel, orderDetailList, cardNo, shop.ShopCode, requestModel, nowTime, null, null, request.SelfBuy);
                if (orderDetailResult.Code != CodeEnum.Success)
                {
                    result.Code = orderDetailResult.Code;
                    result.Message = orderDetailResult.Message;
                    return result;
                }
                OrderDetail orderDetail = orderDetailResult.Data;

                #endregion
                if (!orderWithItemDict.ContainsKey(order))
                {
                    orderWithItemDict[order] = new List<long>();
                }
                orderWithItemDict[order].Add(product.ID);
                //运费处理
                decimal? costprice = productSpecExpensesPCL != null ? productSpecExpensesPCL.CostPrice : productSpecExpenses.CostPrice;
                if (existsLogistics)
                {
                    OrderBusiness.GetInstance.GetDeliverInfo(deliverTypeDict, deliverTypeDictKeyFormat, product, productSpecExpenses.SumPrice, costprice, _productModel, deliverTemplateModel, deliverInfoModel, productSpec);
                }

                // Order实体赋值
                OrderBusiness.GetInstance.OrderInit(order, orderDetail, shopBaseConfigs);
                cOrderProductSModelDict.Add(productModel, orderDetail);
            }

            if (existsLogistics)
            {
                //计算物流价格
                var deliverTypeDictRes = DeliverTemplateBusiness.GetInstance.CalculateFreight(deliverTypeDict, userAddr);
                if (deliverTypeDictRes.Code != CodeEnum.Success)
                {
                    result.Code = deliverTypeDictRes.Code;
                    result.Message = deliverTypeDictRes.Message;
                    return result;
                }
            }

            // 券核销 并计算优惠详细信息
            var list = new PromotionDetailList();
            Result<Tuple<List<OrderPromotionDetail>, Dictionary<long, decimal>, Dictionary<string, decimal>>> promotionList = OrderBusiness.GetInstance.GetPromotions(requestModel, orderTradeModel, orderDictForShopAndTransportFormType, null, null, mallconfig, orderDetailList, out list, true);
            if (promotionList.Code != CodeEnum.Success)
            {
                OrderRep_Redis.LockRelease(requestModel.UserID, "OS");
                result.Code = promotionList.Code;
                result.Message = promotionList.Message;
                return result;
            }


            //重新计算订单主表的总金额
            OrderBusiness.GetInstance.GetOrderTotal(orderDictForShopAndTransportFormType, orderDetailList, promotionList.Data.Item1);


            #region 汇总订单金额
            //这里会计算运费 以及totalprice3得价格
            var sumResult = OrderBusiness.GetInstance.PriceSum(orderDictForShopAndTransportFormType, deliverTypeDict, orderWithItemDict, orderTradeModel);
            if (sumResult.Code != CodeEnum.Success)
            {
                OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                result.Code = sumResult.Code;
                result.Message = sumResult.Message;
                return result;
            }
            #endregion

            // 获取服务费
            var feeResult = GetServiceFee(mallId, request, orderTradeModel, orderDictForShopAndTransportFormType, orderDetailList, depositConfig);
            if (feeResult.Code != CodeEnum.Success)
            {
                OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                result.Code = feeResult.Code;
                result.Message = feeResult.Message;
                return result;
            }

            //计算用户使用得积分(寄存服务费也可以抵扣) 按照实际扣减为主
            CalculateOrderBonus(request.UseBonus, orderDictForShopAndTransportFormType, orderDetailList, mallconfig, orderTradeModel, promotionList.Data.Item1);

            //获取支付方式
            GetPayMethod(orderTradeModel, orderDictForShopAndTransportFormType, havePay, isRemit);

            //有积分抵扣时 先判断用户积分是否充足
            var checkPointResult = OrderBusiness.GetInstance.CheckPoint(havePay, mallCardResult, request.PromotionData, orderTradeModel, uid, mallId, request.UseBonus,isCustom:true);
            if (checkPointResult.Code != CodeEnum.Success)
            {
                result.Code = checkPointResult.Code;
                result.Message = checkPointResult.Message;
                return result;
            }

            // 保存订单交易数据
            using (UnitOfWork work = new UnitOfWork())
            {
                if (isRemit)
                {
                    orderTradeModel.PayType = PayType.OfflineRemit;
                }
                orderTradeModel = work.OrderTradeRep.Insert(orderTradeModel);
                work.Save();

                if (orderTradeModel == null || orderTradeModel.ID == 0)
                {
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                    result.Code = CodeEnum.Error;
                    result.Message = "提交订单失败";
                    return result;
                }


                //扣库存
                Result<List<DeductModel>> inventoryRes = await InventoryReduct(requestModel, productList, specToUpdateQuaList_Mall
                    , orderTradeModel, orderDetailList, request, shoppingCarts);
                if (inventoryRes.Code != CodeEnum.Success)
                {
                    InventoryFail(orderTradeModel);
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                    result.Code = inventoryRes.Code;
                    result.Message = inventoryRes.Message;
                    return result;
                }

                //获取分销佣金比例 ，暂不考虑比例大于30%的情况(由于退款的情况，下单是可能小于30%，最终分账时大于30%)
                Result<ProductBkgRateModel> shareRateRes = await GetShareRate(request, requestModel.MallID, requestModel.UserID, orderDetailList, orderTradeModel, promotionList.Data.Item1, shoppingCarts, inventoryRes.Data);
                if (shareRateRes.Code != CodeEnum.Success)
                {
                    //还库存 任务还库存
                    CreateReturnStockTask(orderTradeModel, inventoryRes.Data, request.DistributOrderNo);
                    InventoryFail(orderTradeModel);
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                    result.Code = CodeEnum.Error;
                    result.Message = "提交订单失败";
                    return result;
                }

                //订单金额需要重新计算
                var res = await CalculateOrderAmount(mallId, uid, orderDictForShopAndTransportFormType, orderWithItemDict, orderDetailList, orderTradeModel, inventoryRes.Data, request.SelfBuy, request.DistributOrderNo, work);
                if (res.Code != CodeEnum.Success)
                {
                    //还库存 任务还库存
                    CreateReturnStockTask(orderTradeModel, inventoryRes.Data, request.DistributOrderNo);
                    InventoryFail(orderTradeModel);
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                    result.Code = res.Code;
                    result.Message = "扣库存失败";
                    return result;
                }

                //扣库存成功
                InventorySuccess(orderTradeModel, orderDictForShopAndTransportFormType, orderDetailList, orderWithItemDict,mallconfig);

                //保存优惠详情
                SaveOrderPromotion(promotionList.Data.Item1, orderDetailList, null, mallconfig);
                //记录用户购买商品数量
                GetProductRecordBusiness.GetInstance.QtyLimitUpdateCount(requestModel.MallID, requestModel.UserID, qtyLimitList);
                // 保存订单商品快照
                OrderBusiness.GetInstance.SaveOrderSnpshoot(orderTradeModel.OrderTradeNo, productList, customActivities, customConfigs, depositConfig);

                ProductBkgRateModel BkgRateModel = res.Data2;
                if (!request.SelfBuy && string.IsNullOrWhiteSpace(request.DistributOrderNo))
                {
                    BkgRateModel = shareRateRes.Data;
                }
                // 创建支付单
                bool isDeposit = request.ProductModelList.Any(x => x.DeliverType == Enum.Custom.CDeliverTypeEnum.Deposit);
                Result<DrpOrderCreateTask> cashPayResult = CreatePayOrder(res.Data, BkgRateModel, orderTradeModel, orderDetailList, requestModel, havePay, nowTime, orderWithItemDict, mallconfig, promotionList.Data.Item2, inventoryRes.Data, request.SelfBuy, request.DistributOrderNo, isDeposit, isRemit);
                if (cashPayResult.Code != CodeEnum.Success)
                {
                    //还库存 任务还库存
                    CreateReturnStockTask(orderTradeModel, inventoryRes.Data, request.DistributOrderNo);
                    InventoryFail(orderTradeModel);
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                    result.Code = cashPayResult.Code;
                    result.Message = cashPayResult.Message;
                    return result;
                }
                havePay.HaveCash = orderTradeModel.TotalAmount > 0;

                string errMessage = string.Empty;
                //如果商品是混合支付（xx元+xx积分），则必须要先创建支付单成功，若不是混合支付，则按正常流程走
                if (cashPayResult.Code == CodeEnum.Success)
                {
                    errMessage = OrderBusiness.GetInstance.MemberPointPay(cardNo, orderTradeModel, orderDetailList, orderDictForShopAndTransportFormType, requestModel, havePay, nowTime, true);
                }

                //不需要支付
                if (!havePay.HavePoint && !havePay.HaveCash)
                {
                    OrderBusiness.GetInstance.OrderNoPay(orderTradeModel, requestModel.MallID, nowTime, orderDetailList, orderDictForShopAndTransportFormType, cardNo, shopBaseConfigs,new List<OrderProductSModel>());
                }

                //订单相关流程已经处理完成，更新所有订单的处理状态
                var orderCompleteResult = OrderBusiness.GetInstance.OrderComplete(requestModel.UserID, requestModel.UserName, errMessage, orderTradeModel, orderDetailList, orderDictForShopAndTransportFormType);
                if (orderCompleteResult.Code != CodeEnum.Success)
                {
                    //还库存 任务还库存
                    CreateReturnStockTask(orderTradeModel, inventoryRes.Data, request.DistributOrderNo);
                    InventoryFail(orderTradeModel);
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                    result.Code = orderCompleteResult.Code;
                    result.Message = orderCompleteResult.Message;
                    return result;
                }

                //发票
                var invoice = OrderBusiness.GetInstance.SaveOrderExpand(orderTradeModel, requestModel, orderDictForShopAndTransportFormType.Values.ToList(), mallconfig,new List<ProductExpand>(), shopBaseConfigs, orderDetailList);

                //添加定制单信息 标记是否是自用提货
                CreateCustomOrder(havePay.HaveCash, user, orderDictForShopAndTransportFormType.Values.ToList(), orderDetailList, customActivities, customConfigs, depositConfig, request, cOrderProductSModelDict, cashPayResult.Data, cardLevel, cardTitle, invoice.ID > 0 ? invoice.InvoiceType : 0);

                //清理购物车
                ClearShopCart(mallId, uid, request.ShoppingCartIds);

                //无金额直接交易成功
                if (!havePay.HaveCash)
                {
                    // 添加支付成功事件
                    orderEventTaskRep.AddTask(orderTradeModel.MallID, orderTradeModel.ID, OrderEventType.Paid);

                    //无现金支付 更新优惠明细的 OrderTime值
                    orderPromotionDetailRep.UpdateOrderPromotion(orderDetailList.Select(x => x.OrderID).ToList());


                }
                orderTradeExpandRep.Insert(new OrderTradeExpand(orderTradeModel.MallID, orderTradeModel.ID, mallconfig.ProductMoney, mallconfig.ProductBonus));

                //三五好友酒局相关
                if (request.WineID > 0) {
                    tastingActivityRep.ConfirmOrder(request.WineID);
                }
                //解除并发锁
                OrderRep_Redis.LockRelease(requestModel.UserID, "OS");

                //添加order未支付 15分钟后自动取消任务 （需要金额支付的情况）
                if (havePay.HaveCash)
                {
                    pay_ExpireMintues = isRemit ? ((int)(PayConfigBusiness.GetInstance.GetPayConfig(mallId)?.ValidTime ?? 48) * 60) : pay_ExpireMintues;
                    OrderBusiness.GetInstance.AddUnPayOrderCancelTask(orderDictForShopAndTransportFormType.Values.ToList(), pay_ExpireMintues);
                }
                result.Data = orderTradeModel;

                //订单生成任务，保存订单优惠类型
                OrderBusiness.GetInstance.SaveOrderCreateTask(orderTradeModel.MallID, orderTradeModel.ID);
                //添加订单来源任务
                customOrderSourceTaskRep.Insert(new CustomOrderSourceTask(orderTradeModel.MallID, orderTradeModel.ID,uid));
                //添加订阅消息授权记录
                msgAuthApplyRecordRep.InsertRecord(orderTradeModel.MallID, orderTradeModel.UID, orderTradeModel.ID, SubscribeMsgNodeType.Custom_Pay, requestModel.MsgAuthApplyId);
                return result;
            }
        }

        /// <summary>
        /// 商品合并
        /// </summary>
        /// <param name="productModelList"></param>
        /// <returns></returns>
        private List<COrderProductSModel> ProductMerge(List<COrderProductSModel> productModelList)
        {
            var dict = new Dictionary<string, COrderProductSModel>();
            foreach (var item in productModelList)
            {
                string key = $"{item.ProductID}_{item.PropertyValueIds}_{item.WineLabelId}_{item.WineLabelBackId}_{item.WineWishId}_{item.WishTitle}_{item.WTFont}_{item.WishContent}_{item.WCFont}_{item.WCFontSize}_{item.TitleConfigID}_{item.TitleTemplateID}";
                if (dict.ContainsKey(key))
                {
                    dict[key].Quantity += item.Quantity;
                    continue;
                }
                dict.Add(key, new COrderProductSModel
                {
                    Quantity = item.Quantity,
                    ProductID = item.ProductID,
                    ContentImg = item.ContentImg,
                    DeliverType = item.DeliverType,
                    ProductName = item.ProductName,
                    Property1ValueID = item.Property1ValueID,
                    Property2ValueID = item.Property2ValueID,
                    PropertyValueIds = item.PropertyValueIds,
                    TitleConfigID = item.TitleConfigID,
                    TitleImg = item.TitleImg,
                    TitleTemplateID = item.TitleTemplateID,
                    TransportFormType = item.TransportFormType,
                    WCFont = item.WCFont,
                    WCFontSize = item.WCFontSize,
                    WineLabelBackId = item.WineLabelBackId,
                    WineLabelId = item.WineLabelId,
                    WineWishId = item.WineWishId,
                    WishContent = item.WishContent,
                    WishTitle = item.WishTitle,
                    WTFont = item.WTFont,
                    WCTextAlign = item.WCTextAlign,
                    WCVerticalAlign = item.WCVerticalAlign
                });
            }

            return dict.Select(x => x.Value).ToList();
        }


        /// <summary>
        /// 保存优惠明细
        /// </summary>
        /// <param name="orderPromotionDetails"></param>
        /// <param name="orderDetails"></param>
        public void SaveOrderPromotion(List<OrderPromotionDetail> orderPromotionDetails, List<OrderDetail> orderDetails,
            List<GroupPriceSModel> gPriceModels, ShoppingMall.Entity.MallConfig mallConfig)
        {
            if (orderPromotionDetails == null || orderPromotionDetails.Count == 0)
            {
                return;
            }
            orderPromotionDetails.ForEach(o =>
            {
                var info = orderDetails.FirstOrDefault(x => x.OrderDetailNbr == o.OrderDetailNbr);

                o.ProductMoney = mallConfig.ProductMoney;
                o.ProductBonus = mallConfig.ProductBonus;
                o.OrderID = info.OrderID;
                o.OrderDetailId = info.ID;
                o.OrderNo = info.OrderNo;
            });
            orderPromotionDetailRep.InsertBatch(orderPromotionDetails);
        }



        /// <summary>
        /// 获取订单实体
        /// </summary>
        /// <param name="product">数据库中的商品实体</param>
        /// <param name="productModel">前端传入的商品实体</param>
        /// <param name="orderGroupByKeyFormat">订单分组的key规范</param>
        /// <param name="orderDictForShopAndTransportFormType">按照配送分组的订单字典</param>
        /// <param name="userAddr">用户收货地址</param>
        /// <param name="shop">商户实体</param>
        /// <param name="requestModel">前端请求入参实体</param>
        /// <param name="nowTime">当前时间</param>
        /// <returns></returns>
        public Order GetOrderEntity(CustomActivity activity, Product product, OrderProductSModel productModel, string orderGroupByKeyFormat
            , Dictionary<string, Order> orderDictForShopAndTransportFormType, UserAddress userAddr, Shop shop, OrderSubmitSModel requestModel
            , DateTime nowTime, string cardNo)
        {
            Order order = null;

            var orderGroupByKey = "";

            #region 配送信息
            //物流
            if (productModel.DeliverType == DeliverType.Logistics)
            {
                orderGroupByKey = string.Format(orderGroupByKeyFormat, product.ShopID, product.ChannelID, productModel.TransportFormType, DeliverType.Logistics, activity.ActType);
            }
            //电子券
            else if (productModel.DeliverType == DeliverType.Coupon)
            {
                orderGroupByKey = string.Format(orderGroupByKeyFormat, product.ShopID, "", "", DeliverType.Coupon, activity.ActType);
            }
            //自提
            else
            {
                orderGroupByKey = string.Format(orderGroupByKeyFormat, product.ShopID, product.ChannelID, "", DeliverType.StorePickup, activity.ActType);
            }
            #endregion

            if (orderDictForShopAndTransportFormType.ContainsKey(orderGroupByKey))
            {
                order = orderDictForShopAndTransportFormType[orderGroupByKey];
                return order;
            }

            order = new Order();
            order.CreateTime = nowTime;
            order.Mobile = requestModel.Mobile;
            order.CardNo = cardNo;
            order.OrderType = GetOrderType(activity.ActType);

            #region 收货地址
            if (userAddr != null)
            {
                //配送地址
                order.SendAddress = shop.Address;

                order.Province = userAddr.Province;
                order.ProvinceID = userAddr.ProvinceID;
                order.City = userAddr.City;
                order.CityID = userAddr.CityID;
                order.District = userAddr.District;
                order.DistrictID = userAddr.DistrictID;
                order.Town = userAddr.Town;
                order.TownID = userAddr.TownID;
                order.ReceiveAddress = userAddr.Address;
                order.Receiver = userAddr.UserName;
                order.ReceiverPhone = userAddr.Mobile;
                order.ZipCode = userAddr.ZipCode;
            }
            else
            { //若没有收货地址，则将当前用户的姓名和手机号当作收货人信息保存
                order.Receiver = requestModel.UserName;
                order.ReceiverPhone = requestModel.Mobile;
            }
            #endregion

            order.OrderStatus = OrderStatus.Unpay;
            order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnCreated;//第三方订单状态
            order.OrderPayStatus = OrderPayStatus.Unpay;
            order.LogisticsStatus = LogisticsStatus.UnSend;
            order.ProductSource3TP = product.ProductSource3TP;//订单的商品来源(订单已经按商品渠道拆分过，所以同一个订单下的商品来源应该是一致的)
            order.IsComment = false;

            order.UID = requestModel.UserID;
            order.UserName = requestModel.UserName;
            order.MallID = requestModel.MallID;
            order.ShopID = product.ShopID;
            order.ShopCode = shop.ShopCode;
            order.ChannelID = product.ChannelID;
            if (productModel.TransportFormType != null)
            {
                order.TransportFormType = (TransportFormType)productModel.TransportFormType;
            }
            order.DeliverType = productModel.DeliverType;

            order.OrderPoints = 0;
            order.OrderPointsDeductionPrice = 0;
            order.TotalPrice = 0;
            order.TotalPoints = 0;
            order.PostFee = 0;
            order.BackTotalPrice = 0;

            order.InvoiceIssuedType = InvoiceIssuedType.Ordinary;
            order.Status = Status.Normal;
            order.DataSource = requestModel.DataSource;

            //客户备注
            order.ClientRemark = productModel.ClientRemark;
            //真实姓名和身份证号
            order.IdentityName = requestModel.IdentityName;
            order.IdentityNo = requestModel.IdentityNo;

            //用户预约配送时间
            order.SBDTimeStart = productModel.SBDTimeStart;
            order.SBDTimeEnd = productModel.SBDTimeEnd;

            //订单
            order.OrderProcessState = (OrderProcessState)(OrderProcessState.Processing | OrderProcessState.UnSucces);
            //在此时还没有调用第三方接口·
            order.OrderThirdPartyProcess = OrderThirdPartyProcess.NoCall;

            order.OrderNo = AutoIncrementedBusiness.GetInstance.GetOrderNo(requestModel.MallID);


            orderDictForShopAndTransportFormType.Add(orderGroupByKey, order);

            return order;
        }

        private OrderType GetOrderType(ActTypeEnum actType)
        {
            switch (actType)
            {
                case ActTypeEnum.Normal:
                    return OrderType.Custom;
                case ActTypeEnum.Creation:
                    return OrderType.CustomCreation;
                case ActTypeEnum.TasteWine:
                    return OrderType.CustomTasteWine;
                case ActTypeEnum.TastWineBoxDeposit:
                    return OrderType.CustomTastWineBoxDeposit;
                case ActTypeEnum.TastWineBox:
                    return OrderType.CustomTastWineBox;
                default:
                    return 0;
            }
        }

        /// <summary>
        /// 计算订单积分
        /// </summary>
        /// <param name="useBonus"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailList"></param>
        private decimal CalculateOrderBonus(decimal useBonus, Dictionary<string, Order> orderDictForShopAndTransportFormType, List<OrderDetail> orderDetailList, ShoppingMall.Entity.MallConfig mallconfig, OrderTrade orderTradeModel, List<OrderPromotionDetail> orderPromotionDetails)
        {
            if (useBonus <= 0)
            {
                return 0;
            }
            int index = 1;
            decimal tempBonus = useBonus;
            var totalPrice = orderDictForShopAndTransportFormType.Sum(x => x.Value.TotalPrice);
            if (totalPrice <= 0)
            {
                return 0;
            }

            if (orderPromotionDetails == null) { orderPromotionDetails = new List<OrderPromotionDetail>(); }
            var orders = orderDictForShopAndTransportFormType.Where(x => x.Value.TotalPrice > 0).Select(x => x.Value).ToList();
            var totalBonus = Math.Ceiling(mallconfig.ProductBonus * orders.Sum(x => x.TotalPrice));
            if (useBonus > totalBonus)
            {
                useBonus = totalBonus;
            }

            decimal discountAmount = Math.Floor(useBonus * 100 / mallconfig.ProductBonus) / 100;
            bool isAll = false;
            if (discountAmount > totalPrice)
            {
                discountAmount = totalPrice;
                isAll = true;
            }
            orderTradeModel.TotalAmount -= discountAmount;
            orderTradeModel.TotalPoints += useBonus;
            decimal tempAmount = discountAmount;
            foreach (var item in orders)
            {
                if (tempBonus == 0 && tempAmount == 0)
                {
                    break;
                }

                decimal producBonus = 0; //商品部分积分
                decimal productBonusPrice = 0; //商品部分扣减金额
                decimal serviceBonus = 0; //服务费部分积分
                decimal serviceBonusPrice = 0; //服务 费部分扣减金额
                if (index == orderDictForShopAndTransportFormType.Count)
                {
                    item.TotalPoints = tempBonus;
                    item.TotalPoints2 = tempBonus;
                    item.TotalPoints3 = tempBonus;


                    producBonus = tempBonus;
                    decimal deductMoney = tempAmount;
                    if (deductMoney > item.TotalPrice)
                    {
                        deductMoney = item.TotalPrice;
                    }
                    item.TotalPrice -= deductMoney;
                    productBonusPrice = deductMoney;
                    item.TotalPrice2 -= deductMoney;
                    item.TotalPrice3 -= deductMoney;
                    //商品部分金额
                    decimal productAmount = item.TotalPrice + deductMoney - item.ServiceFee;
                    if (deductMoney > productAmount)
                    {
                        deductMoney -= productAmount;
                        productBonusPrice = productAmount;
                        producBonus = Math.Ceiling(productAmount * mallconfig.ProductBonus);

                        tempBonus -= producBonus;
                        serviceBonus = tempBonus;
                        if (deductMoney > 0 || tempBonus > 0)
                        {
                            item.ServiceBonus += tempBonus;
                            item.ServiceFee -= deductMoney;
                            serviceBonusPrice = deductMoney;
                        }
                    }
                    tempBonus = 0;
                    tempAmount = 0;
                }
                else
                {
                    decimal bonus = Math.Ceiling((item.TotalPrice * useBonus) / totalPrice);
                    item.TotalPoints = bonus;
                    item.TotalPoints2 = bonus;
                    item.TotalPoints3 = bonus;
                    producBonus = bonus;
                    decimal deductMoney = Math.Ceiling(bonus * 100 / mallconfig.ProductBonus) / 100M;

                    if (deductMoney > item.TotalPrice)
                    {
                        deductMoney = item.TotalPrice;
                    }
                    productBonusPrice = deductMoney;
                    item.TotalPrice -= deductMoney;
                    item.TotalPrice2 -= deductMoney;
                    item.TotalPrice3 -= deductMoney;


                    tempBonus -= bonus;
                    decimal productAmount = item.TotalPrice + deductMoney - item.ServiceFee;
                    if (deductMoney > productAmount)
                    {
                        deductMoney -= productAmount;
                        tempAmount -= productAmount;
                        productBonusPrice = productAmount;
                        producBonus = Math.Ceiling(productAmount * mallconfig.ProductBonus);
                        bonus -= producBonus;

                        if (deductMoney > 0 || bonus > 0)
                        {
                            item.ServiceBonus += bonus;
                            serviceBonus = bonus;
                            item.ServiceFee -= deductMoney;
                            serviceBonusPrice = deductMoney;
                        }
                    }
                    tempAmount -= deductMoney;
                }
                CalculateOrderDetailBonus(item, orderDetailList.Where(x => x.OrderNo == item.OrderNo && x.SubTotalPrice > 0).ToList(), mallconfig, productBonusPrice, producBonus, serviceBonusPrice, serviceBonus, orderPromotionDetails);

                index++;
            }
            return useBonus;
        }

        /// <summary>
        /// 计算订单明细积分
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        private void CalculateOrderDetailBonus(Order order, List<OrderDetail> orderDetails, ShoppingMall.Entity.MallConfig mallconfig, decimal productBonusPrice, decimal producBonus, decimal serviceBonusPrice, decimal serviceBonus
            , List<OrderPromotionDetail> orderPromotionDetails)
        {
            int index = 1;
            var totalPrice = orderDetails.Sum(x => x.SubTotalPrice - x.ServiceFee);
            var totalFee = orderDetails.Sum(x => x.ServiceFee);
            decimal tempBonus = producBonus;
            decimal tempAmount = productBonusPrice;
            decimal tempServiceBonus = serviceBonus;
            decimal tempServiceAmount = serviceBonusPrice;
            foreach (var item in orderDetails)
            {
                if (item.SubTotalPrice <= 0)
                {
                    continue;
                }
                if (tempBonus == 0 && tempServiceBonus == 0 && tempAmount == 0 && tempServiceAmount == 0)
                {
                    break;
                }
                var orderProductAmount = item.SubTotalPrice - item.ServiceFee;
                var orderServiceAmount = item.ServiceFee;
                decimal _bonus = 0;
                decimal _bonusAmount = 0;
                decimal _serviceBonus = 0;
                decimal _serviceBonusAmount = 0;
                if (index == orderDetails.Count)
                {
                    decimal deductMoney = tempAmount;
                    if (orderProductAmount < deductMoney)
                    {
                        deductMoney = orderProductAmount;
                    }
                    item.SubTotalPrice -= deductMoney;
                    item.SubTotalPrice2 = (double)(Convert.ToDecimal(item.SubTotalPrice2) - deductMoney);
                    item.SubTotalPoints += tempBonus;
                    item.SubTotalPoints2 = Convert.ToDouble(Convert.ToDecimal(item.SubTotalPoints2) + tempBonus);
                    _bonusAmount = deductMoney;
                    _bonus = tempBonus;

                    if ((tempServiceBonus > 0 || tempServiceAmount > 0) && totalFee > 0)
                    {
                        _serviceBonusAmount = tempServiceAmount;
                        if (tempServiceAmount > item.ServiceFee)
                        {
                            _serviceBonusAmount = item.ServiceFee;
                        }
                        _serviceBonus = tempServiceBonus;
                        item.ServiceBonus += _serviceBonus;
                        item.ServiceFee -= _serviceBonusAmount;

                        item.SubTotalPrice -= _serviceBonusAmount;
                        item.SubTotalPrice2 = (double)(Convert.ToDecimal(item.SubTotalPrice2) - _serviceBonusAmount);
                        item.SubTotalPoints += _serviceBonus;
                        item.SubTotalPoints2 = Convert.ToDouble(Convert.ToDecimal(item.SubTotalPoints2) + _serviceBonus);

                    }
                    tempBonus = 0;
                    tempAmount = 0;
                    tempServiceBonus = 0;
                    tempServiceAmount = 0;
                }
                else
                {
                    decimal bonus = totalPrice == 0 ? 0 : Math.Ceiling((orderProductAmount * producBonus) / totalPrice);
                    item.SubTotalPoints += bonus;
                    item.SubTotalPoints2 = Convert.ToDouble(Convert.ToDecimal(item.SubTotalPoints2) + bonus);
                    decimal deductMoney = totalPrice == 0 ? 0 : Math.Ceiling((orderProductAmount * productBonusPrice) / totalPrice);
                    if (deductMoney > orderProductAmount)
                    {
                        deductMoney = orderProductAmount;
                    }
                    _bonus = bonus;
                    _bonusAmount = deductMoney;
                    item.SubTotalPrice -= deductMoney;
                    item.SubTotalPrice2 = (double)(Convert.ToDecimal(item.SubTotalPrice2) - deductMoney);

                    tempAmount -= deductMoney;
                    tempBonus -= bonus;
                    if ((tempServiceBonus > 0 || tempServiceAmount > 0) && totalFee > 0)
                    {
                        _serviceBonusAmount = totalFee == 0 ? 0 : Math.Floor(serviceBonusPrice * item.ServiceFee * 100 / totalFee) / 100M;
                        _serviceBonus = totalFee == 0 ? 0 : Math.Ceiling(serviceBonus * item.ServiceFee / totalFee);
                        if (tempServiceBonus < _serviceBonus)
                        {
                            _serviceBonus = tempServiceBonus;
                        }
                        item.ServiceBonus += _serviceBonus;
                        item.ServiceFee -= _serviceBonusAmount;
                        item.SubTotalPoints += _serviceBonus;
                        item.SubTotalPoints2 = Convert.ToDouble(Convert.ToDecimal(item.SubTotalPoints2) + _serviceBonus);

                        item.SubTotalPrice -= _serviceBonusAmount;
                        item.SubTotalPrice2 = (double)(Convert.ToDecimal(item.SubTotalPrice2) - _serviceBonusAmount);
                        tempServiceBonus -= _serviceBonus;
                        tempServiceAmount -= _serviceBonusAmount;
                    }

                }
                index++;
                SaveOrderDetailPromotion(item, orderPromotionDetails, _bonus, _bonusAmount, _serviceBonus, _serviceBonusAmount, mallconfig);
            }

        }

        /// <summary>
        /// 保存优惠明细
        /// </summary>
        /// <param name="item"></param>
        /// <param name="orderPromotionDetails"></param>
        /// <param name="orderBonus"></param>
        /// <param name="orderBonusPrice"></param>
        /// <param name="mallconfig"></param>
        private void SaveOrderDetailPromotion(OrderDetail item, List<OrderPromotionDetail> orderPromotionDetails, decimal productBonus, decimal productBonusPrice, decimal serviceBonus, decimal serviceBonusAmount, ShoppingMall.Entity.MallConfig mallconfig)
        {
            var info = orderPromotionDetails.FirstOrDefault(x => x.OrderID == item.OrderID && x.OrderDetailId == item.ID && x.OrderDetailNbr == item.OrderDetailNbr);
            if (info != null)
            {
                if (info.PromotionItems == null) { info.PromotionItems = new List<PromotionItem>(); }
                if (productBonusPrice > 0 || productBonus > 0)
                {
                    info.PromotionItems.Add(new PromotionItem
                    {

                        PromotionPrice = productBonusPrice,
                        PromotionPoints = -productBonus,
                        SubPromotionPrice = productBonusPrice,
                        SubPromotionPoints = -productBonus,
                        Type = PromotionType.ProductBonus,
                    });
                }
                if (serviceBonusAmount > 0 || serviceBonus > 0)
                {
                    info.PromotionItems.Add(new PromotionItem
                    {

                        PromotionPrice = serviceBonusAmount,
                        PromotionPoints = -serviceBonus,
                        SubPromotionPrice = serviceBonusAmount,
                        SubPromotionPoints = -serviceBonus,
                        Type = PromotionType.ServiceBonus,
                    });
                }
                info.ProductBonus = mallconfig.ProductBonus;
                info.ProductMoney = mallconfig.ProductMoney;
                return;
            }
            info = new OrderPromotionDetail();
            info.CreateTime = DateTime.Now;
            info.UpdateTime = DateTime.Now;
            info.Updator = item.Updator;
            info.UpdatorID = item.UpdatorID;
            info.OrderID = item.OrderID;
            info.OrderDetailId = item.ID;
            info.OrderDetailNbr = item.OrderDetailNbr;
            info.MallID = item.MallID;
            info.ShopID = item.ShopID;
            info.PropertyValueIds = item.PropertyValueIds;
            info.OrderNo = item.OrderNo;
            info.Type = OrderPromotionDetailType.Order;
            if (productBonusPrice > 0 || productBonus > 0)
            {
                info.PromotionItems.Add(new PromotionItem
                {

                    PromotionPrice = productBonusPrice,
                    PromotionPoints = -productBonus,
                    SubPromotionPrice = productBonusPrice,
                    SubPromotionPoints = -productBonus,
                    Type = PromotionType.ProductBonus,
                });
            }

            if (serviceBonusAmount > 0 || serviceBonus > 0)
            {
                info.PromotionItems.Add(new PromotionItem
                {

                    PromotionPrice = serviceBonusAmount,
                    PromotionPoints = -serviceBonus,
                    SubPromotionPrice = serviceBonusAmount,
                    SubPromotionPoints = -serviceBonus,
                    Type = PromotionType.ServiceBonus,
                });
            }

            info.ProductBonus = mallconfig.ProductBonus;
            info.ProductMoney = mallconfig.ProductMoney;
            orderPromotionDetails.Add(info);
        }

        /// <summary>
        /// 获取平台佣金比例信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="list"></param>
        /// <param name="shoppingCarts"></param>
        /// <returns></returns>
        private async Task<Result<ProductBkgRateModel>> GetShareRate(COrderSubmitRequest request, long mallID, long userID, List<OrderDetail> orderDetailList
            , OrderTrade orderTradeModel, List<OrderPromotionDetail> list
            , List<DShoppingCart> shoppingCarts, List<DeductModel> deductModels)
        {
            var result = new Result<ProductBkgRateModel>();
            result.Data = new ProductBkgRateModel();
            if (request.SelfBuy || !string.IsNullOrWhiteSpace(request.DistributOrderNo)) { return result; }
            var req = new DistributeRateRequest(userID, mallID, list.Count > 0, orderTradeModel.ID, request.DistributCode);
            req.Products = GetInventoryProductModel(request, shoppingCarts, orderDetailList);
            var res = await DistributeRateService.GetInstance.Execute(req, mallID, orderTradeModel.ID.ToString());
            if (res.BizCode != 1)
            {
                //超时重试一次
                res = await DistributeRateService.GetInstance.Execute(req, mallID, orderTradeModel.ID.ToString());
            }
            if (res.BizCode != 1)
            {
                result.Data = new ProductBkgRateModel();
                //result.Code = CodeEnum.Error;
                //result.Message = "创建交易失败，请稍后重试";
                return result;
            }
            result.Data = new ProductBkgRateModel();
            result.Data.SharerID = res.Data.SharerID;
            result.Data.SharerType = res.Data.SharerType;
            result.Data.PlateformRateModel.BkgeRate = res.Data.PlatformInfo?.BkgeRate ?? 0;
            result.Data.PlateformRateModel.PkgSvcRate = res.Data.PlatformInfo?.PkgSvcRate ?? 0;
            result.Data.PlateformRateModel.ReBkgeRate = res.Data.PlatformInfo?.ReBkgeRate ?? 0;
            result.Data.PlateformRateModel.ShopID = res.Data.PlatformInfo?.ShopID ?? 0;
            if (result.Data.PlateformRateModel.ShopID == 0)
            {
                result.Data.PlateformRateModel.ShopID = orderDetailList.FirstOrDefault().ShopID;
            }
            result.Data.PlateformRateModel.UserID = res.Data.PlatformInfo?.UserID ?? 0;
            //是否复购
            using (UnitOfWork work = new UnitOfWork())
            {
                result.Data.PlateformRateModel.IsReOrder = work.OrderRep.Count(x => x.MallID == mallID && x.UID == userID && x.OrderPayStatus == Enum.OrderPayStatus.Payed) > 0;
            }
            foreach (var item in res.Data.Products)
            {
                var deductModel = deductModels.FirstOrDefault(x => x.RefSkuID == item.RefSkuID && x.SkuID == item.SkuID) ?? new DeductModel();
                SkuBkgRateModel model = new SkuBkgRateModel();
                model.ProductID = item.ProductID;
                model.RefSkuID = item.RefSkuID;
                model.SkuID = item.SkuID;
                model.ShopID = deductModel.ShopID;
                model.AgentID = deductModel.AgentID;
                model.BkgeRate = item.DistributorInfo?.BkgeRate ?? 0;
                model.UserID = item.DistributorInfo?.UserID ?? 0;
                model.PayID = item.DistributorInfo?.PayID ?? 0;
                model.SuperiorBkgeRate = item.SuperiorInfo?.BkgeRate ?? 0;
                model.SuperiorUserID = item.SuperiorInfo?.UserID ?? 0;
                model.SuperiorPayID = item.SuperiorInfo?.PayID ?? 0;
                model.SharerID = res.Data.SharerID;
                model.SharerType = res.Data.SharerType;
                result.Data.SkuRateList.Add(model);
            }
            return result;
        }

        /// <summary>
        /// 创建支付单
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="requestModel"></param>
        /// <param name="havePay"></param>
        /// <param name="nowTime"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="mallconfig"></param>
        /// <param name="item2"></param>
        /// <param name="isOpenRebate"></param>
        /// <param name="selfBuy"></param>
        /// <returns></returns>
        private Result<DrpOrderCreateTask> CreatePayOrder(Dictionary<long, List<string>> orderDict, ProductBkgRateModel bkgRateModel, OrderTrade orderTradeModel, List<OrderDetail> orderDetailList, OrderSubmitSModel requestModel, HavePay havePay, DateTime nowTime
            , Dictionary<Order, List<long>> orderWithItemDict, ShoppingMall.Entity.MallConfig mallconfig
            , Dictionary<long, decimal> promotionList, List<DeductModel> deductModels, bool selfBuy, string distributOrderNo, bool isDeposit, bool isRemit)
        {
            //经销商自用提货
            if (selfBuy)
            {
                return SelfBuyPay(orderTradeModel, orderWithItemDict, requestModel, orderDetailList, nowTime, deductModels, bkgRateModel, isRemit);
            }
            //员工代下单
            if (!string.IsNullOrWhiteSpace(distributOrderNo))
            {
                return StaffBuyPay(orderTradeModel, orderDetailList, deductModels, bkgRateModel, distributOrderNo);
            }
            return DrpPay(bkgRateModel, orderTradeModel, deductModels, orderDetailList, requestModel, nowTime, isDeposit, havePay, orderWithItemDict, isRemit);
        }

        /// <summary>
        /// 员工代下单
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="requestModel"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="nowTime"></param>
        /// <param name="deductModels"></param>
        /// <param name="bkgRateModel"></param>
        /// <returns></returns>
        private Result<DrpOrderCreateTask> StaffBuyPay(OrderTrade orderTradeModel, List<OrderDetail> orderDetailList, List<DeductModel> deductModels, ProductBkgRateModel bkgRateModel, string distributOrderNo)
        {

            //员工代下单 当前一定是0元支付
            var result = new Result<DrpOrderCreateTask>();

            //保存相关信息 合单支付信息
            DrpSubAccount drpSubAccount = new DrpSubAccount(orderTradeModel.MallID, orderTradeModel.ID, orderTradeModel.UID, bkgRateModel.PlateformRateModel.ShopID, "", false);
            orderTradeModel.PayType = PayType.NoSelect;
            drpSubAccount.DistributOrderNo = distributOrderNo;
            drpSubAccountRep.Insert(drpSubAccount);
            //添加 生成分销单任务
            result.Data = DrpOrderCreateTask(orderTradeModel, orderDetailList, deductModels, bkgRateModel, false, DrpUserType.Staff);
            result.Data.DistributOrderNo = distributOrderNo;

            return result;
        }

        /// <summary>
        /// 分销创建支付单
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="deductModels"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private Result<DrpOrderCreateTask> DrpPay(ProductBkgRateModel bkgRateModel, OrderTrade orderTradeModel, List<DeductModel> deductModels, List<OrderDetail> orderDetailList, OrderSubmitSModel requestModel, DateTime nowTime, bool isDeposit, HavePay havePay, Dictionary<Order, List<long>> orderWithItemDict, bool isRemit)
        {
            var result = new Result<DrpOrderCreateTask>();
            string completePay_Url = requestModel.CompletePay_Url.Replace("{MallID}", requestModel.MallID.ToString());
            completePay_Url = completePay_Url.Replace("{TradeNo}", orderTradeModel.OrderTradeNo);
            var payOrderRequest = new CombineOrderRequest()
            {
                OrderNo = orderTradeModel.OrderTradeNo,
                Amount = orderTradeModel.TotalAmount,
                MallId = requestModel.MallID,
                OrderDes = "积分商城",
                UserId = requestModel.UserID,
                ExpireMintues = requestModel.Pay_ExpireMintues,
                PayTarget = 8,
                ReturnUrl = completePay_Url,
                CreateTime = nowTime,
                OrderType = "积分商城订单"
            };
            //无金额支付 不能线下打款 
            if (isRemit && orderTradeModel.TotalAmount == 0)
            {
                orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processed);
                result.Code = CodeEnum.Error;
                result.Message = "当前订单无金额支付，不支持线下打款";
                return result;
            }


            payOrderRequest.CombineOrderNo = orderTradeModel.OrderTradeNo;
            //拼接订单描述
            payOrderRequest.ExtendStr = GetExtendStr(orderDetailList);

            payOrderRequest.PaymentOrderList = new List<SubPaymentOrder>();
            List<DrpOrderCreateTaskItem> items = GetShopAmount(deductModels, orderDetailList, bkgRateModel, isDeposit);
            var bkgRate = items.Sum(t => t.ReBkgeRate + t.SuperiorBkgeRate + t.BkgeRate + t.PkgBkgeRate + t.PkgSvcRate);
            var dirtAmonut = items.Sum(t => t.Amount);

            List<DrpSubAccount> drpSubAccounts = new List<DrpSubAccount>();
            List<Tuple<long, string>> tradeRebateNoTup = new List<Tuple<long, string>>();
            var list = items.Select(x => new DrpOrderCreateTaskItem { ShopID = x.ShopID, Amount = x.Amount, Quantity = x.Quantity, RefShopID = x.RefShopID }).ToList();
            if (items.Sum(x => x.ServiceFee) > 0)
            {
                list.Add(new DrpOrderCreateTaskItem
                {
                    Amount = items.Sum(x => x.ServiceFee),
                    ShopID = bkgRateModel.PlateformRateModel.ShopID,
                    RefShopID = items.FirstOrDefault().RefShopID,
                    Quantity = items.Sum(x => x.Quantity)
                });
            }
            var gpList = list.GroupBy(x => x.ShopID).ToList();
            foreach (var gp in gpList)
            {
                if (gp.Sum(x => x.Amount) == 0) { continue; }
                string tradeRebateNo = AutoIncrementedBusiness.GetInstance.GetTradeRebateNo(requestModel.MallID, gp.Key);

                payOrderRequest.PaymentOrderList.Add(new SubPaymentOrder
                {
                    OrderNo = tradeRebateNo,
                    Amount = gp.Sum(x => x.Amount),
                    OrderDes = "电商订单",
                    MchId = 0,
                    ShopId = gp.Key,//商户ID
                    SharingDataExtend = new SharingDataExtend()
                    {
                        NeedShare = true,
                        NeedFreeze = true,
                        SharingData = new List<SharingData>()
                    }
                });
                //保存相关信息 合单支付信息
                DrpSubAccount drpSubAccount = new DrpSubAccount(orderTradeModel.MallID, orderTradeModel.ID, orderTradeModel.UID, gp.Key, tradeRebateNo);
                drpSubAccount.TotalPrice = gp.Sum(x => x.Amount);
                drpSubAccount.Quantity = gp.Sum(x => x.Quantity);
                drpSubAccounts.Add(drpSubAccount);
                tradeRebateNoTup.Add(new Tuple<long, string>(gp.FirstOrDefault().RefShopID, tradeRebateNo));
            }
            payOrderRequest.Amount = payOrderRequest.TotalAmount = payOrderRequest.PaymentOrderList.Sum(x => x.Amount);
            if (payOrderRequest.Amount == 0) { havePay.HaveCash = false; }
            if (havePay.HaveCash && !isRemit)
            {
                var payOrderResponse = Mc.PayCenter.Client.PayService.Instance.CreatePayOrder(payOrderRequest);
                if (payOrderResponse.Code != (int)CodeEnum.Success)
                {
                    //将订单交易表的状态调整为：处理完成且失败的订单
                    orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processed);
                    result.Code = (CodeEnum)payOrderResponse.Code;
                    result.Message = payOrderResponse.Message;
                    return result;
                }
                orderTradeModel.PayOrderID = payOrderResponse.Data.PayOrderId;
                drpSubAccounts.ForEach(x => x.PayOrderId = payOrderResponse.Data.PayOrderId);
            }
            if (isRemit)
            {
                orderTradeModel.PayType = PayType.OfflineRemit;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                List<Tuple<long, string>> orderTupList = new List<Tuple<long, string>>();
                foreach (var item in orderWithItemDict)
                {
                    var tradeRebate = tradeRebateNoTup.Where(x => x.Item1 == item.Key.ShopID).FirstOrDefault();

                    if (tradeRebate != null)
                    {
                        orderTupList.Add(new Tuple<long, string>(item.Key.ID, tradeRebate.Item2));
                    }

                }
                work.OrderRep.UpdateOrderTradeRebateRef(orderTupList);
            }
            if (drpSubAccounts.Count > 0)
            {
                drpSubAccountRep.InsertBatch(drpSubAccounts);
            }

            //添加分销订单生成任务
            var task = new DrpOrderCreateTask(orderTradeModel.MallID, orderTradeModel.ID, orderTradeModel.UID, false);
            task.Items = items;

            result.Data = task;
            return result;
        }


        /// <summary>
        /// 获取支付 收款账号信息
        /// </summary>
        /// <param name="deductModels"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="bkgRateModel"></param>
        /// <returns></returns>
        private List<DrpOrderCreateTaskItem> GetShopAmount(List<DeductModel> deductModels, List<OrderDetail> orderDetailList, ProductBkgRateModel bkgRateModel, bool isDeposit)
        {
            var data = new List<DrpOrderCreateTaskItem>();

            var deductsList = JsonConvert.DeserializeObject<List<DeductModel>>(JsonConvert.SerializeObject(deductModels));

            //先排序 好计算支付的价格 经销商的价格先计算
            var tempDeducts = deductsList.Where(x => x.StockItemID > 0).OrderByDescending(x => x.SkuID).ToList();
            tempDeducts.AddRange(deductsList.Where(x => x.StockItemID == 0).OrderByDescending(x => x.SkuID).ToList());
            foreach (var orderDetail in orderDetailList)
            {
                decimal tempAmount = 0;
                decimal tempBonus = 0;
                decimal tempServiceFee = 0;
                decimal tempServiceBonus = 0;
                int quantity = orderDetail.Quantity;
                var tempItem = new List<DrpOrderCreateTaskItem>();
                var _tempDeducts = tempDeducts.Where(x => x.RefSkuID == orderDetail.PropertyValueIds).ToList();
                foreach (var m in _tempDeducts)
                {
                    if (m.Quantity == 0) { continue; }
                    if (quantity == 0) { break; }
                    var bModel = bkgRateModel.SkuRateList.FirstOrDefault(x => x.RefSkuID == m.RefSkuID && x.SkuID == m.SkuID) ?? new SkuBkgRateModel();
                    int _quantity = m.Quantity;
                    if (m.Quantity > quantity)
                    {
                        _quantity = quantity;
                    }
                    quantity -= _quantity;
                    m.Quantity -= _quantity;
                    decimal amount = Math.Floor(((orderDetail.SubTotalPrice - orderDetail.ServiceFee) * 100 * _quantity) / orderDetail.Quantity) / 100;
                    decimal bonus = Math.Floor((orderDetail.SubTotalPoints * 100 * _quantity) / orderDetail.Quantity) / 100;

                    decimal sFee = Math.Floor((orderDetail.ServiceFee * 100 * _quantity) / orderDetail.Quantity) / 100;
                    decimal sBonus = Math.Floor((orderDetail.ServiceBonus * 100 * _quantity) / orderDetail.Quantity) / 100;
                    if (quantity == 0)
                    {
                        amount = orderDetail.SubTotalPrice - orderDetail.ServiceFee - tempAmount;
                        bonus = orderDetail.ServiceBonus - tempBonus;

                        sFee = orderDetail.ServiceFee - tempServiceFee;
                        sBonus = orderDetail.ServiceBonus - tempServiceBonus;
                    }
                    if (amount < 0) { amount = 0; }
                    tempAmount += amount;
                    tempBonus += bonus;

                    var item = new DrpOrderCreateTaskItem();
                    item.SkuID = m.SkuID;
                    item.RefShopID = orderDetail.ShopID;
                    item.RefSkuID = m.RefSkuID;
                    item.OrderID = orderDetail.OrderID;
                    item.OrderDetailID = orderDetail.ID;
                    item.StockItemID = m.StockItemID;
                    item.Quantity = _quantity;
                    item.Price = m.Price;
                    item.Amount = amount;
                    item.Bonus = bonus;

                    item.AgentID = bModel.AgentID;
                    item.ShopID = m.StockItemID == 0 ? m.ShopID : bModel.ShopID;

                    item.OrderNo = orderDetail.OrderNo;
                    item.OrderType = isDeposit ? 2 : 1;

                    item.ShareID = bModel.SharerID;
                    item.SharerType = bModel.SharerType;
                    bkgRateModel.PlateformRateModel = bkgRateModel.PlateformRateModel ?? new PlateformRateModel();
                    //平台
                    item.PkgBkgeRate = bkgRateModel.PlateformRateModel.BkgeRate;
                    item.PkgSvcRate = bkgRateModel.PlateformRateModel.PkgSvcRate;
                    item.ReBkgeRate = bkgRateModel.PlateformRateModel.IsReOrder ? bkgRateModel.PlateformRateModel.ReBkgeRate : 0;
                    item.PlatformShopID = bkgRateModel.PlateformRateModel.ShopID;
                    item.PlatformUserID = bkgRateModel.PlateformRateModel.UserID;

                    //分销员
                    item.BkgeRate = bModel.BkgeRate;
                    item.PayID = bModel.PayID;
                    item.UserID = bModel.UserID;

                    //上级分销
                    item.SuperiorBkgeRate = bModel.SuperiorBkgeRate;
                    item.SuperiorPayID = bModel.SuperiorPayID;
                    item.SuperiorUserID = bModel.SuperiorUserID;

                    //寄存服务费
                    item.ServiceFee = sFee;
                    item.ServiceBonus = sBonus;

                    tempServiceFee += sFee;
                    tempServiceBonus += sBonus;
                    data.Add(item);
                    tempItem.Add(item);
                }



            }


            return data;
        }

        /// <summary>
        /// 经销商自用提货创建支付单
        /// </summary>
        /// <param name="orderTup"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderWithItemDict"></param>
        /// <returns></returns>
        private Result<DrpOrderCreateTask> SelfBuyPay(OrderTrade orderTradeModel, Dictionary<Order, List<long>> orderWithItemDict
            , OrderSubmitSModel requestModel, List<OrderDetail> orderDetailList, DateTime nowTime
            , List<DeductModel> deductModels, ProductBkgRateModel bkgRateModel, bool isRemit)
        {
            var result = new Result<DrpOrderCreateTask>();
            string completePay_Url = requestModel.CompletePay_Url.Replace("{MallID}", requestModel.MallID.ToString());
            completePay_Url = completePay_Url.Replace("{TradeNo}", orderTradeModel.OrderTradeNo);
            //无金额支付 不能线下打款 
            if (isRemit && orderTradeModel.TotalAmount == 0)
            {
                orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processed);
                result.Code = CodeEnum.Error;
                result.Message = "当前订单无金额支付，不支持线下打款";
                return result;
            }
            var bkgRate = (bkgRateModel.PlateformRateModel?.BkgeRate ?? 0) + (bkgRateModel.PlateformRateModel?.PkgSvcRate ?? 0) + bkgRateModel.PlateformRateModel.GetReBkgeRate();

            var payOrderRequest = new CombineOrderRequest()
            {
                OrderNo = orderTradeModel.OrderTradeNo,
                Amount = orderTradeModel.TotalAmount,
                MallId = requestModel.MallID,
                OrderDes = "积分商城",
                UserId = requestModel.UserID,
                ExpireMintues = requestModel.Pay_ExpireMintues,
                PayTarget = 8,
                ReturnUrl = completePay_Url,
                CreateTime = nowTime,
                OrderType = "积分商城订单",
            };

            payOrderRequest.CombineOrderNo = orderTradeModel.OrderTradeNo;
            //拼接订单描述
            payOrderRequest.ExtendStr = GetExtendStr(orderDetailList);

            payOrderRequest.PaymentOrderList = new List<SubPaymentOrder>();
            payOrderRequest.Amount = orderDetailList.Sum(x => x.SubTotalPrice);
            payOrderRequest.TotalAmount = orderDetailList.Sum(x => x.SubTotalPrice);
            //经销商自用提货只需要支付平台抽佣，直接支付给平台账户，订单完成后直接解冻
            string tradeRebateNo = AutoIncrementedBusiness.GetInstance.GetTradeRebateNo(requestModel.MallID, bkgRateModel.PlateformRateModel.ShopID);
            payOrderRequest.PaymentOrderList.Add(new SubPaymentOrder
            {
                OrderNo = tradeRebateNo,
                Amount = orderDetailList.Sum(x => x.SubTotalPrice),
                OrderDes = "电商订单",
                MchId = 0,
                ShopId = bkgRateModel.PlateformRateModel.ShopID,//商户ID
                SharingDataExtend = new SharingDataExtend()
                {
                    NeedShare = true,
                    NeedFreeze = true,
                    SharingData = new List<SharingData>()
                }
            });
            //保存相关信息 合单支付信息
            DrpSubAccount drpSubAccount = new DrpSubAccount(orderTradeModel.MallID, orderTradeModel.ID, orderTradeModel.UID, bkgRateModel.PlateformRateModel.ShopID, tradeRebateNo, true);
            if (payOrderRequest.Amount > 0 && !isRemit)
            {
                var payOrderResponse = Mc.PayCenter.Client.PayService.Instance.CreatePayOrder(payOrderRequest);
                if (payOrderResponse.Code != (int)CodeEnum.Success)
                {
                    //将订单交易表的状态调整为：处理完成且失败的订单
                    orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processed);
                    result.Code = (CodeEnum)payOrderResponse.Code;
                    result.Message = payOrderResponse.Message;
                    return result;
                }
                orderTradeModel.PayOrderID = payOrderResponse.Data.PayOrderId;
                drpSubAccount.PayOrderId = payOrderResponse.Data.PayOrderId;
                drpSubAccount.TotalPrice = payOrderRequest.Amount;
                UpdateOrderRebateNo(orderWithItemDict, tradeRebateNo);
            }
            if (isRemit)
            {
                orderTradeModel.PayType = PayType.OfflineRemit;
            }
            drpSubAccountRep.Insert(drpSubAccount);


            //添加 生成分销单任务
            result.Data = DrpOrderCreateTask(orderTradeModel, orderDetailList, deductModels, bkgRateModel);

            using (UnitOfWork work = new UnitOfWork())
            {
                List<Tuple<long, string>> orderTupList = new List<Tuple<long, string>>();
                foreach (var item in orderWithItemDict)
                {
                    orderTupList.Add(new Tuple<long, string>(item.Key.ID, tradeRebateNo));

                }
                work.OrderRep.UpdateOrderTradeRebateRef(orderTupList);
            }

            return result;
        }

        private void UpdateOrderRebateNo(Dictionary<Order, List<long>> orderWithItemDict, string tradeRebateNo)
        {
            #region 更新订单表Order中的TradeRebateNo
            using (UnitOfWork work = new UnitOfWork())
            {
                List<Tuple<long, string>> orderTupList = new List<Tuple<long, string>>();
                foreach (var item in orderWithItemDict)
                {
                    orderTupList.Add(new Tuple<long, string>(item.Key.ID, tradeRebateNo));
                }
                work.OrderRep.UpdateOrderTradeRebateRef(orderTupList);
            }
            #endregion
        }

        /// <summary>
        /// 获取支付接口参数extendStr
        /// </summary>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private string GetExtendStr(List<OrderDetail> orderDetailList)
        {
            var str = string.Empty;
            StringBuilder sb_ExtendStr = new StringBuilder();
            foreach (var orderDetail in orderDetailList)
            {
                var key = string.Format("{0}[{1}]", orderDetail.ProductName, orderDetail.PropertyValueNames);
                var value = string.Format("数量 x {0}", orderDetail.Quantity);
                sb_ExtendStr.Append(string.Format("\"{0}\":\"{1}\",", key, value));
            }
            str = sb_ExtendStr.ToString();
            if (!string.IsNullOrEmpty(str))
            {
                str = "{" + str.TrimEnd(',') + "}";
            }
            return str;
        }

        /// <summary>
        /// 分销订单生成任务
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="deductModels"></param>
        /// <param name="bkgRateModel"></param>
        private DrpOrderCreateTask DrpOrderCreateTask(OrderTrade orderTradeModel, List<OrderDetail> orderDetailList, List<DeductModel> deductModels
            , ProductBkgRateModel bkgRateModel, bool selfBuy = true, DrpUserType shareType = DrpUserType.Agency)
        {
            var task = new DrpOrderCreateTask(orderTradeModel.MallID, orderTradeModel.ID, orderTradeModel.UID, selfBuy);
            foreach (var orderDetail in orderDetailList)
            {
                var index = 1;
                var tempItem = new List<DrpOrderCreateTaskItem>();
                decimal tempBonus = orderDetail.SubTotalPoints;
                var skuRateList = bkgRateModel.SkuRateList.Where(x => x.RefSkuID == orderDetail.PropertyValueIds).ToList();
                foreach (var m in skuRateList)
                {
                    decimal amount = m.Amount;
                    var item = new DrpOrderCreateTaskItem();
                    item.SkuID = m.SkuID;
                    item.ShopID = m.ShopID;
                    item.RefShopID = orderDetail.ShopID;
                    item.OrderID = orderDetail.OrderID;
                    item.OrderDetailID = orderDetail.ID;
                    item.StockItemID = m.StockItemID;
                    item.Quantity = m.Quantity;
                    item.Price = m.Price;
                    item.Amount = amount;
                    item.OrderNo = orderDetail.OrderNo;
                    item.OrderType = 1;

                    item.PkgBkgeRate = bkgRateModel.PlateformRateModel.BkgeRate;
                    item.PkgSvcRate = bkgRateModel.PlateformRateModel.PkgSvcRate;
                    item.ReBkgeRate = bkgRateModel.PlateformRateModel.IsReOrder ? bkgRateModel.PlateformRateModel.ReBkgeRate : 0;
                    item.PlatformUserID = bkgRateModel.PlateformRateModel.UserID;
                    item.PlatformShopID = bkgRateModel.PlateformRateModel.ShopID;
                    item.ShareID = orderTradeModel.UID;
                    item.SharerType = (int)shareType;

                    item.Bonus = Math.Floor(orderDetail.SubTotalPoints * m.Quantity / orderDetail.Quantity);
                    tempBonus -= item.Bonus;
                    if (index == bkgRateModel.SkuRateList.Count)
                    {
                        item.Bonus = tempBonus;
                        tempBonus = 0;
                    }

                    task.Items.Add(item);
                    tempItem.Add(item);

                }
            }


            return task;
        }

        /// <summary>
        /// 重新计算订单的价格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="deductModelList"></param>
        /// <param name="selfBuy"></param>
        /// <returns></returns>
        private async Task<Result<Dictionary<long, List<string>>, ProductBkgRateModel>> CalculateOrderAmount(long mallID, long uid, Dictionary<string, Order> orderDictForShopAndTransportFormType, Dictionary<Order, List<long>> orderWithItemDict, List<OrderDetail> orderDetailList, OrderTrade orderTradeModel, List<DeductModel> deductModelList, bool selfBuy, string distributOrderNo, UnitOfWork work)
        {

            if (!string.IsNullOrWhiteSpace(distributOrderNo))
            {
                return CalculateStaffOrderAmount(orderDictForShopAndTransportFormType, orderWithItemDict, orderDetailList, orderTradeModel, deductModelList, work);
            }
            var result = new Result<Dictionary<long, List<string>>, ProductBkgRateModel>();
            if (!selfBuy) { return result; }
            //扣完库存需要重新计算 平台费用
            var res = await YODBusiness.GetInstance.GetPlateformRate(mallID, uid);

            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = "获取平台佣金比例失败";
                return result;
            }
            result.Data2 = new ProductBkgRateModel();
            result.Data2.PlateformRateModel = res.Data;
            if (result.Data2.PlateformRateModel == null)
            {
                result.Data2.PlateformRateModel = new PlateformRateModel();
            }
            result.Data2.PlateformRateModel.ShopID = orderDictForShopAndTransportFormType.Values.FirstOrDefault()?.ShopID ?? 0;
            var _deductModelList = ModelConverter.ConvertObject<List<DeductModel>, List<DeductModel>>(deductModelList);
            foreach (var item in orderDetailList)
            {
                var quantity = item.Quantity;
                var deductModels = _deductModelList.Where(x => x.RefSkuID == item.PropertyValueIds).Distinct().ToList();

                foreach (var deduct in deductModels)
                {
                    if (quantity == 0) { break; }
                    if (deduct.Quantity >= quantity)
                    {
                        deduct.Quantity -= quantity;
                        var _bkgeRate = Math.Floor(res.Data.BkgeRate * deduct.Price * quantity) / 100;
                        var _pkgSvcRate = Math.Floor(res.Data.PkgSvcRate * deduct.Price * quantity) / 100;
                        var _reBkgeRate = Math.Floor(res.Data.GetReBkgeRate() * deduct.Price * quantity) / 100;
                        item.SubTotalPrice += _bkgeRate + _pkgSvcRate + _reBkgeRate;
                        result.Data2.SkuRateList.Add(new SkuBkgRateModel
                        {
                            ShopID = deduct.ShopID,
                            AgentID = deduct.AgentID,
                            SkuID = deduct.SkuID,
                            RefSkuID = deduct.RefSkuID,
                            Quantity = quantity,
                            StockItemID = deduct.StockItemID,
                            Price = deduct.Price,
                            Amount = _bkgeRate + _pkgSvcRate + _reBkgeRate
                        });
                        continue;
                    }
                    var bkgeRate = Math.Floor(res.Data.BkgeRate * deduct.Price * deduct.Quantity) / 100;
                    var pkgSvcRate = Math.Floor(res.Data.PkgSvcRate * deduct.Price * deduct.Quantity) / 100;
                    var reBkgeRate = Math.Floor(res.Data.GetReBkgeRate() * deduct.Price * deduct.Quantity) / 100;
                    quantity -= deduct.Quantity;
                    item.SubTotalPrice += bkgeRate + pkgSvcRate + reBkgeRate;
                    result.Data2.SkuRateList.Add(new SkuBkgRateModel
                    {
                        ShopID = deduct.ShopID,
                        AgentID = deduct.AgentID,
                        SkuID = deduct.SkuID,
                        RefSkuID = deduct.RefSkuID,
                        Quantity = deduct.Quantity,
                        StockItemID = deduct.StockItemID,
                        Price = deduct.Price,
                        Amount = bkgeRate + pkgSvcRate + reBkgeRate
                    });
                    deduct.Quantity = 0;
                }
                item.SalePrice = Math.Floor(item.SubTotalPrice * 100 / item.Quantity) / 100;
                item.BackPrice = 0;
                item.SubTotalPrice2 = (double)item.SubTotalPrice;

                if (deductModels.Count == 0) { continue; }
                //先按照平均数来
                //item.OrlSalePrice = Convert.ToDecimal(deductModels.Select(x => new { x.Price }).Distinct().Sum(x => x.Price) / deductModels.Count());

            }
            result.Data = new Dictionary<long, List<string>>();
            foreach (var item in orderDictForShopAndTransportFormType)
            {
                var orderDetails = orderDetailList.Where(x => x.OrderNo == item.Value.OrderNo).ToList();
                item.Value.TotalPrice = orderDetails.Sum(x => x.SubTotalPrice);
                item.Value.TotalPrice2 = orderDetails.Sum(x => x.SubTotalPrice);
                item.Value.TotalPrice3 = orderDetails.Sum(x => x.SubTotalPrice);
                if (!result.Data.ContainsKey(res.Data.ShopID))
                {
                    result.Data.Add(res.Data.ShopID, new List<string> { item.Value.OrderNo });
                }
                else
                {
                    result.Data[res.Data.ShopID].Add(item.Value.OrderNo);
                }
            }

            foreach (var item in orderWithItemDict)
            {
                var orderDetails = orderDetailList.Where(x => x.OrderNo == item.Key.OrderNo).ToList();
                item.Key.TotalPrice = orderDetails.Sum(x => x.SubTotalPrice);
                item.Key.TotalPrice2 = orderDetails.Sum(x => x.SubTotalPrice);
                item.Key.TotalPrice3 = orderDetails.Sum(x => x.SubTotalPrice);
            }
            orderTradeModel.TotalAmount = orderDetailList.Sum(x => x.SubTotalPrice);
            orderTradeModel.OrderPayStatus = orderTradeModel.TotalAmount > 0 ? OrderPayStatus.Unpay : OrderPayStatus.Payed;
            work.OrderTradeRep.Update(orderTradeModel);
            result.Data2.SkuRateList = result.Data2.SkuRateList.Distinct().ToList();
            work.Save();
            return result;
        }

        /// <summary>
        /// 员工订单金额计算
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="deductModelList"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        private Result<Dictionary<long, List<string>>, ProductBkgRateModel> CalculateStaffOrderAmount(Dictionary<string, Order> orderDictForShopAndTransportFormType, Dictionary<Order, List<long>> orderWithItemDict, List<OrderDetail> orderDetailList, OrderTrade orderTradeModel, List<DeductModel> deductModelList, UnitOfWork work)
        {
            var result = new Result<Dictionary<long, List<string>>, ProductBkgRateModel>();
            result.Data2 = new ProductBkgRateModel();
            result.Data2.PlateformRateModel = new PlateformRateModel();
            result.Data2.PlateformRateModel.ShopID = orderDictForShopAndTransportFormType.Values.FirstOrDefault()?.ShopID ?? 0;
            foreach (var item in orderDetailList)
            {
                var deductModel = deductModelList.Where(x => x.RefSkuID == item.PropertyValueIds).FirstOrDefault();
                result.Data2.SkuRateList.Add(new SkuBkgRateModel
                {
                    ShopID = deductModel.ShopID,
                    AgentID = deductModel.AgentID,
                    SkuID = deductModel.SkuID,
                    RefSkuID = deductModel.RefSkuID,
                    Quantity = item.Quantity,
                    StockItemID = deductModel.StockItemID,
                    Price = 0,
                    Amount = 0
                });
                item.SalePrice = deductModel.Price;
                item.BackPrice = 0;
                item.SubTotalPrice = 0;
                item.SubTotalPrice2 = (double)item.SubTotalPrice;

                //先按照平均数来
                //item.OrlSalePrice = deductModel.Price;
            }
            result.Data = new Dictionary<long, List<string>>();
            foreach (var item in orderDictForShopAndTransportFormType)
            {
                var orderDetails = orderDetailList.Where(x => x.OrderNo == item.Value.OrderNo).ToList();
                item.Value.TotalPrice = orderDetails.Sum(x => x.SubTotalPrice);
                item.Value.TotalPrice2 = orderDetails.Sum(x => x.SubTotalPrice);
                item.Value.TotalPrice3 = orderDetails.Sum(x => x.SubTotalPrice);
                if (!result.Data.ContainsKey(result.Data2.PlateformRateModel.ShopID))
                {
                    result.Data.Add(result.Data2.PlateformRateModel.ShopID, new List<string> { item.Value.OrderNo });
                }
                else
                {
                    result.Data[result.Data2.PlateformRateModel.ShopID].Add(item.Value.OrderNo);
                }
            }

            foreach (var item in orderWithItemDict)
            {
                var orderDetails = orderDetailList.Where(x => x.OrderNo == item.Key.OrderNo).ToList();
                item.Key.TotalPrice = orderDetails.Sum(x => x.SubTotalPrice);
                item.Key.TotalPrice2 = orderDetails.Sum(x => x.SubTotalPrice);
                item.Key.TotalPrice3 = orderDetails.Sum(x => x.SubTotalPrice);
            }
            orderTradeModel.TotalAmount = orderDetailList.Sum(x => x.SubTotalPrice);
            orderTradeModel.OrderPayStatus = orderTradeModel.TotalAmount > 0 ? OrderPayStatus.Unpay : OrderPayStatus.Payed;
            work.OrderTradeRep.Update(orderTradeModel);
            result.Data2.SkuRateList = result.Data2.SkuRateList.Distinct().ToList();
            work.Save();
            return result;
        }

        /// <summary>
        /// 获取支付方式
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="havePay"></param>
        private void GetPayMethod(OrderTrade orderTradeModel, Dictionary<string, Order> orderDictForShopAndTransportFormType, HavePay havePay, bool isRemit)
        {
            // 提取支付方式
            if (orderTradeModel.TotalAmount > 0)
            {
                havePay.HaveCash = true;
            }
            if (orderTradeModel.TotalPoints > 0)
            {
                havePay.HavePoint = true;
            }
            // order的支付方式处理
            foreach (var orderValue in orderDictForShopAndTransportFormType.Values)
            {
                orderValue.PayType = isRemit ? PayType.OfflineRemit : PayType.NoSelect;

                orderValue.MemberPay = havePay.HavePoint;
            }

            orderTradeModel.PayType = isRemit ? PayType.OfflineRemit : PayType.NoSelect;
            orderTradeModel.MemberPay = havePay.HavePoint;

            orderTradeModel.Status = Status.Normal;
            orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processing);
        }

        /// <summary>
        /// 扣存储
        /// </summary>
        /// <param name="requestModel"></param>
        /// <param name="productList"></param>
        /// <param name="specToUpdateQuaList_Mall"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="selfBuy"></param>
        /// <returns></returns>
        private async Task<Result<List<DeductModel>>> InventoryReduct(OrderSubmitSModel requestModel, List<Product> productList
            , List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList_Mall, OrderTrade orderTradeModel
            , List<OrderDetail> orderDetailList, COrderSubmitRequest request, List<DShoppingCart> shoppingCarts)
        {
            //经销商自用提货扣减库存
            if (request.SelfBuy)
            {
                return await SelfBuyInventoryReduct(requestModel, orderTradeModel, orderDetailList);
            }
            //员工代下单
            if (!string.IsNullOrWhiteSpace(request.DistributOrderNo))
            {
                return await StaffInventoryReduct(requestModel, orderTradeModel, request);
            }

            return await DrpBuyInventoryReduct(orderTradeModel, request, requestModel, shoppingCarts, orderDetailList, productList, specToUpdateQuaList_Mall);
        }

        /// <summary>
        /// 员工代下单扣库存
        /// </summary>
        /// <param name="requestModel"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Result<List<DeductModel>>> StaffInventoryReduct(OrderSubmitSModel requestModel, OrderTrade orderTradeModel, COrderSubmitRequest request)
        {
            var result = new Result<List<DeductModel>>();
            var data = new List<DeductModel>();
            var res = await StaffSubmitService.GetInstance.Execute(new StaffSubmitRequest { CustomerID = orderTradeModel.UID, CustomNbr = request.DistributOrderNo, ProjectID = orderTradeModel.MallID, TradeID = orderTradeModel.ID, UserCode = request.DistributCode }
            , orderTradeModel.MallID, request.DistributOrderNo);
            if (res.BizCode != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Msg;
                return result;
            }
            result.Data = res.Data.Select(item => new DeductModel
            {
                ProductID = item.ProductID,
                RefSkuID = item.RefSkuID,
                StockItemID = item.StockItemID,
                SkuID = item.SkuID,
                AgentID = item.AgentID,
                ShopID = item.ShopID,
                Price = item.Price,
                Quantity = item.Quantity,
            }).ToList();
            return result;
        }




        /// <summary>
        /// 分销扣库存
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="request"></param>
        /// <param name="requestModel"></param>
        /// <param name="shoppingCarts"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="productList"></param>
        /// <param name="specToUpdateQuaList_Mall"></param>
        /// <returns></returns>
        private async Task<Result<List<DeductModel>>> DrpBuyInventoryReduct(OrderTrade orderTradeModel, COrderSubmitRequest request, OrderSubmitSModel requestModel, List<DShoppingCart> shoppingCarts, List<OrderDetail> orderDetailList, List<Product> productList, List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList_Mall)
        {
            var result = new Result<List<DeductModel>>();
            //不是经销商自用提货 都需要去分销那边扣一下库存
            var req = new InventoryRequest(orderTradeModel.UID, orderTradeModel.ID, orderTradeModel.MallID);
            req.Products = GetInventoryProductModel(request, shoppingCarts, orderDetailList);

            var data = new List<DeductModel>();

            var drpRes = await InventoryDeductService.GetInstance.Execute(req, requestModel.MallID);
            if (drpRes.BizCode == 1)
            {
                foreach (var item in drpRes.Data)
                {
                    long shopID = item.ShopID;
                    if (shopID == 0)
                    {
                        shopID = orderDetailList.FirstOrDefault(x => x.PropertyValueIds == item.RefSkuID)?.ShopID ?? 0;
                    }
                    data.Add(new DeductModel
                    {
                        ProductID = item.ProductID,
                        RefSkuID = item.RefSkuID,
                        StockItemID = item.StockItemID,
                        SkuID = item.SkuID,
                        AgentID = item.AgentID,
                        ShopID = shopID,
                        Quantity = item.Quantity,
                    });
                }
            }
            else
            {
                foreach (var item in req.Products)
                {
                    long shopID = orderDetailList.FirstOrDefault(x => x.PropertyValueIds == item.RefSkuID)?.ShopID ?? 0;
                    data.Add(new DeductModel
                    {
                        ProductID = item.ProductID,
                        RefSkuID = item.RefSkuID,
                        StockItemID = 0,
                        SkuID = 0,
                        Quantity = item.Quantity,
                        ShopID = shopID
                    });
                }
            }

            var mallcooStockList = data.Where(a => a.StockItemID == 0).ToList();
            result.Data = data;
            //猫库库存扣减
            Result res = MallcooDeductInventory(mallcooStockList, requestModel.MallID, productList, specToUpdateQuaList_Mall);

            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                if (drpRes.BizCode == 1)
                {
                    //退还 经销上库存
                    CreateReturnStockTask(orderTradeModel, data.Where(x => x.StockItemID > 0).ToList(), request.DistributOrderNo);
                }
            }
            return result;
        }

        /// <summary>
        /// 添加退库存任务
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="deductModels"></param>
        public void CreateReturnStockTask(OrderTrade orderTradeModel, List<DeductModel> deductModels, string distributOrderNo)
        {
            if (!string.IsNullOrWhiteSpace(distributOrderNo))
            {
                staffSubmitRollbackRep.Insert(new StaffSubmitRollbackTask(orderTradeModel.MallID, distributOrderNo, orderTradeModel.ID, orderTradeModel.UID));
                return;
            }
            if (deductModels.Count == 0) { return; }

            foreach (var item in deductModels)
            {
                var task = new DrpReturnStockTask(orderTradeModel.MallID, orderTradeModel.ID
                    , orderTradeModel.UID, item.StockItemID > 0 ? 2 : 1
                    , item.ProductID, item.SkuID, item.StockItemID, 0, item.RefSkuID, item.Quantity);

                drpReturnStockTaskRep.Insert(task);
            }
        }
        /// <summary>
        /// 获取InventoryProductModel
        /// </summary>
        /// <param name="request"></param>
        /// <param name="shoppingCarts"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private List<InventoryProductModel> GetInventoryProductModel(COrderSubmitRequest request, List<DShoppingCart> shoppingCarts, List<OrderDetail> orderDetailList)
        {
            var data = new List<InventoryProductModel>();
            //立即下单
            if (shoppingCarts == null || shoppingCarts.Count == 0)
            {
                foreach (var orderDetail in orderDetailList)
                {
                    data.Add(new InventoryProductModel
                    {
                        ProductID = orderDetail.ProductID,
                        RefSkuID = orderDetail.PropertyValueIds,
                        UserCode = request.DistributCode,
                        Quantity = orderDetail.Quantity
                    });
                }
            }
            else
            {
                var orderDetailListDict = orderDetailList.GroupBy(x => x.PropertyValueIds).ToDictionary(x => x.Key, x => x.Sum(t => t.Quantity));
                var shoppingCartQuery = (from a in shoppingCarts
                                         group a by a.PropertyValueIds into gp
                                         select new
                                         {
                                             PropertyValueIds = gp.Key,
                                             ProductID = gp.FirstOrDefault().ProductID,
                                             DistributCode = gp.OrderByDescending(x => x.DistributTime).FirstOrDefault().DistributCode,
                                         }).ToList();
                foreach (var item in orderDetailListDict)
                {
                    var shoppingCart = shoppingCartQuery.FirstOrDefault(x => x.PropertyValueIds == item.Key);
                    data.Add(new InventoryProductModel
                    {
                        ProductID = shoppingCart.ProductID,
                        RefSkuID = item.Key,
                        UserCode = shoppingCart.DistributCode,
                        Quantity = item.Value
                    });
                }

            }
            data = (from a in data
                    group a by new { a.UserCode, a.RefSkuID } into gp
                    select new InventoryProductModel
                    {
                        RefSkuID = gp.FirstOrDefault().RefSkuID,
                        UserCode = gp.FirstOrDefault().UserCode,
                        ProductID = gp.FirstOrDefault().ProductID,
                        Quantity = gp.Sum(t => t.Quantity)
                    }).ToList();
            return data;
        }

        /// <summary>
        /// 库存扣减成功
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderWithItemDict"></param>
        private void InventorySuccess(OrderTrade orderTradeModel, Dictionary<string, Order> orderDictForShopAndTransportFormType, List<OrderDetail> orderDetailList, Dictionary<Order, List<long>> orderWithItemDict, MallConfig mallconfig)
        {
            //筛选及保存订单和订单详细的数据
            var orderList = orderDictForShopAndTransportFormType.Values.Where(x => x.InventoryThirdType == InventoryThirdType.Mall).ToList();
            if (orderList.Count <= 0) { return; }

            OrderBusiness.GetInstance.ScreenOrder(orderTradeModel, orderList, orderDetailList, orderWithItemDict, Code.CodeEnum.Success,mallconfig);
        }

        /// <summary>
        /// 库存扣减失败
        /// </summary>
        /// <param name="orderTradeModel"></param>
        private void InventoryFail(OrderTrade orderTradeModel)
        {
            //修改订单交易为未成功
            orderTradeModel.OrderProcessState = OrderProcessState.UnSucces | OrderProcessState.Processed;
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderTradeRep.UpdateOrderStatus(orderTradeModel.ID, orderTradeModel.UpdatorID, orderTradeModel.Updator, orderTradeModel.OrderProcessState, orderTradeModel.PayOrderID);
                work.Save();
            }
        }

        /// <summary>
        /// 猫库库存扣减
        /// </summary>
        /// <param name="mallcooStockList"></param>
        /// <param name="mallID"></param>
        /// <param name="productList"></param>
        /// <returns></returns>
        public Result MallcooDeductInventory(List<DeductModel> mallcooStockList, long mallID, List<Product> productList, List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList_Mall)
        {
            var result = new Result();
            if (mallcooStockList.Count == 0) { return result; }
            var specList = specToUpdateQuaList_Mall.Select(x => x.Item2).ToList();
            var productSpecList = Web.Util.ModelConverter.ConvertObject<List<ProductSpecBModel>, List<ProductSpec>>(specList);
            List<Tuple<int, ProductSpec>> list = new List<Tuple<int, ProductSpec>>();
            var stockGp = (from a in mallcooStockList
                           group a by a.RefSkuID into gp
                           select new
                           {
                               Quantity = gp.Sum(t => t.Quantity),
                               SkuID = gp.Key,
                           }).ToList();
            foreach (var item in mallcooStockList)
            {
                list.Add(new Tuple<int, ProductSpec>(item.Quantity, productSpecList.FirstOrDefault(x => x.PropertyValueIds == item.RefSkuID)));
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var res = work.ProductSpecRep.DeductInventory(list);
                if (res.Count != 0)
                {
                    result.Code = CodeEnum.Error;
                    var str = "";
                    foreach (var item in res)
                    {
                        var spec = productSpecList.FirstOrDefault(o => o.ID == item);
                        var product = productList.FirstOrDefault(o => o.ID == spec.ProductID);
                        str += string.Format("商品{0}({1})库存不足", product.Name, spec.PropertyValueNames);
                    }
                    result.Message = str;
                }
            }

            return result;
        }

        /// <summary>
        /// 经销商自用提货扣减库存
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private async Task<Result<List<DeductModel>>> SelfBuyInventoryReduct(OrderSubmitSModel requestModel, OrderTrade orderTradeModel, List<OrderDetail> orderDetailList)
        {
            var result = new Result<List<DeductModel>>();
            var request = new PickupDeductRequest();
            request.ProjectID = orderTradeModel.MallID;
            request.TradeID = orderTradeModel.ID;
            request.CustomerID = orderTradeModel.UID;
            foreach (var item in orderDetailList)
            {
                request.Products.Add(new PickupDeductProduct
                {
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    RefSkuID = item.PropertyValueIds
                });
            }
            var res = await PickupDeductService.GetInstance.Execute(request, orderTradeModel.MallID, orderTradeModel.ID.ToString());
            if (res.BizCode != 1)
            {
                OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                result.Code = CodeEnum.ProductNoStock;
                result.Message = "扣减库存失败";
            }
            result.Data = new List<DeductModel>();
            foreach (var item in res.Data)
            {
                result.Data.Add(new DeductModel
                {
                    Price = item.Price,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    RefSkuID = item.RefSkuID,
                    SkuID = item.SkuID,
                    StockItemID = item.StockItemID,
                    ShopID = item.ShopID,
                    AgentID = item.AgentID,
                });
            }
            return result;
        }


        /// <summary>
        /// 订单回滚
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="promotionData"></param>
        private void OrderRollBack(long mallID, long userID, string orderTradeNo, string promotionData)
        {
            if (string.IsNullOrEmpty(promotionData))
            {
                return;
            }
            OrderBusiness.GetInstance.OrderRollBack(mallID, userID, orderTradeNo);
        }



        /// <summary>
        /// 库存校验
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="requestModel"></param>
        /// <param name="productList"></param>
        /// <param name="selfBuy"></param>
        /// <returns></returns>
        private async Task<Result> CheckStore(List<ProductSpecBModel> specList, OrderSubmitSModel requestModel, List<ProductSpecExpenses> specExpensesList, COrderSubmitRequest request, List<DShoppingCart> shoppingCarts, List<Product> productList, List<GetStaffCustomDetailModel> staffCustomModels)
        {
            //员工代下单不做库存校验
            if (!string.IsNullOrWhiteSpace(request.DistributOrderNo))
            {
                CheckStaffModel(specList, specExpensesList, staffCustomModels);
                return new Result();
            }
            //分销 经销商自用提货 库存校验
            var result = await CheckAgentStore(requestModel.MallID, requestModel.UserID, specList, specExpensesList, requestModel, request.SelfBuy, request.DistributCode);
            if (result.Code != CodeEnum.Success) { return result; }
            result = await CheckDrpStore(requestModel.MallID, requestModel.UserID, specList, specExpensesList, requestModel, request, shoppingCarts, productList);
            return result;
        }



        /// <summary>
        /// 库存校验 如果经销商库存不够需要校验电商库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="specList"></param>
        /// <param name="specExpensesList"></param>
        /// <param name="requestModel"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Result> CheckDrpStore(long mallID, long userID, List<ProductSpecBModel> specList, List<ProductSpecExpenses> specExpensesList, OrderSubmitSModel requestModel, COrderSubmitRequest request, List<DShoppingCart> shoppingCarts, List<Product> productList)
        {
            Result result = new Result();
            if (request.SelfBuy) { return result; }
            var productQtyDict = request.ProductModelList.GroupBy(x => x.PropertyValueIds).ToDictionary(x => x.Key, x => x.Sum(t => t.Quantity));
            //校验分销库存分销立即下单
            InventoryQueryRequest req = new InventoryQueryRequest(mallID, 0, userID);
            var productID = request.ProductModelList.FirstOrDefault().ProductID;
            var skuID = request.ProductModelList.FirstOrDefault().PropertyValueIds;
            req.Products = YODBusiness.GetInstance.GetInventoryQueryProduct(request.ShoppingCartIds, productID, skuID, request.DistributCode, shoppingCarts);

            var res = await InventoryQueryService.GetInstance.Execute(req, mallID, userID.ToString());
            //若失败 则全部验证猫酷库存
            if (res.BizCode == 1)
            {
                foreach (var item in res.Data)
                {
                    if (productQtyDict.ContainsKey(item.RefSkuID) && productQtyDict[item.RefSkuID] > 0)
                    {
                        productQtyDict[item.RefSkuID] -= item.Quantity;
                        if (productQtyDict[item.RefSkuID] < 0) { productQtyDict[item.RefSkuID] = 0; }
                    }
                }
            }
            //如果经销商库存不够需要校验本地库存
            foreach (var item in productQtyDict)
            {
                if (item.Value == 0) { continue; }
                var spec = specList.FirstOrDefault(x => x.PropertyValueIds == item.Key);
                if (spec.StoreCount >= item.Value) { continue; }
                var product = productList.FirstOrDefault(t => t.ID == spec.ProductID);
                result.Code = CodeEnum.ProductNoStock;
                result.Message = $"商品库存不足:{product.Name}({spec.PropertyValueNames})";
                return result;
            }
            return result;
        }


        /// <summary>
        /// 分销 经销商自用提货 库存校验
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="requestModel"></param>
        /// <param name="selfBuy"></param>
        /// <returns></returns>
        private async Task<Result> CheckAgentStore(long mid, long uid, List<ProductSpecBModel> specList, List<ProductSpecExpenses> specExpensesList, OrderSubmitSModel requestModel, bool selfBuy, string distributCode)
        {

            Result result = new Result();
            if (!selfBuy) { return result; }
            ResponseModel<int, decimal> res = await YODBusiness.GetInstance.GetAgentStock(mid, uid, requestModel, distributCode);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
                return result;
            }
            foreach (var item in requestModel.ProductModelList)
            {
                if (item.Quantity > res.Data)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "库存不足";
                    return result;
                }
            }
            foreach (var item in specList)
            {
                item.StoreCount = res.Data;
            }
            foreach (var item in specExpensesList)
            {
                //item.Price = res.Data2;
                item.Points = 0;
                item.SumPrice = res.Data2;
                item.CostPrice = res.Data2;
            }
            return result;
        }

        /// <summary>
        /// 获取订单明细
        /// </summary>
        /// <param name="product"></param>
        /// <param name="productSpec"></param>
        /// <param name="order"></param>
        /// <param name="productSpecExpenses"></param>
        /// <param name="productModel"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="cardNo"></param>
        /// <param name="shopCode"></param>
        /// <param name="requestModel"></param>
        /// <param name="nowTime"></param>
        /// <param name="seckillPrices"></param>
        /// <param name="gPriceModel"></param>
        /// <returns></returns>
        public async Task<Result<OrderDetail>> GetOrderDetailEntity(Product product, ProductSpecBModel productSpec, Order order, ProductSpecExpenses productSpecExpenses
        , OrderProductSModel productModel, List<OrderDetail> orderDetailList, string cardNo, string shopCode, OrderSubmitSModel requestModel, DateTime nowTime, List<SeckillPricesSModel> seckillPrices
        , GroupPriceSModel gPriceModel, bool selfBuy)
        {
            Result<OrderDetail> result = new Result<OrderDetail>();
            OrderDetail orderDetail = new OrderDetail();

            decimal orlSalePrice = 0;
            decimal orlSalePoint = 0;
            var seckillPriceModel = seckillPrices?.FirstOrDefault(t => t.PropertyValueIds == productSpec.PropertyValueIds);

            // 拼团处理
            if (gPriceModel != null)
            {
                orlSalePrice = productSpecExpenses.SumPrice;//拼团的原支付金额取sku的销售价
                orlSalePoint = 0;//拼团的原支付积分设置为0
                productSpecExpenses.Price = gPriceModel.Price;//拼团的实际需支付金额取活动中配置的金额
                productSpecExpenses.Points = gPriceModel.Points;//拼团的实际需支付积分取活动中配置的积分
            }
            // 秒杀处理
            else if (seckillPriceModel != null && seckillPriceModel.SeckillPrice < productSpecExpenses.SumPrice)
            {
                // 秒杀的原销售价
                orlSalePrice = productSpecExpenses.SumPrice;

                // 秒杀价
                productSpecExpenses.Price = seckillPriceModel.SKPrice;

                // 秒杀的原积分
                orlSalePoint = 0;

                // 秒杀积分
                productSpecExpenses.Points = seckillPriceModel.SKPoints;
            }
            //订单详情
            else
            {
                if (seckillPriceModel != null)
                {
                    seckillPrices.Remove(seckillPriceModel);
                }

                #region 获取商品折扣后的价格
                ProductPriceDiscountRateBModel ppdrBModel = new ProductPriceDiscountRateBModel()
                {
                    ShopID = product.ShopID,
                    IsOpenCLDiscount = product.IsOpenCLDiscount,
                    ProductSpecPrice = productSpecExpenses.Price,
                    ProductSpecBonus = productSpecExpenses.Points,
                };
                orlSalePrice = productSpecExpenses.Price;
                orlSalePoint = productSpecExpenses.Points;

                //经销商自用提货 不享受会员折扣
                if (!selfBuy)
                {
                    ///有优惠券的情况不需要计算 会员等级折扣
                    OrderBusiness.GetInstance.ProductPriceRate(product.MallID, requestModel.UserID, ppdrBModel);

                    if (ppdrBModel.CardLevelDRConfig != null)
                    {
                        orderDetail.DiscountRate = ppdrBModel.CardLevelDRConfig.DiscountRate;
                    }
                    orderDetail.DiscountPrice = ppdrBModel.DiscountPrice;
                    orderDetail.DiscountPoints = ppdrBModel.DiscountBonus;
                }

                #endregion
            }

            //订单详情
            result.Data = orderDetail;
            orderDetail.CreateTime = nowTime;
            orderDetail.PropertyIds = productSpec.PropertyIds;
            orderDetail.PropertyNames = productSpec.PropertyNames;
            orderDetail.PropertyValueIds = productSpec.PropertyValueIds;
            orderDetail.PropertyValueNames = productSpec.PropertyValueNames;
            orderDetail.UID = requestModel.UserID;
            orderDetail.UserName = requestModel.UserName;
            orderDetail.ProductID = product.ID;
            orderDetail.ProductName = product.Name;
            orderDetail.ProductSpecCode = productSpec.Code;
            orderDetail.OrlSalePrice = orlSalePrice;
            orderDetail.OrlSalePoint = orlSalePoint;
            //商品备用字段
            orderDetail.ProductRemark1 = product.Remark1;
            orderDetail.ProductRemark2 = product.Remark2;

            orderDetail.OrderNo = order.OrderNo;
            orderDetail.VipCode = cardNo;
            orderDetail.MallID = requestModel.MallID;
            orderDetail.ShopID = product.ShopID;
            orderDetail.ShopCode = shopCode;

            //商品编码
            orderDetail.ProductCode = product.Code;


            orderDetail.MarketPrice = productSpecExpenses.MarketPrice;
            orderDetail.Price = productSpecExpenses.SumPrice;

            orderDetail.Quantity = productModel.Quantity;
            orderDetail.BackQuantity = 0;

            orderDetail.ExpensesType = product.ExpensesType;

            orderDetail.OrderDetailNbr = Guid.NewGuid().ToString("n");

            if (!selfBuy)
            {
                //积分 或 积分+现金 支付
                if (orderDetail.ExpensesType == ExpensesType.Points || orderDetail.ExpensesType == ExpensesType.CashAndPoints)
                {
                    orderDetail.Points = productSpecExpenses.Points;
                    orderDetail.SubTotalPoints = orderDetail.Points * productModel.Quantity;
                    orderDetail.BackPoints = 0;
                    orderDetail.SubTotalPoints2 = (double)orderDetail.SubTotalPoints - orderDetail.BackPoints;
                }
                //现金 或 积分+现金 支付
                if (orderDetail.ExpensesType == ExpensesType.Cash || orderDetail.ExpensesType == ExpensesType.CashAndPoints)
                {
                    orderDetail.SalePrice = productSpecExpenses.Price;
                    orderDetail.SubTotalPrice = orderDetail.SalePrice * orderDetail.Quantity;
                    orderDetail.BackPrice = 0;
                    orderDetail.SubTotalPrice2 = (double)orderDetail.SubTotalPrice - orderDetail.BackPrice;
                }

                //商品积分 和 商品价格 至少得有一个大于0
                if (orderDetail.SubTotalPoints2 <= 0 && orderDetail.SubTotalPrice2 <= 0)
                {
                    result.Code = CodeEnum.ItemPriceIsWrong;
                    result.Message = "商品售价异常";
                    return result;
                }
            }



            //订单详情保存成本价
            orderDetail.CostPrice = productSpecExpenses.CostPrice;


            orderDetail.Status = Status.Normal;
            orderDetail.OrderDetailStatus = OrderDetailStatus.Normal;
            orderDetail.OrderMode = OrderMode.Order;
            //商品类别
            orderDetail.ProductPrepaidType = product.ProductPrepaidType;
            orderDetail.OrderProcessState = (OrderProcessState)(OrderProcessState.Processing | OrderProcessState.UnSucces);

            //备用字段
            orderDetail.DistributionID = productModel.BackupField1;
            orderDetail.DistributionRoomID = productModel.BackupField2;

            //分销字段
            orderDetail.DistributionNo = productModel.DistributerNo;
            orderDetail.DAID = productModel.DAID;


            orderDetailList.Add(orderDetail);

            return result;
        }

        /// <summary>
        /// 保存定制单
        /// </summary>
        /// <param name="orders"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="customActivity"></param>
        /// <param name="customConfigs"></param>
        /// <param name="depositConfig"></param>
        /// <param name="request"></param>
        private void CreateCustomOrder(bool haveCash, User user, List<Order> orders, List<OrderDetail> orderDetailList, List<CustomActivity> customActivities, List<CustomConfig> customConfigs, DepositConfig depositConfig, COrderSubmitRequest request
            , Dictionary<COrderProductSModel, OrderDetail> cOrderProductSModelDict, DrpOrderCreateTask task, int cardLevel, string cardTitle, InvoiceIssuedType invoiceType)
        {
            bool isDeposit = request.ProductModelList.Any(x => x.DeliverType == Enum.Custom.CDeliverTypeEnum.Deposit);
            foreach (var order in orders)
            {
                CustomOrderType orderType = request.SelfBuy ? CustomOrderType.SelfBuy : CustomOrderType.Normal;
                if (!string.IsNullOrWhiteSpace(request.DistributOrderNo))
                {
                    orderType = CustomOrderType.StaffBuy;
                }
                var orderDetails = orderDetailList.Where(x => x.OrderID == order.ID).ToList();
                var productIds = orderDetails.Select(x => x.ProductID).Distinct().ToList();
                var act = customActivities.FirstOrDefault(x => productIds.Contains(x.ProductID));
                CustomOrder customOrder = SaveCustomOrder(haveCash, user, order, isDeposit, orderType, cardLevel, cardTitle, invoiceType, act);
                var cOrderDetails = SaveCustomOrderDetail(haveCash, user, customOrder, customActivities, orderDetails, customConfigs, depositConfig, isDeposit, request.DepositUniqueID, request.ProductModelList, cOrderProductSModelDict);
                //若不需要支付 并且为寄存 猫管家点击定制时生成酒窖
                //无需支付需要 添加活动数据
                if (order.TotalPrice2 == 0)
                {
                    SaveSustomStatisticsTask(order, customOrder, cOrderDetails, customActivities);
                }
                SaveOrderDepositConfig(customOrder, depositConfig);
                if (!haveCash)
                {
                    SaveDrpAgentOrderTask(customOrder);
                }
            }

            if (task != null && customActivities.Exists(x => x.ActType == ActTypeEnum.Normal || x.ActType == ActTypeEnum.Creation))
            {
                drpOrderCreateTaskRep.Insert(task);

                if (!haveCash)
                {
                    var info = drpVaultCreateTaskRep.Get(x => x.TargetID == task.OrderTradeID && x.Type == 1);
                    if (info == null) { drpVaultCreateTaskRep.Insert(new DrpVaultCreateTask(task.MallID, task.OrderTradeID, 1)); }

                }
            }
        }

        private void SaveDrpAgentOrderTask(CustomOrder customOrder)
        {
            if (customOrder.ActType != ActTypeEnum.Normal && customOrder.ActType != ActTypeEnum.Creation) { return; }
            drpAgentOrderTaskRep.Insert(new DrpAgentOrderTask(customOrder.MallID, customOrder.OrderID, customOrder.UID));
        }

        /// <summary>
        /// 订单数据统计任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="customOrder"></param>
        /// <param name="orderDetails"></param>
        /// <param name="customActivities"></param>
        private void SaveSustomStatisticsTask(Order order, CustomOrder customOrder, List<CustomOrderDetail> orderDetails, List<CustomActivity> customActivities)
        {
            foreach (var item in customActivities)
            {
                var _orderDetails = orderDetails.Where(x => x.ProductID == item.ProductID).ToList();
                customStatisticsTaskRep.Insert(new CustomStatisticsTask(order.UID, order.UserName)
                {
                    ActID = item.ID,
                    MallID = customOrder.MallID,
                    ShopID = customOrder.ShopID,
                    COrderID = customOrder.ID,
                    TotalPrice = (double)_orderDetails.Sum(x => Convert.ToDecimal(x.TotalPrice)),
                    TotalPoints = (double)_orderDetails.Sum(x => Convert.ToDecimal(x.TotalPoints)),
                });

            }
            titleUsedStatsTaskRep.Insert(new CustomTitleUsedStatsTask(order.MallID, order.ID));
        }



        /// <summary>
        /// 保存订单的寄存配置
        /// </summary>
        /// <param name="order"></param>
        /// <param name="depositConfig"></param>
        private void SaveOrderDepositConfig(CustomOrder order, DepositConfig depositConfig)
        {
            if (order.ActType != ActTypeEnum.Normal && order.ActType != ActTypeEnum.Creation) { return; }
            var orderDepositConfig = new CustomOrderDepositConfig();
            orderDepositConfig.COrderID = order.ID;
            orderDepositConfig.MallID = order.MallID;
            orderDepositConfig.ShopID = order.ShopID;
            orderDepositConfig.Items = depositConfig.Items;
            orderDepositConfig.DepositConfigID = depositConfig.ID;
            customOrderDepositConfigRep.Insert(orderDepositConfig);
        }

        /// <summary>
        /// 保存定制单明细(下单时)
        /// </summary>
        /// <param name="customOrder"></param>
        /// <param name="orderDetails"></param>
        /// <param name="customConfigs"></param>
        /// <param name="depositConfig"></param>
        /// <param name="isDeposit"></param>
        /// <param name="depositUniqueID"></param>
        /// <param name="productModelList"></param>
        private List<CustomOrderDetail> SaveCustomOrderDetail(bool haveCash, User user, CustomOrder customOrder, List<CustomActivity> customActivities, List<OrderDetail> orderDetails, List<CustomConfig> customConfigs, DepositConfig depositConfig, bool isDeposit, string depositUniqueID
            , List<COrderProductSModel> productModelList, Dictionary<COrderProductSModel, OrderDetail> cOrderProductSModelDict)
        {
            List<CustomOrderDetail> cOrderDetails = new List<CustomOrderDetail>();
            var depositConfigItem = depositConfig?.Items.FirstOrDefault(x => x.UniqueID == depositUniqueID);
            foreach (var orderDeatil in orderDetails)
            {
                var activity = customActivities.FirstOrDefault(x => x.ProductID == orderDeatil.ProductID);
                CustomOrderDetail cOrderDetail = ModelConverter.ConvertObject<OrderDetail, CustomOrderDetail>(orderDeatil);
                cOrderDetail.ID = 0;
                cOrderDetail.COrderID = customOrder.ID;
                cOrderDetail.OrderDetailID = orderDeatil.ID;
                cOrderDetail.COrderDetailStatus = Enum.Custom.COrderDetailStatus.UnCustom;
                cOrderDetail.TotalPrice = cOrderDetail.SubTotalPrice;
                cOrderDetail.TotalPoints = cOrderDetail.SubTotalPoints;
                cOrderDetail.Creator = customOrder.Creator;
                cOrderDetail.Updator = customOrder.Updator;
                cOrderDetail.ActID = activity.ID;
                var salePrice = Math.Floor((Convert.ToDecimal(cOrderDetail.SubTotalPrice) - Convert.ToDecimal(cOrderDetail.ServiceFee)) * 100 / cOrderDetail.Quantity) / 100;
                cOrderDetail.SalePrice = Convert.ToDouble(salePrice);
                var salePoints = Math.Floor(Convert.ToDecimal(cOrderDetail.SubTotalPoints) * 100 / cOrderDetail.Quantity) / 100;
                cOrderDetail.SalePoints = Convert.ToDouble(salePoints);
                CustomOrderDetailRep.Insert(cOrderDetail);
                cOrderDetails.Add(cOrderDetail);
                if (activity.ActType != ActTypeEnum.Normal && activity.ActType != ActTypeEnum.Creation)
                {
                    continue;
                }
                //添加sku批次销量统计任务 todo 
                SaveBatchSaleTask(haveCash, cOrderDetail);
                var productModel = GetProductBModel(orderDeatil, cOrderProductSModelDict);
                SaveOrderCustionize(customOrder, cOrderDetail, customConfigs, productModel);
                SaveImg(productModel, cOrderDetail);
                if (!isDeposit) { continue; }
                OrderDeposit orderDeposit = ModelConverter.ConvertObject<DepositConfig, OrderDeposit>(depositConfig);
                orderDeposit.ID = 0;
                orderDeposit.Name = depositConfigItem.Name;
                orderDeposit.Photo = depositConfigItem.Photo;
                orderDeposit.Desc = depositConfigItem.Desc;
                orderDeposit.DUniqueID = depositUniqueID;
                orderDeposit.DepositID = depositConfig.ID;
                orderDeposit.COrderID = customOrder.ID;
                orderDeposit.COrderDetailID = cOrderDetail.ID;
                orderDeposit.DepositFee = depositConfigItem.FreeDuration > 0 ? 0 : depositConfigItem.UnitFee;
                orderDeposit.FreeDuration = depositConfigItem.FreeDuration;
                orderDeposit.CreateTime = DateTime.Now;
                orderDeposit.Creator = customOrder.Creator;
                orderDeposit.CreatorID = customOrder.CreatorID;
                orderDeposit.UpdateTime = DateTime.Now;
                orderDeposit.Updator = customOrder.Creator;
                orderDeposit.UpdatorID = customOrder.CreatorID;
                orderDeposit.Status = Status.Normal;
                orderDepositRep.Insert(orderDeposit);
                SaveWineCellar(haveCash, cOrderDetail, orderDeposit, customOrder, user);
            }
            return cOrderDetails;
        }

        /// <summary>
        /// 保存批次销量统计任务
        /// </summary>
        /// <param name="cOrderDetail"></param>
        private void SaveBatchSaleTask(bool haveCash, CustomOrderDetail cOrderDetail)
        {
            if (haveCash) { return; }
            var tasks = new List<ProductSaleTask>();
            for (int i = 0; i < cOrderDetail.Quantity; i++)
            {
                tasks.Add(new ProductSaleTask(cOrderDetail.MallID, cOrderDetail.ShopID, cOrderDetail.ProductID, ShoppingMall.Enum.Custom.SaleType.Order, cOrderDetail.ID, cOrderDetail.PropertyValueIds, ""));
            }
            if (tasks.Count > 0)
            {
                productSaleTaskRep.InsertBatch(tasks);
            }
        }


        /// <summary>
        /// 生成酒窖单
        /// </summary>
        /// <param name="item"></param>
        /// <param name="orderDeposit"></param>
        private void SaveWineCellar(bool haveCash, CustomOrderDetail item, OrderDeposit orderDeposit, CustomOrder customOrder, User user)
        {
            if (haveCash) { return; }
            var wineCellar = new WineCellar(item.CreatorID, item.Creator);
            wineCellar.COrderID = item.COrderID;
            wineCellar.ActType = customOrder.ActType;
            wineCellar.CellarNo = AutoIncrementedBusiness.GetInstance.GetCellarNo(wineCellar.MallID);
            wineCellar.COrderDetailID = item.ID;
            wineCellar.MallID = item.MallID;
            wineCellar.Quantity = item.Quantity - item.BackQuantity;
            wineCellar.ShopID = item.ShopID;
            wineCellar.UID = customOrder.UID;
            wineCellar.DepositID = orderDeposit.DepositID;
            wineCellar.DUniqueID = orderDeposit.DUniqueID;
            wineCellar.FreeDuration = orderDeposit.FreeDuration;
            wineCellar.UserName = user.NickName;
            wineCellar.Mobile = user.Mobile;
            wineCellar.CellarStatus = CellarStatus.UnCustom;
            wineCellar.DepositFee = orderDeposit.DepositFee;
            wineCellar.DepositName = orderDeposit.Name;
            wineCellarRep.Insert(wineCellar);
            SetRenewOrder(wineCellar, orderDeposit, item.ServiceFee);
        }

        /// <summary>
        /// 生成续费记录
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="orderDeposit"></param>
        /// <param name="serviceFee"></param>
        private void SetRenewOrder(WineCellar wineCellar, OrderDeposit orderDeposit, double serviceFee)
        {
            var entity = new RenewOrder(wineCellar.CreatorID, wineCellar.Creator);
            entity.MallID = wineCellar.MallID;
            entity.Quantity = wineCellar.Quantity;
            entity.OrderType = RenewOrderType.Order;
            entity.ReOrderNo = AutoIncrementedBusiness.GetInstance.GetCellarNo(wineCellar.MallID);
            entity.ReOrderStatus = ReOrderStatus.Paid;
            entity.ShopID = wineCellar.ShopID;
            entity.UID = wineCellar.UID;
            entity.COrderID = wineCellar.COrderID;
            entity.COrderDetailID = wineCellar.COrderDetailID;
            entity.CellarID = wineCellar.ID;
            entity.Days = 12;
            entity.DepositID = orderDeposit.DepositID;
            entity.OverDays = 0;
            entity.RecycleDate = null;
            entity.ExpireTime = wineCellar.ExpireTime;
            entity.Amount = Convert.ToDecimal(serviceFee);
            entity.StartTime = DateTime.Now;
            entity.PayOrderNo = "";
            entity.DepositName = orderDeposit.Name;
            entity.DUniqueID = orderDeposit.DUniqueID;
            entity.FreeDuration = orderDeposit.FreeDuration;
            entity.Photo = orderDeposit.Photo;
            entity.Desc = orderDeposit.Desc;
            entity.ReOrderDeposit.RecycleTime = orderDeposit.RecycleTime;
            entity.ReOrderDeposit.RecycleType = orderDeposit.RecycleType;
            entity.ReOrderDeposit.RenewTime = orderDeposit.RenewTime;
            entity.ReOrderDeposit.RenewType = orderDeposit.RenewType;
            entity.ReOrderDeposit.DepositFee = orderDeposit.DepositFee;
            entity.ReOrderDeposit.EffectTime = orderDeposit.EffectTime;
            entity.ReOrderDeposit.BillTime = orderDeposit.BillTime;
            entity.ReOrderDeposit.BillType = orderDeposit.BillType;
            renewOrderRep.Insert(entity);
        }

        /// <summary>
        /// 保存3D合成图片
        /// </summary>
        /// <param name="productModel"></param>
        /// <param name="cOrderDetail"></param>
        private void SaveImg(COrderProductSModel productModel, CustomOrderDetail cOrderDetail)
        {
            var title_photo = new CustomPhoto(cOrderDetail.MallID, cOrderDetail.ID, CustomPhotoType.Order_WishTitle, productModel.TitleImg);
            var content_photo = new CustomPhoto(cOrderDetail.MallID, cOrderDetail.ID, CustomPhotoType.Order_WishContent, productModel.ContentImg);
            CustomPhotoBusiness.GetInstance.InsertBatch(new List<CustomPhoto> {
             title_photo,
             content_photo
            });
        }

        /// <summary>
        /// 获取订单明细对应的  定制配置相关信息
        /// </summary>
        /// <param name="orderDeatil"></param>
        /// <param name="cOrderProductSModelDict"></param>
        /// <returns></returns>
        private COrderProductSModel GetProductBModel(OrderDetail orderDeatil, Dictionary<COrderProductSModel, OrderDetail> cOrderProductSModelDict)
        {
            foreach (var pSModel in cOrderProductSModelDict.Keys)
            {
                var item = cOrderProductSModelDict[pSModel];
                if (item.ID == orderDeatil.ID)
                {
                    return pSModel;
                }
            }
            return new COrderProductSModel();
        }

        /// <summary>
        /// 定制项目顺序
        /// </summary>
        List<Enum.Custom.CustomConfigType> sortList = new List<Enum.Custom.CustomConfigType> {
            Enum.Custom.CustomConfigType.WineBody,
            Enum.Custom.CustomConfigType.Relish,
            Enum.Custom.CustomConfigType.WineLabel,
            Enum.Custom.CustomConfigType.WineLabelBack,
            Enum.Custom.CustomConfigType.Wishes
        };

        List<CustomConfigType> types = new List<CustomConfigType> {
        CustomConfigType.WineBody,
        CustomConfigType.Relish,
        CustomConfigType.WineLabel,
        CustomConfigType.WineLabelBack,
        CustomConfigType.Wishes,
        };
        /// <summary>
        /// 保存定制明细
        /// </summary>
        /// <param name="customOrder"></param>
        /// <param name="cOrderDetail"></param>
        /// <param name="customConfigs"></param>
        /// <param name="productModel"></param>
        private void SaveOrderCustionize(CustomOrder customOrder, CustomOrderDetail cOrderDetail, List<CustomConfig> customConfigs, COrderProductSModel productModel)
        {
            List<OrderCustomizeDetail> orderCustomizeDetails = new List<OrderCustomizeDetail>();
            foreach (var type in types)
            {
                //创世版无酒体与风味的配置
                if (customOrder.ActType == ActTypeEnum.Creation && type == CustomConfigType.Relish)
                {
                    continue;
                }
                long configID = GetConfigID(productModel, type, customConfigs);
                var config = customConfigs.FirstOrDefault(x => x.Type == type && configID == x.ID) ?? new CustomConfig();
                if (type == CustomConfigType.Wishes)
                {
                    config = customConfigs.FirstOrDefault(x => x.Type == type) ?? new CustomConfig();
                }
                OrderCustomizeDetail detail = ModelConverter.ConvertObject<CustomConfig, OrderCustomizeDetail>(config);
                config.Type = type;
                detail.Type = type;
                detail.ID = 0;
                detail.ShopID = cOrderDetail.ShopID;
                detail.COrderID = customOrder.ID;
                detail.COrderDetailID = cOrderDetail.ID;
                detail.Sort = sortList.IndexOf(detail.Type) + 1;
                detail.CustomStatus = CustomStatus.UnCustom;
                detail.CreateTime = DateTime.Now;
                detail.Creator = customOrder.Creator;
                detail.CreatorID = customOrder.CreatorID;
                detail.UpdateTime = DateTime.Now;
                detail.Updator = customOrder.Creator;
                detail.UpdatorID = customOrder.CreatorID;
                detail.CustomConfigID = config.ID;
                detail.Status = Status.Normal;
                detail.TitleConfigID = productModel.TitleConfigID;
                detail.TitleTemplateID = productModel.TitleTemplateID;

                if (detail.Type != CustomConfigType.Wishes)
                {
                    orderCustomizeDetails.Add(detail);
                    continue;
                }
                config.ColorAttr = config?.ColorAttr ?? new List<ColorAttribute>();
                detail.FontAttr = ModelConverter.ConvertObject<List<ColorAttribute>, List<FontAttribute>>(config.ColorAttr);
                detail.Property1 = productModel.WishTitle;
                detail.Property2 = productModel.WishContent;
                if (detail.FontAttr.Count == 0)
                {
                    detail.FontAttr.Add(new FontAttribute()
                    {
                        Type = ColorTypeEnum.MainTitle,
                    });
                    detail.FontAttr.Add(new FontAttribute()
                    {
                        Type = ColorTypeEnum.Wishes,
                    });
                }
                foreach (var item in detail.FontAttr)
                {
                    int index = detail.FontAttr.IndexOf(item);
                    if (customOrder.ActType == ActTypeEnum.Creation)
                    {
                        item.Typeface = config.ColorAttr[index].Font;
                        //if (item.Type == ColorTypeEnum.Wishes) { item.Size = item.Size; }
                    }
                    else
                    {
                        item.Typeface = item.Type == ColorTypeEnum.MainTitle ? productModel.WTFont : productModel.WCFont;
                        if (item.Type == ColorTypeEnum.Wishes)
                        {
                            item.Size = productModel.WCFontSize;
                            item.TextAlign = productModel.WCTextAlign;
                            item.VerticalAlign = productModel.WCVerticalAlign;
                        }
                    }
                }
                orderCustomizeDetails.Add(detail);
            }
            if (orderCustomizeDetails.Count > 0) { orderCustomizeDetailRep.InsertBatch(orderCustomizeDetails); }
        }

        private long GetConfigID(COrderProductSModel productModel, CustomConfigType type, List<CustomConfig> customConfigs)
        {
            switch (type)
            {
                case CustomConfigType.WineBody:
                    return customConfigs.FirstOrDefault(x => x.ProductID == productModel.ProductID && x.PropertyValueID == productModel.Property1ValueID).ID;
                case CustomConfigType.Relish:
                    return customConfigs.FirstOrDefault(x => x.ProductID == productModel.ProductID && x.PropertyValueID == productModel.Property2ValueID).ID;
                case CustomConfigType.WineLabel:
                    return productModel.WineLabelId;
                case CustomConfigType.WineLabelBack:
                    return productModel.WineLabelBackId;
                case CustomConfigType.Wishes:
                    return productModel.WineWishId;
                default:
                    return 0;
            }

        }

        /// <summary>
        /// 保存定制单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="isDeposit"></param>
        /// <returns></returns>
        private CustomOrder SaveCustomOrder(bool haveCash, User user, Order order, bool isDeposit, CustomOrderType orderType, int cardLevel, string cardTitle, InvoiceIssuedType invoiceType, CustomActivity act)
        {
            CustomOrder customOrder = ModelConverter.ConvertObject<Order, CustomOrder>(order);
            customOrder.ID = 0;
            customOrder.OrderID = order.ID;
            customOrder.SubTotalPrice = customOrder.TotalPrice;
            customOrder.SubTotalPoints = customOrder.TotalPoints;
            customOrder.DeliverType = isDeposit ? CDeliverTypeEnum.Deposit : CDeliverTypeEnum.Logistics;
            customOrder.COrderStatus = !haveCash ? COrderStatus.UnCustom : COrderStatus.UnPay;
            customOrder.OrderPostStatus = OrderPostStatusEnum.MakeTag;
            customOrder.OrderDepositStatus = OrderDepositStatusEnum.MakeTag;
            customOrder.CreateTime = DateTime.Now;
            customOrder.Creator = user.NickName;
            customOrder.CreatorID = user.ID;
            customOrder.UpdateTime = DateTime.Now;
            customOrder.Updator = user.NickName;
            customOrder.UpdatorID = user.ID;
            //customOrder.ActID = 0;
            customOrder.ActType = GetActType(order.OrderType);
            customOrder.WorkShopType = act.WorkShopType;
            //如是品鉴类商品，则状态为待装配
            if (order.OrderType != OrderType.Custom && order.OrderType != OrderType.CustomCreation)
            {
                customOrder.OrderPostStatus = OrderPostStatusEnum.ToBeShipped;
            }
            customOrder.OrderType = orderType;
            customOrder.PayType = order.PayType;
            customOrder.CardLevel = cardLevel;
            customOrder.CardTitle = cardTitle;
            customOrder.InvoiceType = invoiceType;
            if (order.PayType == PayType.OfflineRemit)
            {
                customOrder.RemitStatus = RemitStatusEnum.UpPay;
            }
            customOrderRep.Insert(customOrder);
            if (customOrder.COrderStatus == COrderStatus.UnCustom)
            {
                drpOrderStatusTaskRep.Insert(new DrpOrderStatusTask(customOrder.MallID, customOrder.OrderTradeID, customOrder.OrderID, customOrder.COrderStatus));
            }
            return customOrder;
        }

        private ActTypeEnum GetActType(OrderType orderType)
        {
            switch (orderType)
            {
                case OrderType.None:
                case OrderType.Common:
                case OrderType.Group:
                    return 0;
                case OrderType.Custom:
                    return ActTypeEnum.Normal;
                case OrderType.CustomCreation:
                    return ActTypeEnum.Creation;
                case OrderType.CustomTasteWine:
                    return ActTypeEnum.TasteWine;
                case OrderType.CustomTastWineBoxDeposit:
                    return ActTypeEnum.TastWineBoxDeposit;
                case OrderType.CustomTastWineBox:
                    return ActTypeEnum.TastWineBox;
                default:
                    return 0; ;
            }

        }

        /// <summary>
        /// 清除购物车
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="shoppingCartIds"></param>
        private void ClearShopCart(long mid, long uid, List<long> shoppingCartIds)
        {
            if (shoppingCartIds == null || shoppingCartIds.Count == 0) { return; }
            dShoppingCartRep.UpdateMany(x => x.MallID == mid && x.UID == uid && shoppingCartIds.Contains(x.ID), x => x.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, DateTime.Now)
             .Set(t => t.Updator, "下单清除购物车").Set(t => t.UpdatorID, uid));
        }

        /// <summary>
        /// 添加服务fee
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private Result<Dictionary<string, decimal>> GetServiceFee(long mallId, COrderSubmitRequest request, OrderTrade orderTradeModel, Dictionary<string, Order> orderDictForShopAndTransportFormType, List<OrderDetail> orderDetailList, DepositConfig depositConfig)
        {
            var result = new Result<Dictionary<string, decimal>>();
            result.Data = new Dictionary<string, decimal>();
            if (string.IsNullOrWhiteSpace(request.DepositUniqueID)) { return result; }

            if (depositConfig == null)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "储存方式选择有误，请重新选择";
                return result;
            }

            var configItem = depositConfig.Items.FirstOrDefault(x => x.UniqueID == request.DepositUniqueID);
            if (configItem.UnitFee == 0) { return result; }
            foreach (var order in orderDictForShopAndTransportFormType.Values)
            {
                var orderDetails = orderDetailList.Where(x => x.OrderNo == order.OrderNo);
                decimal serviceFee = 0;
                foreach (var orderDetail in orderDetails)
                {
                    decimal fee = (orderDetail.Quantity - orderDetail.BackQuantity) * configItem.UnitFee;
                    if (configItem.FreeDuration > 0)
                    {
                        fee = 0;
                    }
                    orderDetail.SubTotalPrice += fee;
                    orderDetail.ServiceFee = fee;
                    orderDetail.OrlServiceFee = fee;
                    orderDetail.SubTotalPrice2 = Convert.ToDouble(fee + Convert.ToDecimal(orderDetail.SubTotalPrice2));
                    serviceFee += fee;
                    if (!result.Data.ContainsKey(orderDetail.PropertyValueIds)) { result.Data.Add(orderDetail.PropertyValueIds, fee); }
                }
                order.TotalPrice += serviceFee;
                order.TotalPrice2 += serviceFee;
                order.TotalPrice3 += serviceFee;
                order.ServiceFee = serviceFee;
                orderTradeModel.TotalAmount += serviceFee;
            }
            return result;
        }

        /// <summary>
        /// request 转成OrderSubmitSModel
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private OrderSubmitSModel ConvertToRequestModel(COrderSubmitRequest request, long uid, long mallId, string userName, string mobile, string completePay_Url, int pay_ExpireMintues)
        {
            var model = ModelConverter.ConvertObject<COrderSubmitRequest, OrderSubmitSModel>(request);
            model.MallID = mallId;
            model.Mobile = mobile;
            model.OrderType = 0;
            model.IdentityName = request.IdentityName;
            model.IdentityNo = request.IdentityNo;
            model.UserID = uid;
            model.UserName = userName;
            model.CompletePay_Url = completePay_Url;
            model.Pay_ExpireMintues = pay_ExpireMintues;
            model.promotionData = request.PromotionData;
            model.UserInvoiceId = request.UserInvoiceId;
            return model;
        }

        /// <summary>
        /// 定制活动相关配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="depositUniqueID"></param>
        /// <returns></returns>
        public Result<Tuple<List<CustomActivity>, List<CustomConfig>, DepositConfig>> CheckCustomActivity(long mallId, long uid, List<long> productIds, COrderSubmitRequest request)
        {
            var result = new Result<Tuple<List<CustomActivity>, List<CustomConfig>, DepositConfig>>();
            List<CustomActivity> activities = CustomActRep.GetActivities(x => x.MallID == mallId && x.Status == Status.Normal && x.IsOnline && productIds.Contains(x.ProductID));
            if (activities.Count == 0)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "未查到定制配置";
                return result;
            }
            var products = ProductBusiness.GetInstance.GetListByIds(productIds, Status.Normal);
            if (products.Count == 0 || products.Exists(x => x.OnSaleStatus != OnSaleStatus.OnSale))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "商品不存在或未上线";
                return result;
            }
            if (request.ShoppingCartIds != null && request.ShoppingCartIds.Count > 0)
            {
                var shoppingCartList = dShoppingCartRep.GetList(x => x.UID == uid && request.ShoppingCartIds.Contains(x.ID) && x.Status == Status.Normal);
                if (shoppingCartList.Count == 0 || shoppingCartList.Count < request.ShoppingCartIds.Count)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "购物车已失效，请重新选择";
                    return result;
                }
            }
            var actIds = activities.Select(x => x.ID).ToList();
            List<CustomConfig> customConfigs = customConfigRep.GetConfigs(x => x.Status == Status.Normal && actIds.Contains(x.ActID) && x.MallID == mallId);
            customConfigs.AddRange(GetCustomConfigsByTitleIds(mallId, request.ProductModelList.Where(x => x.TitleConfigID > 0).Select(x => x.TitleConfigID).ToList()));
            customConfigs = customConfigs.Distinct(x => x.ID).ToList();
            List<CustomConfig> newCustomConfigs = new List<CustomConfig>();
            Result res = new Result();
            res = GetCustomConfigsForCreation(activities, customConfigs, request, newCustomConfigs);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }
            res = GetCustomConfigs(activities, customConfigs, request, newCustomConfigs);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }

            DepositConfig depositConfig = depositConfigRep.GetConfigByShopID(mallId, activities.FirstOrDefault().ShopID);
            if (depositConfig == null)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "商品配置有误";
                return result;
            }
            if (!string.IsNullOrEmpty(request.DepositUniqueID) && !(depositConfig?.Items?.Exists(t => t.UniqueID == request.DepositUniqueID) ?? false))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "请选选择储存方式";
                return result;
            }
            result.Data = new Tuple<List<CustomActivity>, List<CustomConfig>, DepositConfig>(activities, newCustomConfigs, depositConfig);
            return result;
        }

        private Result GetCustomConfigs(List<CustomActivity> activities, List<CustomConfig> customConfigs, COrderSubmitRequest request, List<CustomConfig> newCustomConfigs)
        {
            Result result = new Result();
            var activity = activities.FirstOrDefault(x => x.ActType == ActTypeEnum.Normal);
            if (activity == null) { return result; }
            var models = request.ProductModelList.Where(x => x.ProductID == activity.ProductID);
            foreach (var item in models)
            {
                if (string.IsNullOrWhiteSpace(item.WCFontSize))
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "请选择酒标寄语字体大小";
                    return result;
                }
                var config = customConfigs.FirstOrDefault(x => x.ID == item.WineLabelId);
                if (config == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "酒标配置不存在";
                    return result;
                }
                if (!newCustomConfigs.Exists(x => x.ID == config.ID)) { newCustomConfigs.Add(config); }
                var config1 = customConfigs.FirstOrDefault(x => x.ID == item.WineLabelBackId);
                if (config1 == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "酒标背景配置不存在";
                    return result;
                }
                if (!newCustomConfigs.Exists(x => x.ID == config1.ID)) { newCustomConfigs.Add(config1); }
                var config2 = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
                //寄语不做强校验，若有则添加，无则后面生成
                //if (config2 == null)
                //{
                //    result.Code = CodeEnum.ParameterError;
                //    result.Message = "寄语配置不存在";
                //    return result;
                //}
                if (config2 != null && !newCustomConfigs.Exists(x => x.ID == config2.ID)) { newCustomConfigs.Add(config2); }
                var config3 = customConfigs.FirstOrDefault(x => x.PropertyValueID == item.Property1ValueID);
                if (config3 == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "酒体配置不存在";
                    return result;
                }
                if (!newCustomConfigs.Exists(x => x.ID == config3.ID)) { newCustomConfigs.Add(config3); }
                var config4 = customConfigs.FirstOrDefault(x => x.PropertyValueID == item.Property2ValueID);
                if (config3 == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "风味配置不存在";
                    return result;
                }
                if (!newCustomConfigs.Exists(x => x.ID == config4.ID)) { newCustomConfigs.Add(config4); }
            }
            return result;
        }

        private Result GetCustomConfigsForCreation(List<CustomActivity> activities, List<CustomConfig> customConfigs, COrderSubmitRequest request, List<CustomConfig> newCustomConfigs)
        {
            Result result = new Result();
            var activity = activities.Where(x => x.ActType == ActTypeEnum.Creation).ToList();
            if (activity.Count == 0) { return result; }
            var productIds = activity.Select(x => x.ProductID).ToList();
            var models = request.ProductModelList.Where(x => productIds.Contains(x.ProductID)).ToList();
            foreach (var model in models)
            {
                var config = customConfigs.FirstOrDefault(x => x.SkuID == model.PropertyValueIds && x.Type == CustomConfigType.WineLabel);
                if (config == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "酒标配置不存在";
                    return result;
                }
                if (!newCustomConfigs.Exists(x => x.ID == config.ID)) { newCustomConfigs.Add(config); }
                var config1 = customConfigs.FirstOrDefault(x => x.SkuID == model.PropertyValueIds && x.Type == CustomConfigType.WineLabelBack);
                if (config1 == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "酒标背景配置不存在";
                    return result;
                }
                if (!newCustomConfigs.Exists(x => x.ID == config1.ID)) { newCustomConfigs.Add(config1); }
                var config2 = customConfigs.FirstOrDefault(x => x.SkuID == model.PropertyValueIds && x.Type == CustomConfigType.Wishes);
                if (config2 == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "寄语配置不存在";
                    return result;
                }
                if (!newCustomConfigs.Exists(x => x.ID == config2.ID)) { newCustomConfigs.Add(config2); }
                var config3 = customConfigs.FirstOrDefault(x => x.PropertyValueID == model.Property1ValueID);
                if (config3 == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "酒体配置不存在";
                    return result;
                }
                if (!newCustomConfigs.Exists(x => x.ID == config3.ID)) { newCustomConfigs.Add(config3); }
            }

            return result;
        }
        #endregion

        #region 订单、明细、定制明细获取
        /// <summary>
        /// 获取订单集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<CustomOrder> GetCustomOrders(List<long> ids)
        {
            return customOrderRep.GetList(x => ids.Contains(x.ID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public CustomOrder GetCustomOrder(long id)
        {
            return customOrderRep.Get(x => x.ID == id && x.Status == Status.Normal);
        }

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public CustomOrder GetCustomOrder(string  orderNo)
        {
            return customOrderRep.Get(x => x.OrderNo == orderNo && x.Status == Status.Normal);
        }


        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<CustomOrder> GetCustomOrder(List<string> orderNos,long uid,int limit=2)
        {
            return customOrderRep.GetList(x => orderNos.Contains(x.OrderNo)&&x.UID==uid && x.Status == Status.Normal,limit: limit);
        }


        /// <summary>
        /// 获取批量定制单下的定制单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<CustomOrder> GetListByBCOrderId(long bcOrderId)
        {
            return customOrderRep.GetList(x => x.BCOrderID == bcOrderId && x.Status == Status.Normal);
        }

        /// <summary>
        /// 获取订单明细集合
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<CustomOrderDetail> GetCustomOrderDetails(List<long> ids)
        {
            return CustomOrderDetailRep.GetList(x => ids.Contains(x.ID) && x.Status == Status.Normal);
        }
        /// <summary>
        /// 获取订单明细
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public CustomOrderDetail GetCustomOrderDetail(long id)
        {
            return CustomOrderDetailRep.Get(x => x.ID == id && x.Status == Status.Normal);
        }

        /// <summary>
        /// 获取指定订单集合对应的所有定制单明细集合
        /// </summary>
        /// <param name="orderIds">订单ID集合</param>
        /// <returns></returns>
        public List<OrderCustomizeDetail> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            return orderCustomizeDetailRep.GetListByOrderIds(orderIds);
        }

        /// <summary>
        /// 获取指定订单对应的所有定制单明细集合
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<OrderCustomizeDetail> GetListByOrderIds(long orderId, long orderDetailId)
        {
            return orderCustomizeDetailRep.GetListByOrderId(orderId, orderDetailId);
        }

        /// <summary>
        /// 获取历史寄存配置
        /// </summary>
        /// <param name="orderDetailIds"></param>
        /// <returns></returns>
        public List<OrderDeposit> getOrderDeposits(List<long> corderIds, IEnumerable<long> orderDetailIds)
        {
            return orderDepositRep.GetList(x => orderDetailIds.Contains(x.COrderDetailID) && corderIds.Contains(x.COrderID));
        }

        /// <summary>
        /// 获取历史寄存配置
        /// </summary>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public List<OrderDeposit> getOrderDeposits(long orderId, long orderDetailId)
        {
            return orderDepositRep.GetList(x => x.COrderID == orderId && x.COrderDetailID == orderDetailId);
        }

        /// <summary>
        /// 根据订单Id获取订单明细
        /// </summary>
        /// <param name="cOrderId"></param>
        /// <returns></returns>
        public List<CustomOrderDetail> GetOrderDetailsByOrderId(long cOrderId) {
            return CustomOrderDetailRep.GetList(x => x.COrderID == cOrderId && x.Status == Status.Normal);
        }
        #endregion

        #region 订单发货

        /// <summary>
        /// 订单确认收货
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <returns></returns>
        public ResponseModel OrderReceipt(OrderReceiptRequest request, long mallId, long uid, string uName)
        {
            var result = new ResponseModel();
            bool locked = OrderRep_Redis.LockeTake(request.COrderID, "OrderReceipt");
            if (!locked)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "订单正在处理中，请勿重复操作";
                OrderRep_Redis.LockRelease(request.COrderID, "OrderReceipt");
                return result;
            }
            var customOrder = customOrderRep.Get(x => x.ID == request.COrderID && x.MallID == mallId && x.UID == uid);
            if (customOrder == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "订单不存在";
                OrderRep_Redis.LockRelease(request.COrderID, "OrderReceipt");
                return result;
            }
            if (customOrder.DeliverType == CDeliverTypeEnum.Deposit)
            {
                result.Code = CodeEnum.Error;
                result.Message = "储存订单不能确认收货";
                OrderRep_Redis.LockRelease(request.COrderID, "OrderReceipt");
                return result;
            }
            if (customOrder.COrderStatus != COrderStatus.Send)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前订单状态有变化，请刷新后重试";
                OrderRep_Redis.LockRelease(request.COrderID, "OrderReceipt");
                return result;
            }
            //保存订单历史记录
            var orderHistory = OrderBusiness.GetInstance.AddOld(customOrder.OrderID, uid, uName);

            OrderBusiness.GetInstance.AddOneOrderHistory(customOrder.OrderID, uid, uName, "用户确认收货", OrderOperateType.Order_Recieve);
            int count = 0;
            bool isAllFinish = false;
            using (UnitOfWork work = new UnitOfWork())
            {
                count = work.OrderRep.ConfirmReceive(uid, uName, customOrder.OrderID);
                isAllFinish = work.OrderRep.Count(x => x.OrderTradeID == customOrder.OrderTradeID && x.ID != customOrder.OrderID && x.OrderStatus == OrderStatus.Accomplished) == 0;
            }
            if (count < 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = "确认收货失败";
                OrderRep_Redis.LockRelease(request.COrderID, "OrderReceipt");
                return result;
            }
            customOrderRep.UpdateOne(x => x.ID == customOrder.ID, x => x.Set(t => t.COrderStatus, COrderStatus.Accomplished)
            .Set(t => t.CompleteTime, DateTime.Now).Set(t => t.OrderPostStatus, OrderPostStatusEnum.Complete)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, uName).Set(t => t.UpdatorID, uid));
            OrderBusiness.GetInstance.AddConsume(orderHistory);
            // 调整为拣货后解冻
            //if (isAllFinish)
            //{
            //    SaveSubAccountTask(customOrder);
            //}
            OrderRep_Redis.LockRelease(request.COrderID, "OrderReceipt");

            drpOrderStatusTaskRep.Insert(new DrpOrderStatusTask(customOrder.MallID, customOrder.OrderTradeID, customOrder.OrderID, COrderStatus.Accomplished));
            return result;
        }


        #endregion


        /// <summary>
        /// 获取订单3D预览数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetOrderPreDataModel> GetPreData(GetOrderPreDataRequest request)
        {
            var result = new ResponseModel<GetOrderPreDataModel>();
            var orderDetail = CustomOrderDetailRep.Get(x => x.MallID == request.MallID && x.ID == request.COrderDetailID);
            if (orderDetail == null)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var data = new GetOrderPreDataModel();
            WineCellar cellar = null;
            if (request.CellarID > 0)
            {
                cellar = wineCellarRep.Get(x => x.MallID == request.MallID && x.ID == request.CellarID);
                if (cellar == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "参数错误,未获取到酒窖信息";
                    return result;
                }
            }
            var cellarCustomizeList = WineCellarBusiness.GetInstance.GetCellarCustomizeDetail(request.MallID, request.CellarID);
            if (cellarCustomizeList.Count > 0)
            {
                data.WineLabel = GetWineLabel(cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel));
                data.WinLabelBack = GetWineLabel(cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack));
                data.Wishes = GetWishs(cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes));
                if (cellar.ActType == ActTypeEnum.Normal)
                {
                    Get3DImgByCellarID(data, cellar.ID);
                }
                else if (cellar.ActType == ActTypeEnum.Creation)
                {
                    Get3DImg(data);
                }
                data.TitleID = cellarCustomizeList.FirstOrDefault().TitleConfigID;
                data.TitleTemplateID = cellarCustomizeList.FirstOrDefault().TitleTemplateID;
                data.BottleType = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? BottleType.liquor.ToString();
            }
            else
            {
                var list = orderCustomizeDetailRep.GetList(x => x.MallID == request.MallID && x.COrderID == orderDetail.COrderID && x.COrderDetailID == orderDetail.ID);
                var corder = customOrderRep.Get(x => x.ID == orderDetail.COrderID);
                data.WineLabel = GetWineLabel(list.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel));
                data.WinLabelBack = GetWineLabel(list.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack));
                data.Wishes = GetWishs(list.FirstOrDefault(x => x.Type == CustomConfigType.Wishes));
                if (corder.ActType == ActTypeEnum.Normal)
                {
                    Get3DImg(data, request.COrderDetailID);
                }
                else if (corder.ActType == ActTypeEnum.Creation)
                {
                    Get3DImg(data);
                }
                data.TitleID = list.FirstOrDefault().TitleConfigID;
                data.TitleTemplateID = list.FirstOrDefault().TitleTemplateID;
                data.BottleType = list.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? BottleType.liquor.ToString();
            }
            result.Data = data;

            return result;
        }

        /// <summary>
        /// 获取3d效果图
        /// </summary>
        /// <param name="data"></param>
        /// <param name="cOrderDetailID"></param>
        private void Get3DImgByCellarID(GetOrderPreDataModel data, long cellarID)
        {
            var photos = customPhotoRep.GetList(x => x.RID == cellarID && (x.Type == CustomPhotoType.Cellar_WishContent || x.Type == CustomPhotoType.Cellar_WishTitle));
            data.TitleImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Cellar_WishTitle)?.Url ?? "";
            data.ContentImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Cellar_WishContent)?.Url ?? "";

        }

        private WishesSModel GetWishs(CellarCustomizeDetail wishesConfig)
        {
            return new WishesSModel()
            {
                ID = wishesConfig.ID,
                MainTitleExample = wishesConfig.Property1,
                SubTitleExample = wishesConfig.Property2,
                FrontEffectPhoto = wishesConfig.Photo1,
                BackEffectPhoto = wishesConfig.Photo2,
                SizeAttr = ModelConverter.ConvertObject<List<SizeAttribute>, List<SizeAttributeSModel>>(wishesConfig.SizeAttr),
                ColorAttr = ModelConverter.ConvertObject<List<FontAttribute>, List<ColorAttributeSModel>>(wishesConfig.FontAttr)
            };
        }

        private WineLabelAndBackSModel GetWineLabel(CellarCustomizeDetail item)
        {
            WineLabelAndBackSModel _item = new WineLabelAndBackSModel();
            _item.ID = item.ID;
            _item.Code = item.Property1;
            _item.Name = item.Property2;
            _item.Photo = item.Photo1;
            return _item;
        }

        /// <summary>
        /// 创世版预览图
        /// </summary>
        /// <param name="data"></param>
        private void Get3DImg(GetOrderPreDataModel data)
        {
            data.TitleImg = data.Wishes?.FrontEffectPhoto ?? "";
            data.ContentImg = data.Wishes?.BackEffectPhoto ?? "";

        }

        /// <summary>
        /// 获取3d效果图
        /// </summary>
        /// <param name="data"></param>
        /// <param name="cOrderDetailID"></param>
        private void Get3DImg(GetOrderPreDataModel data, long cOrderDetailID)
        {
            var photos = customPhotoRep.GetList(x => x.RID == cOrderDetailID && (x.Type == CustomPhotoType.Order_WishContent || x.Type == CustomPhotoType.Order_WishTitle));
            data.TitleImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishTitle)?.Url ?? "";
            data.ContentImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishContent)?.Url ?? "";

        }
        /// <summary>
        /// 获取寄语相关信息
        /// </summary>
        /// <param name="wishesConfig"></param>
        /// <returns></returns>
        private WishesSModel GetWishs(OrderCustomizeDetail wishesConfig)
        {
            return new WishesSModel()
            {
                ID = wishesConfig.ID,
                MainTitleExample = wishesConfig.Property1,
                SubTitleExample = wishesConfig.Property2,
                FrontEffectPhoto = wishesConfig.Photo1,
                BackEffectPhoto = wishesConfig.Photo2,
                SizeAttr = ModelConverter.ConvertObject<List<SizeAttribute>, List<SizeAttributeSModel>>(wishesConfig.SizeAttr),
                ColorAttr = ModelConverter.ConvertObject<List<FontAttribute>, List<ColorAttributeSModel>>(wishesConfig.FontAttr)
            };
        }

        /// <summary>
        /// 获取酒标和寄语相关图片
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private WineLabelAndBackSModel GetWineLabel(OrderCustomizeDetail item)
        {
            WineLabelAndBackSModel _item = new WineLabelAndBackSModel();
            _item.ID = item.ID;
            _item.Code = item.Property1;
            _item.Name = item.Property2;
            _item.Photo = item.Photo1;
            return _item;
        }

        /// <summary>
        /// 根据订单明细ID 获取订单明细
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public CustomOrderDetail GetCustomOrderDetail(long orderID, long OrderDetailID)
        {
            return CustomOrderDetailRep.Get(x => x.OrderID == orderID && x.OrderDetailID == OrderDetailID && x.Status == Status.Normal);
        }


        /// <summary>
        /// 获取指定状态的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="cOrderStatusList"></param>
        /// <returns></returns>
        public List<CustomOrder> GetOrderByOrderStatus(long mallId, long uid, List<COrderStatus> cOrderStatusList)
        {
            var filter = CustomOrderRepository.Filter.Where(x => x.MallID == mallId && x.Status == Status.Normal && x.UID == uid && cOrderStatusList.Contains(x.COrderStatus));
            var project = CustomOrderRepository.Projection.Include(x => x.ID).Include(x => x.COrderStatus);
            return customOrderRep.GetList(filter: filter, projection: project);
        }

        /// <summary>
        /// 申请退款(定制单退款)
        /// </summary>
        /// <returns></returns>
        public Result<ApplyReturnOrderBModel> ApplyReturnOrder(ShoppingMall.Entity.MallConfig mallConfig, CustomOrder customOrder, long uid, string uName, long mallId
            , long orderId, long orderDetailId, int backQuantity
            , string returnNote, string returnReason
            , Order order, OrderDetail orderDetail, Shop shop, string msgAuthApplyId)
        {

            DateTime nowTime = DateTime.Now;
            //退款单 退款类型 自提备货后也可以申请退款
            ReturnOrderType returnOrderType = order.OrderStatus == OrderStatus.Payed ? ReturnOrderType.ReturnAmount : ReturnOrderType.ReturnProduct;
            var result = new Result<ApplyReturnOrderBModel>();
            result.Data = new ApplyReturnOrderBModel();
            if (returnOrderType == ReturnOrderType.ReturnProduct)
            {
                result.Code = CodeEnum.Error;
                result.Message = "该订单不支持售后";
                return result;
            }
            ReturnOrder returnOrder = new ReturnOrder()
            {
                ApplyReturnTime = nowTime,
                OrderID = order.ID,
                OrderDetailID = orderDetail.ID,
                OrderNo = order.OrderNo,
                RefundNo = AutoIncrementedBusiness.GetInstance.GetOrderRefundNo(mallId),
                ShopName = shop.Name,
                ReturnNote = returnNote,
                ReturnReason = returnReason,
                Status = Status.Normal,
                ReturnOrderStatus = ReturnOrderStatus.Request,
                MallID = mallId,
                ShopID = order.ShopID,
                UID = uid,
                CreateTime = nowTime,
                UpdateTime = nowTime,
                Updator = uName,
                UpdatorID = uid,
                ReturnAmount = 0,//退款金额需要在下面综合计算
                ReturnBonus = 0, //退还积分需要在下面综合计算
                ReturnOrderType = returnOrderType,//是受理前的申请退款，还是受理后的申请售后
                ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Request,
            };

            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            OrderPromotionDetail orderPromotionDetail = null;
            OrderDetail returnOrderDetail = null;
            OrderPromotionDetail oldOrderPromotionDetail = null;
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
                {
                    using (EFContext context = new EFContext())
                    {
                        context.ReturnOrders.Add(returnOrder);
                        context.SaveChanges();
                        //生成退单明细 以及相关分销数据
                        var tupleRes = GetReturnDetail(uid, orderDetail, backQuantity, returnOrder, context);
                        if (tupleRes.Code != CodeEnum.Success)
                        {
                            result.Code = tupleRes.Code;
                            result.Message = tupleRes.Message;
                            return result;
                        }
                        var tuple = tupleRes.Data;
                        returnOrderDetail = tuple.Item1;
                        orderPromotionDetail = tuple.Item2;
                        oldOrderPromotionDetail = tuple.Item3;
                        //更新退单
                        returnOrder.ReturnAmount = Convert.ToDecimal(returnOrderDetail.BackPrice);
                        returnOrder.ReturnBonus = Convert.ToDecimal(returnOrderDetail.BackPoints);
                        returnOrder.ReturnOrderDetailID = returnOrderDetail.ID;
                        context.ReturnOrders.Attach(returnOrder);
                        context.Entry<ReturnOrder>(returnOrder).State = EntityState.Modified;
                        context.SaveChanges();
                        //更新原订单明细
                        var BackQuantity = orderDetail.BackQuantity += returnOrderDetail.BackQuantity;
                        var BackPrice = orderDetail.BackPrice += returnOrderDetail.BackPrice;
                        var BackPoints = orderDetail.BackPoints += returnOrderDetail.BackPoints;
                        var BackServiceFee = orderDetail.BackServiceFee += returnOrderDetail.BackServiceFee;
                        var ServiceFee = orderDetail.ServiceFee -= returnOrderDetail.BackServiceFee;
                        var SubTotalPrice2 = orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice - Convert.ToDecimal(orderDetail.BackPrice));
                        var SubTotalPoints2 = orderDetail.SubTotalPoints2 = Convert.ToDouble(orderDetail.SubTotalPoints - Convert.ToDecimal(orderDetail.BackPoints));
                        var resOD = ApplyRefundOrderDetail(uid, uName, orderDetail.ID, BackQuantity, BackPrice, BackPoints, SubTotalPrice2, SubTotalPoints2, BackServiceFee, context);
                        if (resOD < 1)
                        {
                            result.Code = CodeEnum.Error;
                            result.Message = "退单失败";
                            return result;
                        }

                        //更新原订单
                        order.BackTotalPoints += Convert.ToDecimal(returnOrderDetail.BackPoints);
                        order.BackTotalPrice += Convert.ToDecimal(returnOrderDetail.BackPrice);
                        order.TotalPoints2 = order.TotalPoints2 - Convert.ToDecimal(returnOrderDetail.BackPoints);
                        order.TotalPoints3 = order.TotalPoints2 + order.PostFeeToBonus.Value;
                        order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
                        order.TotalPrice3 = order.TotalPrice2 + order.PostFee;
                        order.BackServiceFee += returnOrderDetail.BackServiceFee;
                        order.BackServiceBonus += returnOrderDetail.BackServiceBonus;
                        order.IsRefunding = true;//表示当前订单正在退款
                        order.UpdateTime = DateTime.Now;
                        order.Updator = uName;
                        order.UpdatorID = uid;
                        context.Orders.Attach(order);
                        context.Entry<Order>(order).State = EntityState.Modified;
                        context.SaveChanges();
                        //分销相关调整 
                        //SaveOrderCreateTask(order.OrderTradeID, returnOrder);

                        scope.Complete();
                    }
                }

            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
                result.Exception = new List<Exception> { ex };
                return result;
            }

            //售后定制单状态调整
            ReturnOrderBusiness.GetInstance.CustomOrderUpdateReunding(customOrder, order, orderDetail, uid, uName, returnOrder, backQuantity, returnOrderDetail);

            OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, uid, uName, "创建猫酷退款单", OrderOperateType.Refund_Create);

            //保存订单变更记录
            if (orderPromotionDetail != null && orderPromotionDetail.PromotionItems.Count > 0)
            {
                orderPromotionDetail.OrderID = returnOrder.OrderID;
                orderPromotionDetail.ReturnOrderID = returnOrder.ID;
                orderPromotionDetail.OrderDetailId = returnOrderDetail.ID;
                orderPromotionDetail.Updator = uName;
                orderPromotionDetail.UpdatorID = uid;
                orderPromotionDetail.OrderNo = returnOrderDetail.OrderNo;
                orderPromotionDetailRep.Insert(orderPromotionDetail);
                orderPromotionDetailRep.UpdateOne(o => o.ID == oldOrderPromotionDetail.ID, oldOrderPromotionDetail);
            }
            result.Data.ReturnOrder = returnOrder;
            result.Data.OrderDetail = orderDetail;

            //解除并发锁
            OrderRep_Redis.LockRelease_ApplyReturnOrder(uid);

            #region 获取当前商户的短信提醒配置
            var shopMessageConfig = shopMessageConfigRep.GetInfoByShopId(mallId, order.ShopID);
            if (shopMessageConfig != null && shopMessageConfig.IsReturnRemind)
            {
                ShopMessageSendTaskBusiness.GetInstance.Add(new Entity.ShopMessage.ShopMessageSendTask
                {
                    MallID = order.MallID,
                    ShopID = order.ShopID,
                    OrderId = order.ID,
                    ReturnOrderId = returnOrder.ID,//只需要提醒一次即可
                    MessageType = Entity.ShopMessage.MessageType.ReturnOrder
                });
            }
            //退款申请的短信通知
            ReturnOrderBusiness.GetInstance.SendByReturn(mallId, uid, mallConfig.OrderReturnPhone, order.Receiver, order.OrderNo, mallConfig.OrderReturnSmsTemplate);
            #endregion      

            #region 商户微信模板消息推送
            var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(mallId, order.ShopID) ?? new Entity.Other.ShopBaseConfig();
            if (shopBaseConfig.IsOpenMgMessage)
            {
                MPMessageTaskBusiness.GetInstance.SetMPMessageTaskForReturn(result.Data.ReturnOrder, orderDetail);
            }
            #endregion

            //添加订阅消息授权记录
            msgAuthApplyRecordRep.InsertRecord(mallId, uid, returnOrder.ID, Enum.SubscribeMsgNodeType.Apply_Refund, msgAuthApplyId);

            //自动退款
            if (shopBaseConfig.AutoRefund)
            {

                orderRefundTaskRep.Insert(new Entity.Task.OrderRefundTask(returnOrder.MallID, returnOrder.ID));
                SaveRefundExpand(returnOrder, uName);
            }

            return result;
        }

        /// <summary>
        /// 保存下线退款内容
        /// </summary>
        /// <param name="request"></param>
        /// <param name="returnOrder"></param>
        /// <param name="user"></param>
        private void SaveRefundExpand(ReturnOrder returnOrder, string uName)
        {
            var expand_entity = returnOrderExpandRep.Get(x => x.ReturnOrderId == returnOrder.ID);
            if (expand_entity == null)
            {
                var expand = new ReturnOrderExpand();
                expand.MallId = returnOrder.MallID;
                expand.ShoppId = returnOrder.ShopID;
                expand.ReturnNo = returnOrder.RefundNo;
                expand.ReturnOrderId = returnOrder.ID;
                expand.DealTime = default(DateTime);
                expand.DealMethod = "";
                expand.AutoRefund = true;
                expand.CreatorId = returnOrder.UID;
                expand.Creator = uName;
                returnOrderExpandRep.Insert(expand);
            }
            else
            {
                returnOrderExpandRep.UpdateOne(x => x.ReturnOrderId == returnOrder.ID,
                    x => x.Set(t => t.AutoRefund, true));
            }
        }

        /// <summary>
        /// 退款时修改订单明细
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="orderDetailId"></param>
        /// <param name="BackQuantity"></param>
        /// <param name="BackPrice"></param>
        /// <param name="BackPoints"></param>
        /// <param name="SubTotalPrice2"></param>
        /// <param name="SubTotalPoints2"></param>
        /// <param name="backServiceFee"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        public int ApplyRefundOrderDetail(long uid, string uName, long orderDetailId, int BackQuantity, double BackPrice, double BackPoints, double SubTotalPrice2, double SubTotalPoints2, decimal backServiceFee, EFContext context)
        {
            string sqlUpdate = @"  update `order_detail` set IsRefund = 1,IsRefunding = 1,IsAllRefund = 0,BackQuantity=@BackQuatity, BackPrice=@BakcPrice, BackPoints=@BackPoints, SubTotalPrice2=@SubTotalPrice2, SubTotalPoints2=@SubTotalPoints2,
            backServiceFee=@backServiceFee,
            UpdatorID = @UID,Updator = @UName,UpdateTime = @NowTime where UID = @UID and ID = @OrderDetailId and OrderDetailStatus = @OrderDetailStatus ";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@BackQuatity",BackQuantity),
                new MySqlParameter("@BakcPrice",BackPrice),
                new MySqlParameter("@BackPoints",BackPoints),
                new MySqlParameter("@SubTotalPrice2",SubTotalPrice2),
                new MySqlParameter("@SubTotalPoints2",SubTotalPoints2),
                new MySqlParameter("@backServiceFee",backServiceFee),
                new MySqlParameter("@UID",uid),
                new MySqlParameter("@UName",RepositoryConfig.GetEnCodeParam(uName)),
                new MySqlParameter("@NowTime",DateTime.Now),
                new MySqlParameter("@OrderDetailId",orderDetailId),
                new MySqlParameter("@OrderDetailStatus",(int)OrderDetailStatus.Normal),
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }

        /// <summary>
        /// 获取退款明细
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderDetail"></param>
        /// <param name="backQuantity"></param>
        /// <param name="returnOrder"></param>
        /// <returns></returns>
        private Result<Tuple<OrderDetail, OrderPromotionDetail, OrderPromotionDetail>> GetReturnDetail(long uid, OrderDetail orderDetail
            , int backQuantity, ReturnOrder returnOrder, EFContext context)
        {
            var result = new Result<Tuple<OrderDetail, OrderPromotionDetail, OrderPromotionDetail>>();
            var tuple = GetBackPrice(orderDetail, backQuantity);
            bool isLast = orderDetail.Quantity == orderDetail.BackQuantity + backQuantity;
            //生成退款单明细数据
            var returnOrderDetail = new OrderDetail()
            {
                BackPoints = tuple.Item3,
                BackPrice = tuple.Item1,
                BackQuantity = backQuantity,
                ClientRemark = orderDetail.ClientRemark,
                DiscountPrice = orderDetail.DiscountPrice,
                ExpensesType = orderDetail.ExpensesType,
                InventoryThirdType = orderDetail.InventoryThirdType,
                MallID = orderDetail.MallID,
                MarketPrice = orderDetail.MarketPrice,
                OrderDetailStatus = OrderDetailStatus.Refunding,
                OrderID = orderDetail.OrderID,
                OrderMode = OrderMode.ReplenishOrder,
                OrderNo = orderDetail.OrderNo,
                OrderProcessState = orderDetail.OrderProcessState,
                OrderTradeID = 0,
                OrderTradeNo = "",
                Points = orderDetail.Points,
                Price = orderDetail.Price,
                ProductCode = orderDetail.ProductCode,
                ProductPrepaidType = orderDetail.ProductPrepaidType,
                ProductID = orderDetail.ProductID,
                ProductName = orderDetail.ProductName,
                ProductRemark1 = orderDetail.ProductRemark1,
                ProductRemark2 = orderDetail.ProductRemark2,
                ProductSpecCode = orderDetail.ProductSpecCode,
                PropertyIds = orderDetail.PropertyIds,
                PropertyNames = orderDetail.PropertyNames,
                PropertyValueIds = orderDetail.PropertyValueIds,
                PropertyValueNames = orderDetail.PropertyValueNames,
                Quantity = orderDetail.Quantity,
                SalePrice = orderDetail.SalePrice,
                ShopID = orderDetail.ShopID,
                SourceOrderDetailID = orderDetail.ID,
                Status = Mc.Mall.Enum.Status.Normal,
                SubTotalPoints = 0,
                SubTotalPoints2 = 0,
                SubTotalPrice = 0,
                SubTotalPrice2 = 0,
                UID = uid,
                VipCode = orderDetail.VipCode,
                OrlSalePoint = orderDetail.OrlSalePoint,
                OrlSalePrice = orderDetail.OrlSalePrice,
                BackServiceFee = isLast ? (orderDetail.ServiceFee - orderDetail.BackServiceFee) : (Math.Floor(orderDetail.ServiceFee * backQuantity * 100 / orderDetail.Quantity) / 100M),
                BackServiceBonus = isLast ? (orderDetail.ServiceBonus - orderDetail.BackServiceBonus) : Math.Floor(orderDetail.ServiceBonus * backQuantity / orderDetail.Quantity)

            };
            context.OrderDetails.Add(returnOrderDetail);
            context.SaveChanges();

            result.Data = new Tuple<OrderDetail, OrderPromotionDetail, OrderPromotionDetail>(returnOrderDetail, tuple.Item2, tuple.Item4);
            return result;
        }




        /// <summary>
        /// 计算退款金额
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="backQuantity"></param>
        /// <returns></returns>
        private Tuple<double, OrderPromotionDetail, double, OrderPromotionDetail> GetBackPrice(OrderDetail orderDetail, int backQuantity)
        {

            var orderPromoteDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID && o.Type == OrderPromotionDetailType.Order);
            decimal price = 0;
            decimal points = 0;
            var promotionItems = new List<PromotionItem>();
            if (orderPromoteDetail == null)
            {
                var tupRes = GetBackPriceAndPoints(orderDetail, backQuantity);
                return new Tuple<double, OrderPromotionDetail, double, OrderPromotionDetail>(tupRes.Item1, null, tupRes.Item2, null);
            }

            decimal promotionPrice = orderPromoteDetail.PromotionItems.Sum(x => x.SubPromotionPrice);
            decimal promotionPoines = orderPromoteDetail.PromotionItems.Sum(x => x.SubPromotionPoints);
            //数据优惠金额都为0时，说明没有参与优惠，按照原来的逻辑来
            if (promotionPrice == 0 && promotionPoines == 0)
            {
                var tup = GetBackPriceAndPoints(orderDetail, backQuantity);
                return new Tuple<double, OrderPromotionDetail, double, OrderPromotionDetail>(tup.Item1, null, tup.Item2, null);
            }
            foreach (var x in orderPromoteDetail.PromotionItems)
            {
                decimal backPromotionPrice = x.SubPromotionPrice;
                decimal backPromotionPoints = x.SubPromotionPoints;
                decimal backSCAmount = x.SubSCAmount;

                if (orderDetail.BackQuantity + backQuantity != orderDetail.Quantity)
                {
                    backPromotionPrice = Math.Floor(x.PromotionPrice * backQuantity * 100 / orderDetail.Quantity) / 100;
                    backPromotionPoints = Math.Ceiling(x.PromotionPoints * backQuantity / orderDetail.Quantity);
                    backSCAmount = Math.Floor(x.SCAmount * backQuantity * 100 / orderDetail.Quantity) / 100;

                    x.SubPromotionPrice = x.SubPromotionPrice - backPromotionPrice;
                    x.SubPromotionPoints = x.SubPromotionPoints - backPromotionPoints;
                    x.SubSCAmount = x.SubSCAmount - backSCAmount;

                    x.BackPromotionPrice += backPromotionPrice;
                    x.BackPromotionPoints += backPromotionPoints;
                    x.BackSCAmount += backSCAmount;
                }
                else
                {
                    x.BackPromotionPrice = x.SubPromotionPrice;
                    x.BackPromotionPoints = x.SubPromotionPoints;
                    x.BackSCAmount = x.SubSCAmount;

                    x.SubPromotionPrice = 0;
                    x.SubPromotionPoints = 0;
                    x.SubSCAmount = 0;
                }

                promotionItems.Add(new PromotionItem
                {
                    CouponCode = x.CouponCode,
                    OpenBudget=x.OpenBudget,
                    CouponID = x.CouponID,
                    BackPromotionPrice = backPromotionPrice,
                    BackPromotionPoints = backPromotionPoints,
                    BackSCAmount = backSCAmount,
                    RefId = x.RefId,
                    ShopIds = x.ShopIds,
                    Type = x.Type,
                    VCode = x.VCode,
                    RefItemId=x.RefItemId
                });
            }

            price = Convert.ToDecimal(orderDetail.SubTotalPrice2);
            points = Convert.ToDecimal(orderDetail.SubTotalPoints2);
            if (orderDetail.BackQuantity + backQuantity != orderDetail.Quantity)
            {
                price = Math.Floor(orderDetail.SubTotalPrice * 100 * backQuantity / orderDetail.Quantity) / 100;
                points = Math.Floor(orderDetail.SubTotalPoints * backQuantity / orderDetail.Quantity);
            }

            var info = new OrderPromotionDetail();
            info.CreateTime = DateTime.Now;
            info.Type = OrderPromotionDetailType.OrderBack;
            info.UpdateTime = DateTime.Now;
            info.PromotionItems = promotionItems;
            info.MallID = orderDetail.MallID;
            info.ShopID = orderDetail.ShopID;

            return new Tuple<double, OrderPromotionDetail, double, OrderPromotionDetail>(Convert.ToDouble(price), info, Convert.ToDouble(points), orderPromoteDetail);
        }

        /// <summary>
        /// 获取退款金额与积分
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="backQuantity"></param>
        /// <returns>Item1 退款金额 Item 退款积分</returns>
        private Tuple<double, double> GetBackPriceAndPoints(OrderDetail orderDetail, int backQuantity)
        {
            //判断是否时最后一笔
            bool isLast = false;
            if (backQuantity == orderDetail.Quantity - orderDetail.BackQuantity)
            {
                isLast = true;
            }
            double price = isLast ? orderDetail.SubTotalPrice2 : Convert.ToDouble(Math.Floor(orderDetail.SubTotalPrice * backQuantity * 100 / orderDetail.Quantity) / 100);
            double points = isLast ? orderDetail.SubTotalPoints2 : Convert.ToDouble(Math.Floor(orderDetail.SubTotalPoints * backQuantity / orderDetail.Quantity));
            return new Tuple<double, double>(price, points);
        }

        /// <summary>
        /// 定制单取消（分销相关） 
        /// </summary>
        /// <param name="returnOrder"></param>
        public void CancemDrpOrderReturn(ReturnOrder returnOrder)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                List<DrpOrderReturn> drpOrderReturns = work.DrpOrderReturnRep.GetList(x => x.RefReturnID == returnOrder.ID).ToList();
                if (drpOrderReturns.Count == 0) { return; }
                var orderItemIds = drpOrderReturns.Select(x => x.OrderItemID).ToList();
                List<DrpOrderItem> drpOrderItems = work.DrpOrderItemRep.GetList(x => orderItemIds.Contains(x.ID)).ToList();
                var returnOrderIds = drpOrderReturns.Select(x => x.ID).ToList();
                List<DrpCharge> drpCharges = work.DrpChargeRep.GetList(x => orderItemIds.Contains(x.OrderItemID) & returnOrderIds.Contains(x.ID)).ToList();
                foreach (var item in drpOrderReturns)
                {
                    DrpOrderItem drpOrderItem = drpOrderItems.FirstOrDefault(x => x.ID == item.OrderItemID);
                    if (drpOrderItem == null) { continue; }
                    var drpChargeList = drpCharges.Where(x => x.ReturnID == item.ID && x.OrderItemID == item.OrderItemID).ToList();

                    //更新 drpOrderItem
                    drpOrderItem.UpdateTime = DateTime.Now;
                    drpOrderItem.ReturnQuantity -= item.Quantity;
                    drpOrderItem.ReturnAmount -= drpChargeList.Sum(x => x.Amount);
                    work.DrpOrderItemRep.Update(drpOrderItem);

                    // 删除 drp记录
                    foreach (var drpCharge in drpChargeList)
                    {
                        drpCharge.IsDelete = true;
                        drpCharge.UpdateTime = DateTime.Now;
                        work.DrpChargeRep.Update(drpCharge);
                    }

                    //删除 drpOrderReturn记录
                    item.IsDelete = true;
                    item.UpdateTime = DateTime.Now;
                    work.DrpOrderReturnRep.Update(item);

                }
                work.Save();
            }


        }


        /// <summary>
        /// 获取寄送配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopID"></param>
        /// <param name="depositUniqueID"></param>
        /// <returns></returns>
        public DepositItem GetDepositConfigItem(long mallId, long shopID, string depositUniqueID)
        {
            var deopsiteConfig = depositConfigRep.GetConfigByShopID(mallId, shopID);
            if (deopsiteConfig == null)
            {
                return null;
            }
            return deopsiteConfig.Items.FirstOrDefault(x => x.UniqueID == depositUniqueID);
        }

        /// <summary>
        /// 获取分销比例
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="request"></param>
        /// <param name="orderConfirmProductList"></param>
        /// <returns></returns>
        public async Task<Result<decimal>> GetDistributeRate(long mallID, long uid, COrderConfirmRequest request, List<COrderConfirmProductSModel> orderConfirmProductList)
        {

            var result = new Result<decimal>();
            var productModelList = orderConfirmProductList.GroupBy(t => t.PropertyValueIds).Select(t => new InventoryProductModel
            {
                ProductID = t.FirstOrDefault().ProductID,
                Quantity = t.Sum(c => c.Quantity),
                RefSkuID = t.FirstOrDefault().PropertyValueIds,
                UserCode = request.DistributCode
            }).ToList();
            var res = await DistributeRateService.GetInstance.Execute(new DistributeRateRequest
            {
                CustomerID = uid,
                ProjectID = mallID,
                UserCode = request.DistributCode,
                Products = productModelList,
            }, mallID, mallID.ToString());
            result.Code = res.BizCode != 1 ? CodeEnum.Error : CodeEnum.Success;
            result.Data = res?.Data?.Products.Where(x => x.DistributorInfo != null).Sum(x => x.DistributorInfo.BkgeRate) ?? 0;
            result.Data += (res.Data?.PlatformInfo?.BkgeRate ?? 0) + (res.Data?.PlatformInfo?.PkgSvcRate ?? 0) + (res.Data?.PlatformInfo?.ReBkgeRate ?? 0);
            return result;

        }


        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<CustomOrder> GetCustomOrderByTradeID(long tradeID, long uid)
        {
            return customOrderRep.GetList(x => x.OrderTradeID == tradeID && x.UID == uid && x.Status == Status.Normal);
        }

        /// <summary>
        /// 下线打款订单确认汇款
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tradeID"></param>
        /// <param name="uid"></param>
        public Result ConfirmRemit(long mallID, long tradeID, long uid)
        {
            var result = new Result();
            if (!OrderRep_Redis.LockeTake(tradeID, "ConfirmRemit_FORCE", 1))
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "操作中，请勿重复提交";
                return result;
            }
            bool lockedForce = OrderRep_Redis.LockeTake(tradeID, "OS_FORCE_ConfirmRemit", 5);
            if (!lockedForce)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "操作中，请勿重复提交";
                return result;
            }
            var orderList = CustomOrderBusiness.GetInstance.GetCustomOrderByTradeID(tradeID, uid);
            if (orderList.Count == 0)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "未查到订单信息";
                return result;
            }
            var upPayTask = OrderBusiness.GetInstance.GetUnPayTasks(orderList.Select(x => x.OrderID).ToList());
            //确认打款后 72小时 后再自动取消退款
            OrderBusiness.GetInstance.UpdateUnPayOrderCancelTask(upPayTask.Select(x => x.ID).ToList(), DateTime.Now.AddDays(3));
            customOrderRep.UpdateMany(x => x.MallID == mallID && x.OrderTradeID == tradeID,
                x => x.Set(t => t.RemitStatus, RemitStatusEnum.UnAudit).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.UpdatorID, uid));
            OrderRep_Redis.LockRelease(tradeID, "OS_FORCE_ConfirmRemit");
            return result;
        }


        /// <summary>
        /// 顺丰下单预检查
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<Result> AddressCheck(AddressCheckRequest request, long userID)
        {
            SfOrderPreCheckRequest tRequest = ModelConverter.ConvertObject<AddressCheckRequest, SfOrderPreCheckRequest>(request);
            tRequest.UserID = userID;
            ERPBase<object> sfCheckResponse = await SfOrderPreCheckService.GetInstance.Execute(tRequest, request.MallID, request.OrderID.ToString());
            //只有因为疫情导致的异常才会返回，否则是正常
            if (sfCheckResponse.BizCode == (int)CodeEnum.OrderReceiveAddressAffected)
            {
                return new Result() { Code = (CodeEnum)sfCheckResponse.BizCode, Message = sfCheckResponse.Msg };
            }

            return new Result();
        }


        /// <summary>
        /// 员工代下单获取相关数据
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <param name="customConfigList"></param>
        /// <param name="result"></param>
        /// <param name="act"></param>
        /// <returns></returns>
        private async Task<Result<SortedDictionary<string, ChooseProductBModel>, CDeliverTypeEnum, string, List<CustomActivity>, List<CustomConfig>>> GetStaffOrderData(long mid, COrderConfirmRequest request, long uid)
        {
            Result<SortedDictionary<string, ChooseProductBModel>, CDeliverTypeEnum, string, List<CustomActivity>, List<CustomConfig>> result = new Result<SortedDictionary<string, ChooseProductBModel>, CDeliverTypeEnum, string, List<CustomActivity>, List<CustomConfig>>();
            //员工代下单 仅支持邮寄
            result.Data2 = CDeliverTypeEnum.Logistics;
            var checkRessult = CustomTitleBusiness.GetInstance.CheckTitleData(mid, new List<long> { request.TitleID }, new List<long> { request.WineLabelId }, new List<long> { request.WineLabelBackId });
            if (checkRessult.Code != CodeEnum.Success)
            {
                result.Code = checkRessult.Code;
                result.Message = checkRessult.Message;
                if (checkRessult.Code == CodeEnum.TitleOffLine)
                {
                    result.Message = "主题已下架，请重新下单";
                }
                return result;
            }

            var res = await GetStaffCustomDetailService.GetInstance.Execute(new GetStaffCustomDetailRequest { CustomerID = uid, CustomNbr = request.DistributOrderNo, ProjectID = mid, UserCode = request.DistributCode }, mid, request.DistributOrderNo);
            if (res.BizCode != 1)
            {
                //1001 用户登录信息不统一
                result.Code = res.BizCode == 1001 ? CodeEnum.UserTokenIsError : CodeEnum.Error;
                result.Message = res.Msg;
                return result;
            }
            var productIds = res.Data.Select(x => x.ProductID).Distinct().ToList();
            var acts = customActivityRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal && x.IsOnline);
            if (acts == null || acts.Count == 0)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "当前活动已下线";
                return result;
            }
            var _actIds = acts.Select(x => x.ID).ToList();
            var customConfigList = customConfigRep.GetList(x => _actIds.Contains(x.ActID) && x.Status == Status.Normal);
            customConfigList.AddRange(GetCustomConfigsByTitleIds(mid, new List<long> { request.TitleID }));
            customConfigList = customConfigList.Distinct(x => x.ID).ToList();

            result.Data = GetData(request, res.Data, acts.FirstOrDefault(), customConfigList);
            result.Data4 = acts;
            result.Data5 = customConfigList;
            return result;
        }



        /// <summary>
        /// 组装代下单数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="models"></param>
        /// <param name="act"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private SortedDictionary<string, ChooseProductBModel> GetData(COrderConfirmRequest request, List<GetStaffCustomDetailModel> models, CustomActivity act, List<CustomConfig> customConfigList)
        {
            customConfigList = customConfigRep.GetList(x => act.ID == x.ActID && x.Status == Status.Normal);
            customConfigList.AddRange(GetCustomConfigsByTitleIds(act.MallID, new List<long> { request.TitleID }));
            customConfigList = customConfigList.Distinct(x => x.ID).ToList();
            var data = new SortedDictionary<string, ChooseProductBModel>();
            var productSpecs = new List<ProductSpec>();
            var skuIds = models.Select(x => x.RefSkuID).Distinct().ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                productSpecs = work.ProductSpecRep.GetList(x => skuIds.Contains(x.PropertyValueIds) && x.Status == Status.Normal).ToList();
            }
            foreach (var item in models)
            {
                string key = $"{item.ProductID}_{item.RefSkuID}";
                if (data.ContainsKey(key))
                {
                    data[key].BuyQuantity += item.Quantity;
                    continue;
                }
                var splitStr = request.PropertyValueIds.Split(',');
                long wineBodyId = 0;
                if (splitStr.Count() > 0)
                {
                    long.TryParse(splitStr[0], out wineBodyId);
                }
                var model = new ChooseProductBModel
                {
                    ProductID = item.ProductID,
                    PropertyValueIds = item.RefSkuID,
                    BuyQuantity = item.Quantity,
                    WCFont = request.WCFont,
                    WishTitle = request.WishTitle,
                    WineLabelBackID = request.WineLabelBackId,
                    WineLabelID = request.WineLabelId,
                    WineWishID = 0,
                    WishContent = request.WishContent,
                    WTFont = request.WTFont,
                    WCFontSize = request.WCFontSize,
                    Property1ValueID = long.Parse(item.RefSkuID.Split(',')[0]),
                    Property2ValueID = long.Parse(item.RefSkuID.Split(',')[1]),
                    PropertyValueNames = productSpecs.FirstOrDefault(x => x.PropertyValueIds == item.RefSkuID)?.PropertyValueNames ?? "",
                    ActType = act.ActType,
                    TitleConfigID = request.TitleID,
                    TitleTemplateID = request.TitleTemplateID,
                    WCTextAlign = request.WCTextAlign,
                    WCVerticalAlign = request.WCVerticalAlign,
                    BackupField1 = request.TitleImg,
                    BackupField2 = request.ContentImg,
                    BottleType = customConfigList.FirstOrDefault(x => x.PropertyValueID == wineBodyId && x.Type == CustomConfigType.WineBody)?.Property4 ?? ""
                };

                data.Add(key, model);
            }
            return data;
        }


        /// <summary>
        /// 员工代下单库存 即为接口获取到的数量
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private List<StockDto> GetStaffStock(SortedDictionary<string, ChooseProductBModel> data)
        {
            var productSpecs = data.Select(x => x.Value).ToList();
            return (from b in productSpecs
                    group b by b.PropertyValueIds into gp
                    select new StockDto
                    {
                        ProductID = gp.FirstOrDefault().ProductID,
                        PropertyValueIds = gp.Key,
                        Stock = gp.Sum(t => t.BuyQuantity)
                    }).ToList();
            throw new NotImplementedException();
        }


        /// <summary>
        /// 员工代下单价格组装
        /// </summary>
        /// <param name="specList"></param>
        /// <param name="specExpensesList"></param>
        /// <param name="staffCustomModels"></param>
        private void CheckStaffModel(List<ProductSpecBModel> specList, List<ProductSpecExpenses> specExpensesList, List<GetStaffCustomDetailModel> staffCustomModels)
        {
            foreach (var item in staffCustomModels)
            {
                var spec = specList.FirstOrDefault(x => x.PropertyValueIds == item.RefSkuID);
                spec.StoreCount = item.Quantity;
                var specExp = specExpensesList.FirstOrDefault(x => x.ProductSpecID == spec.ID);
                specExp.SumPrice = item.Price;
                specExp.CostPrice = item.Price;
            }
        }

        /// <summary>
        /// 获取预览图片
        /// </summary>
        /// <param name="prePhotos"></param>
        /// <param name="bottleType"></param>
        /// <returns></returns>
        public string GetPrePhoto(Tuple<string, string> prePhotos, string bottleType, string defaulrImgUrl)
        {
            var photo = prePhotos.Item1;
            if (bottleType == BottleType.liquor_gold.ToString())
            {
                photo = prePhotos.Item2;
            }
            if (string.IsNullOrWhiteSpace(photo)) {
                return defaulrImgUrl;
            }
            return photo;
        }
    }

}
