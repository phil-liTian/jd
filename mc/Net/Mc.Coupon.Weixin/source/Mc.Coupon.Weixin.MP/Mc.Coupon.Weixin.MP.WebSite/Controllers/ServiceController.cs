using Mc.Coupon.Weixin.MP.Service;
using Mc.Coupon.Weixin.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Coupon.Weixin.MP.WebSite.Controllers
{
    public class ServiceController : Controller
    {
        MallService _service = new MallService();
        WxApiConfigService _service2 = new WxApiConfigService();
        private CardVoucherRuleService ruleService = new CardVoucherRuleService();


        [HttpPost]
        public JsonResult Import()
        {
            HttpPostedFileBase file = Request.Files["Filedata"];

            int fileSizeInBytes = file.ContentLength;
            MemoryStream target = new MemoryStream();
            file.InputStream.CopyTo(target);
            byte[] data = target.ToArray();

            return Json(new { FileName = file.FileName, KeyContent = Convert.ToBase64String(data) });
        }

        [HttpPost]
        public JsonResult ImportFotUtf8()
        {
            HttpPostedFileBase file = Request.Files["Filedata"];

            int fileSizeInBytes = file.ContentLength;
            MemoryStream target = new MemoryStream();
            file.InputStream.CopyTo(target);
            byte[] data = target.ToArray();

            return Json(new { FileName = file.FileName, KeyContent = System.Text.Encoding.UTF8.GetString(data) });
        }

        /// <summary>
        /// 查找商场
        /// </summary>
        /// <param name="name"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetMallList(string name, int limit = 10)
        {
            List<object> dataList = new List<object>();

            var mallList = await _service.GetMallList(name, limit: limit);
            if (mallList != null)
            {
                foreach (var mall in mallList)
                {
                    dataList.Add(new
                    {
                        mall.ID,
                        mall.Name,
                        FullName = string.Format("[{0}]|{1}", mall.ID, mall.Name),
                        Logo = mall.Logo ?? "",
                    });
                }
            }

            return Json(new { total = mallList.Count(), malls = dataList });
        }

        /// <summary>
        /// 临时方法 复制10008的配置到-10000，只操作一次，后期可删
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> Copy10008ToFu10000(string code)
        {
            if (code.Equals("AKGk8eDQEQ"))
            {
                var mallId = Convert.ToInt64(WebConfig.DefaultMallID);
                await _service2.Copy10008ToFu10000(mallId);
                return "OK";

            }
            return "不要瞎操作！";
        }

        /// <summary>
        /// 券模板名称自动补全
        /// </summary>
        /// <param name="name"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> RuleNameAuto(string name, int limit = 10)
        {
            var ruleList = await ruleService.RuleAutoComplete(name, limit);
            return Json(new { rules = ruleList });
        }
    }
}