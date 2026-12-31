using Mall.Entity;
using Mc.Mall.Enum;
using MallCoo.Framework.MongoDB;
using Mc.Util;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Order;
using ShoppingMall.ClientApp.ServiceModel.Custom.Order.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static MongoDB.Driver.WriteConcern;

namespace ShoppingMall.ClientApp.Service.Custom
{
    /// <summary>
    /// 定制单
    /// </summary>
    public class CustomOrderService
    {
        #region GetInstance

        private static Lazy<CustomOrderService> _instance = new Lazy<CustomOrderService>(() => new CustomOrderService());
        public static CustomOrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private OrderService orderService;

        public CustomOrderService()
        {
            orderService = new OrderService();
        }

        #region 仓储

        /// <summary>
        /// 定制订单 仓储实例
        /// </summary>
        private CustomOrderRepository CustomOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制订单明细 仓储实例
        /// </summary>
        private CustomOrderDetailRepository CustomOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();


        /// <summary>
        /// 定制单明细 仓储实例
        /// </summary>
        private OrderCustomizeDetailRepository OrderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        private OrderPromotionDetailRepository OrderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        /// <summary>
        /// 购物车
        /// </summary>
        private DShoppingCartRepository dShoppingCartRep => RepositoryContainer.Resolve<DShoppingCartRepository>();
        #endregion

        #region 订单确认

        /// <summary>
        /// 订单确认
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="isNew">是否是新版本</param>
        /// <returns></returns>
        public async Task<ResponseModel<COrderConfirmResponse>> OrderConfirm(COrderConfirmRequest request, long mid, long uid)
        {
            ///data ：商品信息集合
            ///data2：用户收货地址
            ///data3：商品与运费模板集合键值对
            ///data4：是否为自提商品
            ResponseModel<COrderConfirmResponse> response = new ResponseModel<COrderConfirmResponse>();

            //经销商自购不能走购物车
            if (request.SelfBuy && string.IsNullOrEmpty(request.PropertyValueIds) && request.COrderID == 0)
            {
                response.Code = CodeEnum.ParameterError;
                response.Message = "参数错误";
                return response;
            }

            List<DShoppingCart> shoppingCarts = new List<DShoppingCart>();
            var result = await CustomOrderBusiness.GetInstance.OrderConfirm(request, mid, uid);
            if (result.Code != CodeEnum.Success)
            {
                response.Code = result.Code;
                response.Message = result.Message;
                return response;
            }
            shoppingCarts = result.Data.Item1.ShoppingCarts;
            CDeliverTypeEnum deliverType = result.Data.Item1.DeliverType;
            string depositUniqueID = result.Data.Item1.DepositUniqueID;
            int customDays = result.Data.Item1.CustomDays;
            COrderConfirmResponse orderConfirmModel = new COrderConfirmResponse();
            orderConfirmModel.OrderPromotionSModelList = new List<PromotionItemModel>();
            orderConfirmModel.OrderConfirmProductList = Convert2OrderConfirmModel(result.Data.Item1.ProductBModels);
            orderConfirmModel.ProductStockList = result.Data.Item2;
            orderConfirmModel.ProductLimitList = result.Data.Item3;
            orderConfirmModel.DeliverType = deliverType;
            orderConfirmModel.DepositUniqueID = depositUniqueID;
            //获取该商品对应的商户名称
            List<long> shopids = orderConfirmModel.OrderConfirmProductList.Select(x => x.ShopID).ToList();
            List<Shop> shopList = ShopBusiness.GetInstance.GetListByIds(shopids, mid);

            //获取该商品对应的渠道名称
            List<long> channelids = orderConfirmModel.OrderConfirmProductList.Select(x => x.ChannelID).ToList();
            List<ProductChannel> channelList = new List<ProductChannel>();
            using (UnitOfWork work = new UnitOfWork())
            {
                channelList = work.ProductChannelRep.GetListByIds(channelids);
            }

            foreach (var p in orderConfirmModel.OrderConfirmProductList)
            {
                Shop shop_B = shopList.FirstOrDefault(x => x.ID == p.ShopID);
                p.ShopName = shop_B?.Name;

                List<ProductChannel> channelList_B = channelList.Where(x => x.ID == p.ChannelID).ToList();
                if (channelList_B != null && channelList_B.Count > 0) { p.ChannelName = channelList_B[0].Name; }

            }
            orderConfirmModel.UserAddressModel = ModelConverter.ConvertObject<UserAddress, OrderConfirmUserAddressSModel>(result.Data.Item1.UserAddress);
            orderConfirmModel.OrderConfirmDeliverList = BusinessModelHelper.ConvertToListWithOrderConfirmDeliverAllSModel(result.Data.Item1.DeliverBModelDict);

            orderConfirmModel.OrderConfirmJudgeSModel = ModelConverter.ConvertObject<OrderConfirmJudgeBModel, OrderConfirmJudgeSModel>(result.Data.Item1.OrderConfirmJudgeBModel);

            // 订单来源
            //购物车过来
            orderConfirmModel.Source = request.ShoppingCartIds?.Count > 0 ? 1 : 2;

            //经销商自下单库存相关处理
            ResponseModel res = await GetAgentStock(mid, uid, orderConfirmModel, request);
            if (res.Code != CodeEnum.Success)
            {
                response.Code = res.Code;
                response.Message = res.Message;
                return response;
            }

            await GetDrpStock(mid, uid, orderConfirmModel, request, shoppingCarts);

            //计算商品折扣与优惠
            GetProductPromotion(mid, uid, orderConfirmModel, request.SelfBuy, request.DistributOrderNo);

            #region 商场基配置(友情提示文案)
            var config = MallConfigBusiness.GetInstance.GetByMallID(mid) ?? new ShoppingMall.Entity.MallConfig();

            orderConfirmModel.ReminderText = config.ReminderText;
            orderConfirmModel.Config = new ConfigResponse();
            orderConfirmModel.Config.SupportInvoice = config.IsSupportInvoice;

            //如全部都是虚拟商品则不支持开票
            if (config.IsSupportInvoice)
            {
                var tup = ShopBaseConfigBusiness.GetInstance.SupportInvoice(new List<long> { mid }, shopids);
                orderConfirmModel.Config.SupportInvoice = tup.Item1;
                orderConfirmModel.Config.SupportVATInvoice = tup.Item2;
                orderConfirmModel.Config.VATInvoiceTips = ShoppingMall.Web.Util.DataDict.VATInvoiceTips;
            }
            #endregion
            orderConfirmModel.CustomDays = customDays;
            response.Code = result.Code;
            response.Message = result.Message;
            response.Data = orderConfirmModel;
            response.Data.BonusRate = config.ProductBonus;
            response.Data.PriceRate = config.ProductMoney;
            response.Data.OpenOfflineRemit = true;//都支持线下支付
            response.Data.ActType = result.Data.Item1.ActType;
            response.Data.ShowCouponModule = GetShowConponModule(response.Data.ActType, request.DistributOrderNo);
            response.Data.ShowIntegralModule = GetShowIntegralModule(response.Data.ActType, request.DistributOrderNo);
            if (response.Data.ActType == ActTypeEnum.TastWineBoxDeposit || response.Data.ActType == ActTypeEnum.TastWineBox || response.Data.ActType == ActTypeEnum.TasteWine)
            {
                response.Data.OpenOfflineRemit = false;
            }
            //押金不支持开票
            if (response.Data.ActType == ActTypeEnum.TastWineBoxDeposit)
            {
                response.Data.Config.SupportInvoice = false;
                ResponseModel checkRes = await CustomService.GetInstance.CheckEligibility(mid, uid);
                if (checkRes.Code != Code.CodeEnum.Success)
                {
                    response.Code = checkRes.Code;
                    response.Message = checkRes.Message;
                    return response;
                }
            }
            //品鉴酒不支持开发票
            else if (response.Data.ActType == ActTypeEnum.TasteWine)
            {
                response.Data.Config.SupportInvoice = false;
            }
            return response;
        }

        /// <summary>
        /// 是否展示优惠券组件
        /// </summary>
        /// <param name="actType"></param>
        /// <returns></returns>
        private bool GetShowConponModule(ActTypeEnum actType, string distributOrderNo)
        {
            var isShow = actType == ActTypeEnum.Normal || actType == ActTypeEnum.Creation || actType == ActTypeEnum.TasteWine || actType == ActTypeEnum.TastWineBox;
            //如是员工代下单 则不展示相关组件
            if (!string.IsNullOrWhiteSpace(distributOrderNo))
            {
                isShow = false;
            }
            return isShow;
        }

        /// <summary>
        /// 是否展示积分抵扣组件
        /// </summary>
        /// <param name="actType"></param>
        /// <returns></returns>
        private bool GetShowIntegralModule(ActTypeEnum actType, string distributOrderNo)
        {
            var isShow = actType == ActTypeEnum.Normal || actType == ActTypeEnum.Creation || actType == ActTypeEnum.TastWineBox;
            // 如是员工代下单 则不展示相关组件
            if (!string.IsNullOrWhiteSpace(distributOrderNo))
            {
                isShow = false;
            }
            return isShow;
        }


        /// <summary>
        /// 判断是否可以线下支付
        /// </summary>
        /// <param name="request"></param>
        /// <param name="orderConfirmProductList"></param>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [Obsolete]
        private async Task<bool> OpenOfflineRemit(COrderConfirmRequest request, List<COrderConfirmProductSModel> orderConfirmProductList, long mid, long uid)
        {
            var config = PayConfigBusiness.GetInstance.GetPayConfig(mid);
            if (config == null)
            {
                return false;
            }
            var res = await CustomOrderBusiness.GetInstance.GetDistributeRate(mid, uid, request, orderConfirmProductList);
            if (res.Code != CodeEnum.Success)
            {
                return false;
            }

            return res.Data == 0;
        }




        /// <summary>
        /// 获取库存
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="orderConfirmModel"></param>
        /// <param name="request"></param>
        /// <param name="shoppingCarts"></param>
        /// <returns></returns>
        private async Task GetDrpStock(long mid, long uid, COrderConfirmResponse orderConfirmModel, COrderConfirmRequest request, List<DShoppingCart> shoppingCarts)
        {
            if (request.SelfBuy || !string.IsNullOrWhiteSpace(request.DistributOrderNo)) { return; }
            if ((request.ShoppingCartIds == null || request.ShoppingCartIds.Count == 0) && string.IsNullOrEmpty(request.DistributCode))
            {
                return;
            }
            await YODBusiness.GetInstance.GetDrpStock(mid, uid, orderConfirmModel, request, shoppingCarts);
        }



        /// <summary>
        /// 经销商库存
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="orderConfirmModel"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<ResponseModel> GetAgentStock(long mid, long uid, COrderConfirmResponse orderConfirmModel, COrderConfirmRequest request)
        {
            var response = new ResponseModel();
            if (!request.SelfBuy)
            {
                return response;
            }
            ResponseModel res = await YODBusiness.GetInstance.GetAgentStock(mid, uid, orderConfirmModel, request.SelfBuy, request.DistributCode);
            if (res.Code != CodeEnum.Success)
            {
                response.Code = res.Code;
                response.Message = res.Message;
                return response;
            }
            var resPlateformRateRes = await YODBusiness.GetInstance.GetPlateformRate(mid, uid);
            if (resPlateformRateRes.Code != CodeEnum.Success)
            {
                response.Code = res.Code;
                response.Message = res.Message;
                return response;
            }
            orderConfirmModel.BkgeRate = resPlateformRateRes.Data.BkgeRate;
            orderConfirmModel.PkgSvcRate = resPlateformRateRes.Data.PkgSvcRate;
            orderConfirmModel.ReBkgeRate = resPlateformRateRes.Data.GetReBkgeRate();
            return response;
        }

        private void GetProductPromotion(long mid, long uid, COrderConfirmResponse orderConfirmModel, bool selfBuy, string distributOrderNo)
        {
            //经销商自购 不计算会员折扣价与相关的优惠
            if (selfBuy)
            {
                orderConfirmModel.OrderPromotionSModelList.Add(new PromotionItemModel
                {
                    PromotionType = PromotionCatetory.AgentNone,
                    PromotionName = "自用提货",
                    PromotionPrice = orderConfirmModel.OrderConfirmProductList.Sum(x => x.SumPrice),
                });
                return;
            }
            if (!string.IsNullOrWhiteSpace(distributOrderNo))
            {
                orderConfirmModel.OrderPromotionSModelList.Add(new PromotionItemModel
                {
                    PromotionType = PromotionCatetory.StaffNone,
                    PromotionName = "自用提货（员工代下单）",
                    PromotionPrice = orderConfirmModel.OrderConfirmProductList.Sum(x => x.SumPrice * x.Quantity),
                });
                return;
            }
            #region 商品折扣价格计算
            var ppdRateBModelList = ModelConverter.ConvertObject<List<COrderConfirmProductSModel>, List<ProductPriceDiscountRateBModel>>(orderConfirmModel.OrderConfirmProductList);
            OrderBusiness.GetInstance.ProductPriceRate(mid, uid, ppdRateBModelList);
            for (int i = 0; i < orderConfirmModel.OrderConfirmProductList.Count; i++)
            {
                var confirmProduct = orderConfirmModel.OrderConfirmProductList[i];
                confirmProduct.ProductSpecPrice2 = ppdRateBModelList[i].ProductSpecPrice2;
                confirmProduct.ProductSpecBonus2 = ppdRateBModelList[i].ProductSpecBonus2;
                confirmProduct.DiscountPrice = ppdRateBModelList[i].DiscountPrice;
                confirmProduct.DiscountBonus = ppdRateBModelList[i].DiscountBonus;
                if (ppdRateBModelList[i].CardLevelDRConfig != null) { confirmProduct.DiscountRate = ppdRateBModelList[i].CardLevelDRConfig.DiscountRate; }
            }
            #endregion

            #region 计算不同优惠总金额 便于前端展示（暂时只有会员等级优惠）
            orderConfirmModel.OrderPromotionSModelList.AddRange(ConverToListWithOrderProductSModel(orderConfirmModel.OrderConfirmProductList));

            #endregion
        }



        /// <summary>
        /// 优惠信息
        /// </summary>
        /// <param name="dataList"></param>
        /// <returns></returns>
        private List<PromotionItemModel> ConverToListWithOrderProductSModel(List<COrderConfirmProductSModel> dataList)
        {
            ///暂时只有会员等级金额会在确认页面预先显示优惠的金额
            var list = new List<PromotionItemModel>();
            if (dataList != null && dataList.Count > 0)
            {
                var oPSM = new PromotionItemModel();
                oPSM.PromotionType = PromotionCatetory.Member;
                foreach (var item in dataList)
                {
                    oPSM.PromotionPrice += (item.ProductSpecPrice - item.ProductSpecPrice2) * item.Quantity;
                    oPSM.PromotionPoints += item.DiscountBonus * item.Quantity;
                }
                oPSM.PromotionName = PromotionCatetory.Member.GetDescription();
                if (oPSM.PromotionPrice > 0 || oPSM.PromotionPoints > 0)
                {
                    list.Add(oPSM);
                }
            }
            return list;
        }

        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="bModelList"></param>
        /// <returns></returns>
        private List<COrderConfirmProductSModel> Convert2OrderConfirmModel(List<COrderConfirmProductBModel> bModelList)
        {
            var list = new List<COrderConfirmProductSModel>();
            foreach (var bModel in bModelList)
            {
                var sModel = new COrderConfirmProductSModel()
                {
                    ProductImage = bModel.ImgUrl,
                    ProductID = bModel.Product.ID,
                    ProductName = bModel.Product.Name,
                    ShopID = bModel.Product.ShopID,
                    ChannelID = bModel.Product.ChannelID,
                    ProductSpecID = bModel.ProductSpec.Item1.ID,
                    PropertyValueIds = bModel.ProductSpec.Item1.PropertyValueIds,
                    PropertyValueNames = bModel.ProductSpec.Item1.PropertyValueNames,
                    Quantity = bModel.Quantity,
                    ProductSpecPrice = bModel.ProductSpec.Item2.Price,
                    SumPrice = bModel.ProductSpec.Item2.SumPrice,
                    MarketPrice = bModel.ProductSpec.Item2.MarketPrice,
                    ProductSpecBonus = bModel.ProductSpec.Item2.Points,
                    ExpensesType = bModel.Product.ExpensesType,
                    IsOpenCLDiscount = bModel.Product.IsOpenCLDiscount,
                    IsSBDTime = bModel.Product.IsSBDTime,
                    WTFont = bModel.WTFont,
                    WCFont = bModel.WCFont,
                    WishTitle = bModel.WishTitle,
                    WishContent = bModel.WishContent,
                    WineLabelBackID = bModel.WineLabelBackID,
                    WineLabelID = bModel.WineLabelID,
                    WineWishID = bModel.WineWishID,
                    Property1ValueID = bModel.Property1ValueID,
                    Property2ValueID = bModel.Property2ValueID,
                    Property1Name = bModel.Property1Name,
                    Property2Name = bModel.Property2Name,
                    WineLabelName = bModel.WineLabelName,
                    TitleImg = bModel.TitleImg,
                    ContentImg = bModel.ContentImg,
                    WCFontSize = bModel.WCFontSize,
                    ActType = bModel.ActType,
                    TitleConfigID = bModel.TitleConfigID,
                    TitleTemplateID = bModel.TitleTemplateID,
                    WCTextAlign = bModel.WCTextAlign,
                    WCVerticalAlign = bModel.WCVerticalAlign

                };
                sModel.DeliverTypeList = new List<Enum.DeliverType>() { Enum.DeliverType.Logistics };
                list.Add(sModel);
            }
            return list;
        }

        #endregion

        #region 订单提交

        /// <summary>
        ///订单提交接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<OrderSubmitInfoSModel>> OrderSubmit(COrderSubmitRequest request, long mid, long uid, string completePay_Url, int pay_ExpireMintues, bool isRemit = false)
        {
            ResponseModel<OrderSubmitInfoSModel> result = new ResponseModel<OrderSubmitInfoSModel>();
            //判断是否为返回进入订单确认页面并重复提交订单
            if (request.ProductModelList.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "选购商品信息不存在";
                return result;
            }


            var mallconfig = MallConfigBusiness.GetInstance.GetByMallID(mid);
            if (mallconfig != null && mallconfig.IsStopService)
            {
                result.Code = CodeEnum.Error;
                result.Message = "商家暂时停止商品购买服务，请稍后再试";
                return result;
            }
            //会员等级
            int cardLevel = 0;
            //会员等级名称
            string cardTitle = "";
            //商品配置的会员权限检查 - 仅当立即购买时判断，购物车过来的不做判断(特殊逻辑)
            if (request.ShoppingCartIds == null || request.ShoppingCartIds.Count == 0)
            {
                ResponseModel<Tuple<bool, int, string>> checkVipRightsResponse = OrderBusiness.GetInstance.CheckVipRightsAndLevel(uid, request.ProductModelList[0].ProductID, mid);
                if (checkVipRightsResponse.Code != CodeEnum.Success)
                {
                    result.Code = checkVipRightsResponse.Code;
                    result.Message = checkVipRightsResponse.Message;
                    return result;
                }
                cardLevel = checkVipRightsResponse.Data.Item2;
                cardTitle = checkVipRightsResponse.Data.Item3;
            }
            else
            {
                Tuple<int, string> tuple = OrderBusiness.GetInstance.GetMemberLevel(mid, uid);
                cardLevel = tuple.Item1;
                cardTitle = tuple.Item2;
            }
            if (request.ProductModelList.Any(x => x.DeliverType == Enum.Custom.CDeliverTypeEnum.Logistics))
            {
                request.DepositUniqueID = "";
            }
            if (string.IsNullOrEmpty(request.DepositUniqueID) && request.ProductModelList.Any(x => x.DeliverType == Enum.Custom.CDeliverTypeEnum.Deposit))
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择寄存方式";
                return result;
            }

            //验证定制活动信息
            Result<Tuple<List<CustomActivity>, List<CustomConfig>, DepositConfig>> checkRes = CustomOrderBusiness.GetInstance.CheckCustomActivity(mid, uid, request.ProductModelList.Select(x => x.ProductID).ToList(), request);
            if (checkRes.Code != CodeEnum.Success)
            {
                result.Code = checkRes.Code;
                result.Message = checkRes.Message;
                return result;
            }
            if (isRemit && checkRes.Data.Item1.Exists(x => x.ActType != ActTypeEnum.Creation && x.ActType != ActTypeEnum.Normal))
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前商品不支持线下打款";
                return result;
            }
            if (checkRes.Data.Item1.Exists(x => !x.IsDeposit) && request.ProductModelList.Any(x => x.DeliverType == Enum.Custom.CDeliverTypeEnum.Deposit))
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前存在商品不可以寄存,请重新选择";
                return result;
            }
            var user = UserBusiness.GetInstance.GetByUID(uid, mid);
            //若是寄存 则不需要用户地址
            if (request.ProductModelList.Any(x => x.DeliverType == Enum.Custom.CDeliverTypeEnum.Deposit)) { request.AddrId = null; }
            if ((request.ShoppingCartIds == null || request.ShoppingCartIds.Count == 0) && (checkRes.Data.Item1.FirstOrDefault().ActType == ActTypeEnum.Normal && (request.ProductModelList.Exists(x => string.IsNullOrEmpty(x.TitleImg)) || request.ProductModelList.Exists(x => string.IsNullOrEmpty(x.ContentImg)))))
            {
                result.Code = CodeEnum.Error;
                result.Message = "参数错误";
                return result;
            }
            List<DShoppingCart> shoppingCarts = new List<DShoppingCart>();
            if (request.ShoppingCartIds?.Count > 0)
            {
                var get3DImgResult = GetProduct3DImg(request, checkRes.Data.Item1, uid, mid);
                if (get3DImgResult.Code != CodeEnum.Success)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = get3DImgResult.Message;
                    return result;
                }
                shoppingCarts = get3DImgResult.Data;
            }
            //经销商自用提货不能走购物车
            if (request.SelfBuy && request.ProductModelList.Count > 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = "参数错误";
                return result;
            }

            //经销商自用提货/员工代下单 不能走储存
            if ((request.SelfBuy || !string.IsNullOrWhiteSpace(request.DistributOrderNo)) && request.ProductModelList.Any(x => x.DeliverType == Enum.Custom.CDeliverTypeEnum.Deposit))
            {
                result.Code = CodeEnum.Error;
                result.Message = "参数错误,当前仅支持邮寄";
                return result;
            }
            //经销商自用提货/员工代下单 不支持优惠
            if (request.SelfBuy || !string.IsNullOrWhiteSpace(request.DistributOrderNo)) { request.PromotionData = ""; }
            if (request.ShoppingCartIds == null || request.ShoppingCartIds.Count == 0)
            {
                var response = CustomTitleBusiness.GetInstance.CheckTitleData(mid, request.ProductModelList.Where(x => x.TitleConfigID > 0).Select(x => x.TitleConfigID).ToList(), request.ProductModelList.Where(x => x.TitleConfigID > 0).Select(x => x.WineLabelId).ToList(), request.ProductModelList.Where(x => x.TitleConfigID > 0).Select(x => x.WineLabelBackId).ToList());
                if (response.Code != CodeEnum.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }
            }
            if (checkRes.Data.Item1.Exists(x => x.ActType == ActTypeEnum.TastWineBoxDeposit))
            {
                ResponseModel check_Res = await CustomService.GetInstance.CheckEligibility(mid, uid);
                if (checkRes.Code != Code.CodeEnum.Success)
                {
                    result.Code = check_Res.Code;
                    result.Message = check_Res.Message;
                    return result;
                }
            }
            var res = await CustomOrderBusiness.GetInstance.OrderSubmit(request, mid, uid, mallconfig, user, checkRes.Data.Item1, checkRes.Data.Item2, checkRes.Data.Item3, shoppingCarts, completePay_Url, pay_ExpireMintues, cardLevel, cardTitle, isRemit);
            result.Code = res.Code;
            result.Message = res.Message;
            result.Data = BusinessModelHelper.ConvertToOrderSubmitInfoSModel(res.Data);
            return result;
        }



        /// <summary>
        /// 购物车获取相关3d图片
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <returns></returns>
        private Result<List<DShoppingCart>> GetProduct3DImg(COrderSubmitRequest request, List<CustomActivity> customActivities, long uid, long mid)
        {
            var result = CustomOrderBusiness.GetInstance.CheckCartData(mid, request.ShoppingCartIds, uid);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }

            var customPhotos = CustomPhotoBusiness.GetInstance.GetPhotos(mid, request.ShoppingCartIds, new List<CustomPhotoType> {
            CustomPhotoType.Cart_WishContent,
            CustomPhotoType.Cart_WishTitle
            });
            foreach (var item in result.Data)
            {
                var act = customActivities.FirstOrDefault(x => x.ProductID == item.ProductID);
                if (act.ActType == ActTypeEnum.Creation) { continue; }
                var photos = customPhotos.Where(x => x.RID == item.ID).ToList();
                if (photos.Count < 2)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "参数错误";
                    return result;
                }
                var m = request.ProductModelList.FirstOrDefault(x => x.ProductID == item.ProductID && x.PropertyValueIds == item.PropertyValueIds
                && x.WineLabelId == item.WineLabelID && x.WineLabelBackId == item.WineLabelBackID && x.WineWishId == item.WineWishID
                && x.WishTitle == item.WishTitle && x.WishContent == item.WishContent && x.WTFont == item.WTFont && x.WCFont == item.WCFont);
                if (m == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "参数错误";
                    return result;
                }
                m.TitleImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Cart_WishTitle).Url;
                m.ContentImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Cart_WishContent).Url;
            }
            return result;
        }


        #endregion

        #region 订单发货

        /// <summary>
        /// 订单确认收货
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel OrderReceipt(OrderReceiptRequest request, long mallId, long uid)
        {
            var result = new ResponseModel();
            if (request.COrderID <= 0 || mallId <= 1000)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var user = UserBusiness.GetInstance.GetByUID(uid, mallId);
            return CustomOrderBusiness.GetInstance.OrderReceipt(request, mallId, uid, user.Name);
        }
        #endregion

        /// <summary>
        /// 获取订单商品3D预览数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetOrderPreDataModel> GetPreData(GetOrderPreDataRequest request)
        {
            var result = new ResponseModel();
            if (request.COrderDetailID <= 0 || request.MallID <= 1000)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误";
            }
            return CustomOrderBusiness.GetInstance.GetPreData(request);
        }

        /// <summary>
        /// 个人中心订单统计--显示红点的逻辑与定制单列表的逻辑不一样
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<GetOrderStatisticsModel> GetOrderStatistics(long mallID, long uid)
        {
            var result = new ResponseModel<GetOrderStatisticsModel>();
            result.Data = new GetOrderStatisticsModel();
            var orderList = CustomOrderBusiness.GetInstance.GetOrderByOrderStatus(mallID, uid, cOrderStatusList);
            result.Data.UnPay = orderList.Count(x => x.COrderStatus == COrderStatus.UnPay);
            result.Data.UnSend = orderList.Count(x => x.COrderStatus == COrderStatus.UnSend);
            result.Data.UnReceipt = orderList.Count(x => x.COrderStatus == COrderStatus.Send);
            result.Data.SaleAfter = orderList.Count(x => x.COrderStatus == COrderStatus.Refunding || x.COrderStatus == COrderStatus.SaleAftering);
            result.Data.Deposit = WineCellarBusiness.GetInstance.GetDepositTotal(mallID, uid);
            return result;
        }


        /// <summary>
        /// 订单统计需要的订单状态
        /// </summary>
        private static List<COrderStatus> cOrderStatusList = new List<COrderStatus>
        {
               COrderStatus.SaleAftering,
               COrderStatus.Refunding,
               COrderStatus.UnSend,
               COrderStatus.Send,
               COrderStatus.UnPay,
        };


        /// <summary>
        /// 订单列表获取交易曲线图概览数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetOverViewByOrderModel> GetOverView(GetOverViewByOrderRequest request)
        {
            var res = new ResponseModel<GetOverViewByOrderModel>();
            if (request.MallID < 1000 || request.COrderID == 0 || request.COrderDetailID == 0)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            var customOrderDetail = CustomOrderBusiness.GetInstance.GetCustomOrderDetail(request.COrderDetailID);
            if (customOrderDetail == null || customOrderDetail.MallID != request.MallID || customOrderDetail.COrderID != request.COrderID)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            return CustomCurveBussiness.GetInstance.GetOverViewByOrder(customOrderDetail, request.Batch);
        }

        /// <summary>
        /// 订单列表获取 交易曲线图数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetCurveDataModel>> GetCurveData(GetCurveDataByOrderRequest request)
        {
            var res = new ResponseModel<List<GetCurveDataModel>>();
            if (request.MallID < 1000 || request.COrderID == 0 || request.COrderDetailID == 0 || string.IsNullOrWhiteSpace(request.Batch))
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            var customOrderDetail = CustomOrderBusiness.GetInstance.GetCustomOrderDetail(request.COrderDetailID);
            if (customOrderDetail == null || customOrderDetail.MallID != request.MallID || customOrderDetail.COrderID != request.COrderID)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }

            res.Data = CustomCurveBussiness.GetInstance.GetCurveData(customOrderDetail.PropertyValueIds, request.Batch, request.DataType);
            return res;
        }




        /// <summary>
        /// 用户选择优惠券 实时计算价格
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="UID"></param>
        /// <param name="extendIn"></param>
        /// <returns></returns>
        public ResponseModel<CustomPromotionResult> GetPromotionPrice(long mallId, long UID, List<string> vcodes, string extendIn, string discountList, decimal useBonus, string depositUniqueID, int type)
        {
            var resp = new ResponseModel<CustomPromotionResult>();
            try
            {
                resp.Data = new CustomPromotionResult();
                var res = orderService.GetPromotionPrice(mallId, UID, vcodes, extendIn, discountList, memberDiscount: true);
                resp.Data.Promotions = JsonConvert.DeserializeObject<List<PromotionBResponse>>(JsonConvert.SerializeObject(res.Item1));
                resp.Data.Tips = res.Item2;

                var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extendIn);
                var totalPrice = extendInData.ExtendIn_Items?.Sum(x => x.BuyCount * x.Price) ?? 0;
                var shopId = extendInData.ExtendIn_Items.FirstOrDefault().ShopID;
                if (!string.IsNullOrWhiteSpace(depositUniqueID))
                {
                    var depositConfigItem = CustomOrderBusiness.GetInstance.GetDepositConfigItem(mallId, shopId, depositUniqueID);
                    if (depositConfigItem == null)
                    {
                        resp.Code = CodeEnum.Error;
                        resp.Message = "参数错误";
                        return resp;
                    }
                    //下单时 若有免费时长，则需要先给用户免费
                    if (depositConfigItem.FreeDuration == 0)
                    {
                        totalPrice += depositConfigItem.UnitFee * extendInData.ExtendIn_Items.Sum(x => x.BuyCount);
                    }
                }
                totalPrice -= res.Item1.Sum(x => x.PromotionPrice);

                var accountBonus = Convert.ToDecimal(MemberBusiness.GetInstance.GetUserBonus_Real(UID, mallId));
                resp.Data.UserBonus = accountBonus;
                var config = MallConfigBusiness.GetInstance.GetByMallID(mallId);
                if (config == null)
                {
                    resp.Code = CodeEnum.Error;
                    resp.Message = "缺少配置";
                    return resp;
                }
                if (type == 1)
                {
                    if (useBonus > accountBonus)
                    {
                        useBonus = accountBonus;
                    }
                    if (totalPrice <= 0) { return resp; }
                    decimal totalBonus = totalPrice * config.ProductBonus;
                    //向上取整
                    totalBonus = Math.Ceiling(totalBonus);
                    if (totalBonus <= useBonus)
                    {
                        resp.Data.DeductBonus = totalBonus;
                        resp.Data.DeductMoney = totalPrice;
                    }
                    else
                    {
                        resp.Data.DeductBonus = useBonus;
                        resp.Data.DeductMoney = Math.Floor(useBonus * 100M / config.ProductBonus) / 100M;
                    }
                    if (totalPrice < resp.Data.DeductMoney)
                    {
                        resp.Data.DeductMoney = totalPrice;
                    }
                    return resp;
                }
                if (totalPrice <= 0) { return resp; }
                useBonus = totalPrice * config.ProductBonus;
                useBonus = Math.Ceiling(useBonus);
                if (accountBonus < useBonus)
                {
                    useBonus = accountBonus;
                }
                resp.Data.DeductBonus = useBonus;
                resp.Data.DeductMoney = Math.Floor(useBonus * 100 / config.ProductBonus) / 100m;
                if (totalPrice < resp.Data.DeductMoney)
                {
                    resp.Data.DeductMoney = totalPrice;
                }
                return resp;
            }
            catch (Exception ex)
            {

                resp.Code = CodeEnum.Error;
                resp.Message = $"获取失败：{ex.Message}";
                return resp;
            }

        }

        /// <summary>
        /// 获取订单的分销码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cOrderID"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public ResponseModel<GetOrderDistributCodeModel> GetOrderDistributCode(long mallID, long cOrderID, long uid)
        {
            var res = new ResponseModel<GetOrderDistributCodeModel>();
            res.Data = new GetOrderDistributCodeModel();
            var order = CustomOrderBusiness.GetInstance.GetCustomOrder(cOrderID);
            if (order == null)
            {
                return res;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var drpUser = work.DrpUserRep.Get(x => x.UID == order.UID && x.Status == 1 && x.ProjectID == mallID);
                res.Data.DistributCode = drpUser?.Code ?? "";
                res.Data.SelfBuy = order.OrderType == CustomOrderType.SelfBuy;
                res.Data.Type = (int)(drpUser?.Type ?? 0);
            }
            return res;
        }


        #region 物流地址校验
        /// <summary>
        /// 物流地址校验
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<ResponseModel> AddressCheck(AddressCheckRequest request, long userID)
        {
            Result result = await CustomOrderBusiness.GetInstance.AddressCheck(request, userID);
            return new ResponseModel() { Code = result.Code, Message = result.Message };
        }
        #endregion



        /// <summary>
        /// 获取用户订单信息
        /// </summary>
        /// <param name="uID"></param>
        /// <param name="v"></param>
        /// <returns></returns>
        public ResponseModel<List<GetUserOrdersModel>> GetUserOrders(GetUserOrdersRequest request, int count = 10)
        {
            var res = new ResponseModel<List<GetUserOrdersModel>>();
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.UserCode))
            {
                res.Code = CodeEnum.Error;
                res.Message = "参数错误";
                return res;
            }

            var mid = request.MallID;
            long uid = UserInfoBusiness.GetInstance.GetUserNo(request.UserCode);
            if (uid == 0)
            {
                res.Code = CodeEnum.Error;
                res.Message = "参数错误";
                return res;
            }
            res.Data = GetUserOrdersModes(mid, uid, count);

            return res;
        }

        /// <summary>
        /// 获取客户订单列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<GetUserOrdersModel> GetUserOrdersModes(long mid, long uid, int count)
        {
            var list = new List<GetUserOrdersModel>();
            //获取Order集合
            List<CustomOrder> uppayOrderList = GetOrderList(mid, uid, ListOrderStatus.UnPay, count);
            var orderIds = uppayOrderList.Select(x => x.ID).ToList();
            count -= uppayOrderList.GroupBy(x => x.OrderTradeID).Count();
            List<CustomOrder> orderList = GetOrderList(mid, uid, ListOrderStatus.All, count);
            orderIds.AddRange(orderList.Select(x => x.ID).ToList());

            if (orderIds.Count == 0) { return list; }

            List<CustomOrderDetail> orderDetailList = GetOrderDetailList(orderIds);

            //获取对应定制单明细集合
            List<OrderCustomizeDetail> customizeDetailList = OrderCustomizeDetailRep.GetListByOrderIds(orderIds);

            //获取订单对应商品默认图片
            List<ShoppingMall.Entity.Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(orderDetailList.Select(x => x.ProductID), ShoppingMall.Enum.PhotoType.ProductPhoto);

            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(mid, customizeDetailList);
            var _orderIds = orderList.Select(x => x.OrderID).ToList();
            var orderPromotions = OrderPromotionDetailRep.GetList(x => _orderIds.Contains(x.OrderID));
            //获取未支付的订单对应的所有订单交易信息集合
            var orderTradeIds = uppayOrderList.Where(x => x.COrderStatus == COrderStatus.UnPay).Select(x => x.OrderTradeID).Distinct().ToList();
            orderList.AddRange(uppayOrderList);

            //结果集拼接
            list = HandleGetListData(orderList, orderTradeIds, orderDetailList, customizeDetailList, photoList, prePhotos, orderPromotions);
            return list;
        }

        private List<GetUserOrdersModel> HandleGetListData(List<CustomOrder> orderList, List<long> orderTradeIds, List<CustomOrderDetail> orderDetailList, List<OrderCustomizeDetail> customizeDetailList, List<ShoppingMall.Entity.Photo> photoList, Dictionary<string, Tuple<string, string>> prePhotos, List<OrderPromotionDetail> orderPromotions)
        {
            List<GetUserOrdersModel> modelList = new List<GetUserOrdersModel>();

            foreach (CustomOrder order in orderList)
            {
                GetUserOrdersModel model = new GetUserOrdersModel();
                bool isExist = false;
                if (orderTradeIds.Contains(order.OrderTradeID) && modelList.Exists(x => x.OrderTradeID == order.OrderTradeID))
                {
                    isExist = true;
                }
                else
                {
                    model.OrderStatus = CustomOrderInfoService.GetInstance.GetOrderStatusName(order);
                    model.OrderTime = order.CreateTime;
                    model.OrderNo = order.OrderNo;
                }
                model.OrderID = order.ID;
                model.TotalPrice = Convert.ToDecimal(order.TotalPrice);
                model.Promotion = orderPromotions.Where(x => x.OrderID == order.OrderID && x.PromotionItems != null).SelectMany(x => x.PromotionItems).Sum(x => x.SubPromotionPrice);
                //订单对应的所有定制单
                List<OrderCustomizeDetail> customizeOrderListForOrder = customizeDetailList.Where(x => x.COrderID == order.ID).ToList();
                //订单明细拼接
                List<CustomOrderDetail> orderDetailListForOrder = orderDetailList.Where(x => x.COrderID == order.ID).ToList();
                GetOrderDetailModelList(model, orderDetailListForOrder, customizeOrderListForOrder, photoList, prePhotos);

                if (!isExist)
                {
                    GetLogistics(model, order);
                    modelList.Add(model);
                }
                else
                {
                    GetUserOrdersModel modelOld = modelList.FirstOrDefault(x => x.OrderTradeID == order.OrderTradeID);
                    modelOld.TotalPrice = (Convert.ToDecimal(modelOld.TotalPrice) + Convert.ToDecimal(order.TotalPrice));
                    modelOld.Promotion = (Convert.ToDecimal(modelOld.Promotion) + Convert.ToDecimal(model.Promotion));
                    modelOld.OrderItem.AddRange(model.OrderItem);
                }
            }

            return modelList;
        }

        /// <summary>
        /// 获取物流信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="order"></param>
        private void GetLogistics(GetUserOrdersModel model, CustomOrder order)
        {
            if (order.DeliverType != CDeliverTypeEnum.Logistics) { return; }

            model.Logistics = model.Logistics ?? new LogisticsInfo();
            model.Logistics.ShowLogistics = true;
            model.Logistics.ExpressComCode = order.ExpressComCode;
            model.Logistics.ExpressComName = order.ExpressComName;
            model.Logistics.ExpressNumber = order.ExpressNumber;
            model.Logistics.Receiver = order.Receiver;
            model.Logistics.ReceiverPhone = order.ReceiverPhone;
            model.Logistics.SendAddress = $"{order.Province}{order.City}{order.District}{order.Town}{order.ReceiveAddress}";
            model.Logistics.ExpressStatus = string.IsNullOrWhiteSpace(order.ExpressNumber) ? "待发货" : "已发货";
            if (order.COrderStatus == COrderStatus.Accomplished)
            {
                model.Logistics.ExpressStatus = "已收货";
            }
        }

        private void GetOrderDetailModelList(GetUserOrdersModel model, List<CustomOrderDetail> orderDetailList, List<OrderCustomizeDetail> customizeDetailList, List<ShoppingMall.Entity.Photo> photoList, Dictionary<string, Tuple<string, string>> prePhotos)
        {
            if (orderDetailList.Count == 0) { return; }

            model.OrderItem = model.OrderItem ?? new List<UserOrderItem>();
            foreach (var item in orderDetailList)
            {
                UserOrderItem orderDetailModel = new UserOrderItem();
                //商品默认图片
                orderDetailModel.Photo = photoList.FirstOrDefault(x => x.RID == item.ProductID)?.Url;
                orderDetailModel.ProductName = item.ProductName;
                orderDetailModel.Quantity = item.Quantity;
                orderDetailModel.SalePrice = Convert.ToDecimal(item.OrlSalePrice);
                orderDetailModel.TotalPrice = item.Quantity * Convert.ToDecimal(item.OrlSalePrice);
                var splits = item.PropertyValueNames.Split(',');
                orderDetailModel.WineBodyDesc = splits[0];
                orderDetailModel.RelishDesc = splits.Length > 1 ? splits[1] : "";
                //定制单明细
                List<OrderCustomizeDetail> customizeOrderListForOrderDetail = customizeDetailList.Where(x => x.COrderDetailID == item.ID).ToList();
                orderDetailModel.WinesLabelName = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.Property2 ?? "";

                var key = $"{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                if (prePhotos.ContainsKey(key))
                {
                    var wineBody = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineBody) ?? new OrderCustomizeDetail();
                    orderDetailModel.Photo = CustomOrderInfoService.GetInstance.GetPrePhoto(prePhotos[key], wineBody.Property4, orderDetailModel.Photo);
                }

                model.OrderItem.Add(orderDetailModel);
            }
        }

        private List<CustomOrderDetail> GetOrderDetailList(List<long> orderIds)
        {
            return CustomOrderDetailRep.GetListByOrderIds(orderIds);
        }


        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="mallID"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private List<CustomOrder> GetOrderList(long mid, long userID, ListOrderStatus status, int count)
        {
            List<CustomOrder> order;

            switch (status)
            {
                case ListOrderStatus.All: //全部 除了未支付订单
                    order = CustomOrderRep.GetList(x => x.UID == userID && x.MallID == mid && x.COrderStatus != COrderStatus.UnPay, sortExp: x => x.ID, sortType: SortType.Descending, limit: count);
                    break;
                case ListOrderStatus.UnPay:
                    order = CustomOrderRep.GetList(x => x.UID == userID && x.MallID == mid && x.COrderStatus == COrderStatus.UnPay, sortExp: x => x.ID, sortType: SortType.Descending, limit: count);
                    break;
                default:
                    order = new List<CustomOrder>();
                    break;
            }

            return order;
        }


        /// <summary>
        /// 新版本 订单确认接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<COrderConfirmResponse>> Confirm(ConfirmRequest request, long mallID, long uid)
        {
            COrderConfirmRequest req = ModelConverter.ConvertObject<ConfirmRequest, COrderConfirmRequest>(request);
            CustomActivity act = null;
            List<DShoppingCart> cartList = new List<DShoppingCart>();
            if (request.ShoppingCartIds != null && request.ShoppingCartIds.Count > 0)
            {
                cartList = dShoppingCartRep.GetList(x => request.ShoppingCartIds.Contains(x.ID) && x.UID == uid && x.Status == Status.Normal).ToList();
            }
            if (!string.IsNullOrWhiteSpace(request.DistributOrderNo) && string.IsNullOrWhiteSpace(request.DistributCode))
            {
                return ResponseModel<COrderConfirmResponse>.Error(CodeEnum.ParameterError, "参数错误，当前需要缺少分享码参数");
            }
            if (!string.IsNullOrWhiteSpace(request.UniqueCode))//从缓存中获取数据
            {
                var res = CustomService.GetInstance.GetArguments(request.UniqueCode);
                if (res.Code == CodeEnum.Invalid_Key)
                {
                    return ResponseModel<COrderConfirmResponse>.Error(CodeEnum.Invalid_Key, "参数错误");
                }
                if (res.Code != CodeEnum.Success)
                {
                    return ResponseModel<COrderConfirmResponse>.Error(res.Code, res.Message);
                }
                req.ProductId = res.Data.ProductID;
                req.Property1ValueID = res.Data.Property1ValueID;
                req.Property2ValueID = res.Data.Property2ValueID;
                req.ProductId = res.Data.ProductID;
                req.WCFont = res.Data.WCFont;
                req.WCFontSize = res.Data.WCFontSize;
                req.WTFont = res.Data.WTFont;
                req.WishTitle = res.Data.WishTitle;
                req.WishContent = res.Data.WishContent;
                req.WineLabelId = res.Data.WineLabelId;
                req.WineLabelBackId = res.Data.WineLabelBackId;
                req.TitleID = res.Data.TitleID;
                req.TitleTemplateID = res.Data.TitleTemplateID;
                req.TitleImg = res.Data.TitleImg;
                req.ContentImg = res.Data.ContentImg;
                req.WCTextAlign = res.Data.WCTextAlign;
                req.WCVerticalAlign = res.Data.WCVerticalAlign;
                act = CustomBusiness.GetInstance.GetActivityByProductID(res.Data.ProductID) ?? new CustomActivity();
            }
            else if (cartList.Count > 0)//从购物车获取数据
            {
                act = CustomBusiness.GetInstance.GetActivityByProductID(cartList.FirstOrDefault()?.ProductID ?? 0) ?? new CustomActivity();
            }
            else if (request.COrderID.HasValue)
            {
                List<OrderCustomizeDetail> customizeDetailList = OrderCustomizeDetailRep.GetListByOrderIds(new List<long> { request.COrderID.Value });
                act = CustomBusiness.GetInstance.GetActivityByProductID(customizeDetailList.FirstOrDefault()?.ProductID ?? 0) ?? new CustomActivity();
                if (act.ActType == ActTypeEnum.Normal && customizeDetailList.Where(x => x.Type == CustomConfigType.WineLabel).Count(x => x.TitleConfigID <= 0) > 0)
                {
                    return ResponseModel<COrderConfirmResponse>.Error(CodeEnum.ParameterError, "配置失效,请重新下单");
                }
            }
            //品鉴酒
            else if (request.IsTastWine)
            {
                act = CustomBusiness.GetInstance.getDefaultActivity(mallID, ActTypeEnum.TasteWine);
                if (act == null)
                {
                    return ResponseModel<COrderConfirmResponse>.Error(CodeEnum.ParameterError, "当前商品活动已下线");
                }
                req.Quantity = 1;
                req.ProductId = act.ProductID;
                ProductSpec productSpec = GetProductSpec(mallID, act.ProductID);
                if (productSpec == null)
                {
                    return ResponseModel<COrderConfirmResponse>.Error(CodeEnum.Error, "当前商品已无库存");
                }
                req.PropertyValueIds = productSpec.PropertyValueIds;
            }
            else
            {
                act = CustomBusiness.GetInstance.GetActivityByProductID(request?.ProductId ?? 0) ?? new CustomActivity();
            }

            if (act.ActType == ActTypeEnum.Normal && !request.COrderID.HasValue && (request.ShoppingCartIds == null || request.ShoppingCartIds.Count == 0) && (req.TitleID <= 0 || req.TitleTemplateID <= 0))
            {
                return ResponseModel<COrderConfirmResponse>.Error(CodeEnum.ParameterError, "参数错误,缺少主题相关信息");
            }
            //购物车 主题相关信息校验（后期可以放到方法里面，当前主题兼容老版本）
            if (cartList.Exists(x => x.ActType == ActTypeEnum.Normal) && cartList.Where(x => x.ActType == ActTypeEnum.Normal).Count(x => x.TitleConfigID <= 0) > 0)
            {
                return ResponseModel<COrderConfirmResponse>.Error(CodeEnum.ParameterError, "参数错误,缺少主题相关信息");
            }

            return await OrderConfirm(req, mallID, uid);
        }

        /// <summary>
        /// 获取商品sku
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        private ProductSpec GetProductSpec(long mallID, long productID)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var list = work.ProductSpecRep.GetList(x => x.MallID == mallID && x.ProductID == productID && x.Status == Status.Normal && x.IsSale && x.StoreCount > 0).ToList();
                return list.OrderByDescending(x => x.StoreCount).FirstOrDefault();
            }
        }


        /// <summary>
        /// 新版本 订单提交接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallID"></param>
        /// <param name="uID"></param>
        /// <param name="completePay_Url"></param>
        /// <param name="pay_ExpireMintues"></param>
        /// <returns></returns>
        public async Task<ResponseModel<OrderSubmitInfoSModel>> Submit(COrderSubmitRequest request, long mallID, long uid, string completePay_Url, int pay_ExpireMintues, bool isRemit = false)
        {
            var act = CustomBusiness.GetInstance.GetActivities(mallID, ActTypeEnum.Normal).FirstOrDefault() ?? new CustomActivity();
            if (act.ActType == ActTypeEnum.Normal && request.ProductModelList != null && request.ProductModelList.Exists(x => x.ProductID == act.ProductID && (x.TitleConfigID <= 0 || x.TitleTemplateID <= 0)))
            {
                return ResponseModel<OrderSubmitInfoSModel>.Error(CodeEnum.ParameterError, "参数错误,缺少主题相关信息");
            }
            return await OrderSubmit(request, mallID, uid, completePay_Url, pay_ExpireMintues, isRemit);
        }

    }
}
