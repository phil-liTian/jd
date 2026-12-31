using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.FundOversea;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    /// <summary>
    /// 资金出境
    /// </summary>
    public partial class PayService
    {
        #region 资金出境信息完善

        /// <summary>
        /// 报关接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Obsolete]
        public async Task<PayResponse<OrderFundOverseaMsgCompleteResponse>> OrderFundOverseaMsgCompleteAsync(OrderFundOverseaMsgCompleteRequest request)
        {
            return await _client.PostAsync<OrderFundOverseaMsgCompleteRequest, PayResponse<OrderFundOverseaMsgCompleteResponse>>(Resource.OrderFundOverseaMsgComplete, request);
        }

        /// <summary>
        /// 报关接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<OrderFundOverseaMsgCompleteResponse> OrderFundOverseaMsgComplete(OrderFundOverseaMsgCompleteRequest request)
        {
            return _client.Post<OrderFundOverseaMsgCompleteRequest, PayResponse<OrderFundOverseaMsgCompleteResponse>>(Resource.OrderFundOverseaMsgComplete, request);
        }

        #endregion

        #region 创建支付中心资金出境单


        /// <summary>
        ///异步c
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundOverseaPayOrderCreateResponse>> CreatePayFundOverseaOrderAsync(FundOverseaPayOrderCreateRequest request)
        {
            return await _client.PostAsync<FundOverseaPayOrderCreateRequest, PayResponse<FundOverseaPayOrderCreateResponse>>(Resource.CreatePayFundOverseaOrder, request);
        }

        /// <summary>
        /// 创建支付中心资金出境单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<FundOverseaPayOrderCreateResponse> CreatePayFundOverseaOrder(FundOverseaPayOrderCreateRequest request)
        {
            return _client.Post<FundOverseaPayOrderCreateRequest, PayResponse<FundOverseaPayOrderCreateResponse>>(Resource.CreatePayFundOverseaOrder, request);
        }

        #endregion

        #region 获取可出境订单列表

        /// <summary>
        /// 获取可出境订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ShopOrderListCanFundOverSeaResponse>> GetShopOrderListCanFundOverSeaAsync(ShopOrderListCanFundOverSeaRequest request)
        {
            return await _client.PostAsync<ShopOrderListCanFundOverSeaRequest, PayResponse<ShopOrderListCanFundOverSeaResponse>>(Resource.GetShopOrderListCanFundOverSea, request);
        }

        /// <summary>
        /// 获取可出境订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<ShopOrderListCanFundOverSeaResponse> GetShopOrderListCanFundOverSea(ShopOrderListCanFundOverSeaRequest request)
        {
            return _client.Post<ShopOrderListCanFundOverSeaRequest, PayResponse<ShopOrderListCanFundOverSeaResponse>>(Resource.GetShopOrderListCanFundOverSea, request);
        }

        #endregion


        #region 查询商户资金出境详情

        /// <summary>
        /// 异步查询商户资金出境详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ShopFundOverseaDetailResult>> ShopFundOverseaDetailQueryAsync(ShopFundOverseaDetailRequest request)
        {
            return await _client.PostAsync<ShopFundOverseaDetailRequest, PayResponse<ShopFundOverseaDetailResult>>(Resource.QueryShopFundOverseaDetail, request);
        }

        /// <summary>
        /// 查询商户资金出境详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<ShopFundOverseaDetailResult> ShopFundOverseaDetailQuery(ShopFundOverseaDetailRequest request)
        {
            return _client.Post<ShopFundOverseaDetailRequest, PayResponse<ShopFundOverseaDetailResult>>(Resource.QueryShopFundOverseaDetail, request);
        }

        #endregion

        #region 创建临时出境批次单

        /// <summary>
        /// 异步创建临时出境批次单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<TempFundOverseaBatchResponse>> CreateTempFundOverseaBatchAsync(TempFundOverseaBatchRequest request)
        {
            return await _client.PostAsync<TempFundOverseaBatchRequest, PayResponse<TempFundOverseaBatchResponse>>(Resource.CreateTempFundOverseaBatch, request);
        }

        /// <summary>
        /// 创建临时出境批次单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<TempFundOverseaBatchResponse> CreateTempFundOverseaBatch(TempFundOverseaBatchRequest request)
        {
            return _client.Post<TempFundOverseaBatchRequest, PayResponse<TempFundOverseaBatchResponse>>(Resource.CreateTempFundOverseaBatch, request);
        }

        #endregion


        #region 获取临时出境数据

        /// <summary>
        /// 获取临时出境数据
        /// </summary>
        /// <returns></returns>
        public async Task<PayResponse<GetTempFundOverseaResponse>> GetTempFundOverseaOrderAsync(GetTempFundOverseaRequest request)
        {
            return await _client.PostAsync<GetTempFundOverseaRequest, PayResponse<GetTempFundOverseaResponse>>(Resource.GetTempFundOverseaOrder, request);
        }

        /// <summary>
        /// 获取临时出境数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<GetTempFundOverseaResponse> GetTempFundOverseaOrder(GetTempFundOverseaRequest request)
        {
            return _client.Post<GetTempFundOverseaRequest, PayResponse<GetTempFundOverseaResponse>>(Resource.GetTempFundOverseaOrder, request);
        }

        #endregion


        #region 申请资金出境

        /// <summary>
        /// 异步申请资金出境
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundOverseaOrderBatchResponse>> CreateFundOverseaOrderBatchAsync(FundOverseaOrderBatchRequest request)
        {
            return await _client.PostAsync<FundOverseaOrderBatchRequest, PayResponse<FundOverseaOrderBatchResponse>>(Resource.ApplyFundOversea, request);
        }

        /// <summary>
        /// 申请资金出境
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<FundOverseaOrderBatchResponse> CreateFundOverseaOrderBatch(FundOverseaOrderBatchRequest request)
        {
            return _client.Post<FundOverseaOrderBatchRequest, PayResponse<FundOverseaOrderBatchResponse>>(Resource.ApplyFundOversea, request);
        }

        #endregion



        #region 申请资金出境

        /// <summary>
        /// 资金出境余额查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundOverseaPoolAmountResponse>> GetFundOverseaPoolAmountAsync(FundOverseaPoolAmountRequest request)
        {
            return await _client.PostAsync<FundOverseaPoolAmountRequest, PayResponse<FundOverseaPoolAmountResponse>>(Resource.QueryFundOverseaPoolAmount, request);
        }

        /// <summary>
        /// 资金出境余额查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public  PayResponse<FundOverseaPoolAmountResponse> GetFundOverseaPoolAmount(FundOverseaPoolAmountRequest request)
        {
            return _client.Post<FundOverseaPoolAmountRequest, PayResponse<FundOverseaPoolAmountResponse>>(Resource.QueryFundOverseaPoolAmount, request);
        }
        #endregion


        #region 查询资金出境申请记录

        /// <summary>
        /// 异步查询资金出境申请记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<GetFundOverseaRecordListResponse>> GetFundOverseaRecordListAsync(GetFundOverseaRecordListRequest request)
        {
            return await _client.PostAsync<GetFundOverseaRecordListRequest, PayResponse<GetFundOverseaRecordListResponse>>(Resource.QueryFundOverseaRecordList, request);
        }

        /// <summary>
        /// 资金出境余额查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<GetFundOverseaRecordListResponse> GetFundOverseaRecordList(GetFundOverseaRecordListRequest request)
        {
            return _client.Post<GetFundOverseaRecordListRequest, PayResponse<GetFundOverseaRecordListResponse>>(Resource.QueryFundOverseaRecordList, request);
        }
        #endregion
    }
}
