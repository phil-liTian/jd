using Mallcoo.PMS.Client;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class MessageController : BaseController
    {
        SMSVCodeRepo smsVCodeRepo = MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeRepo>();
        SMSVCodeListLogRepo smsVCodeListLogRepo = MongoDB.Repository.RepositoryContainer.Resolve<SMSVCodeListLogRepo>();
        /// <summary>
        /// 短信明细列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.SMSVCodeList)]
        public ActionResult SMSVCodeList()
        {
            ViewBag.mallID = Identity.MallID;
            return this.View();
        }

        /// <summary>
        /// 短信明细列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.SMSVCodeList)]
        public async Task<ActionResult> SMSVCodeListView(long? mallID, string mobile, DateTime? expTimeStart, DateTime? expTimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 20)
        {
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }
            var smsvcodelist = await smsVCodeRepo.GetList(mallID, mobile, expTimeStart, expTimeEnd, pageIndex, pageSize);
            long count = await smsVCodeRepo.GetCount(mallID, mobile, expTimeStart, expTimeEnd);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            List<long> smsVcodeIDList = new List<long>();
            if (smsvcodelist?.Count > 0)
            {
                smsVcodeIDList = smsvcodelist.Select(t => t.ID).ToList();
            }

            await smsVCodeListLogRepo.InsertAsync(new Entity.SMSVCodeListLog()
            {
                MallID = mallID.Value,
                SMSVCodeIDList = smsVcodeIDList,
                OperatorID = Identity.CMSUser.ID,
                Operator = Identity.CMSUser.Name
            });

            ViewBag.SMSVCodeList = smsvcodelist;
            ViewBag.pager = pager;
            return View();
        }

        /// <summary>
        /// 导出用户列表(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SMSVCodeList)]
        public async Task ExportSMSVodeByCondition(long? mallID, string mobile, DateTime? expTimeStart, DateTime? expTimeEnd)
        {
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }
            var smsvcodelist = await smsVCodeRepo.GetList(mallID, mobile, expTimeStart, expTimeEnd);

            if (smsvcodelist != null && smsvcodelist.Count() > 0)
            {
                var title = "验证码短信列表";
                //导出Excel文件
                string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                Mc.ClientUser.Util.ExcelUtil.ExportDownload(DownExcelBLL.GetSMSVcodeHistoryDataTable(smsvcodelist), fileName);
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据')</script>");
                // TODO: Response.End();
            }
        }
    }
}