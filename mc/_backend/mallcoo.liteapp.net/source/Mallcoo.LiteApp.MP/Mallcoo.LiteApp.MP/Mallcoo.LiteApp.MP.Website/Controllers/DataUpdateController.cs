using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class DataUpdateController : Controller
    {
        private WxMiniAppService wxappService = new WxMiniAppService();
        private TemplateService templateService = new TemplateService();
        private static ComponentService componentService = new ComponentService();
        private HistoryService historyService = new HistoryService();
        private AliMiniAppService aliMiniAppService = new AliMiniAppService();

        /// <summary>
        /// 更新商场小程序配置
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ContentResult> UpdateBusinessMiniApp()
        {
            await componentService.UpdateBusinessMiniApp();
            return Content("ok");
        }

        /// <summary>
        /// 更新模板的小程序类型
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ContentResult> UpdateTemplateType()
        {
            await templateService.UpdateTemplateType();
            return Content("ok");
        }

        /// <summary>
        /// 更新历史数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ContentResult> UpdateHistoryData()
        {
            await historyService.UpdateHistoryData();
            return Content("ok");
        }

        /// <summary>
        /// 更新由于MallId带来的缓存问题
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ContentResult> UpdateAliMiniAppMallId() 
        {
            await aliMiniAppService.UpdateMiniMallId();
            return Content("ok");
        }
    }
}