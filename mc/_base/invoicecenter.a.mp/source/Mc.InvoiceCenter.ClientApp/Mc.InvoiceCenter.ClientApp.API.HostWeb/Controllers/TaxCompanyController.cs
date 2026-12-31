using Mc.InvoiceCenter.ClientApp.API.HostCore.Filter;
using Mc.InvoiceCenter.ClientApp.Service;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.InvoiceCenter.ClientApp.API.HostCore.Controllers
{
    public class TaxCompanyController : BaseApiController
    {
        /// <summary>
        /// 根据名称查询纳税公司信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TaxCompanyListResponse> QueryTaxCompanyList(TaxCompanyListRequest request)
        {
           return await TaxCompanyService.QueryTaxCompanyList(request);
        }

        /// <summary>
        /// 注册回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PtCommonResponse> RegisterNotify(PtCommonRequest request)
        {
            return await TaxCompanyService.RegisterNotify(request);
        }
    }
}
