using ShoppingMall.Entity;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ThirdParty.Service.Model.JD;
using System.Runtime.Remoting.Contexts;
using ShoppingMall.ThirdParty.Service.Impl.JDMiniPay;
using ShoppingMall.Enum;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ThirdParty.Service.Impl.JDMiniPay.Response;
using System.Runtime.CompilerServices;
using System.Net.Http;
using Newtonsoft.Json;

namespace ShoppingMall.ClientApp.Business.JD
{
    /// <summary>
    /// 京东云交易相关
    /// </summary>
    public class JDWorldwideService
    {
        #region GetInstance
        private static Lazy<JDWorldwideService> _instance = new Lazy<JDWorldwideService>(() => new JDWorldwideService());

        public static JDWorldwideService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region init
        private OrderSkuMappingRepository OrderSkuMappingRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<OrderSkuMappingRepository>();
            }
        }
        #endregion

        public void CreateOrder(OrderTrade orderTrade, Order order, List<OrderDetail> orderDetailList, string openId, string wxAppId,string token)
        {
            List<CPT_OrderSku> cpt_skuList = new List<CPT_OrderSku>();
            foreach (var orderDetail in orderDetailList)
            {
                cpt_skuList.Add(new CPT_OrderSku()
                {
                    skuPrice = orderDetail.CostPrice.HasValue ? Convert.ToDouble(orderDetail.CostPrice.Value) : 0,
                    skuId = orderDetail.ProductSpecCode,
                    skuName = "mallcoo",
                    quantity = orderDetail.Quantity - orderDetail.BackQuantity
                });
            }

            ApiShipmentTypeParam apiShipmentTypeParam = new ApiShipmentTypeParam()
            {
                paymentType = 2,
                pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                address = new ThirdParty.Service.Model.JD.JDCPT.CPT_Product.Address() { fullAddress = order.Address() },
                skuList = cpt_skuList
            };

            CPT_GetShipmentTypeRequest getShipmentTypeRequest = new CPT_GetShipmentTypeRequest()
            {
                protocol = JDCPTService.GetInstance.GetProtocol(Enum.ThirdApiType.JDWorldwide),
                apiShipmentTypeParam = apiShipmentTypeParam
            };

            var getShipmentTypeResponse = GetShipmentTypeService.GetInstance.InvokeSync(getShipmentTypeRequest, order.MallID, "", JDCPTUtil.GetByProductSource3tp(order.ProductSource3TP));
            if (getShipmentTypeResponse.code != "0" || getShipmentTypeResponse.result.success == false || getShipmentTypeResponse.result.data.shipmentType == 9)
            {
                //获取配送方式失败，无法创建订单
                //todo 
                return;
            }
            var shipmentType = getShipmentTypeResponse.result.data.shipmentType;

            var submitOrderResponse = SubmitOrder(orderTrade, order, orderDetailList, shipmentType);
            if (submitOrderResponse.code != "0" || submitOrderResponse.result.success == false)
            {
                //创建订单失败
                //todo 
                return;
            }
            long jdcpt_orderId = submitOrderResponse.result.data.orderId;
            AddSkuMappings(jdcpt_orderId, orderDetailList);  //已经创建成功的订单保存到关联关系表中
            JDMiniPayReponse res = JDMiniPayService.GetInstance.Execute(orderTrade.OrderTradeNo, openId, wxAppId, orderTrade.TotalAmount, DateTime.Now.AddMinutes(16).ToString("yyyyMMddHHmmss"), "", order.MallID, token, orderTrade.OrderTradeNo).ConfigureAwait(false).GetAwaiter().GetResult();
            if (res.StatusCode != "200")
            {
                //创建支付单失败
                //todo 
                return;
            }
        }

        private void AddSkuMappings(long jdcpt_orderId, List<OrderDetail> orderDetailList)
        {
            List<OrderSkuMapping> successCreated3TPOrders = new List<OrderSkuMapping>();//创建成功的京东订单
            foreach (var orderDetail in orderDetailList)
            {
                successCreated3TPOrders.Add(new OrderSkuMapping()
                {
                    OrderID = orderDetail.OrderID,
                    OrderDetailID = orderDetail.ID,
                    ThirdPartyOrderNo = jdcpt_orderId.ToString(),
                    ThirdPartySkuID = Convert.ToInt64(orderDetail.ProductSpecCode),
                    ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnPayed,//由JCQ通知创建成功与否
                    ReceivableAmount = orderDetailList.Sum(x => x.SubTotalPrice),
                    ProductSource3TP = ProductSource3TP.JDWorldwide,
                });
            }
            if (successCreated3TPOrders.Count > 0)
            {
                OrderSkuMappingRep.InsertBatch(successCreated3TPOrders);
            }
        }

        private JDCPT_Response<JDCPTResponseBase<CPT_SubmitOrderResponse>> SubmitOrder(OrderTrade orderTrade, Order order, List<OrderDetail> orderDetailList, int shipmentType)
        {
            #region 商品信息
            List<CPT_Product> productList = new List<CPT_Product>();
            foreach (var orderDetail in orderDetailList)
            {
                decimal skuPrice = orderDetail.SubTotalPrice * 100 / orderDetail.Quantity;
                CPT_OrderSku orderSku = new CPT_OrderSku()
                {
                    skuPrice = Convert.ToDouble(skuPrice),
                    skuId = orderDetail.ProductSpecCode,
                    skuName = "mallcoo",
                    quantity = orderDetail.Quantity - orderDetail.BackQuantity,
                    taxPrice = orderDetail.TaxAmount//云交易 需要传税费
                };
                productList.Add(new CPT_Product() { mainSku = orderSku });
            }
            #endregion


            ApiSubmitOrderParam param = new ApiSubmitOrderParam()
            {
                channelOrderId = orderTrade.OrderTradeNo,
                pin = JDMiniPayConfig.Pin,
                productList = productList,
                orderFee = Convert.ToDouble(productList.Sum(x => (decimal)x.mainSku.skuPrice * x.mainSku.quantity)),
                freightFee = Convert.ToDouble(order.JDSendPostFee),

                address = new ThirdParty.Service.Model.JD.JDCPT.CPT_Product.Address() { fullAddress = order.Address() },
                receiver = new CPT_Receiver()
                {
                    receiverName = order.Receiver,
                    receiverMobile = order.ReceiverPhone,
                    receiverEmail = "mallcoo@jd.com",
                    zipCode = string.IsNullOrEmpty(order.ZipCode) ? "100001" : order.ZipCode
                },
                paymentType = 2,
                shipmentType = shipmentType,
                channelOrderSource = "JD",
                sendGoods = 1,
                userIp = "127.0.0.1",
            };

            CPT_SubmitOrderRequest request = new CPT_SubmitOrderRequest()
            {
                protocol = JDCPTService.GetInstance.GetProtocol(Enum.ThirdApiType.JDWorldwide),
                param = param
            };

            return SubmitOrderService.GetInstance.InvokeSync(request, order.MallID, order.ID.ToString(), Enum.ThirdApiType.JDWorldwide);

        }


        /// <summary>
        /// 融合收银台 接口测试
        /// </summary>
        public async Task PayTest()
        {
            long mallId = 10365;
            string orderNo = "smo134B2411036510172596";
            decimal totalAmount = 1;
            string openId = "o-_Qg0W_2ltIXP5dvp3J7wiaeOOw";
            string wxAppId = "wx4b967a22c172d061";
            string token = "jdd01w4ASKH4ZYUJDCQMMZK3BREJ4FJQH7FEXZCRR2A6TO2QOUTTIECAT7HGI4PGQTS7SRF33B7JK77VV33V37QTVKD7RUT5K3TR6M6PVMCRNVXYGLTZNUSNA5P2X7XEHUUAXT4N";
            
            var result = await JDMiniPayService.GetInstance.Execute(orderNo, openId, wxAppId, totalAmount, DateTime.Now.AddMinutes(15).ToString("yyyyMMddHHmmss"), "", mallId, token, orderNo); ;

            System.Console.WriteLine(JsonConvert.SerializeObject(result));
        }
    }
}