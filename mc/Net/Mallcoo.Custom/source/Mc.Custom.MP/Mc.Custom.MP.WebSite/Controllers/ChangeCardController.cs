using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class ChangeCardController : BaseController<ChangeCardService>
    {
        // GET: ChangeCard
        [HttpGet]
        [CheckPermission(Util.PermissionList.ChangeCard)]
        public ActionResult Index()
        {
            return View();
        }
        [CheckPermission(Util.PermissionList.ChangeCard)]
        [AsyncTimeout(1000*60*10)]
        public async Task<JsonResult> upload(long mallid)
        {
            var fileData = Request.Files[0];
            if (fileData != null)
            {
                try
                {
                    if(!fileData.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)&& !fileData.FileName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new Exception("只能上传excel文件");
                    }
                    DataTable tab = ExcelUtil.ExcelToDataTable(fileData.InputStream, null, true,fileData.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)? ExcelType.xlsx: ExcelType.xls);
                    string message =await baseBusiness.changeMallCard(mallid, tab,Identity.CMSUser.RealName );
                    return Json(new { Success = true, Message = message });
                }
                catch (Exception ex)
                {
                    return Json(new { Success = false, Message = ex.Message }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json(new { Success = false, Message = "请选择要上传的文件！" }, JsonRequestBehavior.AllowGet);
            }

        }

        [CheckPermission(Util.PermissionList.ChangeCard)]
        public async Task<ActionResult> downloadTemplate()
        {
            return (FileResult)await getCache("XC.changeCard", new Func<Task<object>>(async () =>
             {
                 using (var stream = ExportUtil.CreateTemplate(
                     new List<sheetDetail>() {
                         new sheetDetail() {
                             Fields=new List<string>() { "手机号", "会员等级名称" },
                             defaultval=new List<excelCell>() { new excelCell() { Y = 0, X = 1, cellVal = "输入11位手机号" },new excelCell() { Y = 1, X = 1, cellVal = "例如：水晶卡" }  },
                             sheetName="刷新卡等级"
                             }
                         }))
                 {
                     return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "批量更新卡等级模板.xlsx");
                 }
             }));
        }
    }
}