using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models.FundOversea;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Mc.MPUserIdentity.Enum;

namespace Mc.PayCenter.MP.Controllers
{
    /// <summary>
    /// 资金出境单列表
    /// </summary>
    [CheckPermission(PayCenterPermissionList.FundOverSeaOrderList)]
    public class FundOverseaController : BaseController
    {

        /// <summary>
        /// 任务
        /// </summary>
        private ExportTaskService exportTaskSer = new ExportTaskService();

        /// <summary>
        /// 资金出境单列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 资金出境单下载
        /// </summary>
        /// <param name="searchModel">支付单实体</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> FundOverseaOrdersExport(FundOverseaGetListRequest searchModel)
        {
            if (Identity.CMSUser != null && Identity.CMSUser.ID > 0 && searchModel.MallId > 0)
            {
                //判断商场权限
                if (Identity.CMSUser.IdentityType != CMSUserType.InnerUser && !Identity.CMSUser.MallIDList.Contains(searchModel.MallId))
                {
                    return Json(new { success = false, mess = "没有此权限" });
                }

                var minute = WebConfig.Search_Minute;
                if (IsInt(minute))
                {
                    var _minute = Convert.ToInt32(minute);
                    var isExists = await exportTaskSer.IsExists(mallid: searchModel.MallId, uid: Identity.CMSUser.ID, exportType: ExportTaskType.FundOverseaOrderList, minute: _minute, FilterExp: JsonConvert.SerializeObject(searchModel));
                    if (isExists)
                    {
                        return Json(new { success = true, mess = _minute + "分钟内已下载过" });
                    }
                    else
                    {
                        ExportTask exportTask = new ExportTask();
                        exportTask.ExportTaskType = ExportTaskType.FundOverseaOrderList;
                        exportTask.FilterExp = JsonConvert.SerializeObject(searchModel);
                        exportTask.MallID = searchModel.MallId;
                        exportTask.Status = ExportTaskStatus.Queue;
                        exportTask.UID = Identity.CMSUser.ID;
                        await exportTaskSer.InsertAsync(entity: exportTask);
                        return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
                    }
                }
                else
                {
                    return Json(new { success = false, mess = "配置文件分钟设置错误,请联系管理员" });
                }
            }
            else
            {
                return Json(new { success = false, mess = "查询条件错误" });
            }
        }

    }
}