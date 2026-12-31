using Mc.Custom.Entity;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 积分兑换
    /// </summary>
    public class PointExchangeController : BaseController
    {
        // GET: PointExchange
        public async Task<ActionResult> Index()
        {
            return View();
        }

        public async Task<string> Test()
        {
            ExchangeRecord er = null;
            await PointExchangeBusiness.Add(er = new ExchangeRecord
            {
                MallID = 1,
                CardID = "10001",
                CardNo = "10001",
                Mobile = "",
                ExchangeTime = DateTime.Now,
                EffectivityTime = DateTime.Now.AddDays(1),
                Cash = 100,
                UsedPoint = 10000,
                GiftType = "可用礼金券",
                IsSuccess = true,
                UID = 10024,
            });
            return er.ID;
        }
        /// <summary>
        /// 查询兑换规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ActionResult> SearchExchangeRule(long mallID)
        {
            if (!CheckMallPermission(mallID))
                CommonBLL.GotoError();
            var model = await PointExchangeBusiness.Get(mallID);
            return JsonResult(new { data = model });
        }
        /// <summary>
        /// 保存兑换规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task<ActionResult> SaveExchangeRule(long mallID, string desc)
        {
            try
            {
                if (!CheckMallPermission(mallID))
                    CommonBLL.GotoError();
                var iModel = new PointExchangeRules
                {
                    MallID = mallID,
                    Description = desc,
                    Creator = base.Identity.CMSUser.Name,
                    CreatorID = base.Identity.CMSUser.ID,
                };
                await PointExchangeBusiness.InsertOrUpdate(iModel);
                return JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 保存兑换限制
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task<ActionResult> SaveExchangeLimit(long mallID, string configValue)
        {
            try
            {
                if (!CheckMallPermission(mallID))
                    CommonBLL.GotoError();
                var config = await MallExtentionConfigBusiness.GetMallExtentionConfig(mallID, "PointExchangeMinMaxGrade");
                config.ConfigValue = configValue;
                config.Updator = Identity.CMSUser.Name;
                config.UpdatorID = Identity.CMSUser.ID;
                config.UpdateTime = DateTime.Now;
                await MallExtentionConfigBusiness.UpdateConfig(config);
                return JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, err = ex.Message });
            }
        }
        #region 积分规则

        #endregion

        #region 兑换记录

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<ActionResult> ExchangeRecordList(long mallID)
        {
            if (!CheckMallPermission(mallID))
                CommonBLL.GotoError();
            var config = await MallExtentionConfigBusiness.GetMallExtentionConfig(mallID, "PointExchangeMinMaxGrade");
            ViewBag.ExchangeLimit = config.ConfigValue;
            return View("ExchangeRecordList");
        }

        /// <summary>
        /// 列表视图
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<ActionResult> ExchangeRecordListView(long mallID, DateTime? startTime, DateTime? endTime, string jsFunc = "List.getList", int pageSize = 10, int pageIndex = 1)
        {
            if (!CheckMallPermission(mallID))
                CommonBLL.GotoError();
            var tuple = await PointExchangeBusiness.GetList(mallID, startTime, endTime, pageSize, pageIndex);
            ViewBag.ExchangeRecordList = tuple.Item1;
            long count = tuple.Item2;
            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View("ExchangeRecordListView");
        }

        /// <summary>
        /// 根据筛选条件导出猫酷对账单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="itemName"></param>
        /// <param name="productLPrice"></param>
        /// <param name="productHPrice"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="payType"></param>
        /// <param name="orderNo"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        //[HttpPost]
        public async Task<ActionResult> ExportExchangeRecordData(long mallID, DateTime? startTime, DateTime? endTime, int pageSize = 100000, int pageIndex = 1)
        {
            #region 下载通过服务器端任务

            //var taskID = RunExportAccountFinalData(search);
            //return Json(new { taskID = taskID });

            #endregion

            #region 直接下载
            try
            {
                var tuple = await PointExchangeBusiness.GetList(mallID, startTime, endTime, pageSize, pageIndex);

                using (var stream = new ExportUtil().Export(GetExchangeRecordDataTable(tuple.Item1)))
                {
                    var fileName = string.Format("积分换礼兑换列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }

        /// <summary>
        /// 导出订单信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetExchangeRecordDataTable(List<ExchangeRecord> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("用户ID", typeof(string));
            dt.Columns.Add("会员ID", typeof(string));
            dt.Columns.Add("兑换时间", typeof(string));
            dt.Columns.Add("使用积分数", typeof(string));
            dt.Columns.Add("礼金类型", typeof(string));
            dt.Columns.Add("礼金金额", typeof(string));
            dt.Columns.Add("兑换是否成功", typeof(string));

            if (list != null)
            {
                foreach (var account in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["用户ID"] = account.UID;
                    dr["会员ID"] = account.CardID;
                    dr["兑换时间"] = account.ExchangeTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["使用积分数"] = account.UsedPoint;
                    dr["礼金类型"] = account.GiftType;
                    dr["礼金金额"] = account.Cash;
                    dr["兑换是否成功"] = account.IsSuccess ? "成功" : "失败";

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
    }
    #endregion

}