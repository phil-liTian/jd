using Mc.Custom.Entity;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Enum;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ApplyController : BaseController
    {
        /// <summary>
        /// 报名信息列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List(long mallid, string activityid)
        {
            ViewBag.ActivityID = activityid;
            return View();
        }

        /// <summary>
        /// partial页面
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(long mallId, DateTime? startTime, DateTime? endTime, long? userid, string activityid, string mobile, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var listRet = await ApplyBusiness.GetApplyMessage(mallId, startTime, endTime, userid, activityid, mobile, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)listRet.Item1, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(listRet.Item2);
        }


        /// <summary>
        /// 报名配置页面
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> ApplyConfig(long mallid, long? activityID)
        {
            //查询报名配置信息
            ViewBag.MallID = mallid;

            if (activityID.HasValue && activityID.Value > 0)
            {
                var applyConfig = await ApplyBusiness.GetApplyConfig(mallid, activityID.Value);
                return View(applyConfig);

            }
             return View(new Entity.Apply.ApplyConfig());
        }


        #region Apply 配置相关数据操作
        /// <summary>
        /// 保存报名配置
        /// </summary>
        /// <param name="postData">提交数据</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.CustomArticleEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveApplyConfig(string formData)
        {
            if (string.IsNullOrWhiteSpace(formData))
                return Json(new { success = false, err = "提交的数据为空" });
            try
            {
                var sumbited = JsonConvert.DeserializeObject<Mc.Custom.Entity.Apply.ApplyConfig>(formData);
                if (sumbited.ID > 0)
                {
                    sumbited.Updator = Identity.CMSUser.Name;
                    sumbited.UpdatorID = Identity.CMSUser.ID;
                    sumbited.UpdateTime = DateTime.Now;
                    await ApplyBusiness.UpdateConfig(sumbited);
                }
                else
                {
                    sumbited.Creator = Identity.CMSUser.Name;
                    sumbited.CreatorID = Identity.CMSUser.ID;
                    sumbited.CreateTime = DateTime.Now;
                    sumbited.UpdateTime = DateTime.Now;

                    await ApplyBusiness.InsertConfig(sumbited);
                }

                return Json(new { success = true, aid = sumbited.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }


        #endregion


        #region 导出
        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userKeyWord"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="isReply"></param>
        /// <param name="status"></param>
        /// <param name="labDrop"></param>
        /// <param name="SourceType"></param>
        /// <returns></returns>
        public async Task<ActionResult> ExportMallApplyByCondition(long mallId, DateTime? startTime, DateTime? endTime, long? userid, string activityid, string mobile)
        {


            #region 直接下载
            try
            {
                var recordList = await ApplyBusiness.GetApplyMessage(mallId, startTime, endTime, userid, activityid, mobile);

                using (var stream = new ExportUtil().Export(GetRecordListTable(recordList.Item2)))
                {
                    var fileName = string.Format("报名列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion

        }

        public DataTable GetRecordListTable(List<ApplyMessage> records)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("报名ID", typeof(string));
            dt.Columns.Add("报名用户ID", typeof(string));
            dt.Columns.Add("用户手机号", typeof(string));
            dt.Columns.Add("报名时间", typeof(string));
            dt.Columns.Add("小票图片地址", typeof(string));
            dt.Columns.Add("小票金额", typeof(string));
            dt.Columns.Add("用户姓名", typeof(string));
            dt.Columns.Add("用户性别", typeof(string));
            dt.Columns.Add("用户出生日期", typeof(string));
            dt.Columns.Add("用户喜好", typeof(string));

            if (records != null)
            {
                foreach (var record in records)
                {
                    DataRow dr = dt.NewRow();
                    dr["报名ID"] = record.ID;
                    dr["报名用户ID"] = record.UserID;
                    dr["用户手机号"] = record.Mobile;
                    dr["报名时间"] = record.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");

                    dr["小票图片地址"] = record.ReceiptImage;
                    dr["小票金额"] = record.ReceiptAmount;
                    dr["用户姓名"] = record.UserName;
                    dr["用户性别"] = record.Gender;
                    dr["用户出生日期"] = record.Birthday;
                    dr["用户喜好"] = record.FocusInfo;

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        #endregion
    }

}