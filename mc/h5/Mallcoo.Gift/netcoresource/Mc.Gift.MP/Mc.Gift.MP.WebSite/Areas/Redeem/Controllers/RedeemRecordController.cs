using Mc.Gift.MP.WebSite.Controllers;
using Mc.Gift.MP.WebSite.Filters;
using Mc.Gift.MP.WebSite.Util;
using Mc.Redeem.Entity;
using Mc.Redeem.MP.Business;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.Gift.MP.WebSite.Areas.Redeem.Controllers
{
    public class RedeemRecordController : BaseController
    {
        private readonly IWebHostEnvironment _env;

        public RedeemRecordController(IWebHostEnvironment env)
        {
            _env = env;
        }
        #region 兑换记录列表
        [CheckPermission(PermissionList.RedeemRecordList)]
        public ActionResult List(long mallID, long? ID)
        {
            ViewBag.mallID = mallID;
            ViewBag.ID = ID;
            return View();
        }

        public async Task<PartialViewResult> ListView(long mallID, long? ID, string NickName, string Mobile, DateTime? StartTime, DateTime? EndTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (EndTime.HasValue)
            {
                EndTime = EndTime.Value.Date.AddDays(1);
            }
            var list = RedeemRecordBusiness.GetList(mallID, ID, NickName, Mobile, StartTime, EndTime, pageIndex, pageSize);
            var count = RedeemRecordBusiness.GetListCount(mallID, ID, NickName, Mobile, StartTime, EndTime);
            await Task.WhenAll(list, count);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
            ViewBag.MallID = mallID;
            return PartialView(list.Result);
        }
        #endregion
        #region 导出
        public async Task<JsonResult> RecordExport(long mallID, long? ID, string NickName, string Mobile, DateTime? StartTime, DateTime? EndTime)
        {
            try
            {
                if (EndTime.HasValue)
                {
                    EndTime = EndTime.Value.Date.AddDays(1);
                }
                var UploadUrl = ConfigurationManager.AppSettings["UploadBasePath"];
                var list = await RedeemRecordBusiness.GetList(mallID, ID, NickName, Mobile, StartTime, EndTime, 0, 0);
                if (list == null || list.Count <= 0)
                {
                    return JsonResult(new
                    {
                        success = false,
                        message = "没有可以导出的数据"
                    });
                }
                var getExport = await Mc.Mall.Client.APIClient.GetInstance.GetExcel(new Mall.Service.ContractModel.Export.GetExportExcelRequest()
                {
                    ExportExcelType = 910,
                });
                long downloadID = 0;

                if (getExport.Code == 1 && getExport.Data != null)
                {
                    downloadID = getExport.Data.ID;
                }
                else
                {
                    Mall.Service.ContractModel.Export.AddExportExcelRequest request = new Mall.Service.ContractModel.Export.AddExportExcelRequest()
                    {
                        MallID = mallID,
                        UserID = Identity.CMSUser.ID,
                        ExportExcelType = 910,
                        FilterExp = Newtonsoft.Json.JsonConvert.SerializeObject(new { mallID = mallID, id = ID, nickName = NickName, mobile = Mobile, startTime = StartTime, endTime = EndTime })
                    };
                    // 下载中心添加一条记录
                    var result = await Mc.Mall.Client.APIClient.GetInstance.AddExcel(request);
                    if (result.Code != 1)
                    {
                        return JsonResult(new
                        {
                            success = false,
                            message = result.Message
                        });
                    }
                    downloadID = result.Data;
                }
                new Task(async()=> {
                    var basePath = Path.Combine(_env.ContentRootPath, "Temp/redeemrecords/");
                    try
                    {
                        var memoryStream = ExcelUtil.ExportExcel(GetDataTable(list));
                        var filename = string.Format("兑换码_{0}_兑换记录_{1}_{2}.xlsx", list[0].Title.Replace('/', '&'), DateTime.Now.ToString("yyyyMMddHHmmssfff"), mallID);
                        
                        if (!Directory.Exists(basePath))
                        {
                            Directory.CreateDirectory(basePath);
                        }
                        var path = basePath + "//" + filename;
                        using (MemoryStream stream = new MemoryStream(memoryStream.ToArray()))
                        {
                            using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
                            {
                                stream.WriteTo(fileStream);
                            }
                        }
                        var Upload = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(UploadUrl, "public", path);
                        if (!string.IsNullOrWhiteSpace(Upload.Item1))
                        {
                            await Mc.Mall.Client.APIClient.GetInstance.UpdateExcel(new Mall.Service.ContractModel.Export.UpdateExportExcelRequest()
                            {
                                ID = downloadID,
                                Url = "",
                                Status = Mall.Enum.ExportExcelStatus.Failure,
                                Desc = $"上传表格失败：{Upload.Item1}"
                            });
                            Directory.Delete(basePath, true);  //删除临时文件
                        }
                        Directory.Delete(basePath, true);  //删除临时文件
                        var url = Upload.Item2 + "?alias=" + HttpUtility.UrlEncode(filename);
                        await Mc.Mall.Client.APIClient.GetInstance.UpdateExcel(new Mall.Service.ContractModel.Export.UpdateExportExcelRequest()
                        {
                            ID = downloadID,
                            Url = url,
                            Status = Mall.Enum.ExportExcelStatus.ExportSuccess,
                            Desc = ""
                        });
                    }
                    catch (Exception ex)
                    {
                        await Mc.Mall.Client.APIClient.GetInstance.UpdateExcel(new Mall.Service.ContractModel.Export.UpdateExportExcelRequest()
                        {
                            ID = downloadID,
                            Url = "",
                            Status = Mall.Enum.ExportExcelStatus.Failure,
                            Desc = $"上传表格失败：{ex.ToString()}"
                        });
                        Directory.Delete(basePath, true);  //删除临时文件
                    }
                }).Start();
                

                return JsonResult(new
                {
                    success = true,
                    message = "已成功加入下载列表"
                });
            }
            catch (Exception ex)
            {
                return JsonResult(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// 生成表单
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private static DataTable GetDataTable(List<RedeemRecord> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("标题", typeof(string));
            dt.Columns.Add("兑换内容", typeof(string));
            dt.Columns.Add("兑换码", typeof(string));
            dt.Columns.Add("兑换时间", typeof(string));
            dt.Columns.Add("用户昵称", typeof(string));
            dt.Columns.Add("用户手机号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            if (list != null)
            {
                foreach (var record in list)
                {
                    DataRow dr = dt.NewRow();
                    dr["标题"] = record.Title;
                    dr["兑换内容"] = record.VoucherName;
                    dr["兑换码"] = record.Code;
                    dr["兑换时间"] = record.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                    dr["用户昵称"] = string.IsNullOrEmpty(record.NickName) ? "--" : record.NickName;
                    dr["用户手机号"] = string.IsNullOrEmpty(record.Mobile) ? "--" : record.Mobile;
                    dr["会员卡号"] = string.IsNullOrEmpty(record.CardNo) ? "--" : record.CardNo;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }
        #endregion


    }
}