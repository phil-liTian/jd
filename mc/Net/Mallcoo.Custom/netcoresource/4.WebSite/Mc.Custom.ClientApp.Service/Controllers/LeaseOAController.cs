using Mc.Custom.ClientApp.Service.ContractModel.LeaseOA;
using Mc.Custom.ClientApp.Service.ContractModel.Response;
using Mc.Custom.Entity.Lease;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Custom.ClientApp.Service.HostCore.Controllers
{
    /// <summary>
    /// 物品租借
    /// </summary>
    public class LeaseOAController : BaseApiController
    {
        #region service注入
        private readonly LeaseOAService _leaseService;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="leaseService"></param>
        public LeaseOAController(LeaseOAService leaseService)
        {
            _leaseService = leaseService;
        }
        #endregion

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<LeaseConfigModel>> LeaseConfig(Mc.Custom.ClientApp.Service.ContractModel.BaseMallIdRequest request)
        {
            var result = await _leaseService.GetLeaseConfig(request);
            if (result != null)
            {
                var data = Mc.Util.ModelConverter.ConvertObject<LeaseConfig, LeaseConfigModel>(result);
                return new BaseResponse<LeaseConfigModel>() { Code = 1, Data = data };
            }
            return new BaseResponse<LeaseConfigModel>() { Code = 0, Message = "未配置物品租借" };
        }

        /// <summary>
        /// 获取租借地点
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<GetStockAddressesModel>> GetStockAddresses(ContractModel.BaseMallIdRequest request)
        {
            var model = await _leaseService.GetLeaseConfig(request);
            if (model == null || model.AddressList == null)
            {
                return new BaseResponse<GetStockAddressesModel>() { Code = 0, Message = "未配置租借地点" };
            }
            GetStockAddressesModel data = new GetStockAddressesModel();
            data.StockAddress = Mc.Util.ModelConverter.ConvertObject<LeaseConfig, LeaseConfigModel>(model);
            data.IsSameAddress = model.IsSameAddress;
            return new BaseResponse<GetStockAddressesModel>() { Code = 1, Data = data };
        }
        /// <summary>
        /// 获取剩余库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<List<StockAddressModel>>> GetStockCount(ContractModel.BaseIDRequest request)
        {
            var model = await _leaseService.GetStockCount(request);
            if (model == null)
            {
                return new BaseResponse<List<StockAddressModel>>() { Code = 0, Message = "无库存地点" };
            }

            var data = Mc.Util.ModelConverter.ConvertObject<List<Entity.Lease.StockAddress>, List<StockAddressModel>>(model);

            return new BaseResponse<List<StockAddressModel>>() { Code = 1, Data = data };
        }


        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<List<LeaseOrderModel>>> GetOrderList(OAGetOrderListRequest request)
        {
            if (request.MallID == 0)
            {
                return new BaseResponse<List<LeaseOrderModel>> { Code = 0, Message = "参数错误" };
            }

            return await _leaseService.GetOrderList(request);
        }

        /// <summary>
        /// 是否支付 费用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<PayLeaseItemInfoModel>> GetPayLeaseItemInfo(OALeaseRemandItemRequest request)
        {
            return await _leaseService.GetPayLeaseItemInfo(request);
        }



        /// <summary>
        /// 确认出借
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse> LeaseItem(OALeaseRemandItemRequest request)
        {
            var entity = await _leaseService.LeaseItem(request);
            return entity;
        }
        /// <summary>
        /// 验证出借
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse<GetCheckLeaseItemModel>> CheckLeaseItem(OALeaseRemandItemRequest request)
        {
            var model = await _leaseService.CheckLeaseItem(request);//获取配置
            return model;
        }
        /// <summary>
        /// 确认归还(无使用费归还)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse> RemandItem(OALeaseRemandItemRequest request)
        {
            var result = await _leaseService.RemandItem(request);
            return result;
        }

        /// <summary>
        /// 退款-重试
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BaseResponse> RetryRemand(OARetryRefundRequest request)
        {
            var result = await _leaseService.RetryRemand(request);
            return result;
        }




    }
}
