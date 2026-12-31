using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.FundOversea;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 资金出境相关能力
    /// </summary>
    public interface IFundOverseaService
    {
        /// <summary>
        /// 获取可出境订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<ShopOrderListCanFundOverSeaResponse>> GetShopOrderListCanFundOverSea(ShopOrderListCanFundOverSeaRequest request);

        /// <summary>
        /// 订单可以使用余额查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<FundOverseaPoolAmountResponse>> GetFundOverseaPoolAmount(FundOverseaPoolAmountRequest request);

        /// <summary>
        /// 创建临时出境单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<TempFundOverseaBatchResponse>> CreateTempFundOverseaBatch(TempFundOverseaBatchRequest request);
        /// <summary>
        /// 得到临时出境数据
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<GetTempFundOverseaResponse>> GetTempFundOverseaOrder(GetTempFundOverseaRequest request);

        /// <summary>
        /// 申请资金出境
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<FundOverseaOrderBatchResponse>> CreateFundOverseaOrderBatch(FundOverseaOrderBatchRequest request);

        /// <summary>
        /// 查询资金出境申请记录
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<GetFundOverseaRecordListResponse>> GetFundOverseaRecordList(GetFundOverseaRecordListRequest request);
        /// <summary>
        /// 查询商户资金出境详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<ShopFundOverseaDetailResult>> ShopFundOverseaDetailQuery(ShopFundOverseaDetailRequest request);

        /// <summary>
        /// 创建资金处境单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<FundOverseaPayOrderCreateResponse>> CreatePayFundOverseaOrder(FundOverseaPayOrderCreateRequest request);
    }
}
