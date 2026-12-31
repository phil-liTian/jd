using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Redeem.Model;
using Mc.Gift.MP.ContractModel.Redeem.Request;
using Mc.Gift.MP.Service.Redeem;
using Mc.Redeem.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Web;

namespace Mc.Gift.MP.API.HostWeb.Controller.Redeem
{
    public class RedeemRecordController : BaseController
    {
        RedeemRecordService redeemRecordService;
        IWebHostEnvironment hostingEnvironment;
        public RedeemRecordController(RedeemRecordService _redeemRecordService, IWebHostEnvironment _hostingEnvironment)
        {
            redeemRecordService = _redeemRecordService;
            hostingEnvironment = _hostingEnvironment;
        }

        [HttpPost]
        [CheckPermission(PermissionList.RedeemRecordList)]
        public async Task<BasePageResponse<RedeemRecordModel>> GetRedeemRecordPageList(RedeemRecordPageRequest request)
        {
            return await redeemRecordService.GetRedeemRecordPageList(request);
        }


        #region 导出
        [HttpPost]
        [CheckPermission(PermissionList.RedeemRecordList)]
        public async Task<BaseResponse> RedeemRecordExport(RedeemRecordPageRequest request)
        {
            try
            {
                if (request.EndTime.HasValue)
                {
                    request.EndTime = request.EndTime.Value.Date.AddDays(1);
                }
                var list = await redeemRecordService.GetList(request);
                if (list == null || list.Count <= 0)
                {
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = "没有可以导出的数据"
                    };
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
                    Mall.Service.ContractModel.Export.AddExportExcelRequest addExportExcelRequest = new Mall.Service.ContractModel.Export.AddExportExcelRequest()
                    {
                        MallID = request.MallID,
                        UserID = Identity.CMSUser.ID,
                        ExportExcelType = 910,
                        FilterExp = Newtonsoft.Json.JsonConvert.SerializeObject(new { mallID = request.MallID, id = request.ID, nickName = request.NickName, mobile = request.Mobile, startTime = request.StartTime, endTime = request.EndTime })
                    };
                    // 下载中心添加一条记录
                    var result = await Mc.Mall.Client.APIClient.GetInstance.AddExcel(addExportExcelRequest);
                    if (result.Code != 1)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = result.Message
                        };
                    }
                    downloadID = result.Data;
                }
                new Task(async () => {
                    var basePath = Path.Combine(hostingEnvironment.ContentRootPath, "Temp/redeemrecords/");
                    try
                    {
                        var memoryStream = ExcelUtil.ExportExcel(GetDataTable(list));
                        var filename = string.Format("兑换码_{0}_兑换记录_{1}_{2}.xlsx", list[0].Title.Replace('/', '&'), DateTime.Now.ToString("yyyyMMddHHmmssfff"), request.MallID);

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
                        var Upload = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(WebConfig.UploadBasePath, "public", path);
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

                return new BaseResponse()
                {
                    Code = 1,
                    Message = "已成功加入下载列表"
                };
            }
            catch (Exception ex)
            {

                return new BaseResponse()
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }

        /// <summary>
        /// 生成表单
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private DataTable GetDataTable(List<RedeemRecord> list)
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
