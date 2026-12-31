using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Service.ContractModel.ViewModel;
using Mc.Promotion.TaskCore.Repository;
using Mc.Util;
using Mc.Web.Util;
using RabbitMQ.Client.Framing.Impl;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using ActEntity = Mc.Mall.Entity.Promotion;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 活动列表导出
    /// </summary>
    public class ActivityListExportService
    {
        #region 构造
        private ExportExcelRepo exportRep;
        private PromotionRepo promotionRepo;
        public ActivityListExportService(ExportExcelRepo exportRep, PromotionRepo promotionRepo)
        {
            this.exportRep = exportRep;
            this.promotionRepo = promotionRepo;
        }

        #endregion

        public async Task Execute()
        {
            var exportType=20089; 
            var isExists = await exportRep.IsExistsV1(exportExcelType: exportType);
            if (isExists)
            {
                var findOneEntity = await exportRep.GetOneOfExportExcelV3(exportExcelType: exportType);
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
                        ActivityExportModel activityExportModel = new ActivityExportModel();
                        try
                        {
                            activityExportModel = Newtonsoft.Json.JsonConvert.DeserializeObject<ActivityExportModel>(findOneEntity.FilterExp);
                        }
                        catch
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "json转对象失败");
                            return;
                        }
                        #endregion
                        #region 字段判断
                        if (activityExportModel == null || activityExportModel.MallID < 1)
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "数据异常");
                            return;
                        }
                        #endregion
                        #region 查询数据
                        var searchCount = await promotionRepo.GetActivityListCount(PromotionUsedForType.Activity, mallID: activityExportModel.MallID, activityExportModel.Status, activityExportModel.StartTime,
                                                                                   activityExportModel.EndTime, activityExportModel.Name, activityExportModel.ActID, activityExportModel.CategoryID, activityExportModel.SubCategoryID,
                                                                                   activityExportModel.ShowList, activityExportModel.Plane, activityExportModel.SessionType, activityExportModel.SortFiled, activityExportModel.SortType);
                        if (searchCount < 1)
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "查询条件无数据");
                            return;
                        }
                        #endregion
                        #region 判断能分多少页每页数据多少
                        //每次最多查询1000条数据 
                        var pageSize = 1000;
                        //共有多少页
                        int totalPageSize = ((int)searchCount - 1) / pageSize + 1;
                        var list = new List<ActEntity>();
                        #endregion
                        #region 循环查询数据并把结果返回
                        try
                        {
                            for (int i = 1; i <= totalPageSize; i++)
                            {
                                var searchOrderList = await promotionRepo.GetActivityList(PromotionUsedForType.Activity, mallID: activityExportModel.MallID, activityExportModel.Status, activityExportModel.StartTime,
                                                                                   activityExportModel.EndTime, activityExportModel.Name, activityExportModel.ActID, activityExportModel.CategoryID, activityExportModel.SubCategoryID,
                                                                                   activityExportModel.ShowList, activityExportModel.Plane, activityExportModel.SessionType, activityExportModel.SortFiled, activityExportModel.SortType, pageIndex: i, pageSize: pageSize);
                                if (searchOrderList != null && searchOrderList.Count > 0)
                                {
                                    list.AddRange(searchOrderList);
                                }
                            }
                        }
                        catch
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "查询条件List_Error");
                            return;
                        }
                        #endregion
                        #region 把数据转为DataTable
                        var dt = GetActListData(list);
                        #endregion
                        #region 生成相关变量
                        var basePaht = AppDomain.CurrentDomain.BaseDirectory;
                        var basePahtDirectoryInfo = new DirectoryInfo(basePaht);
                        if (!basePahtDirectoryInfo.Exists)
                        {
                            basePahtDirectoryInfo.Create();
                        }
                        //基础地址
                        // string basePaht = AppDomain.CurrentDomain.BaseDirectory;
                        //压缩文件名
                        string YaSuoFileName = "活动列表_" + GUDIHelper.GetBy16();
                        // 
                        var bathPath = basePaht + "/Temp/ActivityList/";
                        var bathPathDirectoryInfo = new DirectoryInfo(bathPath);
                        if (!bathPathDirectoryInfo.Exists)
                        {
                            bathPathDirectoryInfo.Create();
                        }

                        //压缩地址
                        string YaSuoFilePath = bathPath + YaSuoFileName + ".zip";
                        //压缩错误信息
                        string errStr = string.Empty;
                        //生成一个存放文件的目录
                        var TempPath = bathPath + $"{findOneEntity.ID}" + "/";
                        var tempPathDirectoryInfo = new DirectoryInfo(TempPath);
                        if (!tempPathDirectoryInfo.Exists)
                        {
                            tempPathDirectoryInfo.Create();
                        }
                        #endregion

                        #region 到Excel
                        try
                        {
                            string fileName = "活动列表_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
                            ExcelHelper.ExportExcel(dt, TempPath, fileName);
                        }
                        catch
                        {
                            await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: "导出到Excel失败");
                            return;
                        }
                        #endregion
                        #region 压缩文件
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
                        var ossFileName = "活动列表_" + DateTime.Now.ToString("yyyyMMddHHmmss") + findOneEntity.ID + ".zip";
                        var uploadUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Upload"];
                        if (!uploadUrl.EndsWith("/"))
                        {
                            uploadUrl = uploadUrl + "/";
                        }
                        var ossUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Oss"];
                        if (!ossUrl.EndsWith("/"))
                        {
                            ossUrl = ossUrl + "/";
                        }
                        try
                        {
                            var uploadResult = MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "public", YaSuoFilePath);
                            if (string.IsNullOrEmpty(uploadResult.Item1))
                            {
                                var mess = $"总条数：{searchCount}条";
                                //修改下载地址以及状态
                                await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.ExportSuccess, url: uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName), desc: mess);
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
                    catch (Exception ex)
                    {
                        await exportRep.ModifyStatus(id: findOneEntity.ID, status: Mall.Enum.ExportExcelStatus.Failure, url: "", desc: $"获取数据失败稍后再试-{ex.Message}");

                    }
                }
            }
        }



        #region 转DT

        private static DataTable GetActListData(List<ActEntity> list)
        {
            var table = new DataTable();
            table.Columns.Add("活动ID", typeof(string));
            table.Columns.Add("活动名称", typeof(string));
            table.Columns.Add("一级分类", typeof(string));
            table.Columns.Add("二级分类", typeof(string));
            table.Columns.Add("列表展示", typeof(string));
            table.Columns.Add("活动阶段", typeof(string));
            table.Columns.Add("排序权重", typeof(string));
            table.Columns.Add("活动时间", typeof(string));
            table.Columns.Add("展示时间", typeof(string));
            table.Columns.Add("需报名", typeof(string));
            table.Columns.Add("场次类型", typeof(string));
            table.Columns.Add("需审核", typeof(string));
            table.Columns.Add("最后修改", typeof(string));
            table.Columns.Add("状态", typeof(string));

            foreach (var item in list)
            {
                var jieduan = "";
                if (item.StartTime > DateTime.Now)
                {
                    jieduan = "即将开始";
                }
                else if (item.EndTime < DateTime.Now)
                {
                    jieduan = "已结束";
                }
                else if (item.StartTime <= DateTime.Now && item.EndTime > DateTime.Now)
                {
                    jieduan = "进行中";
                }
                var desc = "";
                switch (item.SessionType)
                {
                    case PromotionSessionType.Single:
                        desc = "单场次";
                        break;
                    case PromotionSessionType.Multi:
                        desc = "多场次";
                        break;
                    case PromotionSessionType.Cycle:
                        desc = "周期性";
                        break;
                    default:
                        break;
                }

                DataRow row = table.NewRow();
                row["活动ID"] = item.ID;
                row["活动名称"] = item.Name;
                row["一级分类"] = item.CategoryName;
                row["二级分类"] = item.SubCategoryName;
                row["列表展示"] = item.NotShowInList?"隐藏":"展示";
                row["活动阶段"] = jieduan;
                row["排序权重"] = item.Rank;
                row["活动时间"] = item.StartTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") + "~" + item.EndTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                row["展示时间"] = (item.ShowStartTime.HasValue ? (item.ShowStartTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "~") : "") + (item.ShowEndTime.HasValue ? item.ShowEndTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
                row["需报名"] = item.IsNeedSign ? "是" : "否";
                row["场次类型"] = desc;
                row["需审核"] = item.IsAudit ? "是" : "否";
                row["最后修改"] = item.UpdateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") +"，"+(string.IsNullOrEmpty(item.Updator) ? item.Creator : item.Updator);
                row["状态"] = item.Status== Status.Normal ? "启用" : "禁用";
                table.Rows.Add(row);
            }
            return table;
        }
        #endregion

    }
}
