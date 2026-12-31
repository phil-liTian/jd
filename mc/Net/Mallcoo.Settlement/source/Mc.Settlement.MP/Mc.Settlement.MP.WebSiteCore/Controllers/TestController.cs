using Mc.Settlement.Business;
using Mc.Settlement.MP.WebSite.Filter;
using Mc.Settlement.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Settlement.MP.WebSite.Controllers
{
    [Route("[controller]/[action]")]
    public class TestController : BaseController
    {
        private CashPoolingBusiness _cashPoolingBusiness;
        public TestController(CashPoolingBusiness cashPoolingBusiness)
        {
            _cashPoolingBusiness = cashPoolingBusiness;
        }
        [HttpGet]
        public async Task<string> Invoke()
        {
            return "ok";
        }
        [HttpGet]
        [CheckPermission(PermissionList.SettlementList)]
        public async Task<string> RefreshData()
        {

            //try
            //{
            //    await _cashPoolingBusiness.RefreshCashPooling();
            //}
            //catch (Exception ex)
            //{
            //    return ex.Message;
            //}
            return "ok";
        }
    }
}