using Mc.Custom.BIAPIClient.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using YiJia.Tenant.ContractModel;
using YiJia.Tenant.ContractModel.BI;
using YiJia.Tenant.ContractModel.MP;
using YiJia.Tenant.ContractModel.YJ;
using YiJia.Tenant.Entity;
using YiJia.Tenant.Service;

namespace YiJia.Tenant.API.Controllers
{
    /// <summary>
    /// 店铺分布分析
    /// </summary>
    public class ShopDisAnalysisController : BaseAPIController
    {
        /// <summary>
        /// 店铺销售分析
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<ShopSalesAnalysisModel>>> SalesAnalysis(ShopSalesRequest request)
        {
            return await ShopDisAnalysisService.SalesAnalysis(request);
        }

        /// <summary>
        /// 店铺合同分析
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<ShopContractsAnalysisModel>>> ContractAnalysis(ShopContractRequest request)
        {
            return await ShopDisAnalysisService.ContractAnalysis(request);
        }
    }
}
