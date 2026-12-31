using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.Custom.MP.WebSite.Util;
using Mc.Custom.MP.Business;
using Mc.Custom.Entity.MallExtentionConfig;
using System.Threading.Tasks;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.Entity.BI;
using Mc.Custom.BIAPIClient.ContractModel;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 商场BI接口信息配置
    /// </summary>
    [CheckPermission(PermissionList.MallExtentionConfigEdit)]
    public class BIRequestConfigController : BaseController
    {

        [CheckPermission(PermissionList.MallExtentionConfigList)]
        public ActionResult List(long? mallID)
        {
            var mallids = new List<long>();
            if (mallID.HasValue && mallID.Value > 0)
            {
                mallids.Add(mallID.Value);
                if (!CheckMallPermission(mallID))
                    CommonBLL.GotoError();
            }

            var mallList = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mall.Service.ContractModel.GetMallListRequest
            {
                Status = 1,
                MallIDList = mallids,
                PageIndex = 1,
                PageSize = 5000
            });
            if (mallList.Code != 1)
            {
                ViewBag.MallList = new List<Mall.GeneralEntity.Mall>();
            }
            else
            {
                ViewBag.MallList = mallList.Data.Select(e => new Mall.GeneralEntity.Mall
                {
                    ID = e.MallID,
                    Name = e.MallName,
                }).ToList();
            }
            return View();
        }

        public async Task<PartialViewResult> ListView(long? mallID, string keyword, string jsFunc = "List.getList", int pageSize = 10, int pageIndex = 1)
        {
            if (mallID.HasValue && mallID.Value > 0)
            {
                if (!CheckMallPermission(mallID))
                    CommonBLL.GotoError();
            }
            var tuple = await BIBusiness.GetBIRequestList(mallID, keyword, pageSize, pageIndex);
            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            return PartialView(tuple.Item1);
        }

        [CheckPermission(PermissionList.MallExtentionConfigEdit)]
        public async Task<ActionResult> Edit(long mallID, string ID)
        {
            var configList = await BIBusiness.GetBIRequestListByMallID(mallID);
            ViewBag.ConfigList = configList.OrderByDescending(o => o.ID).ToList();
            var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = mallID
            });
            if (mall.Code != 1)
            {
                ViewBag.MallName = "";
            }
            else
            {
                ViewBag.MallName = mall.Data.MallName;
            }
            ViewBag.MallID = mallID;
            ViewBag.ProjectId = (configList == null || configList.Count == 0) ? "" : configList.First().ProjectId + "";
            return View();
        }


        [ValidateInput(false)]
        public async Task<JsonResult> Save(string postData)
        {
            try
            {

                var configList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<BIRequestConfig>>(postData);
                // 校验Key是否已存在
                var isExist = await BIBusiness.IsExistBIRequestConfigKey(configList[0].MallID, configList.Where(e => e.ID == 0).Select(e => e.Action).ToList());
                if (isExist)
                {
                    return JsonResult(new { success = false, message = "存在相同的配置项名称,请检查" });
                }
                // 删除
                //await BIBusiness.RemoveConfigList(extConfigList[0].MallID, Identity.CMSUser.ID, Identity.CMSUser.Name, extConfigList.Where(e => !string.IsNullOrEmpty(e.ID)).Select(e => e.ID).ToList());
                foreach (var config in configList)
                {
                    // 新增
                    //extConfig.Status = Mall.Enum.Status.Normal;
                    config.UpdatorID = Identity.CMSUser.ID;
                    config.Updator = Identity.CMSUser.Name;
                    config.UpdateTime = DateTime.Now;
                    if (config.ID == 0)
                    {
                        config.CreatorID = Identity.CMSUser.ID;
                        config.Creator = Identity.CMSUser.Name;
                        config.CreateTime = DateTime.Now;
                        await BIBusiness.AddBIRequestConfig(config);
                    }
                    else
                    {
                        // 编辑
                        await BIBusiness.UpdateBIRequestConfig(config);
                    }
                }
                return JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, message = ex.ToString() });
            }

        }

        public async Task<ActionResult> BITest(long mallId)
        {
            ViewBag.mallID = mallId;
            var requestList = await BIBusiness.GetBIRequestListByMallID(mallId);
            ViewBag.list = requestList;
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> BITest(long mallId, string apikey, string dateType, string startDate, string endDate, bool hasWebTable = false, string alias = null, string direction = null, int topRangeStart = 0, int topRangeEnd = 0)
        {
            try
            {
                var res = await BIBusiness.BIAPIDebugOnly(mallId, apikey, dateType, startDate, endDate, hasWebTable, alias, direction, topRangeStart, topRangeEnd);
                if (res.Code == 1)
                {
                    return Content(Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        code = "success",
                        data = Newtonsoft.Json.JsonConvert.SerializeObject(res.Data.table, Newtonsoft.Json.Formatting.Indented),
                        columns = Newtonsoft.Json.JsonConvert.SerializeObject(res.Data.columns, Newtonsoft.Json.Formatting.Indented),
                        message = res.Message
                    }), "application/json");
                    //return Content(Newtonsoft.Json.JsonConvert.SerializeObject(res));
                }
                else
                {
                    return Json(new { code = "error", message = res.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { code = "error", message = ex.Message, ex.StackTrace });
            }
        }
    }
}