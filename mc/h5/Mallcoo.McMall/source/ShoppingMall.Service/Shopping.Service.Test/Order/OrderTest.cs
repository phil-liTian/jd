using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Web.Util;

namespace Shopping.Service.Test.Order
{
    [TestClass]
    public class OrderTest
    {
        public OrderTest()
        {
            string url = "http://shopping.service-t.mallcoo.cn/";
            //string url = "http://localhost:8280/"; 
            ShoppingMall.Service.Client.APIClient.Init(new RpcHttpClient(url, timeout: 1000 * 90));
        }
        [TestMethod]
        [Description("测试获取‘交易完成’的订单信息")]
        public void Test_GetCompletedOrders()
        {
            var request = new GetCompletedOrderRequest()
            {  
                MallID=10296,
                pageIndex=1,
                pageSize=100
            };

            ResponseModel<OrderResponse> response = ShoppingMall.Service.Client.APIClient.GetInstance.GetCompletedOrders(request);

            Assert.IsFalse(response.Code != (int)CodeEnum.Success, response.Message.ToString());

        }

        [TestMethod]
        [Description("测试批量获取订单信息")]
        public void Test_GetOrderInfoBatch()
        {
            var request = new GetOrderInfoBatchRequest()
            {
                MallID = 10296,
                OrderIds = new List<long>() { 1008490, 1008450 }
            };

            ResponseModel<OrderResponse> response = ShoppingMall.Service.Client.APIClient.GetInstance.GetOrderInfoBatch(request);

            Assert.IsFalse(response.Code != (int)CodeEnum.Success, response.Message.ToString());

        }

        [TestMethod]
        [Description("测试批量查询退款单信息")]
        public void Test_GetReturnOrderBatch()
        {
            var request = new GetReturnOrderBatchRequest()
            {
                MallID = 10296,
                ReturnOrderIds = new List<long>() { 4459, 4458 }
            };

            ResponseModel<ReturnOrderSearchResponse> response = ShoppingMall.Service.Client.APIClient.GetInstance.GetReturnOrderBatch(request);

            Assert.IsFalse(response.Code != (int)CodeEnum.Success, response.Message.ToString());

        }

        [TestMethod]
        [Description("测试 退款完成回调 ")]
        public void Test_RefundNotifySigned()
        {
            var request = new RefundNotifyRequest()
            {
                RefundNo = "12324",
                Timestamp = DateTime.UtcNow.ToString(),
                AppKey = "",
            };
            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");

            var response = ShoppingMall.Service.Client.APIClient.GetInstance.RefundNotifySigned(request);

            Assert.IsFalse(response.Code != (int)CodeEnum.Success, response.Message.ToString());

        }

        [TestMethod]
        [Description("测试 自动退款")]
        public void Test_AutoRefund()
        {
            var request = new AutoRefundRequest()
            {
                MallID = 10296,
                ShopID = 1004438,
                UID = 0,
                UName = "系统自动退款",
                OrderID = 1004449,
                OrderDetailID = 144682,
                BackQuantity = 1,
                ReturnNote = "系统自动退款",
                ReturnReason = "系统自动退款",
                IsForce = true,
                Timestamp = DateTime.UtcNow.ToString(),
            };
            
            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");

            var response = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);

            Assert.IsFalse(response.Code != (int)CodeEnum.Success, response.Message.ToString());

        }

        [TestMethod]
        public void Test_GetCategoryChosen() {
            string url = "http://shopping.service-t.mallcoo.cn/";
            ShoppingMall.Service.Client.APIClient.Init(new RpcHttpClient(url, timeout: 1000 * 90));
            var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetCategoryChosen(10296);
            var response1 = ShoppingMall.Service.Client.APIClient.GetInstance.GetProductChosenCategory(10296);
        }
    }
}
