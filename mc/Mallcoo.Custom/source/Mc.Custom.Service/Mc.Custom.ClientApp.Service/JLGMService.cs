using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.IdCheck;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.YYWL;
using Mc.Custom.ClientApp.Service.MQBusiness;
using Mc.Custom.Entity.YYWL;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Repository;
using ShoppingMall.ContractModel.ShoppingService.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 吉林国贸
    /// </summary>
    public class JLGMService
    {

        #region 电商销售数据同步
        public static async Task<MQNoResultResponse> SalesOrderfRefundSuccessNotify(PostReturnSaleToMQTaskModel data)
        {
            var orderList = ShoppingMall.Service.Client.APIClient.GetInstance.GetReturnOrderBatch(new ShoppingMall.ContractModel.ShoppingService.Order.GetReturnOrderBatchRequest
            {
                MallID = data.MallID,
                ReturnOrderIds = new List<long> { data.ReturnOrderID }
            });
            var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetOrderInfoBatch(new ShoppingMall.ContractModel.ShoppingService.Order.GetOrderInfoBatchRequest
            {
                MallID = data.MallID,
                OrderIds = new List<long> { data.OrderID }
            });
            if (orderList.Code == 1 && orderList.Data != null && orderList.Data.ReturnOrderCount > 0)
            {
                var order = orderList.Data.ReturnOrderSModels.FirstOrDefault();
                //await SyncOrdersToCRM(order);
                if (response.Code == 1 && response.Data != null && response.Data.OrderCount > 0)
                {
                    await SalesOrderRefundService.SalesOrderRefund_JLGMDSDD(data, response.Data.OrderSModels.FirstOrDefault(), order);
                }
            }
            return new MQNoResultResponse { };
        }

        public static async Task<MQNoResultResponse> SalesOrderfPaySuccessNotify(PostSaleToMQTaskModel data)
        {
            var orderList = ShoppingMall.Service.Client.APIClient.GetInstance.GetOrderInfoBatch(new ShoppingMall.ContractModel.ShoppingService.Order.GetOrderInfoBatchRequest
            {
                MallID = data.MallID,
                OrderIds = new List<long> { data.OrderID }
            });
            if (orderList.Code == 1 && orderList.Data != null && orderList.Data.OrderCount > 0)
            {
                var order = orderList.Data.OrderSModels.FirstOrDefault();
                //await SyncOrdersToCRM(order);
                await SalesOrderPayService.SalesOrderPay_JLGMDSDD(data, order);
            }
            return new MQNoResultResponse { };
        }
        #endregion

    }
}
