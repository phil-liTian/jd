using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class ServiceController : Controller
    {
        private static List<DataModel> tracingDatas = new List<DataModel>()
        {
            new DataModel(){ Id ="systemError",  Name="系统异常"},
            new DataModel(){ Id ="invokeError",  Name="接口异常"},
            new DataModel(){ Id ="webviewError",  Name="网页出错"},
            new DataModel(){ Id ="log",  Name="普通日志"},
            new DataModel(){ Id ="visit",  Name="页面访问"},
             new DataModel(){ Id ="request",  Name="网络请求"},
            new DataModel(){ Id ="memory",  Name="内存不足"},
        };

        // GET: Service
        /// <summary>
        /// 获取tracing自动完成的提示内容
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(LiteAppPermissionList.LiteAppList)]
        public async Task<JsonResult> AutoCompleteTracingId(string fieldValue)
        {
            var tempRules = from c in tracingDatas
                            select new { id = c.Id, name = c.Name };
            List<Object> rules = tempRules.ToList<Object>();
            rules.Insert(0, new { id = "-1", name = fieldValue });//加默认值，默认值是
            return Json(new { code = Code.ApiReponseCode.Success, data = rules.ToList<Object>()});
        }

    }
}