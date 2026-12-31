using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Service.ContractModel.ViewModel;
using Mc.Promotion.TaskCore.Repository;
using Mc.Promotion.TaskCore.Service.Desensitization;
using Mc.Util;
using Mc.Web.Util;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 优惠领取记录导出
    /// </summary>
    public class PromotionReceiveService
    {
        #region 仓储与构造
        private ExportExcelRepo exportRep;
        private PromotionUserReceiveDetailRepo promotionUserReceiveDetailRepo;
        public PromotionReceiveService(ExportExcelRepo exportRep, PromotionUserReceiveDetailRepo promotionUserReceiveDetailRepo)
        {
            this.exportRep = exportRep;
            this.promotionUserReceiveDetailRepo = promotionUserReceiveDetailRepo;
        }
        #endregion

        public async Task Execute()
        {
            //找到一条待导出的数据
            var isExists = await exportRep.IsExists(exportExcelType: ExportExcelType.PromotionReceiveList);
            if (isExists)
            {
                var findOneEntity = await exportRep.GetOneOfExportExcelV2(exportExcelType: ExportExcelType.PromotionReceiveList);
                string YaSuoFilePath = "";
                try
                {
                    #region 判断是否有查询条件
                    if (string.IsNullOrEmpty(findOneEntity.FilterExp))
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "未检测到查询条件");
                        return;
                    }
                    #endregion

                    #region json转对象
                    PromotionReceiveExportModel receiveExportModel = new PromotionReceiveExportModel();
                    try
                    {
                        receiveExportModel = Newtonsoft.Json.JsonConvert.DeserializeObject<PromotionReceiveExportModel>(findOneEntity.FilterExp);

                    }
                    catch
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "json转对象失败");
                        return;
                    }
                    #endregion

                    #region 字段判断
                    if (receiveExportModel == null || receiveExportModel.MallID < 1 || receiveExportModel.PromotionID < 1)
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "数据异常");
                        return;
                    }
                    #endregion

                    #region 查询条件有多少数据
                    long searchCount = await promotionUserReceiveDetailRepo.GetExportReceiveCount(mallID: receiveExportModel.MallID,
                                             promotionID: receiveExportModel.PromotionID, userName: receiveExportModel.UserName,
                                             userMobile: receiveExportModel.UserMobile, receiveStatus: receiveExportModel.ReceiveStatus,
                                             receiveStartTime: receiveExportModel.ReceiveStartTime, receiveEndTime: receiveExportModel.ReceiveEndTime);
                    if (searchCount < 1)
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "查询条件无数据");
                        return;
                    }
                    #endregion

                    #region 获取脱敏权限
                    var desensitizationModel = new DesensitizationModel();
                    var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(findOneEntity.UID);
                    if (cmsUser.ID > 0 && cmsUser.DataPermission != null && cmsUser.DataPermission.IsSensitiveFieldControl &&
                        cmsUser.DataPermission.IsSensitiveFieldExport && cmsUser.DataPermission.SensitiveFieldNameList != null &&
                        cmsUser.DataPermission.SensitiveFieldNameList.Count > 0)
                    {
                        bool isSName = false;
                        bool isSIdCardNumber = false;
                        bool isSMobile = false;
                        bool isSHomeAddress = false;
                        bool isSEmail = false;
                        bool isSCarNumber = false;
                        bool isNickName = false;
                        if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Name"))
                        {
                            isSName = true;
                        }
                        if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("IdCardNumber"))
                        {
                            isSIdCardNumber = true;
                        }
                        if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Mobile"))
                        {
                            isSMobile = true;
                        }
                        if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("HomeAddress"))
                        {
                            isSHomeAddress = true;
                        }
                        if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Email"))
                        {
                            isSEmail = true;
                        }
                        if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("CarNumber"))
                        {
                            isSCarNumber = true;
                        }
                        if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("NickName"))
                        {
                            isNickName = true;
                        }
                        desensitizationModel = new DesensitizationModel
                        {
                            IsSName = isSName,
                            IsSIdCardNumber = isSIdCardNumber,
                            IsSMobile = isSMobile,
                            IsSHomeAddress = isSHomeAddress,
                            IsSEmail = isSEmail,
                            IsSCarNumber = isSCarNumber,
                            IsNickName = isNickName
                        };
                    }
                    #endregion


                    #region 判断能分多少页每页数据多少
                    //每次最多查询1000条数据 
                    var pageSize = 1000;
                    //共有多少页
                    int totalPageSize = ((int)searchCount - 1) / pageSize + 1;
                    var list = new List<PromotionUserReceiveDetail>();
                    #endregion

                    #region 循环查询数据并把结果返回
                    try
                    {
                        list = await promotionUserReceiveDetailRepo.GetExportReceiveList(mallID: receiveExportModel.MallID,
                                             promotionID: receiveExportModel.PromotionID, userName: receiveExportModel.UserName,
                                             userMobile: receiveExportModel.UserMobile, receiveStatus: receiveExportModel.ReceiveStatus,
                                             receiveStartTime: receiveExportModel.ReceiveStartTime, receiveEndTime: receiveExportModel.ReceiveEndTime);
                    }
                    catch
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "查询条件List_Error");
                        return;
                    }
                    #endregion

                    #region 字符判断
                  /*  Func<string, string> newFilesName = x =>
                    {
                        Regex reg = new Regex("[a-zA-Z0-9\u4E00-\u9FA5\uf900-\ufa2d]");
                        string str = "";
                        foreach (var item in x)
                        {
                            if (reg.IsMatch(item.ToString()))
                            {
                                str += item;
                            }
                        }
                        return str;
                    };*/
                    #endregion



                    #region 生成相关变量
                    //基础地址
                    string basePaht = AppDomain.CurrentDomain.BaseDirectory;
                    var basePahtDirectoryInfo = new DirectoryInfo(basePaht);
                    if (!basePahtDirectoryInfo.Exists)
                    {
                        basePahtDirectoryInfo.Create();
                    }
                    //压缩文件名
                    string YaSuoFileName = "优惠领取记录_" + GUDIHelper.GetBy16();
                    var bathPath = basePaht + "/Temp/promotionreceive/";
                    var bathPathDirectoryInfo = new DirectoryInfo(bathPath);
                    if (!bathPathDirectoryInfo.Exists)
                    {
                        basePahtDirectoryInfo.Create();
                    }
                    //压缩地址
                    YaSuoFilePath = bathPath + YaSuoFileName + ".zip";
                    //压缩错误信息
                    string errStr = string.Empty;
                    //生成一个存放文件的目录
                    var TempPath = bathPath + findOneEntity.ID + "/";
                    var tempPathDirectoryInfo = new DirectoryInfo(TempPath);
                    if (!tempPathDirectoryInfo.Exists)
                    {
                        tempPathDirectoryInfo.Create();
                    }
                    #endregion
                    try
                    {
                        // 分批导出
                        var batchCount = 50000; //5万条 一个Excel
                        if (searchCount > batchCount)
                        {
                            int pageBatchSize = ((int)searchCount - 1) / batchCount + 1; //拆分这么多excel
                            for (var i = 0; i < pageBatchSize; i++)
                            {
                                var batchList = list.Skip(i * batchCount)   // 跳过前面页
                                                    .Take(batchCount)       // 取当前页
                                                    .ToList();
                                #region 把数据转为DataTable
                                DataTable dt = GetReceiveDataTable(batchList, desensitizationModel);
                                #endregion
                                #region 到Excel
                                try
                                {
                                    string fileName = $"优惠领取记录_{i}_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
                                    ExcelHelper.ExportExcel(dt, TempPath, fileName);
                                }
                                catch
                                {
                                    await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "分批导出到Excel失败");
                                    return;
                                }
                                #endregion
                            }
                        }
                        else
                        {
                            #region 把数据转为DataTable
                            DataTable dt = GetReceiveDataTable(list, desensitizationModel);
                            #endregion

                            #region 到Excel
                            try
                            {
                                string fileName = "优惠领取记录_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
                                ExcelHelper.ExportExcel(dt, TempPath, fileName);
                            }
                            catch
                            {
                                await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "导出到Excel失败");
                                return;
                            }
                            #endregion
                        }

                    }
                    catch
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "导出到Excel已失败");
                        return;
                    }


                    #region 压缩文件
                    // 对生成的Excel进行压缩，并取得压缩后的文件名称
                    bool issure = Zip.ZipFile(TempPath, YaSuoFilePath, out errStr);
                    if (!issure)
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "压缩文件出错");
                        return;
                    }
                    #endregion

                    #region 清理临时目录
                    //删除临时目录
                    if (System.IO.Directory.Exists(TempPath))
                    {
                        System.IO.Directory.Delete(TempPath, true);
                    }
                    #endregion

                    #region 上传文件到OSS
                    var ossFileName = "优惠领取记录" + DateTime.Now.ToString("yyyyMMddHHmmss") + findOneEntity.ID + ".zip";
                    //var uploadUrl = ConfigurationManager.AppSettings["Site_Upload"];
                    var uploadUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Upload"];
                    if (!uploadUrl.EndsWith("/"))
                    {
                        uploadUrl = uploadUrl + "/";
                    }
                    //var ossUrl = ConfigurationManager.AppSettings["Site_Oss"];
                    var ossUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Oss"];
                    if (!ossUrl.EndsWith("/"))
                    {
                        ossUrl = ossUrl + "/";
                    }
                    var uploadResult = MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "public", YaSuoFilePath);
                    if (string.IsNullOrEmpty(uploadResult.Item1))
                    {
                        //修改下载地址以及状态
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.ExportSuccess, url: uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName), desc: "");
                    }
                    else
                    {
                        //修改下载地址以及状态
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: uploadResult.Item1);
                    }
                    if (System.IO.File.Exists(YaSuoFilePath))
                    {
                        System.IO.File.Delete(YaSuoFilePath);
                    }
                    #endregion
                }
                catch
                {
                }
            }
        }

        #region 数据转换Datatable
        private static DataTable GetReceiveDataTable(List<PromotionUserReceiveDetail> list, DesensitizationModel desensitizationModel)
        {

            var table = new DataTable();
            table.Columns.Add("编号", typeof(string));
            table.Columns.Add("优惠名称", typeof(string));
            table.Columns.Add("用户名", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("领取内容", typeof(string));
            table.Columns.Add("领取数量", typeof(string));
            table.Columns.Add("领取时间", typeof(string));
            table.Columns.Add("领取状态", typeof(string));

            foreach (var model in list)
            {
                var receiveStatusStr = "领取成功";
                switch (model.ReceiveStatus)
                {
                    case PromotionExecuteStatus.Executing:
                    case PromotionExecuteStatus.Queue:
                        receiveStatusStr = "领取中";
                        break;
                    case PromotionExecuteStatus.Failure:
                    case PromotionExecuteStatus.PartSuccess:
                        receiveStatusStr = "领取失败";
                        break;
                    case PromotionExecuteStatus.Success:
                        receiveStatusStr = "领取成功";
                        break;
                    default:
                        receiveStatusStr = "";
                        break;
                }

                DataRow row = table.NewRow();
                row["编号"] = model.OrderID;
                row["优惠名称"] = model.PromotionName;
                row["用户名"] = DesensitizationUtil.ReplaceWithSpecialChars(model.UserName, 1, 0, isReplace: desensitizationModel.IsSName);
                row["手机号"] = DesensitizationUtil.ReplaceWithSpecialChars(model.UserMobile, 3, 4, isReplace: desensitizationModel.IsSMobile);
                row["领取内容"] = model.CVRName;
                row["领取数量"] = 1;
                row["领取时间"] = model.ReceiveTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["领取状态"] = receiveStatusStr;
                table.Rows.Add(row);
            }

            return table;
        }
        #endregion
    }
}
