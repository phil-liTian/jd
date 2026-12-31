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
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Promotion.Task.Service.PromotionTask
{
    class PromotionReceiveService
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
        /// 活动优惠数据
        /// </summary>
        private static PromotionRepo promotionRep
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>();
            }
        }
        /// <summary>
        /// 用户优惠领取
        /// </summary>
        private static PromotionUserReceiveDetailRepo promotionUserReceiveDetailRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<PromotionUserReceiveDetailRepo>();
            }
        }


        #endregion
        /// <summary>
        /// 查询导出的领取记录
        /// </summary>
        /// <returns></returns>
        public static async System.Threading.Tasks.Task ExportReceiveRecordList()
        {
            //找到一条待导出的数据
            var isExists = await exportRep.IsExists(exportExcelType: ExportExcelType.PromotionReceiveList);
            if(isExists)
            {
                var findOneEntity = await exportRep.GetOneOfExportExcelV2(exportExcelType: ExportExcelType.PromotionReceiveList);
                if(findOneEntity!=null)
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
                        //for (int i = 1; i <= totalPageSize; i++)
                        //{
                        //    var searchSignList = await promotionUserReceiveDetailRepo.GetExportReceiveList(mallID: receiveExportModel.MallID,
                        //                     promotionID: receiveExportModel.PromotionID, userName: receiveExportModel.UserName,
                        //                     userMobile: receiveExportModel.UserMobile, receiveStatus: receiveExportModel.ReceiveStatus,
                        //                     receiveStartTime: receiveExportModel.ReceiveStartTime, receiveEndTime: receiveExportModel.ReceiveEndTime,
                        //                     pageIndex: i, pageSize: pageSize);
                        //    if (searchSignList != null && searchSignList.Count > 0)
                        //    {
                        //        list.AddRange(searchSignList);
                        //    }
                        //}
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
                    DataTable dt = GetReceiveDataTable(list);
                    #endregion

                    #region 生成相关变量
                    //基础地址
                    string basePaht = AppDomain.CurrentDomain.BaseDirectory;
                    //压缩文件名
                    string YaSuoFileName = "优惠领取记录_" + GUDIHelper.GetBy16();
                    //压缩地址
                    string YaSuoFilePath = basePaht + "/Temp/SignRecord/" + YaSuoFileName + ".zip";
                    //压缩错误信息
                    string errStr = string.Empty;
                    //生成一个存放文件的目录
                    var TempPath = basePaht + "/Temp/SignRecord/" + findOneEntity.ID + "/";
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
                    var uploadResult = MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "public", YaSuoFilePath);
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
                    if (System.IO.File.Exists(YaSuoFilePath))
                    {
                        System.IO.File.Delete(YaSuoFilePath);
                    }
                    #endregion
                }
            }
        }


        #region 数据转换Datatable
        private static DataTable GetReceiveDataTable(List<PromotionUserReceiveDetail> list)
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
                row["用户名"] = model.UserName;
                row["手机号"] = model.UserMobile;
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
