using Mc.Custom.Entity.ShoppingMall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Repository.ShoppingMall;
using Mc.Custom.ClientApp.Service.ContractModel.ShoppingMall;
using Mc.Mall.Enum;
using Newtonsoft.Json;

namespace Mc.Custom.ClientApp.Service
{
    public class ShoppingMallService
    {
        static OrderRepo orderRepo => new OrderRepo();
        static OrderDetailRepo orderDetailRepo => new OrderDetailRepo();
        static OrderReturnRepo orderReturnRepo => new OrderReturnRepo();
        static OrderTradeRepo orderTradeRepo => new OrderTradeRepo();
        static OrderTradeDetailRepo orderTradeDetailRepo => new OrderTradeDetailRepo();
        static ProductRepo productRepo => new ProductRepo();

        #region 常量
        /// <summary>
        /// 云泰配置MallID
        /// </summary>
        const long YTConfigMallID = 10863L;
        const string YTPayCodeWechat = "C0";
        const string YTPayCodeBWeChat = "27";
        const string YTPayCodePoint = "E0";
        const string YTPayCodeBPoint = "13";
        #endregion

        public static async Task<List<Order>> GetOrderList()
        {
            return await orderRepo.GetListAsync(o => o.ID > 0);
        }

        #region 云泰接口

        public static async Task<YTShoppingMallSaleDataResponse> YTShoppingMallSaleData(YTShoppingMallSaleDataRequest request, string env)
        {
            long exMallID = YTConfigMallID;
            if (env != "2")
            {
                exMallID = 10008L;
            }

            //获取MallID
            var mallIdExConfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = exMallID,
                ConfigKey = "YT_PosGetMallcard"
            });
            if (mallIdExConfig.Code != 1)
            {
                return new YTShoppingMallSaleDataResponse() { Code = 0, Message = "未配置商场对应信息" };
            }
            var storeNoMallDic = JsonConvert.DeserializeObject<Dictionary<string, long>>(mallIdExConfig.Data.ConfigValue);
            var mallStoreNoDic = storeNoMallDic.ToDictionary(o => o.Value, o => o.Key);

            var mallIds = new List<long>();
            if (!string.IsNullOrEmpty(request.storeNo))
            {
                mallIds.Add(storeNoMallDic[request.storeNo]);
            }
            else
            {
                mallIds = storeNoMallDic.Values.ToList();
            }

            Dictionary<long, string> mallNameDic = new Dictionary<long, string>();
            var mallInfoList = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mall.Service.ContractModel.GetMallListRequest()
            {
                MallIDList = mallIds,
                PageSize = mallIds.Count,
            });
            if (mallInfoList.Code == 1)
            {
                mallNameDic = mallInfoList.Data.ToDictionary(o => o.MallID, o => o.MallName);
            }

            var orders = await orderRepo.GetListAsync(o => mallIds.Contains(o.MallID) && o.PayTime >= request.StartDate && o.PayTime <= request.EndDate && o.OrderPayStatus == 2);
            if (orders.Count == 0)
            {
                return new YTShoppingMallSaleDataResponse() { Data = new List<YTShoppingMallOrderModel>() };
            }
            var orderIds = orders.Select(o => o.ID).ToList();
            var orderDic = orders.ToDictionary(o => o.ID, o => o);

            var orderReturns = await orderReturnRepo.GetListAsync(o => mallIds.Contains(o.MallID) && o.ReturnedTime >= request.StartDate && o.ReturnedTime <= request.EndDate && o.ReturnOrderStatus == 4);
            var orderReturnOrderIds = orderReturns.Select(o => o.OrderID);
            var orderReturnOrderIds2 = orderReturnOrderIds.Where(o => !orderIds.Contains(o));
            if (orderReturnOrderIds2.Count() > 0)
            {
                var orderReturnOrders = await orderRepo.GetListAsync(o => orderReturnOrderIds2.Contains(o.ID));
                foreach (var _order in orderReturnOrders)
                {
                    if (!orderDic.ContainsKey(_order.ID))
                    {
                        orders.Add(_order);
                        orderDic.Add(_order.ID, _order);
                    }
                }
            }
            var allOrderIds = orderIds.Concat(orderReturnOrderIds2).Distinct();

            var orderDetails = await orderDetailRepo.GetListAsync(o => allOrderIds.Contains(o.OrderID) && o.Status == 1 && o.OrderMode == 1);
            var orderTradeIds = orders.Select(o => o.OrderTradeID).Distinct();
            var orderTrades = await orderTradeRepo.GetListAsync(o => orderTradeIds.Contains(o.ID));
            var orderTradeDic = orderTrades.ToDictionary(o => o.ID, o => o);
            //var orderDetailDic = orderDetails.ToDictionary(o => o.OrderID, o => o);
            var productIds = orderDetails.Select(o => o.ProductID).Distinct();
            var products = await productRepo.GetListAsync(o => productIds.Contains(o.ID));
            var productDic = products.ToDictionary(o => o.ID, o => o);
            var mallShopDic = new Dictionary<long, Dictionary<long, string>>();
            foreach (var _mallid in mallIds)
            {
                var shopIds = products.Where(o => o.MallID == _mallid).Select(o => o.ShopID).ToList();
                if (shopIds.Count > 0)
                {
                    var _shops = await Mc.Mall.Client.APIClient.GetInstance.GetShopListByIDsAsync(new Mall.Service.ContractModel.GetShopListByIDsRequest()
                    {
                        MallID = _mallid,
                        shopIds = shopIds
                    });
                    if (_shops.Code == 1 && _shops.Data.ShopList != null && _shops.Data.ShopList.Count > 0)
                    {
                        mallShopDic.Add(_mallid, _shops.Data.ShopList.ToDictionary(o => o.ShopID, o => o.Name));
                        continue;
                    }
                }
                mallShopDic.Add(_mallid, new Dictionary<long, string>());
            }
            var resultOrders = new List<YTShoppingMallOrderModel>();
            foreach (var orderId in orderIds)
            {
                var order = orderDic[orderId];
                var _orderDetails = orderDetails.Where(p => p.OrderID == order.ID);
                var _orderTrade = orderTradeDic[order.OrderTradeID];
                var _productIds = _orderDetails.Select(o => o.ProductID);
                //var _products = products.Where(o => _productIds.Contains(o.ID));
                var _shops = mallShopDic[order.MallID];

                var payInfos = new List<YTShoppingMallPaymentModel>();
                if (_orderTrade.PayPrice > 0)
                {
                    payInfos.Add(new YTShoppingMallPaymentModel()
                    {
                        orderNo = order.OrderNo,
                        //payCode = "C0",
                        //payCodeB = "27",
                        payCode = YTPayCodeWechat,
                        payCodeB = YTPayCodeBWeChat,
                        payDate = _orderTrade.PayDateTime.Value.Date.ToString("yyyy-MM-dd"),
                        payTime = _orderTrade.PayDateTime.Value.ToString("HH:mm:ss"),
                        payAmount = _orderTrade.PayPrice,
                        payIntegral = 0,
                        payOrderNo = _orderTrade.PaymentTradeNo,
                        //payName = _orderTrade.PayType.Description(),
                        payName = _orderTrade.PayType.Description(),
                        rowNum = payInfos.Count + 1,
                    });
                }

                if (_orderTrade.MemberPay == true)
                {
                    payInfos.Add(new YTShoppingMallPaymentModel()
                    {
                        orderNo = order.OrderNo,
                        //payCode = "E0",
                        //payCodeB = "13",
                        payCode = YTPayCodePoint,
                        payCodeB = YTPayCodeBPoint,
                        payDate = _orderTrade.PayDateTime.Value.Date.ToString("yyyy-MM-dd"),
                        payTime = _orderTrade.PayDateTime.Value.ToString("HH:mm:ss"),
                        payAmount = _orderTrade.SumPrice,
                        payIntegral = _orderTrade.TotalPoints,
                        payOrderNo = "",
                        payName = "积分",
                        rowNum = payInfos.Count + 1,
                    });
                }

                var resultItem = new YTShoppingMallOrderModel()
                {
                    storeNo = mallStoreNoDic[order.MallID],
                    storeName = mallNameDic[order.MallID],
                    orderNo = order.OrderNo,
                    //amount = order.TotalPrice + order.PostFee,
                    amount = order.TotalPrice,
                    freight = order.PostFee,
                    freightPaid = order.PostFee - order.JDSendPostFee,
                    freightYt = order.JDSendPostFee,
                    vipCard = order.CardNo,
                    saleDate = order.PayTime.Value.Date.ToString("yyyy-MM-dd"),
                    saleTime = order.PayTime.Value.ToString("HH:mm:ss"),
                    saleType = "销售",
                    //originalOrderNo = order.OrderNo,
                    goods_info = _orderDetails.Select(o => new YTShoppingMallGoodsModel()
                    {
                        orderNo = order.OrderNo,
                        contractId = o.ProductRemark1,
                        //brandId = ,
                        brandName = _shops.ContainsKey(o.ShopID) ? _shops[o.ShopID] : "",
                        salePrice = o.SalePrice,
                        saleCode = o.ProductCode,
                        saleQuantity = o.Quantity,
                        saleDiscount = o.DiscountPrice * o.Quantity,
                        //reciveCoupon = 0,
                        //sendCoupon = 0,
                    }).ToList(),
                    pay_info = payInfos,
                };
                resultOrders.Add(resultItem);
            }


            foreach (var orderReturn in orderReturns)
            {
                var order = orderDic[orderReturn.OrderID];
                var _orderDetails = orderDetails.Where(p => p.OrderID == order.ID);
                var _orderTrade = orderTradeDic[order.OrderTradeID];
                var _productIds = _orderDetails.Select(o => o.ProductID);
                var _products = products.Where(o => _productIds.Contains(o.ID));
                var _shops = mallShopDic[order.MallID] ?? new Dictionary<long, string>();

                var payInfos = new List<YTShoppingMallPaymentModel>();
                if (_orderTrade.PayPrice > 0)
                {
                    payInfos.Add(new YTShoppingMallPaymentModel()
                    {
                        orderNo = order.OrderNo,
                        //payCode = "C0",
                        //payCodeB = "27",
                        payCode = YTPayCodeWechat,
                        payCodeB = YTPayCodeBWeChat,
                        payDate = _orderTrade.PayDateTime.Value.Date.ToString("yyyy-MM-dd"),
                        payTime = _orderTrade.PayDateTime.Value.ToString("hh:mm:ss"),
                        payAmount = _orderTrade.PayPrice,
                        payIntegral = 0,
                        payOrderNo = _orderTrade.PaymentTradeNo,
                        payName = _orderTrade.PayType.Description(),
                        rowNum = payInfos.Count + 1,
                    });
                }

                if (_orderTrade.MemberPay == true)
                {
                    payInfos.Add(new YTShoppingMallPaymentModel()
                    {
                        orderNo = order.OrderNo,
                        //payCode = "E0",
                        //payCodeB = "13",
                        payCode = YTPayCodePoint,
                        payCodeB = YTPayCodeBPoint,
                        payDate = _orderTrade.PayDateTime.Value.Date.ToString("yyyy-MM-dd"),
                        payTime = _orderTrade.PayDateTime.Value.ToString("HH:mm:ss"),
                        payAmount = _orderTrade.SumPrice,
                        payIntegral = _orderTrade.TotalPoints,
                        payOrderNo = "",
                        payName = "积分",
                        rowNum = payInfos.Count + 1,
                    });
                }

                var resultItem = new YTShoppingMallOrderModel()
                {
                    storeNo = mallStoreNoDic[order.MallID],
                    storeName = mallNameDic[order.MallID],
                    orderNo = orderReturn.RefundNo,
                    //amount = order.TotalPrice + order.PostFee,
                    amount = order.TotalPrice,
                    freight = order.PostFee,
                    freightPaid = order.PostFee - order.JDSendPostFee,
                    freightYt = order.JDSendPostFee,
                    vipCard = order.CardNo,
                    saleDate = orderReturn.ReturnedTime.Value.Date.ToString("yyyy-MM-dd"),
                    saleTime = orderReturn.ReturnedTime.Value.ToString("HH:mm:ss"),
                    saleType = "退货",
                    originalOrderNo = order.OrderNo,
                    goods_info = _orderDetails.Select(o => new YTShoppingMallGoodsModel()
                    {
                        orderNo = order.OrderNo,
                        contractId = o.ProductRemark1,
                        //brandId = ,
                        brandName = _shops.ContainsKey(o.ShopID) ? _shops[o.ShopID] : "",
                        salePrice = o.SalePrice,
                        saleCode = o.ProductCode,
                        saleQuantity = o.Quantity,
                        saleDiscount = o.DiscountPrice * o.Quantity,
                        //reciveCoupon = 0,
                        //sendCoupon = 0,
                    }).ToList(),
                    pay_info = payInfos,
                };
                resultOrders.Add(resultItem);
            }

            //List<YTShoppingMallOrderModel> orderList = orders.Select(o => new YTShoppingMallOrderModel()
            //{
            //    storeNo = mallStoreNoDic[o.MallID],
            //    storeName = mallNameDic[o.MallID],
            //    orderNo = o.OrderNo,
            //    amount = o.TotalPrice,
            //    freight = o.PostFee,
            //    freightPaid = o.PostFee - o.JDSendPostFee,
            //    freightYt = o.JDSendPostFee,
            //    vipCard = o.CardNo,
            //    saleDate = o.CreateTime.Date.ToString("yyyy-MM-dd"),
            //    saleTime = o.CreateTime.ToString("hh:mm:ss"),
            //    saleType = "销售",
            //    originalOrderNo = o.OrderNo,
            //    goods_info = 
            //}).ToList();

            return new YTShoppingMallSaleDataResponse()
            {
                Data = resultOrders.OrderBy(o => o.saleDate).ThenBy(o => o.saleTime).ToList()
            };
        }
        static string GetPayType(PayType payType)
        {
            switch (payType)
            {
                case PayType.WxMin:
                case PayType.WxNoSec:
                case PayType.WeixinPay:
                case PayType.MpPay:
                    return "微信";
            }
            return payType.Description();
        }
        #endregion
    }
}
