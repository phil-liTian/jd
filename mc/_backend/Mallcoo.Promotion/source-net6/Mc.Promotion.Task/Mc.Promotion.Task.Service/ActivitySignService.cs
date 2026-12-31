using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Service.ContractModel.ViewModel;
using Mc.Promotion.TaskCore.Repository;
using Mc.Promotion.TaskCore.Service.Desensitization;
using Mc.Util;
using Mc.Web.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using PromotionOrder = Mc.Promotion.ActivityEntity.PromotionOrder;
using PromotionSign = Mc.Promotion.ActivityEntity.PromotionSign;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 导出报名记录
    /// </summary>
    public class ActivitySignService
    {
        #region 构造与仓储
        private ExportExcelRepo exportRep;
        private PromotionRepo promotionRep;
        private PromotionSignRepo signRep;
        private PromotionOrderRepo orderRepo;
        public ActivitySignService(ExportExcelRepo exportRep, PromotionRepo promotionRep, PromotionSignRepo signRep, 
            PromotionOrderRepo orderRepo)
        {
            this.exportRep = exportRep;
            this.promotionRep = promotionRep;
            this.signRep = signRep;
            this.orderRepo = orderRepo;
        }
        #endregion

        #region 导出方法
        public async Task ExportSignRecordList()
        {
            var isExists = await exportRep.IsExists(exportExcelType: ExportExcelType.SignRecordList);
            if (isExists)
            {
                var findOneEntity = await exportRep.GetOneOfExportExcel(exportExcelType: ExportExcelType.SignRecordList);
                if (findOneEntity != null && findOneEntity.ID > 0)
                {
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
                        PrmotionSignExportModel signExportModel = new PrmotionSignExportModel();
                        try
                        {
                            signExportModel = Newtonsoft.Json.JsonConvert.DeserializeObject<PrmotionSignExportModel>(findOneEntity.FilterExp);

                        }
                        catch
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "json转对象失败");
                            return;
                        }
                        #endregion

                        #region 字段判断
                        if (signExportModel == null || signExportModel.MallID < 1 || signExportModel.PromotionID < 1)
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "数据异常");
                            return;
                        }
                        #endregion

                        #region 查询活动是否存在
                        var promotionEntity = await promotionRep.GetAsync(id: signExportModel.PromotionID);
                        if (promotionEntity == null)
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "活动数据不存在");
                            return;
                        }
                        #endregion

                        #region 查询条件是否有数据存在
                        long searchCount = 0;
                        try
                        {
                            searchCount = await signRep.GetExportSignCount(mallID: findOneEntity.MallID, startTime: signExportModel.StartTime, endTime: signExportModel.EndTime,
                                auditStatus: signExportModel.AuditStatus, IsConsumed: signExportModel.IsConsumed, promotionID: signExportModel.PromotionID,
                                sessionStartTime: signExportModel.SessionStartTime, sessionEndTime: signExportModel.SessionEndTime, isNormal: signExportModel.IsNormal);
                            if (searchCount < 1)
                            {
                                await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "查询条件无数据");
                                return;
                            }
                        }
                        catch
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "查询条件Count无数据");
                            return;
                        }
                        #endregion

                        #region 判断能分多少页每页数据多少
                        //每次最多查询1000条数据
                        var pageSize = 1000;
                        //共有多少页
                        int totalPageSize = ((int)searchCount - 1) / pageSize + 1;
                        var list = new List<Mc.Promotion.ActivityEntity.PromotionSign>();
                        var orderList = new List<PromotionOrder>();
                        #endregion

                        #region 循环查询数据并把结果返回
                        try
                        {
                            for (int i = 1; i <= totalPageSize; i++)
                            {
                                var searchSignList = await signRep.GetExportSignList(mallID: findOneEntity.MallID, startTime: signExportModel.StartTime, endTime: signExportModel.EndTime,
                                    auditStatus: signExportModel.AuditStatus, IsConsumed: signExportModel.IsConsumed, promotionID: signExportModel.PromotionID, sf: signExportModel.SF,
                                    sd: signExportModel.SD, pageIndex: i, pageSize: pageSize, sessionStartTime: signExportModel.SessionStartTime,
                                    sessionEndTime: signExportModel.SessionEndTime, isNormal: signExportModel.IsNormal);
                                if (searchSignList != null && searchSignList.Count > 0)
                                {
                                    var promotionID = searchSignList[0].PromotionID;
                                    list.AddRange(searchSignList);
                                    var signIdList = searchSignList.Select(o => o.ID).ToList();
                                    var porderList = await orderRepo.GetOrderListBySignIdList(mallID: findOneEntity.MallID, promotionId: promotionID, signIdList: signIdList);
                                    if (porderList != null && porderList.Count > 0)
                                    {
                                        orderList.AddRange(porderList);
                                    }
                                }

                            }
                        }
                        catch
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "查询条件List_Error");
                            return;
                        }
                        #endregion

                        #region 字符判断
                        Func<string, string> newFilesName = x =>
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
                        };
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

                        #region 把数据转为DataTable
                        DataTable dt = GetSignDataTable(list, signExportModel.IsAudit, promotionEntity, orderList, desensitizationModel);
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
                        string YaSuoFileName = "报名记录_" + GUDIHelper.GetBy16();
                        var bathPath = basePaht + "/Temp/SignRecord/";
                        var bathPathDirectoryInfo = new DirectoryInfo(bathPath);
                        if (!bathPathDirectoryInfo.Exists)
                        {
                            basePahtDirectoryInfo.Create();
                        }
                        //压缩地址
                        string YaSuoFilePath = bathPath + YaSuoFileName + ".zip";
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

                        #region 导出到Excel
                        try
                        {
                            //报名记录不是太多直接导出Excel
                            string fileName = "报名记录_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
                            ExcelHelper.ExportExcel(dt, TempPath, fileName);
                        }
                        catch
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "导出到Excel失败");
                            return;
                        }
                        #endregion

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
                        var ossKey = "SignRecord/";
                        var ossFileName = "报名记录" + DateTime.Now.ToString("yyyyMMddHHmmss") + findOneEntity.ID + ".zip";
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
                        try
                        {
                            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "public", YaSuoFilePath);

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
                        }
                        catch
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "上传文件到服务器失败");

                            if (System.IO.File.Exists(YaSuoFilePath))
                            {
                                System.IO.File.Delete(YaSuoFilePath);
                            }
                            return;
                        }
                        if (System.IO.File.Exists(YaSuoFilePath))
                        {
                            System.IO.File.Delete(YaSuoFilePath);
                        }
                        #endregion
                    }
                    catch
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "获取数据失败,稍后再试");
                    }
                }
            }
        }
        #endregion

        #region 数据转换Datatable
        private static DataTable GetSignDataTable(List<Mc.Promotion.ActivityEntity.PromotionSign> list, bool IsAudit, Mall.Entity.Promotion prom, List<PromotionOrder> orderList, DesensitizationModel desensitizationModel)
        {
            var table = new DataTable();
            table.Columns.Add("用户ID", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("会员卡等级", typeof(string));
            table.Columns.Add("会员姓名", typeof(string));
            table.Columns.Add("用户手机号", typeof(string));
            table.Columns.Add("场次名称", typeof(string));

            if (prom != null && prom.PSingleFieldList != null)
            {
                foreach (var sf in prom.PSingleFieldList)
                {
                    table.Columns.Add("【" + sf.Desc + "】", typeof(string));
                }
            }
            if (prom.IsNeedSign && prom.IsWriteRI && prom.IsOpenRealName)
            {
                table.Columns.Add("姓名", typeof(string));
                table.Columns.Add("证件类型", typeof(string));
                table.Columns.Add("证件号", typeof(string));
            }
            table.Columns.Add("报名时间", typeof(string));
            table.Columns.Add("场次时间", typeof(string));
            if (IsAudit)
            {
                table.Columns.Add("审核状态", typeof(string));
                table.Columns.Add("审核人", typeof(string));
            }
            table.Columns.Add("是否签到", typeof(string));
            table.Columns.Add("报名来源", typeof(string));
            table.Columns.Add("最后操作", typeof(string));

            var actSessionTime = string.Empty;

            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                row["用户ID"] = model.UID;
                row["会员卡号"] = model.CardNo;
                row["会员卡等级"] = model.CardTypeId>0?model.CardTypeName: "";
                row["会员姓名"] = DesensitizationUtil.ReplaceWithSpecialChars(model.UserName, 1, 0, isReplace: desensitizationModel.IsSName);
                row["用户手机号"] = DesensitizationUtil.ReplaceWithSpecialChars(model.Mobile, 3, 4, isReplace: desensitizationModel.IsSMobile);
                row["场次名称"] = model.SessionName;
                if (prom.PSingleFieldList != null && model.PSingleFieldValueList != null)
                {
                    foreach (var sf in prom.PSingleFieldList)
                    {
                        var sfv = model.PSingleFieldValueList.Find(x => x.ID == sf.ID);
                        if (sfv != null)
                        {
                            if (sf.Type == MallCardFieldsType.Photo)
                            {
                                row["【" + sf.Desc + "】"] = GetExportPhotoUrls(sfv.Value);
                            }
                            else
                            {
                                row["【" + sf.Desc + "】"] = sfv.Value;
                            }
                        }
                    }
                }
                if (prom.IsNeedSign && prom.IsWriteRI && prom.IsOpenRealName)
                {
                    var orderEn = orderList.Find(x => x.SignID == model.ID);
                    if (orderEn != null && orderEn.ID > 0 && !string.IsNullOrEmpty(orderEn.RealName))
                    {
                        row["姓名"] = DesensitizationUtil.ReplaceWithSpecialChars(orderEn.RealName, 1, 0, isReplace: desensitizationModel.IsSName) ;
                        row["证件类型"] = "身份证";
                        row["证件号"] = desensitizationModel.IsSIdCardNumber? GetCardChart(orderEn.IDCard): orderEn.IDCard;
                    }
                    else
                    {
                        row["姓名"] = "";
                        row["证件类型"] = "身份证";
                        row["证件号"] = "";
                    }
                }
                row["报名时间"] = model.SignTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");

                if (model.Version == 2)
                {
                    actSessionTime = string.Format("{0} {1}~{2}",
                        model.SessionStartTime.ToString("yyyy-MM-dd"),
                        model.SessionStartTime.ToString("HH:mm"),
                        model.SessionEndTime.ToString("HH:mm"));
                }
                row["场次时间"] = actSessionTime;

                if (IsAudit)
                {
                    var _auditStatusDesc = string.Empty;
                    if (model.AuditStatus.HasValue)
                    {
                        switch (model.AuditStatus.Value)
                        {
                            case AuditStatus.AuditNo:
                                _auditStatusDesc = "未通过";
                                break;
                            case AuditStatus.AuditYes:
                                _auditStatusDesc = "已通过";
                                break;
                            case AuditStatus.NotAudit:
                                _auditStatusDesc = "待审核";
                                break;
                            case AuditStatus.Cancelled:
                                _auditStatusDesc = "已取消";
                                break;
                        }
                    }
                    row["审核状态"] = _auditStatusDesc;
                    row["审核人"] = model.AuditOperatorID == 0 ? "" : model.AuditOperator.ToString();
                }
                row["是否签到"] = model.IsConsumed ? "是" : "否";

                row["报名来源"] = model.SignSource == SignSource.LineDown ? "线下报名" : "线上报名";
                row["最后操作"] = model.SignSource == SignSource.LineDown ? model.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss") + "; " + model.Updator : "";


                table.Rows.Add(row);
            }

            return table;
        }

        /// <summary>
        /// 报名图片字段导出转换：支持逗号分隔的多图。
        /// 存储值可能为相对图片key（sp_mall开头）、完整链接、或域名斜杠损坏的残缺链接
        /// （如 https:/i1.mallcoo.cnsp_mallxxx）。逐图提取key后经 GetPhotoByUrl 重建完整URL，
        /// 再以逗号拼接返回。
        /// </summary>
        private static string GetExportPhotoUrls(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }
            var urlList = new List<string>();
            foreach (var seg in value.Split(','))
            {
                var item = seg == null ? string.Empty : seg.Trim();
                if (item.Length == 0)
                {
                    continue;
                }
                // 值中已带域名（含斜杠丢失的残缺域名）时，提取 mallcoo.cn 之后的图片key
                var domainIdx = item.LastIndexOf("mallcoo.cn", StringComparison.OrdinalIgnoreCase);
                if (domainIdx >= 0)
                {
                    item = item.Substring(domainIdx + "mallcoo.cn".Length).TrimStart('/');
                }
                if (item.Length == 0)
                {
                    continue;
                }
                var url = item;
                try { url = ImageUtility.GetPhotoByUrl(item); } catch { }
                if (!string.IsNullOrEmpty(url))
                {
                    urlList.Add(url);
                }
            }
            return string.Join(",", urlList);
        }
        #endregion


        private static string GetCardChart(string idCard)
        {
            if (string.IsNullOrEmpty(idCard))
            {
                return "";
            }
            else
            {
                try
                {
                    var idCardArr = idCard.Split(';');
                    if (idCardArr.Length == 1 && idCard.Length == 18)
                    {
                        return $"{idCard.Substring(0, 4)}****{idCard.Substring(idCard.Length - 4)}";
                    }
                    else
                    {
                        return GetDZCardHideChart(idCardArr);
                    }
                }
                catch
                {
                    return idCard;
                }
            }
        }
        /// <summary>
        /// 定制以分号隔开
        /// </summary>
        /// <param name="idCardArr"></param>
        /// <returns></returns>
        private static string GetDZCardHideChart(string[] idCardArr)
        {
            var idCardStr = string.Empty;
            for (var i = 0; i < idCardArr.Length; i++)
            {
                int chartLength = idCardArr[i].Length / 3;
                if (string.IsNullOrEmpty(idCardStr))
                {
                    idCardStr = chartLength > 0 ? $"{idCardArr[i].Substring(0, chartLength)}****{idCardArr[i].Substring(idCardArr[i].Length - chartLength)}" : idCardArr[i];
                }
                else
                {
                    idCardStr += chartLength > 0 ? $";{idCardArr[i].Substring(0, chartLength)}****{idCardArr[i].Substring(idCardArr[i].Length - chartLength)}" : $";{idCardArr[i]}";
                }
            }
            return idCardStr;
        }

    }
}
