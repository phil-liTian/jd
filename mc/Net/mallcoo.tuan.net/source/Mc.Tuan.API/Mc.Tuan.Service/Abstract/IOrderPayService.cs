using Mc.Mall.Enum;
using Mc.Tuan.API.ContractModel.Order;
using Mc.Tuan.Entity;
using Newtonsoft.Json.Linq;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service.Abstract
{
    /// <summary>
    /// 订单支付服务
    /// </summary>
    public interface IOrderPayService
    {
        /// <summary>
        /// 创建订单
        /// </summary>
        /// <returns></returns>
        Task<ResponseModel<OrderDetailDto, int>> CreateOrderAsync(CreateRequest request, List<KeyValuePair<string, DateTime>> eventTimes = null);
        /// <summary>
        /// 创建支付中心订单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="eventTimes"></param>
        /// <returns></returns>
        Task<ResponseModel<OrderDetailDto, int>> CreateOrderForPayCenterAsync(CreateRequest request, List<KeyValuePair<string, DateTime>> eventTimes = null, string orderIp = "");
        ///// <summary>
        ///// 获取支付票据
        ///// </summary>
        ///// <returns></returns>
        //Task<PayResponse> GetPayTokenAsync(PayRequest request);

        /// <summary>
        /// 支付成功回调
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="orderId"></param>
        /// <param name="payNumber"></param>
        /// <param name="fee"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> PaySuccessCallback(int channel, string orderId, string payNumber, decimal fee, DateTime payTime);

        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="orderId"></param>
        /// <param name="payNumber"></param>
        /// <param name="fee"></param>
        /// <param name="payTime"></param>
        /// <returns></returns>
        ResponseModel<int> PaySuccessCallbackForPayCenter(int channel, string orderId, string payNumber, decimal fee, DateTime payTime);

        ///// <summary>
        ///// 获取支付类型
        ///// </summary>
        ///// <param name="mid"></param>
        ///// <param name="sid"></param>
        ///// <param name="datasource"></param>
        ///// <returns></returns>
        //Task<PayTypeResponse> GetPayType(long mid, long sid = 0, DataSource datasource = DataSource.Web);

        /// <summary>
        /// 创建支付中心支付单
        /// </summary>
        /// <returns></returns>
        Task<ResponseModel<int>> CreatePayOrderAsync(CreatePayOrderRequest request);


        Task<ResponseModel<int>> UpdateGroupOfferedNumber(long groupId, long mallId, long tuanId);

        Task<ResponseModel<int>> UpdateGroupOfferedNumberInc(long groupId, long mallId, long tuanId, int groupPeopleNumber);
    }
}
