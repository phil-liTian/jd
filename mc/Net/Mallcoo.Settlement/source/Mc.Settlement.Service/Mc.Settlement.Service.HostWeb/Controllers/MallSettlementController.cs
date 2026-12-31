using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Settlement.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Raven.AspNetCore.WebApiExtensions.Tracing;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Mc.Settlement.Service.HostWeb.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class MallSettlementController : ControllerBase
    {
        private MallSettlementService _mallSettlementService;
        public MallSettlementController(MallSettlementService mallSettlementService)
        {
            _mallSettlementService = mallSettlementService;
        }

        [HttpPost]
        /// <summary>
        /// 业务资金预操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PreUseResponse> Pre(PreUseRequest request)
        {
            return await _mallSettlementService.Pre(request);
        }
        [HttpPost]
        /// <summary>
        /// 业务资金确认操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> Ensure(EnsureUseRequest request)
        {
            return await _mallSettlementService.Ensure(request);
        }
        [HttpGet]
        /// <summary>
        /// 初始化数据
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> IniteData()
        {
            return await _mallSettlementService.IniteData();
        }
        [HttpPost]
        /// <summary>
        /// 获取资金池资金
        /// </summary>
        /// <returns></returns>
        public async Task<CashPoolMoneyResponse> GetCashPoolMoney(CashPoolMoneyRequest request)
        {
            return await _mallSettlementService.GetCashPoolMoney(request);
        }
        [HttpPost]
        /// <summary>
        /// 批量获取资金池资金
        /// </summary>
        /// <returns></returns>
        public async Task<CashPoolMoneyListResponse> GetCashPoolMoneyList(CashPoolMoneyListRequest request)
        {
            return await _mallSettlementService.GetCashPoolMoneyList(request);
        }
    }
}
