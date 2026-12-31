using Mc.Promotion.MP.Service;
using Mc.Promotion.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Promotion.MP.WebSite.Controllers
{
    public class TestController : BaseController
    {

        #region 初始化

        /// <summary>
        /// 卡券规则信息服务
        /// </summary>
        private static TestService testService = new TestService();

        #endregion

        // GET: Test
        public async Task<ActionResult> Index()
        {
            TestRequest request = new TestRequest() {
                 ID = 1
            };
            var response = await testService.GetTest(request);
            return View();
        }
    }
}