using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel.ViewModel;
using Mc.Util;
using Mc.Web.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    /// <summary>
    /// 执行任务
    /// </summary>
    class ActivitySignService
    {
        #region 仓储
        /// <summary>
        /// 用户导出任务表仓储
        /// </summary>
        private static ExportExcelRepo exportRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }

        /// <summary>
        /// 报名数据
        /// </summary>
        private static PromotionSignRepo signRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionSignRepo>();
            }
        }

        /// <summary>
        /// 活动优惠数据
        /// </summary>
        private static PromotionRepo promotionRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>();
            }
        }

        private static PromotionOrderRepo orderRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionOrderRepo>();
            }
        }
        #endregion

        private static readonly string secret = "ec051478-0f40-41fb-8377-6c013baba427";

        /// <summary>
        /// 查询导出的报名记录
        /// </summary>
        /// <returns></returns>
        public static async System.Threading.Tasks.Task ExportSignRecordList()
        {
            //找到一条待导出的数据
            var isExists = await exportRep.IsExists(exportExcelType: ExportExcelType.SignRecordList);
            if (isExists)
            {
                var findOneEntity = await exportRep.GetOneOfExportExcel(exportExcelType: ExportExcelType.SignRecordList);                
                if (findOneEntity != null)
                {
                    #region 执行操作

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
                    var list = new List<PromotionSign>();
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
                                if(porderList!=null && porderList.Count>0)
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

                    #region 把数据转为DataTable
                    DataTable dt = GetSignDataTable(list, signExportModel.IsAudit, promotionEntity,orderList);
                    #endregion

                    #region 生成相关变量
                    //基础地址
                    string basePaht = AppDomain.CurrentDomain.BaseDirectory;
                    //压缩文件名
                    string YaSuoFileName = "报名记录_" + GUDIHelper.GetBy16();
                    //压缩地址
                    string YaSuoFilePath = basePaht + "/Temp/SignRecord/" + YaSuoFileName + ".zip";
                    //压缩错误信息
                    string errStr = string.Empty;
                    //生成一个存放文件的目录
                    var TempPath = basePaht + "/Temp/SignRecord/" + findOneEntity.ID + "/";
                    ////Excel名字
                    //string fileName = string.Empty;
                    ////每个Excel存储10000条记录
                    //var excelPageSize = 10000;
                    ////可以分多少个Excel
                    //var excelPageCount = ((int)list.Count - 1) / excelPageSize + 1;
                    //if (!System.IO.Directory.Exists(TempPath))
                    //{
                    //    System.IO.Directory.CreateDirectory(TempPath);
                    //}
                    ////计算还剩多少
                    //var overcount = 0;
                    //if (list.Count <= excelPageSize)
                    //{
                    //    overcount = list.Count;
                    //}
                    //else
                    //{
                    //    overcount = excelPageSize;
                    //}
                    #endregion

                    #region 导出到Excel
                    try
                    {
                        #region  分excel导出
                        ////共拿了多少条数据
                        //var totalGenterCount = 0;
                        ////开始坐标
                        //var excelIndex = 0;
                        //for (int i = 0; i < excelPageCount; i++)
                        //{
                        //    fileName = "报名记录_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
                        //    //查询数据
                        //    var exportList = list.GetRange(excelIndex, overcount);
                        //    totalGenterCount += overcount;
                        //    if (list.Count - totalGenterCount <= excelPageSize)
                        //    {
                        //        overcount = list.Count - totalGenterCount;
                        //    }
                        //    else
                        //    {
                        //        overcount = excelPageSize;
                        //    }
                        //    excelIndex = totalGenterCount;

                        //    //导出Excel
                        //    Mc.Web.Util.ExcelHelper.ExportExcel(dt, TempPath, fileName);
                        //}
                        #endregion
                        //报名记录不是太多直接导出Excel
                        string fileName = "报名记录_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
                        ExcelHelper.ExportExcel(dt, TempPath, fileName);
                    }
                    catch
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url:"", desc: "导出到Excel失败");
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
                    var uploadUrl = ConfigurationManager.AppSettings["Site_Upload"];
                    if (!uploadUrl.EndsWith("/"))
                    {
                        uploadUrl = uploadUrl + "/";
                    }
                    var ossUrl = ConfigurationManager.AppSettings["Site_Oss"]; 
                    if (!ossUrl.EndsWith("/"))
                    {
                        ossUrl = ossUrl + "/";
                    }
                    try
                    {
                        var uploadResult = MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "public", YaSuoFilePath);
                        //Mallcoo.Web.Upload.Util.PubUtil.UpLoadFilesWithAuth(uploadUrl, 1, YaSuoFilePath, ossFileName, secret);

                        if (string.IsNullOrEmpty(uploadResult.Item1))
                        {
                            //修改下载地址以及状态
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.ExportSuccess, url: ossUrl + uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName), desc: "");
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

                    #endregion
                }
            }
        }

        #region 数据转换Datatable
        private static DataTable GetSignDataTable(List<PromotionSign> list, bool IsAudit, Mall.Entity.Promotion prom,List<PromotionOrder> orderList)
        {
            var table = new DataTable();
            table.Columns.Add("用户ID", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("会员姓名", typeof(string));
            table.Columns.Add("用户手机号", typeof(string));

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
                row["会员姓名"] = model.UserName;
                row["用户手机号"] = model.Mobile;

                if (prom.PSingleFieldList != null && model.PSingleFieldValueList != null)
                {
                    foreach (var sf in prom.PSingleFieldList)
                    {
                        var sfv = model.PSingleFieldValueList.Find(x => x.ID == sf.ID);
                        if (sfv != null)
                        {
                            if (sf.Type == MallCardFieldsType.Photo)
                            {
                                var sfv_url = "";
                                try { sfv_url=ImageUtility.GetPhotoByUrl(sfv.Value); } catch { }
                                row["【" + sf.Desc + "】"] = sfv_url;// ImageUtility.GetPhotoByUrl(sfv.Value);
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
                        row["姓名"] = orderEn.RealName;
                        row["证件类型"] = "身份证";
                        row["证件号"] = orderEn.IDCard;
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
                    row["审核人"] = model.AuditOperatorID==0?"" : model.AuditOperator.ToString();
                }
                row["是否签到"] = model.IsConsumed ? "是" : "否";

                row["报名来源"] = model.SignSource == SignSource.LineDown ? "线下报名" : "线上报名";
                row["最后操作"] = model.SignSource == SignSource.LineDown ? model.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss") + "; " + model.Updator : "";


                table.Rows.Add(row);
            }

            return table;
        }
        #endregion


    }
}
