using System.Text;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;


namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    public class OpeLogController : BaseController
    {
        /// <summary>
        /// 日志查询
        /// </summary>
        private static OpeLogService opeLogSer = new OpeLogService();

        /// <summary>
        /// 日志查询列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_OfflineList)]
        public ActionResult List(long mallID)
        {
            ViewBag.mallID = mallID;
            return View();
        }

        /// <summary>
        /// 通过查询条件查询
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="tableName">查询表</param>
        /// <param name="logType">日志类型</param>
        /// <param name="jsFunc">方法</param>
        /// <param name="pageIndex">当前第几页</param>
        /// <param name="pageSize">每页显示</param>
        /// <returns></returns>
        public ActionResult ListView(long? mallID, Enum.LogType type,string tableName,string operatingName, DateTime? operatingTimeBegin, DateTime? operatingTimeEnd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            string jsonfind = string.Empty;
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            if (mallID.HasValue && mallID.Value > 0)
            {
                sb.Append("\"MallID\":"+ mallID + ",");
            }

            if ((int)type > 0)
            {
                sb.Append("\"Type\":"+ (int)type + ",");
            }

            if (!string.IsNullOrEmpty(tableName))
            {
                sb.Append("\"TableName\":\""+ tableName + "\",");

            }

            if (!string.IsNullOrEmpty(operatingName))
            {
                sb.Append("\"OperatingName\":\""+ operatingName + "\",");
            }

            if (operatingTimeBegin.HasValue)
            {
                if (operatingTimeEnd.HasValue)
                {
                    sb.Append("\"OperatingTime\":{ \"$gte\":new Date(\""+ operatingTimeBegin.ToString() + "\"),\"$lt\":new Date(\""+ operatingTimeEnd.ToString() + "\")},");
                }
                else
                {
                    sb.Append("\"OperatingTime\":{ \"$gte\":new Date(\"" + operatingTimeBegin.ToString() + "\")},");
                }
            }
            else
            {
                if (operatingTimeEnd.HasValue)
                {
                    if (operatingTimeBegin.HasValue)
                    {
                        sb.Append("\"OperatingTime\":{ \"$gte\":new Date(\"" + operatingTimeBegin.ToString() + "\"),\"$lt\":new Date(\"" + operatingTimeEnd.ToString() + "\")},");
                    }
                    else
                    {
                        sb.Append("\"OperatingTime\":{ \"$lt\":new Date(\"" + operatingTimeEnd.ToString() + "\")},");
                    }
                }
            }
            sb.Append("}");
            jsonfind = sb.ToString();
            long count = 0;
            List<OperatingLog> opelist = null;
            var list = opeLogSer.GetList(out count, out opelist, jsonfind, page:pageIndex,pageSize:pageSize);
            ViewBag.List = opelist;
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View();
        }


        public JsonResult GetData(string id)
        {
            string jsonfind = string.Empty;
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            if (!string.IsNullOrEmpty(id))
            {
                sb.Append("\"_id\":ObjectId(\"" + id + "\"),");
            }
            sb.Append("}");
            jsonfind = sb.ToString();
            var list = opeLogSer.GetBsonByID(jsonfind);
            return Json(new { Rows = list.ToJson()});
        }

    }
}