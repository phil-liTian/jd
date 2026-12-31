using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.CouponThird.API.Client;
using Mc.CouponThird.API.ContractModel.DTO;
using Mc.CouponThird.Enum;
using Mc.Custom.ClientApp.Repository.Coupon;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.LH;
using Mc.Custom.ClientApp.Service.MQBusiness;
using Mc.Custom.ClientApp.Service.MQBusiness.WuYue.CMember;
using Mc.Custom.Entity.Coupons;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using ResponseModel = Mc.Custom.ClientApp.Service.ContractModel.ResponseModel;

namespace Mc.Custom.ClientApp.Service
{
    public class SalesOrderService
    {
        #region 消息订阅处理
        /// <summary>
        /// 消息订阅 - 电商订单支付成功
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> SalesOrderfPaySuccessNotify(SalesDataSyncRequest request)
        {
            switch (request.MallType)
            {
                case "YYWLGC":
                    return await YYWLService.SalesOrderfPaySuccessNotify(request.Data);
                case "JLGMDSDD":
                    return await JLGMService.SalesOrderfPaySuccessNotify(request.Data);
                case "ZYDataSync":
                    return await SalesOrderPayService.SalesOrderPay_ZhuoYueGroup(request.Data);
                case "FXDataSync":
                    return await SalesOrderPayService.SalesOrderPay_FXGroup(request.Data);
                case "XAJAH":
                    return await XAJAHService.SalesOrderfPaySuccessNotify(request.Data);
                case "XYJC":
                    return await XAJAHService.SalesOrderfPaySuccessNotify(request.Data,true);
            }

            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }
        /// <summary>
        /// 消息订阅 - 电商订单退款成功
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> SalesOrderfRefundSuccessNotify(SalesDataReturnSyncRequest request)
        {
            switch (request.MallType)
            {
                case "YYWLGC":
                    return await YYWLService.SalesOrderfRefundSuccessNotify(request.Data);
                case "JLGMDSDD":
                    return await JLGMService.SalesOrderfRefundSuccessNotify(request.Data);
                case "ZYDataSync":
                    return await SalesOrderRefundService.SalesOrderRefund_ZhuoYueGroup(request.Data);
                case "XAJAH":
                    return await XAJAHService.SalesOrderfRefundSuccessNotify(request.Data);
                case "XYJC":
                    return await XAJAHService.SalesOrderfRefundSuccessNotify(request.Data, true);
            }

            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }

        /// <summary>
        /// 消费订阅--电商收货地址变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Service.ContractModel.MQ.MQNoResultResponse> ECommerceAddressChange(ECommerceAddressChangeRequest request)
        {
            switch (request.MallType)
            {
                case "CQDDH":
                    return await ECommerceAddressChangeService.ECAddressChange_CQDDH(request.Data);
            }

            return new Service.ContractModel.MQ.MQNoResultResponse() { Code = 1 };
        }
        #endregion
    }
}
