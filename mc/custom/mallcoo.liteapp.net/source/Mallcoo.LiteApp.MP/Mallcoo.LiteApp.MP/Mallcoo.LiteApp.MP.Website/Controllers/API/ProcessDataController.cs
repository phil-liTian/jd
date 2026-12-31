using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers.Api
{
    /// <summary>
    /// 这边进行数据整理，刷数据使用的方法
    /// 注意控制权限，只能在
    /// </summary>
    public class ProcessDataController : BasicApiController
    {
        private WxMiniAppAutoUpgradeService miniAppAutoUpgradeService = new WxMiniAppAutoUpgradeService();

        /// <summary>
        /// 更新单条数据
        /// </summary>
        /// <param name="taskId"></param>
        /// <returns></returns>
        [ProcessData]
        [HttpGet]
        [CheckPermisssionWebApi(LiteAppPermissionList.LiteAppList)]
        public async Task<string> ProcessAutoUpgradeDataTestOne(long taskId)
        {
            await miniAppAutoUpgradeService.SetUpdateTaskToBegining(taskId);
            return "ok";
        }
    }
}