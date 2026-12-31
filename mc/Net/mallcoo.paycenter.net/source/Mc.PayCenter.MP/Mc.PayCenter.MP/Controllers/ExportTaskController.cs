using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Models.ExportTask;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    /// <summary>
    /// 导出任务
    /// </summary>
    public class ExportTaskController : BaseController
    {

        private readonly IHttpContextAccessor httpContextAccessor;
        public ExportTaskController(IHttpContextAccessor _httpContextAccessor)
        {
            this.httpContextAccessor = _httpContextAccessor;
        }
        /// <summary>
        /// 导出任务
        /// </summary>
        private ExportTaskService exTaskSer = new ExportTaskService();

        public ActionResult List(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="searchModel">查询实体</param>
        /// <param name="jsFunc">方法名</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(SearchExportTaskModel searchModel,string jsFunc,int pageIndex=1,int pageSize=10)
        {
            //判断商场权限
            if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallID))
            {
                throw new McPayMpException(ResponseCode.NotHasAuthorization);
            }

            var turpItem = await exTaskSer.GetList_Async(mallId: searchModel.MallID, UID: Identity.CMSUser.ID, type: searchModel.Type, status: searchModel.Status, startExportTime: searchModel.StartExportTime, endExportTime: searchModel.EndExportTime, skip: (pageIndex - 1)* pageSize, limit: pageSize);
            ViewBag.list = turpItem.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, turpItem.Item2, jsFunc + "({0})");
            return View();
        }

        //导出
        [HttpGet]
        public async Task OssDownload(string url)
        {
            //注入httpContext
            Mc.MultiMedia.OSS.Client.Core.PubUtil.AddHttpContextAccessor(httpContextAccessor);
            await Mc.MultiMedia.OSS.Client.Core.PubUtil.DownLoad(url);
        }
    }
}