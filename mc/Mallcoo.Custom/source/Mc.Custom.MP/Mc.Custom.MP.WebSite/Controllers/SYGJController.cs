using Mc.Custom.Entity.SYGJ;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class SYGJController :  BaseController<SYGJBusiness>
    {
        // GET: SYGJ
        [CheckPermission(PermissionList.SYGJActivity)]
        public ActionResult Index()
        {
            return View();
        }

        [CheckPermission(PermissionList.SYGJActivity)]
        public async Task<ActionResult> ListView(long? mallId, DateTime? begin1, DateTime? begin2, DateTime? end1, DateTime? end2, string title, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }
            var data = await baseBusiness.List(mallId.Value, begin1, begin2, end1, end2, title, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            var SYGJActivityURL = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "SYGJActivityURL",
                MallID = mallId.Value
            });
            var config = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId.Value,
                ConfigKey = "SYGJActivityStatusCode",
            });
            string ActivityUrl = "";

            if (SYGJActivityURL.Code == 1 && SYGJActivityURL.Data != null)
            {
                ActivityUrl = SYGJActivityURL.Data.ConfigValue.Replace("{mallid}", mallId + "");
            }
            else
            {
                ActivityUrl = "";
            }
            if (config.Code == 1 && config.Data != null)
            {
                ActivityUrl = ActivityUrl.Replace("{code}", config.Data.ConfigValue);
            }
            else
            {
                ActivityUrl = ActivityUrl.Replace("&code={code}", config.Data.ConfigValue);
            }
            ViewBag.ActivityUrl = ActivityUrl;
            return View();
        }


        [CheckPermission(PermissionList.SYGJActivity)]
        public async Task<ActionResult> AddOrUpdae(long? id)
        {
            var result = await baseBusiness.getSYGJActivity(id);
            return View(result);
        }

        [CheckPermission(PermissionList.SYGJActivity)]
        public async Task<JsonResult> Save(SYGJActivity entity)
        {
            entity.Description = Server.UrlDecode(entity.Description);
            var result = await baseBusiness.SaveSYGJActivity(entity);
            return Json(new { success = result.Item1, msg = result.Item2 });
        }

        [CheckPermission(PermissionList.SYGJActivity)]
        public async Task<ActionResult> ExportZip(long mallID, int QrNum,long ActivityId)
        {
            //获取二维码数据
            try
            {
                var allCards = await baseBusiness.CearteQR(mallID, QrNum, ActivityId);

                if (allCards != null&& allCards.Count>0)
                {
                    var SYGJActivityURL = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                    {
                        ConfigKey = "SYGJActivityURL",
                        MallID = mallID
                    });
                    string ActivityUrl = "";
                    if (SYGJActivityURL.Code == 1 && SYGJActivityURL.Data != null)
                    {
                        ActivityUrl = SYGJActivityURL.Data.ConfigValue.Replace("{ActivityId}", ActivityId + "").Replace("{mallid}", mallID + "");
                    }
                    var QrIndex = 1;
                    string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "活动码.zip";
                    var zipResult = ZIPQRCreate.ZipQRCodes(Server, mallID, allCards.Select(x => new ZIPQRCreate.QR()
                    {
                        QrName = "活动码" + QrIndex++,
                        QrValue = ActivityUrl.Replace("{code}", x.Code)
                    }).ToList(), fileName, Server.MapPath("~/Temp/QRSYGJ/"));
                    if (zipResult.Key == true)
                    {
                        return File(zipResult.Value, "application/x-zip-compressed", fileName);
                    }
                    else
                    {
                        return File(Encoding.UTF8.GetBytes(zipResult.Value), "text/plan", "导出失败.txt");
                    }
                }
                return File(Encoding.UTF8.GetBytes("未找到能导出的二维码"), "text/plan", "导出失败.txt");
            }
            catch (Exception ex)
            {
                return File(Encoding.UTF8.GetBytes(ex.Message), "text/plan", "导出失败.txt");
            }
        }

        [CheckPermission(PermissionList.SYGJActivity)]
        public async Task<ActionResult> NoUseExportZip(long mallID, long ActivityId)
        {
            //获取二维码数据
            try
            {
                var allCards = await baseBusiness.CearteNoUseQR(mallID,  ActivityId);

                if (allCards != null && allCards.Count > 0)
                {
                    var SYGJActivityURL = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                    {
                        ConfigKey = "SYGJActivityURL",
                        MallID = mallID
                    });
                    string ActivityUrl = "";
                    if (SYGJActivityURL.Code == 1 && SYGJActivityURL.Data != null)
                    {
                        ActivityUrl = SYGJActivityURL.Data.ConfigValue.Replace("{ActivityId}", ActivityId + "").Replace("{mallid}", mallID + "");
                    }
                    else
                    {
                        throw new Exception("未找到活动链接配置信息");
                    }
                    var QrIndex = 1;
                    string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "活动码.zip";
                    var zipResult = ZIPQRCreate.ZipQRCodes(Server, mallID, allCards.Select(x => new ZIPQRCreate.QR()
                    {
                        QrName = "活动码" + QrIndex++,
                        QrValue = ActivityUrl.Replace("{code}", x.Code)
                    }).ToList(), fileName, Server.MapPath("~/Temp/QRSYGJ/"));
                    if (zipResult.Key == true)
                    {
                        return File(zipResult.Value, "application/x-zip-compressed", fileName);
                    }
                    else
                    {
                        return File(Encoding.UTF8.GetBytes(zipResult.Value), "text/plan", "导出失败.txt");
                    }
                }
                return File(Encoding.UTF8.GetBytes("未找到能导出的二维码"), "text/plan", "导出失败.txt");
            }
            catch (Exception ex)
            {
                return File(Encoding.UTF8.GetBytes(ex.Message)  , "text/plan", "导出失败.txt");
            }
        }
    }
}