using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.FXDC;
using Mc.Custom.ClientApp.Service.ContractModel.JMGMDSDD;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.MQBusiness
{
    /// <summary>
    /// 电商订单支付成功
    /// </summary>
    public class SalesOrderPayService
    {

        #region 复星集团
        /// <summary>
        /// 复星集团
        /// </summary>
        /// <param name="postSale"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> SalesOrderPay_FXGroup(PostSaleToMQTaskModel postSale)
        {
            try
            {
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = postSale.MallID, ConfigKey = "FxGroup_DataSync_Config" });
                if (config == null || config.Data == null)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "FxGroup_DataSync_Config：参数未配置" };
                }
                var syncParam = config.Data.ConfigValue.ToJsonObject<FxDataSyncParam>();
                if (syncParam == null)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "FxGroup_DataSync_Config：参数未配置" };
                }
                if (!syncParam.IsEnable)
                {
                    return new MQNoResultResponse() { Code = 0, Message = "数据同步未启用" };
                }
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = postSale.MallID,
                    UserID = postSale.UserID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                var userInfo = await CommonService.GetInstance.GetUserinfo(new UserGetRequest()
                {
                    MallID = postSale.MallID,
                    UID = postSale.UserID
                });
                if (userInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = userInfo.Code,
                        Message = userInfo.Message
                    };
                }
                var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetOrderInfoBatch(new ShoppingMall.ContractModel.ShoppingService.Order.GetOrderInfoBatchRequest
                {
                    MallID = postSale.MallID,
                    OrderIds = new List<long> { postSale.OrderID }
                });
                if (response.Code == 1 && response.Data != null && response.Data.OrderSModels.Any())
                {
                    var order = response.Data.OrderSModels.FirstOrDefault();
                    var json = new
                    {
                        customNo = mallCard.Data.CardNo,
                        industryCode = syncParam.IndustryCode,
                        shopName = order.OrderDetailItems?.FirstOrDefault()?.ShopName,
                        transTime = order.OrderItem.PayTime.DateTimeToString("yyyy-MM-dd HH:mm:ss"),
                        orderNo = order.OrderItem.OrderNo,
                        amount = order.OrderItem.TotalPrice3,
                        amountReal = postSale.TotalPrice,
                        items = order.OrderDetailItems.Select(s => new
                        {
                            skuId = s.ProductID.ToString(),
                            skuName = s.ProductName,
                            price = s.Price,
                            itemCount = s.Quantity,
                            amount = s.Price * s.Quantity,
                            amountReal = s.OrlSalePrice.HasValue ? s.OrlSalePrice : s.SalePrice,
                            amountCoupon = order.OrderItem.TotalDiscountPrice
                        })
                    }.ToJson();
                    var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = postSale.MallID,
                        Method = "Fx_ExternalTran_Register",
                        Args = new List<string>() { json }
                    });
                    return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
                }
                return new MQNoResultResponse() { Code = response.Code, Message = response.Message };

            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 0, Message = ex.Message };
            }
        }
        #endregion

        #region 卓越集团

        /// <summary>
        /// 卓越集团
        /// </summary>
        /// <param name="postSale"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> SalesOrderPay_ZhuoYueGroup(PostSaleToMQTaskModel postSale)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = postSale.MallID,
                    UserID = postSale.UserID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse() { Code = mallCard.Code, Message = mallCard.Message };
                }
                string cardTypeId = "";
                var memberCardConfig = await CommonService.GetInstance.ClientUser_MemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                {
                    MallID = postSale.MallID
                });
                if (memberCardConfig.Code == 1)
                {
                    cardTypeId = memberCardConfig.Data.FirstOrDefault(s => s.ID == mallCard.Data.CardTypeID.Value)?.Code;
                }
                var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetOrderInfoBatch(new ShoppingMall.ContractModel.ShoppingService.Order.GetOrderInfoBatchRequest
                {
                    MallID = postSale.MallID,
                    OrderIds = new List<long> { postSale.OrderID }
                });
                if (response.Code == 1 && response.Data != null && response.Data.OrderSModels.Any())
                {
                    var order = response.Data.OrderSModels.FirstOrDefault();
                    var goods = order.OrderDetailItems.Select(s => new
                    {
                        goodId = s.ProductID,
                        goodName = s.ProductName,
                        goodQuantity = s.Quantity,
                        goodPrices = s.SalePrice
                    });
                    var jsonData = new
                    {
                        shopId = postSale.ShopID,
                        userId = postSale.UserID,
                        orderId = postSale.OrderID,
                        payTime = postSale.PayTime.DateTimeToString(),
                        logisticsMode = postSale.DeliverType.GetDesc(),
                        payType = postSale.PayType.GetDesc(),
                        usedScore = postSale.TotalPoints.HasValue ? postSale.TotalPoints : 0,
                        payCash = postSale.TotalPrice,
                        goodDetails = goods.ToJson(),
                        logisticsStatus = order.OrderItem.LogisticsStatus.GetDesc(),
                        orderElapsedTime = "",
                        userMobile = mallCard?.Data?.Mobile,
                        cardTypeId = cardTypeId,
                        orderStatus = order.OrderItem.OrderStatus.GetDesc(),
                        orderDataSource = ""
                    }.ToJson();
                    var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                    {
                        MallID = postSale.MallID,
                        Method = "ECommerceOrder",
                        Args = new List<string>() { jsonData }
                    });
                    return new MQNoResultResponse();
                }

                return new MQNoResultResponse();
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }
        #endregion

        #region 北京远洋未来

        /// <summary>
        /// 远洋未来下单支付完成即积分
        /// </summary>
        /// <param name="postSale"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> SalesOrderPay_YYWL(PostSaleToMQTaskModel postSale, ShoppingMall.ContractModel.ShoppingService.Order.OrderItem order)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = postSale.MallID,
                    UserID = postSale.UserID,
                    ISRealBonus = false
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }

                var shopInfo = await CommonService.GetInstance.ClientMall_GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                {
                    MallID = postSale.MallID,
                    ShopID = postSale.ShopID
                });
                if (shopInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = shopInfo.Code,
                        Message = shopInfo.Message
                    };
                }

                var result = await CommonService.GetInstance.ClientUser_ConsumeBonusAsync(new Consume.Service.ContractModel.ConsumeRequest()
                {
                    Amount = postSale.TotalPrice.ToDouble(),
                    MallID = postSale.MallID,
                    OpreateUserID = mallCard.Data.UID,
                    UserID = mallCard.Data.UID,
                    TradeTime = postSale.PayTime.Value,
                    TradeSerialNo = order.OrderNo,
                    DeviceID = "",
                    Channel = 4,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.BonusMall,
                    ShopCode = shopInfo.Data.ShopCode
                });

                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };

            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }
        #endregion

        #region 吉林国贸/财富

        /// <summary>
        /// 吉林国贸/财富
        /// </summary>
        /// <param name="postSale"></param>
        /// <param name="orderSModel"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> SalesOrderPay_JLGMDSDD(PostSaleToMQTaskModel postSale, ShoppingMall.ContractModel.ShoppingService.Order.OrderSModel orderSModel)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = postSale.MallID,
                    UserID = postSale.UserID,
                    ISRealBonus = false
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }

                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = postSale.MallID,
                    ConfigKey = "SalesOrder_Extention"
                });
                var orderExtention = mallExtention.Data.ConfigValue.JsonToObject<SalesOrderExtention>();
                var payList = new List<object>();
                if (postSale.TotalPrice > 0)
                {
                    payList.Add(new
                    {
                        id = orderExtention.PayId,
                        name = orderExtention.PayName,
                        type = orderExtention.PayType,
                        money = (postSale.TotalPrice * 100).ToInt32()
                    });
                }
                if (orderSModel.OrderItem.TotalDiscountPrice > 0)
                {
                    payList.Add(new
                    {
                        id = orderExtention.DiscountPayId,
                        name = orderExtention.DiscountPayName,
                        type = orderExtention.DiscountPayType,
                        money = (orderSModel.OrderItem.TotalDiscountPrice * 100).ToInt32()
                    });
                }
                var i = 1;
                var jsonData = new
                {
                    version = orderExtention.Version,
                    storeId = orderExtention.StoreId,
                    cashierNo = orderExtention.CashierNo,
                    flowNo = postSale.OrderID,
                    saleTime = postSale.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    personID = orderExtention.PersonID,
                    vipid = mallCard.Data.RefID,
                    totalMoney = (orderSModel.OrderDetailItems.Sum(s => s.Price * s.Quantity) * 100).ToInt32(),
                    goodsList = orderSModel.OrderDetailItems.Select(s => new
                    {
                        tickInx = 0,
                        inx = i++,
                        id = s.ProductCode,
                        barcode = "SPCODE",
                        name = s.ProductName,
                        price = (s.Price * 100).ToInt32(),
                        count = s.Quantity,
                        amount = (s.Price * s.Quantity * 100).ToInt32(),
                        discount = 0,
                        code = s.ProductCode,
                        preferentialAmount = (orderSModel.OrderPromotionDetailItems.FirstOrDefault(x => x.OrderDetailId == s.ID)?.PromotionItems.Sum(x => x.SubPromotionPrice) * 100).ToInt32(),
                        deptId = s.Remark1,
                        deptCode = s.Remark2
                    }),
                    payList = payList,
                    deptId = orderSModel.OrderDetailItems.FirstOrDefault()?.Remark1,
                    deptCode = orderSModel.OrderDetailItems.FirstOrDefault()?.Remark2,
                    checkCrm = 0,
                    checkFlow = 0,
                    checkDeptid = 1,
                    salerInfoList = new List<object>()
                    {
                        new {
                            tickInx=0,
                            personId=orderExtention.SalePersonId,
                            personDeptId=orderExtention.SalePersonDeptId
                        }
                    }
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = postSale.MallID,
                    Method = "CreateTradeOder",
                    Args = new List<string>() { jsonData }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };

            }
            catch (Exception ex)
            {
                return new MQNoResultResponse()
                {
                    Code = 500,
                    Message = ex.Message
                };
            }
        }
        #endregion

    }
}
