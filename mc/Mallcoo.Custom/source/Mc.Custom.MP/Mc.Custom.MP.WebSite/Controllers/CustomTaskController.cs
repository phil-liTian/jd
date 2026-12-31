using Mc.Custom.Entity.DYC;
using Mc.Custom.MP.Business.DYC;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class CustomTaskController : BaseController<CustomTaskActivityBusiness>
    {
        /// <summary>
        /// 活动列表页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        public async Task<ActionResult> CustomTaskList(long mallid, string ActivityName, int? status, DateTime? begin, DateTime? end, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.GetTaskActivity(mallid, ActivityName, status, begin, end, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;

            var CustomTaskUrl = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "CustomTaskUrl",
                MallID = mallid
            });
            if (CustomTaskUrl.Code == 1 && CustomTaskUrl.Data != null)
            {
                ViewBag.ActivityUrl = CustomTaskUrl.Data.ConfigValue.Replace("{mallid}", mallid + "");
            }

            return View();
        }
        /// <summary>
        /// 活动修改页
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="id"></param>
        /// <param name="Readonly"></param>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        public async Task<ActionResult> CustomTaskEdit(long mallid,long? id,bool Readonly=false)
        {
            CustomTaskActivity entity = new CustomTaskActivity();
            if (id.HasValue)
            {
              var entityresuult=  await baseBusiness.CustomTaskActivityDetail(id.Value);
                if (entityresuult.Item2)
                {
                    entity = entityresuult.Item1;
                }
            }
            ViewBag.entity = entity;
            ViewBag.mallid = mallid;
            ViewBag.Readonly = Readonly;
            return View();
        }
        /// <summary>
        /// 保存活动
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        public async Task<JsonResult> SaveCustomTask(CustomTaskActivity entity)
        {
            var result = await baseBusiness.SaveCustomTaskActivity(entity);
            return Json(new { success = result.Item2, err = result.Item1 });
        }
        /// <summary>
        /// 启用禁用活动
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        public async Task<JsonResult> PublishCustomTaskActivity(long id,int status)
        {
            var result = await baseBusiness.changeStatus(id, status);
            return Json(new { success = result.Item2, err = result.Item1 });
        }
        /// <summary>
        /// 删除任务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        public async Task<JsonResult> DelTaskActivity(long id)
        {
            var result = await baseBusiness.DeleteCustomTaskActivity(id);
            return Json(new { success = result.Item2, err = result.Item1 });
        }
        /// <summary>
        /// 活动完成情况
        /// </summary>
        /// <param name="ActivityId"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        public ActionResult ActivityCompleteds(long ActivityId,long mallid)
        {
            ViewBag.ActivityId = ActivityId;
            ViewBag.mallID = mallid;
            return View();
        }
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        [HttpPost]
        public async Task<ActionResult> ActivityCompletedList(long mallid, long ActivityId, string CardNO,string Mobile, Mc.Custom.Enum.DYC.TaskStatus? ActivityCompletedStatus, bool? IsReceive, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.ActivityCompletedList(mallid, ActivityId, CardNO, Mobile, ActivityCompletedStatus, IsReceive, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }
        /// <summary>
        /// 任务完成情况明细
        /// </summary>
        /// <param name="Mallid"></param>
        /// <param name="ActivityId"></param>
        /// <param name="Mobile"></param>
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        public ActionResult CustomTaskScheduleIndex(long Mallid, long ActivityId, string Mobile = null)
        {
            ViewBag.ActivityId = ActivityId;
            ViewBag.mallID = Mallid;
            ViewBag.Mobile = Mobile;
            return View();
        }
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        [HttpPost]
        public async Task<ActionResult> CustomTaskScheduleListView(long Mallid, long ActivityId, string Mobile, string SubTaskName, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.CustomTaskScheduleList(Mallid, ActivityId, Mobile, SubTaskName, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }
        /// <summary>
        /// 活动参与情况导出
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        public async Task<JsonResult> ActivityCompletedDownLoad(long? mallid, long ActivityId, string CardNO, string Mobile,Mc.Custom.Enum.DYC.TaskStatus? ActivityCompletedStatus, bool? IsReceive)
        {

            if (!mallid.HasValue)
            {
                mallid = Identity.MallID;
            }
            var tab = await baseBusiness.ActivityCompletedList(mallid.Value, ActivityId, CardNO, Mobile, ActivityCompletedStatus, IsReceive);
            try
            {
                var upresult = await ExportUtil.DownloadCenter(Server, 46, tab.Item1, mallid.Value, Identity.CMSUser.ID, mallid.Value + ActivityId + CardNO + Mobile + (ActivityCompletedStatus.HasValue ? ((int)ActivityCompletedStatus.Value) : -1) + (IsReceive.HasValue ? IsReceive.Value.ToString() : "None"), string.Format("活动参与情况{0}.csv", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
                return Json(new { success = upresult, message = upresult ? "已成功加入下载列表" : "未知异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (BaseCustomException ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "未知异常" }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// 活动参与详情情况导出
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.CYDYCCustomTask)]
        public async Task<ActionResult> CustomTaskScheduleDownLoad(long Mallid, long ActivityId, string Mobile, string SubTaskName)
        {
            var tab = await baseBusiness.CustomTaskScheduleList(Mallid, ActivityId, Mobile, SubTaskName);

            #region 直接下载
            try
            {
                var upresult = await ExportUtil.DownloadCenter(Server, 47, tab.Item1, Mallid, Identity.CMSUser.ID, Mallid + ActivityId + Mobile + SubTaskName , string.Format("任务完成情况{0}.csv", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")));
                return Json(new { success = upresult, message = upresult ? "已成功加入下载列表" : "未知异常" }, JsonRequestBehavior.AllowGet);
            }
            catch (BaseCustomException ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

    }
}