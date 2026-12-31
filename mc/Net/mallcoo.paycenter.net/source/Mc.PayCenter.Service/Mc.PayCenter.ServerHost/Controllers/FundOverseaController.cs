using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.FundOversea;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 资金出境接口
    /// </summary>
    [Route("[controller]/[action]")]
    public class FundOverseaController : ApiControllerBase
    {

        private IFundOverseaService fundOverseaService;

        public FundOverseaController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            fundOverseaService = ObjectFactory.GetInstance<IFundOverseaService>(_services);
        }


        /// <summary>
        /// 创建支付中心资金出境单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<FundOverseaPayOrderCreateResponse>> CreatePayFundOverseaOrder(FundOverseaPayOrderCreateRequest request)
        {
            if (!request.Validate())
            {
                return new PayResponse<FundOverseaPayOrderCreateResponse>()
                {
                    Code = (int)ResponseCode.InvalidParam,
                    Data = new FundOverseaPayOrderCreateResponse { },
                    Message = string.Format(ResponseCode.InvalidParam.Description(), "创建资金出境单")
                };
            }
            return await fundOverseaService.CreatePayFundOverseaOrder(request);
        }



        /// <summary>
        /// 获取可出境订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ShopOrderListCanFundOverSeaResponse>> GetShopOrderListCanFundOverSea(ShopOrderListCanFundOverSeaRequest request)
        {
            if (!request.Validate())
            {
                return new PayResponse<ShopOrderListCanFundOverSeaResponse>()
                {
                    Code = (int)ResponseCode.InvalidParam,
                    Data = new ShopOrderListCanFundOverSeaResponse { },
                    Message = string.Format(ResponseCode.InvalidParam.Description(), "获取可出境订单列表")
                };
            }
            return await fundOverseaService.GetShopOrderListCanFundOverSea(request);
        }

        /// <summary>
        /// 资金出境余额查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<FundOverseaPoolAmountResponse>> GetFundOverseaPoolAmount(FundOverseaPoolAmountRequest request)
        {
            return await fundOverseaService.GetFundOverseaPoolAmount(request);
        }

        /// <summary>
        /// 创建临时出境批次单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<TempFundOverseaBatchResponse>> CreateTempFundOverseaBatch(TempFundOverseaBatchRequest request)
        {
            return await fundOverseaService.CreateTempFundOverseaBatch(request);
        }

        /// <summary>
        /// 获取临时出境数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<GetTempFundOverseaResponse>> GetTempFundOverseaOrder(GetTempFundOverseaRequest request)
        {
            return await fundOverseaService.GetTempFundOverseaOrder(request);
        }

        /// <summary>
        /// 申请资金出境
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<FundOverseaOrderBatchResponse>> CreateFundOverseaOrderBatch(FundOverseaOrderBatchRequest request)
        {
            return await fundOverseaService.CreateFundOverseaOrderBatch(request);
        }

        /// <summary>
        /// 查询资金出境申请记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<GetFundOverseaRecordListResponse>> GetFundOverseaRecordList(GetFundOverseaRecordListRequest request)
        {
            return await fundOverseaService.GetFundOverseaRecordList(request);
        }


        /// <summary>
        /// 查询商户资金出境详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ShopFundOverseaDetailResult>> ShopFundOverseaDetailQuery(ShopFundOverseaDetailRequest request)
        {
            return await fundOverseaService.ShopFundOverseaDetailQuery(request);
        }

        /// <summary>
        /// 查询资金出境单列表
        /// </summary>
        /// <returns></returns>
        public PayResponse<FundOverseaOrderListResponse> GetFundOverseaOrderList(FundOverseaOrderListRequest request)
        {
            return null;
        }

        /// <summary>
        /// 订单资金状态出境查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<OrderFundOverseaStateQueryResponse>> OrderFundOverseaStateQuery(OrderFundOverseaStateQueryRequest request)
        {
            return null;
        }
    }
}
