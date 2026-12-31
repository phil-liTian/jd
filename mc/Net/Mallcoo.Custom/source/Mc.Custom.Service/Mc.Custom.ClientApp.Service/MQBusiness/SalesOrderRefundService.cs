using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.JMGMDSDD;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.MQBusiness
{
    /// <summary>
    /// 电商订单退款成功
    /// </summary>
    public class SalesOrderRefundService
    {

        #region 卓越集团

        /// <summary>
        /// 卓越集团
        /// </summary>
        /// <param name="postReturn"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> SalesOrderRefund_ZhuoYueGroup(PostReturnSaleToMQTaskModel postReturn)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = postReturn.MallID,
                    UserID = postReturn.UserID
                });
                var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetReturnOrderBatch(new ShoppingMall.ContractModel.ShoppingService.Order.GetReturnOrderBatchRequest
                {
                    MallID = postReturn.MallID,
                    ReturnOrderIds = new List<long> { postReturn.ReturnOrderID }
                });
                string refundNo = "";
                if (response.Code == 1 && response.Data != null && response.Data.ReturnOrderSModels.Any())
                {
                    refundNo = response.Data.ReturnOrderSModels.FirstOrDefault().ReturnOrderItem.RefundNo;
                }
                var jsonData = new
                {
                    shopId = postReturn.ShopID,
                    userId = postReturn.UserID,
                    orderId = postReturn.OrderID,
                    refundOrderId = postReturn.ReturnOrderID,
                    refundTime = postReturn.ReturnedTime.DateTimeToString(),
                    refundCode = refundNo,
                    refundAmount = postReturn.BackPrice,
                    refundScore = postReturn.BackPoints,
                    returnCount = postReturn.BackQuantity,
                    mobile = mallCard?.Data?.Mobile
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = postReturn.MallID,
                    Method = "ECommerceRefundOrder",
                    Args = new List<string>() { jsonData }
                });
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
        /// 远洋未来退单则执行消费积分退还
        /// </summary>
        /// <param name="postReturn"></param>
        /// <param name="returnOrder"></param>
        /// <param name="tradeTime"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> SalesOrderRefund_YYWL(PostReturnSaleToMQTaskModel postReturn, ShoppingMall.ContractModel.ShoppingService.Order.ReturnOrderItem returnOrder, DateTime tradeTime, decimal amount)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = postReturn.MallID,
                    UserID = postReturn.UserID,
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
                    MallID = postReturn.MallID,
                    ShopID = postReturn.ShopID
                });
                if (shopInfo.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = shopInfo.Code,
                        Message = shopInfo.Message
                    };
                }

                var consume = await CommonService.GetInstance.ClientUser_ReturnConsumeBonusAsync(new ClientUser.Service.ContractModel.ReturnConsumeForOpenRequest()
                {
                    Channel = ClientUser.Enum.ReturnChannelType.BonusMall,
                    ReturnAmount = postReturn.BackPrice,
                    ReturnDateTime = postReturn.ReturnedTime.Value,
                    ReturnSerialNo = returnOrder.RefundNo,
                    UID = mallCard.Data.UID,
                    SerialNumberWeak = new ClientUser.Service.ContractModel.SerialNumberWeak()
                    {
                        MallID = postReturn.MallID,
                        Amount = amount.ToDouble(),
                        DeviceID = "",
                        ShopCode = shopInfo.Data.ShopCode,
                        ShopID = postReturn.ShopID,
                        TradeSerialNo = returnOrder.OrderNo,
                        TradeTime = tradeTime
                    }
                });
                return new MQNoResultResponse()
                {
                    Code = consume.Code,
                    Message = consume.Message
                };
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
        /// <param name="postReturn"></param>
        /// <param name="orderSModel"></param>
        /// <param name="returnOrder"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> SalesOrderRefund_JLGMDSDD(PostReturnSaleToMQTaskModel postReturn, ShoppingMall.ContractModel.ShoppingService.Order.OrderSModel orderSModel, ShoppingMall.ContractModel.ShoppingService.Order.ReturnOrderSModel returnOrder)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = postReturn.MallID,
                    UserID = postReturn.UserID,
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
                    MallID = postReturn.MallID,
                    ConfigKey = "SalesOrder_Extention"
                });
                var orderExtention = mallExtention.Data.ConfigValue.JsonToObject<SalesOrderExtention>();
                var payList = new List<object>();
                if (returnOrder.ReturnOrderItem.ReturnAmount > 0)
                {
                    payList.Add(new
                    {
                        id = orderExtention.PayId,
                        name = orderExtention.PayName,
                        type = orderExtention.PayType,
                        money = -(returnOrder.ReturnOrderItem.ReturnAmount * 100).ToInt32()
                    });
                }
                var retPromotion = returnOrder.OrderPromotionDetailItems?.Sum(s => s.PromotionItems.Sum(x => x.BackPromotionPrice));
                if (retPromotion.HasValue && retPromotion.Value > 0)
                {
                    payList.Add(new
                    {
                        id = orderExtention.DiscountPayId,
                        name = orderExtention.DiscountPayName,
                        type = orderExtention.DiscountPayType,
                        money = -(retPromotion.Value * 100).ToInt32()
                    });
                }
                var i = 1;
                var jsonData = new
                {
                    version = orderExtention.Version,
                    storeId = orderExtention.StoreId,
                    cashierNo = orderExtention.CashierNo,
                    cashierNoOld = orderExtention.CashierNo,
                    flowNo = postReturn.ReturnOrderID,
                    flowNoOld = postReturn.OrderID,
                    saleTime = postReturn.ReturnedTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                    personID = orderExtention.PersonID,
                    vipid = mallCard.Data.RefID,
                    totalMoney = -(returnOrder.ReturnOrderDetailList.Sum(s => s.OrlSalePrice * s.BackQuantity) * 100).ToInt32(),
                    goodsList = returnOrder.ReturnOrderDetailList.Select(s => new
                    {
                        tickInx = 0,
                        inx = i++,
                        id = s.ProductCode,
                        barcode = "SPCODE",
                        name = s.ProductName,
                        price = (s.OrlSalePrice * 100).ToInt32(),
                        count = -s.BackQuantity,
                        amount = -(s.OrlSalePrice * s.BackQuantity * 100).ToInt32(),
                        discount = 0,
                        code = s.ProductCode,
                        preferentialAmount = retPromotion.HasValue && retPromotion.Value > 0 ? -(retPromotion.Value * 100).ToInt32() : 0,
                        deptId = s.Remark1,
                        deptCode = s.Remark2
                    }),
                    payList = payList,
                    deptId = returnOrder.ReturnOrderDetailList.FirstOrDefault()?.Remark1,
                    deptCode = returnOrder.ReturnOrderDetailList.FirstOrDefault()?.Remark2,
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
                    MallID = postReturn.MallID,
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
