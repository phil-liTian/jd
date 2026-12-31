using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using Mc.Tuan.MP.Business;
using Mc.Tuan.MP.WebSite.Filter;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using static Dapper.SqlMapper;

namespace Mc.Tuan.MP.WebSite.Controllers
{
    public class ShareProfitController : BaseController
    {

        [CheckPermission(TuanPermissionList.EnableShareProfit)]
        public async Task<IActionResult> List()
        {
            ViewBag.TuanList = await TuanBusiness.GetTuanByMallId(MallID);
            return View();
        }


        /// <summary>
        /// 拼单导出
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(TuanPermissionList.EnableShareProfit, "json")]
        public async Task<JsonResult> ShareDetailExport(ShareProfitListQueryModel model)
        {
            try
            {
                var task = new ExportTask
                {
                    Creator = Identity.CMSUser.NickName,
                    ExportType = ExportEnum.TuanShareDetail,
                    Status = TaskState.Watting,
                    QueryModel = JsonConvert.SerializeObject(model),
                    CreateTime = DateTime.Now,
                    NextExeTime = DateTime.Now,
                    MallId = model.MallID,
                    CreatorId = Identity.CMSUser.ID
                };
                await OrderBusiness.SaveTask(task);
                return Json(new { Code = 1, Message = "ok" });

            }
            catch (Exception ex)
            {
                return Json(new { Code = 500, ex.Message });
            }
        }
    }
}
