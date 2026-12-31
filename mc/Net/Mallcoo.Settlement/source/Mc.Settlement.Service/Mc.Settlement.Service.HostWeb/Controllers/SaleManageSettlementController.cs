using Mc.Settlement.Code;
using Mc.Settlement.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Mc.Settlement.Service.HostWeb.Controllers
{
    /// <summary>
    /// 销控按量计费产品
    /// </summary>
    [Route("[controller]/[action]")]
    [ApiController]
    public class SaleManageSettlementController : ControllerBase
    {
        private SaleManegeProduceService _saleManegeProduceService;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="saleManegeProduceService"></param>
        public SaleManageSettlementController(SaleManegeProduceService saleManegeProduceService)
        {
            _saleManegeProduceService = saleManegeProduceService;
        }

        /// <summary>
        /// 创建销控计费产品子项资金池配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CreateSaleManageProduce(CreateSaleManageProduceRequest request)
        {
            if (!request.Validate())
            {
                return new ResponseModel()
                {
                    Code = (int)SettlementCode.ParamsError,
                    Message = SettlementCode.ParamsError.GetDesc(),
                };
            }
            return await _saleManegeProduceService.CreateSaleManageProduce(request);
        }

        /// <summary>
        /// 资金池变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ChangeCashPoolResponse> ChangeCashPool(ChangeCashPoolRequest request)
        {
            return await _saleManegeProduceService.ChangeCashPool(request);
        }
        /// <summary>
        /// 业务资金锁定操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<SaleManage_PreUseResponse> Pre(SaleManage_PreUseRequest request)
        {

            return await _saleManegeProduceService.Pre(request);
        }

        /// <summary>
        /// 业务资金确认操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> Ensure(SaleManage_EnsureUseRequest request)
        {
            return await _saleManegeProduceService.Ensure(request);
        }


        /// <summary>
        /// 获取资金池资金
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<CashPoolMoneyResponse> GetCashPoolMoney(SaleManage_CashPoolMoneyRequest request)
        {
            return await _saleManegeProduceService.GetCashPoolMoney(request);
        }

        /// <summary>
        /// 校验商场销控产品可用性
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<CheckMallSaleProductResponse> CheckMallSaleProduct(SaleManage_CashPoolMoneyRequest request)
        {
            return await _saleManegeProduceService.CheckMallSaleProduct(request);
        }
    }
}
