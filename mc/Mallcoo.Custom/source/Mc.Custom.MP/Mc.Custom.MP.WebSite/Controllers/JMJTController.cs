using Mc.Custom.Entity.JMJT;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class JMJTController : BaseController<JMJTPunchCardActivityBusiness>
    {
        [CheckPermission(PermissionList.JMClockInActivityList)]
        // GET: JMJT
        public ActionResult Index()
        {
            return View();
        }

        [CheckPermission(PermissionList.JMClockInActivityList)]
        public async Task<ActionResult> ListView(long? mallId, DateTime? begin, DateTime? end, string Name,  string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }
            var data = await baseBusiness.ActicityList(mallId.Value, begin, end, Name, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            var TJMJTActivityURL =await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "JMJTActivityURL",
                MallID = 10000
            });
            if (TJMJTActivityURL.Code == 1 && TJMJTActivityURL.Data!=null)
            {
                ViewBag.ActivityUrl = TJMJTActivityURL.Data.ConfigValue.Replace("{mallid}", mallId+"");
            }
            return View();
        }

        [CheckPermission(PermissionList.JMClockInActivityEdit)]
        public async Task<ActionResult> AddOrUpdae(long? id)
        {
            var result = await baseBusiness.GetByid(id);
            ViewBag.Message = result.Item2;
            return View(result.Item1);
        }

        [CheckPermission(PermissionList.JMClockInActivityEdit)]
        public async Task<JsonResult> Save(ClockInActivity entity)
        {
            var result = await baseBusiness.SaveActicity(entity);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }


        [CheckPermission(PermissionList.JMClockInActivityEdit)]
        public async Task<JsonResult> Delete(long id)
        {
            var result = await baseBusiness.DeleteActicity(id);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }

        [CheckPermission(PermissionList.JMClockInActivityEdit)]
        public async Task<ActionResult> PunchPointList(long id)
        {
            ViewBag.ClockInActivityId = id;
            var list = await baseBusiness.ClockInPalceList(id);
            if (list == null)
            {
                list = new List<ClockInPalce>();
            }
            return View(list);
        }


        public  async Task<ActionResult> DownLoadpoint(long ClockInActivityId, long mallID)
        {
            var tab = await baseBusiness.ClockInPalceTab(ClockInActivityId);
            #region 直接下载
            try
            {
                using (var stream = ExportUtil.Export(tab))
                {
                    var fileName = string.Format("金茂会员签到地点{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        [CheckPermission(PermissionList.JMClockInActivityEdit)]
        public async Task<ActionResult> AddOrUpdaeClockInPalce(long ClockInActivityId,  long? id)
        {
            ViewBag.ClockInActivityId = ClockInActivityId;
            ClockInPalce entity = new ClockInPalce();
            if (id.HasValue)
            {
                entity= await baseBusiness.GetClockInPalceById(id.Value);
                if (entity == null)
                {
                    entity = new ClockInPalce();
                }
                else
                {
                    ViewBag.ClockInActivityId = entity.ClockInActivityId;
                }
            }
            return View(entity);
        }

        [CheckPermission(PermissionList.JMClockInActivityEdit)]
        public async Task<JsonResult> SaveClockInPalce(ClockInPalce entity)
        {
            var result = await baseBusiness.SaveClockInPalce(entity);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }

        [CheckPermission(PermissionList.JMClockInActivityEdit)]
        public async Task<JsonResult> DeleteClockInPalce(long id)
        {
            var result = await baseBusiness.DeleteClockInPalce(id);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }

        [CheckPermission(PermissionList.JMClockInActivityEdit)]
        public ActionResult ClockInAnnalIndex(long ClockInActivityId)
        {
            ViewBag.ClockInActivityId = ClockInActivityId;
            return View();
        }

        [CheckPermission(PermissionList.JMClockInActivityEdit)]
        public async Task<ActionResult> ClockInAnnalListView(long ClockInActivityId, string Name,string phone, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var result = await baseBusiness.ClockInAnnals(ClockInActivityId, Name, phone, pageIndex, pageSize);
            var count = (int)result.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            ViewBag.list = result.Item1;
            return View();
        }
    }
}