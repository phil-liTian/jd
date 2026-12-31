using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.Code;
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
    public partial class ReportController : BaseController
    {
        /// <summary>
        /// 宜家荟聚报表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.IKEAParkingPageReport)]
        public async Task<ActionResult> IKEAParkingPageReport(long mallId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var mallIds = new List<long>() { 12068, 12036, 12170, 12481 };
            mallIds = CheckMallIDs(mallIds).ToList();
            if (mallIds == null || mallIds.Count == 0 || !mallIds.Contains(mallId))
            {
                if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
                {
                    CommonBLL.GotoError(1, "没有此权限!");
                    return null;
                }
            }
            if (!startDate.HasValue)
            {
                startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1);
            }
            if (!endDate.HasValue)
            {
                endDate = startDate.Value.AddMonths(1).AddDays(-1);
            }

            ViewBag.StartDate = startDate.Value.ToDateTimeString();
            ViewBag.EndDate = endDate.Value.ToDateTimeString();
            //var biRequest = await BIBusiness.GetBIRequest(mallId, "IKEAParkingPageReport");

            var res = new DataTable();
            var resDic = new Dictionary<string, System.Data.DataRow>();
            res.Columns.Add("mallName");

            var tasks = new List<Task<List<Dictionary<string, object>>>>();
            foreach (var _mallId in mallIds)
            {
                var biRequest = await BIBusiness.GetBIRequest(_mallId, "IKEAParkingPageReport");
                if (biRequest != null)
                {
                    biRequest.StartDateTime = startDate.Value;
                    biRequest.EndDateTime = endDate.Value;
                    var biResponse = BIBusiness.BIAPI_New<Dictionary<string, object>>(biRequest);
                    tasks.Add(biResponse);
                }
            }
            if (tasks.Count == 0)
            {
                return View(res);
            }
            await Task.WhenAll(tasks);
            foreach (var biResponse in tasks)
            {
                foreach (var item in biResponse.Result)
                {
                    string buttonDistinctTotalCount = "";
                    string buttonTotalCount = "";
                    string buttonName = item["icon_name_dim"]?.ToString() ?? "";
                    string mallName = item["mallname_dim"].ToString();
                    buttonDistinctTotalCount = buttonName + "|distinct_totalcount";
                    buttonTotalCount = buttonName + "|totalcount";
                    if (!res.Columns.Contains(buttonDistinctTotalCount))
                    {
                        //res.Columns.Add(buttonName);
                        res.Columns.Add(buttonDistinctTotalCount);
                        res.Columns.Add(buttonTotalCount);
                    }
                    DataRow row;
                    if (resDic.ContainsKey(mallName))
                    {
                        row = resDic[mallName];
                    }
                    else
                    {
                        row = res.NewRow();
                        row["mallName"] = mallName;
                        res.Rows.Add(row);
                        resDic.Add(item["mallname_dim"].ToString(), row);
                    }
                    row[buttonDistinctTotalCount] = item["distinct_totalcount_601002"];
                    row[buttonTotalCount] = item["totalcount_601002"];
                }

            }
            return View(res);
        }

        /// <summary>
        /// 荟聚微信菜单点击情况
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.IKEAWechatMenuClickReport)]
        public async Task<ActionResult> IKEAWechatMenuClickReport(long mallId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var malls = new Dictionary<long, string>()
            {
                { 12068, "福州荟聚"},
                { 12036, "南宁荟聚"},
                { 12170, "昆明荟聚"},
                { 12481, "合肥荟聚"}
            };
            var mallIds = malls.Keys.ToList();
            mallIds = CheckMallIDs(mallIds).ToList();
            if (mallIds == null || mallIds.Count == 0 || !mallIds.Contains(mallId))
            {
                if (Identity.CMSUser.IdentityType != MPUserIdentity.Enum.CMSUserType.InnerUser)
                {
                    CommonBLL.GotoError(1, "没有此权限!");
                    return null;
                }
            }
            malls = malls.Where(o => mallIds.Contains(o.Key)).ToDictionary(o => o.Key, o => o.Value);
            ViewBag.Malls = malls;
            if (!startDate.HasValue)
            {
                startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1);
            }
            if (!endDate.HasValue)
            {
                endDate = startDate.Value.AddMonths(1).AddDays(-1);
            }

            ViewBag.StartDate = startDate.Value.ToDateTimeString();
            ViewBag.EndDate = endDate.Value.ToDateTimeString();

            var biRequest = await BIBusiness.GetBIRequest(mallId, "IKEAWechatMenuClickReport");
            if (biRequest == null)
            {
                return View();
            }
            biRequest.StartDateTime = startDate.Value;
            biRequest.EndDateTime = endDate.Value;
            var biResponse = await BIBusiness.BIAPI_New<Dictionary<string, object>>(biRequest);

            return View(biResponse);
        }
    }
}