using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RabbitMQ.Client.Framing.Impl;
using System.Data;
using System.Web;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    /// <summary>
    /// 积分体系相关
    /// </summary>
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class BonusController : BaseController
    {
        private MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }

        private BonusClearHistoryRepo bonusClearHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusClearHistoryRepo>();
            }
        }

        private AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }

        private OperationLogRepo operationLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OperationLogRepo>();
            }
        }

        private BonusClearRuleRepo bonusClearRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusClearRuleRepo>();
            }
        }

        private ReturnBonusRuleRepo returnBonusRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusRuleRepo>();
            }
        }

        private ReturnBonusHistoryRepo returnBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
            }
        }


        private ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }

        public ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private ReturnCouponHistoryRepo returnCouponHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnCouponHistoryRepo>();
            }
        }
        private static Mc.ClientUser.ESRepository.BonusHistoryUserRepo_ES bonusHistoryUserRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.BonusHistoryUserRepo_ES>();
            }
        }
        private static Mc.ClientUser.ESRepository.ReturnBonusHistoryRepo_ES returnBonusHistoryRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.ReturnBonusHistoryRepo_ES>();
            }
        }
        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }

        private static ReturnConsumeRewardHistoryRepo returnConsumeRewardHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnConsumeRewardHistoryRepo>();
            }
        }
        private static BonusClearConfigRepo bonusClearConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusClearConfigRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        private static MpExportBusTaskRepo mpExportBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MpExportBusTaskRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private BonusRemarkConfigRepo bonusRemarkConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusRemarkConfigRepo>();
            }
        }


        public class BIOrder
        {
            public string Type { get; set; }
            public long PlanID { get; set; }
            public string PlanName { get; set; }
            public string BussinessID { get; set; }
            public double BonusNum { get; set; }
            public int BonusAction { get; set; }
            public string EventSerialNo { get; set; }
        }

        public class SelReturnReward
        {
            public int RewardID { get; set; }
            public string RewardName { get; set; }
            public int RewardType { get; set; }
            public string BussinessID { get; set; }
            public string VCode { get; set; }
            public string BonusRefID { get; set; }
            public double Bonus { get; set; }
        }

        #region 积分查询-会员积分

        /// <summary>
        /// 商家奖励积分
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.BonusHistoryUserList)]
        public ActionResult UserHistoryList(long? mallID, string userCardNo = "", string batchID = "")
        {
            if (!string.IsNullOrEmpty(userCardNo))
            {
                ViewBag.userCardNo = userCardNo;
            }
            if (!string.IsNullOrEmpty(batchID))
            {
                ViewBag.batchID = batchID;
            }

            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;
            return View();
        }

        /// <summary>
        /// 会员积分历史
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.BonusHistoryUserList)]
        public async Task<ActionResult> UserHistoryListView(long? mallId, string cardNo, string mobile, int? bonusType, string refID, DateTime? bonusStartTime, DateTime? bonusEndTime, int? bonusVerifyStatus, int? bonusAsyncStatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            //long count = 0;
            //List<BonusHistoryUser> bonusHistoryUserList = null;

            //var mallCard = await mallCardRepo.Get(mallId.Value, cardNo);
            //if (mallCard != null)
            //{
            //    cardNo = mallCard.CardID;
            //    count = await bonusHistoryUserRepo.GetCount(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Mc.Mall.Enum.Status.Normal, bonusType: bonusType, refID: refID, mobile: mobile, cardID: cardNo, pageIndex: pageIndex, pageSize: pageSize);
            //    bonusHistoryUserList = await bonusHistoryUserRepo.GetList(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Mc.Mall.Enum.Status.Normal, bonusType: bonusType, refID: refID, mobile: mobile, cardID: cardNo, pageIndex: pageIndex, pageSize: pageSize);
            //}
            //else

            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;

            DateTime? createStartTime = null;
            DateTime? createEndTime = null;
            if (cmsUser != null
                                && cmsUser.ID > 0
                                && cmsUser.DataPermission != null
                                && cmsUser.DataPermission.DataControlList?.Count > 0
                                && cmsUser.DataPermission.DataControlList.Contains(102)
                                && cmsUser.DataPermission.IsDataControl
                                && cmsUser.DataPermission.IsControlQuery
                                && cmsUser.DataPermission.DataControlByMonth.HasValue)
            {
                DateTime curTime = DateTime.Now;
                createStartTime = curTime.Date.AddMonths(-cmsUser.DataPermission.DataControlByMonth.Value);
                createEndTime = curTime;
            }
            #region 审核状态重构
            DataStatus? dataStatus = null;
            BonusVerifyStatus? bvStatus = null;
            if (bonusVerifyStatus.HasValue)
            {
                if (bonusVerifyStatus.Value == 100)
                {
                    dataStatus = DataStatus.Invalid;
                }
                else
                {
                    bvStatus = (BonusVerifyStatus)bonusVerifyStatus;
                }
            }
            #endregion
            Tuple<List<BonusHistoryUser>, long> data = null;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_BonusHistoryUser"]);
            //int openEs = AppSettingsConfig.EsData_BonusHistoryUser;
            if (openEs)
            {
                data = await bonusHistoryUserRepoEs.GetList(mallId, bonusStartTime, bonusEndTime, Status.Normal, bonusType, refID, mobile, cardNo, bvStatus, bonusAsyncStatus, createStartTime, createEndTime, dataStatus, pageIndex, pageSize);
            }
            else
            {
                data = await bonusHistoryUserRepo.GetTupleList(mallId, bonusStartTime, bonusEndTime, Status.Normal, bonusType, refID, mobile, cardNo, bvStatus, bonusAsyncStatus, createStartTime, createEndTime, dataStatus, pageIndex, pageSize);
            }
            var bonusHistoryUserList = data.Item1;
            var count = (int)data.Item2;

            //count = await bonusHistoryUserRepo.GetCount(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, refID: refID, mobile: mobile, cardNo: cardNo);
            //bonusHistoryUserList = await bonusHistoryUserRepo.GetList(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, refID: refID, mobile: mobile, cardNo: cardNo, pageIndex: pageIndex, pageSize: pageSize);

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");

            ViewBag.BonusHistoryUserList = bonusHistoryUserList;
            ViewBag.pager = pager;

            return View();
        }

        #region 会员积分历史导出

        ///// <summary>
        ///// 会员积分历史导出
        ///// </summary>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.BonusHistoryUserListExcel)]
        //public async Task UserHistoryExport(long? mallId, string mobile, DateTime? bonusStartTime, DateTime? bonusEndTime, int? bonusType, string cardNo)
        //{
        //    List<BonusHistoryUser> bonusHistoryUserList = null;

        //    bonusHistoryUserList = await bonusHistoryUserRepo.GetList(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, mobile: mobile, cardNo: cardNo, pageIndex: 1, pageSize: 50000);

        //    if (bonusHistoryUserList != null && bonusHistoryUserList.Count() > 0)
        //    {
        //        var title = "会员积分历史列表";

        //        //导出Excel文件
        //        string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
        //        Mc.ClientUser.Util.ExcelUtil.ExportDownload(DownExcelBLL.GetBonusHistoryUserDataTable(bonusHistoryUserList), fileName);
        //    }
        //    else
        //    {
        //        Response.Write("<script>alert('没有可以导出的数据')</script>");
        //        Response.End();
        //    }
        //}

        /// <summary>
        /// 会员积分历史导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.BonusHistoryUserListExcel)]
        public async Task<JsonResult> UserHistoryExport(long? mallId, string mobile, DateTime? bonusStartTime, DateTime? bonusEndTime, int? bonusType, string cardNo, int? bonusVerifyStatus,int? bonusAsyncStatus, int exportCount = 200000)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }

            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;

            DateTime? createStartTime = null;
            DateTime? createEndTime = null;
            if (cmsUser != null
                                && cmsUser.ID > 0
                                && cmsUser.DataPermission != null
                                && cmsUser.DataPermission.DataControlList?.Count > 0
                                && cmsUser.DataPermission.DataControlList.Contains(102)
                                && cmsUser.DataPermission.IsDataControl
                                && cmsUser.DataPermission.IsControlExport
                                && cmsUser.DataPermission.DataControlByMonth.HasValue)
            {
                DateTime curTime = DateTime.Now;
                createStartTime = curTime.Date.AddMonths(-cmsUser.DataPermission.DataControlByMonth.Value);
                createEndTime = curTime;
            }

            #region 审核状态重构
            DataStatus? dataStatus = null;
            BonusVerifyStatus? bvStatus = null;
            if (bonusVerifyStatus.HasValue)
            {
                if (bonusVerifyStatus.Value == 100)
                {
                    dataStatus = DataStatus.Invalid;
                }
                else
                {
                    bvStatus = (BonusVerifyStatus)bonusVerifyStatus;
                }
            }
            #endregion

            long count = 0;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_BonusHistoryUser"]);
            //int openEs = AppSettingsConfig.EsData_BonusHistoryUser;
            if (openEs)
            {
                var data = await bonusHistoryUserRepoEs.GetListExport(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, mobile: mobile, cardNo: cardNo, bonusVerifyStatus: bvStatus,bonusAsyncStatus:bonusAsyncStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus: dataStatus, pageSize: 1, id: null);
                count = data.Item2;
            }
            else
            {
                count = await bonusHistoryUserRepo.GetCount(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, mobile: mobile, cardNo: cardNo, bonusVerifyStatus: bvStatus,bonusAsyncStatus:bonusAsyncStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus: dataStatus);
            }

            if (count == 0)
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

            if (count > 5000000)
            {
                return JsonResult(new { success = false, mess = "当前导出数据量过大，请联系客户经理协助导出。" });
            }

            //long count = await bonusHistoryUserRepo.GetCount(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, mobile: mobile, cardNo: cardNo);
            SearchBonusHistoryUserViewModel searchModel = new SearchBonusHistoryUserViewModel
            {
                MallID = mallId,
                CardNo = cardNo,
                Mobile = mobile,
                BonusTimeStart = bonusStartTime,
                BonusTimeEnd = bonusEndTime,
                CreateTimeStart = createStartTime,
                CreateTimeEnd = createEndTime,
                Status = Status.Normal,
                BonusType = bonusType,
                BonusVerifyStatus = bvStatus,
                BonusAsyncStatus=bonusAsyncStatus,
                DataStatus = dataStatus
            };

            var searchModelJson = JsonConvert.SerializeObject(searchModel);

            var stateList = new List<ProcessState> { ProcessState.NotProcess, ProcessState.Processing };
            var mpExportBusTask = await mpExportBusTaskRepo.GetAsync(t => t.MpUserID == Identity.CMSUser.ID && t.MallID == mallId.Value && t.FilterExp.Equals(searchModelJson) && t.BusinessType == 3 && stateList.Contains(t.ProcessState));
            if (mpExportBusTask != null)
            {
                return JsonResult(new { success = false, mess = "请勿重复导出！" });
            }

            var mpExportBusTaskCount = await mpExportBusTaskRepo.CountAsync(t => t.MpUserID == Identity.CMSUser.ID && t.MallID == mallId.Value && t.BusinessType == 3 && stateList.Contains(t.ProcessState));
            if (mpExportBusTaskCount > 3)
            {
                return JsonResult(new { success = false, mess = "请勿频繁导出！" });
            }

            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = Identity.CMSUser.ID;
            exportexcel.MallID = mallId.Value;
            exportexcel.ExportExcelType = ExportExcelType.BonusHistoryUserList;
            exportexcel.FilterExp = searchModelJson;
            exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportexcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportexcel);

            //异步导出任务表
            var taskEntuty = new Entity.Task.MpExportBusTask()
            {
                MallID = mallId.Value,
                BusinessType = 3,
                FilterExp = searchModelJson,
                MpUserID = Identity.CMSUser.ID,
                ExportExcelID = exportexcel.ID,
                ExportCount = exportCount
            };

            await mpExportBusTaskRepo.InsertAsync(taskEntuty);

            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });

            #region 导出执行走异步处理
            //try
            //{
            //    int pagesize = 2000;
            //    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
            //    //var list = await bonusHistoryUserRepo.GetListrExcel(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, mobile: mobile, cardNo: cardNo,id:null);
            //    DataTable filedt = new DataTable();
            //    List<BonusHistoryUser> list;
            //    if (openEs)
            //    {
            //        var dataList = await bonusHistoryUserRepoEs.GetListExport(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, mobile: mobile, cardNo: cardNo, bonusVerifyStatus: bvStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus: dataStatus, pageSize: pagesize, id: null);
            //        list = dataList.Item1;
            //    }
            //    else
            //    {
            //        list = await bonusHistoryUserRepo.GetListrExcel(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, mobile: mobile, cardNo: cardNo, bonusVerifyStatus: bvStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus: dataStatus, pageSize: pagesize, id: null);
            //    }

            //    if (list != null && list.Count > 0)
            //    {
            //        //导出Excel文件
            //        var title = "会员积分历史列表";
            //        DateTime dt = DateTime.Now;
            //        string filePath = Server.MapPath("~/Temp/BonusHistoryUser/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
            //        if (list.Count < pagesize)
            //        {
            //            string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
            //            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetBonusHistoryUserDataTable(list, cmsUser), filePath, fileName);
            //        }
            //        else
            //        {
            //            var firstdt = DownExcelBLL.GetBonusHistoryUserDataTable(list, cmsUser);
            //            filedt.Merge(firstdt);
            //            var tempid = list[list.Count - 1].ID;
            //            int fileindex = 1;
            //            for (int i = 1; i <= pagecount; i++)
            //            {
            //                //var _list = await bonusHistoryUserRepo.GetListrExcel(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, mobile: mobile, cardNo: cardNo, id: tempid);
            //                List<BonusHistoryUser> _list;
            //                if (openEs)
            //                {
            //                    var _dataList = await bonusHistoryUserRepoEs.GetListExport(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, mobile: mobile, cardNo: cardNo, bonusVerifyStatus: bvStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus: dataStatus, pageSize: pagesize, id: tempid);
            //                    _list = _dataList.Item1;
            //                }
            //                else
            //                {
            //                    _list = await bonusHistoryUserRepo.GetListrExcel(mallId: mallId, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, status: Status.Normal, bonusType: bonusType, mobile: mobile, cardNo: cardNo, bonusVerifyStatus: bvStatus, createStartTime: createStartTime, createEndTime: createEndTime, dataStatus: dataStatus, id: tempid);
            //                }
            //                if (_list != null && _list.Count > 0)
            //                {
            //                    tempid = _list[_list.Count() - 1].ID;
            //                    var tempdt = DownExcelBLL.GetBonusHistoryUserDataTable(_list, cmsUser);
            //                    filedt.Merge(tempdt);

            //                    if (filedt.Rows.Count == exportCount)
            //                    {
            //                        string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
            //                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
            //                        fileindex++;
            //                        filedt.Clear();
            //                    }
            //                }
            //                else
            //                {
            //                    break;
            //                }
            //            }
            //            if (filedt.Rows.Count > 0)
            //            {
            //                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
            //                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
            //                filedt.Clear();
            //            }
            //        }
            //        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
            //        {
            //            string errStr = "";
            //            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath("~/Temp/BonusHistoryUser/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
            //            if (!issure)
            //            {
            //                var itemDesc = "压缩文件出错";
            //                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
            //                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //            }
            //            //删除临时导出目录
            //            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
            //            {
            //                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
            //            }

            //            var path = Server.MapPath("~/Temp/BonusHistoryUser/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
            //            //var dpath = "BonusHistoryUser/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
            //            //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
            //            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
            //            var uploadUrl = WebConfig.Site_Upload;
            //            //var ossUrl = WebConfig.Site_Oss;
            //            var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "BonusHistoryUser", path);
            //            if (System.IO.File.Exists(path))
            //            {
            //                System.IO.File.Delete(path);
            //            }
            //            if (string.IsNullOrEmpty(uploadResult.Item1))
            //            {
            //                //修改下载地址以及状态
            //                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
            //                .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
            //                .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
            //                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
            //            }
            //            else
            //            {
            //                //修改下载地址以及状态
            //                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
            //                .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
            //                .Set(x => x.Desc, "文件上传OSS失败"));
            //                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //            }
            //            //if (isFlag)
            //            //{
            //            //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
            //            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
            //            //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
            //            //}
            //            //else
            //            //{
            //            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
            //            //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //            //}
            //        }
            //        else
            //        {
            //            var itemDesc = "生成失败，异常原因：【服务器异常】";
            //            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
            //            return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //        }
            //    }
            //    else
            //    {
            //        return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //    }
            //}
            //catch (Exception ex)
            //{
            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
            //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
            //} 
            #endregion

        }

        #endregion


        #endregion

        #region 调整积分
        /// <summary>
        /// 会员积分
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.BonusHistoryUserEdit)]
        public ActionResult UserBonusAdd(long? mallID)
        {
            ViewBag.CreatorID = Identity.CMSUser.ID;
            ViewBag.Creator = Identity.CMSUser.Name;

            var bonusRemarkConfig = bonusRemarkConfigRepo.Get(x => x.MallID == mallID);
            if (bonusRemarkConfig != null)
            {
                //过滤掉不显示的
                if (bonusRemarkConfig.BonusRemarkList != null && bonusRemarkConfig.BonusRemarkList.Count > 1)
                {
                    bonusRemarkConfig.BonusRemarkList = bonusRemarkConfig.BonusRemarkList.Where(x => x.IsDisplay == 1).ToList();
                }

                if (bonusRemarkConfig.BonusKfRemarkList != null && bonusRemarkConfig.BonusKfRemarkList.Count > 1)
                {
                    bonusRemarkConfig.BonusKfRemarkList = bonusRemarkConfig.BonusKfRemarkList.Where(x => x.IsDisplay == 1).ToList();
                }
            }

            ViewBag.BonusRemarkConfig = bonusRemarkConfig;

            return View();
        }

        ///// <summary>
        ///// 会员积分(检查)
        ///// </summary>
        ///// <returns></returns>
        //public async Task<ActionResult> CheckUserBonusAdd(string cardNoMobile, long mallId)
        //{
        //    bool flag = false;
        //    string msg = string.Empty;
        //    MallCard card = null;

        //    try
        //    {
        //        if (!string.IsNullOrEmpty(cardNoMobile))
        //        {
        //            card = await mallCardRepo.GetByCardNoMobile(mallId, cardNoMobile);
        //            //var model = JsonConvert.DeserializeObject<BonusHistoryUser>(postData, settings);
        //            if (card == null)
        //            {
        //                return Json(new { success = false, err = "该会员卡号/手机号不存在" });
        //            }

        //            //调用代理
        //            //IUser userAgent = ThirdPartContext.GetUserHelper(mallId);
        //            //card = await userAgent.GetMallCard(card.ID);
        //            //if (card == null)
        //            //{
        //            //    return Json(new { success = false, err = "该会员卡不存在(调用代理)" });
        //            //}

        //            ////判断是否使用猫酷会员系统
        //            //var mall = mallRepo.Get(model.MallID);
        //            //if (mall == null || !mall.IsUseMallcooMembershipSystem)
        //            //{
        //            //    return Json(new { success = false, err = "所在商场没有使用猫酷会员系统，无法积分" });
        //            //}

        //            var userInfo = await userInfoRepo.GetAsync(t => t.UID == card.UID, readPreference: ReadPreference.PrimaryPreferred);
        //            return Json(new
        //            {
        //                success = true,
        //                cardID = card.ID,
        //                bonus = card.Bonus,
        //                userID = card.UID,
        //                card.CardTitle,
        //                card.Mobile,
        //                mallCardID = card.ID,
        //                card.CardNo,
        //                CreateTime = card.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
        //                ApplyTime = card.ApplyTime.ToString("yyyy-MM-dd HH:mm:ss"),
        //                card.MallID,
        //                UserName = userInfo != null ? userInfo.UserName : ""
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = flag, err = ex.Message });
        //    }

        //    return Json(new { success = flag });
        //}

        /// <summary>
        /// 会员积分(检查)
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> CheckUserBonusAdd(string cardNoMobile, long mallId)
        {
            bool flag = false;

            try
            {
                if (!string.IsNullOrEmpty(cardNoMobile))
                {
                    var mall = await mallRepo.GetAsync(t => t.ID == mallId && t.Status == Status.Normal);
                    if (mall == null)
                    {
                        return Json(new { success = false, err = "商场不存在或已冻结" });
                    }

                    //是否是手机号查询
                    var isMobile = true;
                    var mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallId && t.Mobile == cardNoMobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (mallCard == null)
                    {
                        mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallId && t.CardNo == cardNoMobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    }

                    //再次查询集团会员？
                    if (mallCard == null)
                    {
                        //查询会员池会员属性
                        var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == BusinessType.MemberPool || t.BusinessType == BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                        if (userBusinessPool != null && userBusinessPool.IDList?.Count > 0)
                        {
                            List<long> listMallID = userBusinessPool.IDList;

                            mallCard = await mallCardRepo.GetAsync(t => listMallID.Contains(t.MallID) && t.Mobile == cardNoMobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                            if (mallCard == null)
                            {
                                isMobile = false;
                                mallCard = await mallCardRepo.GetAsync(t => listMallID.Contains(t.MallID) && t.CardNo == cardNoMobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                            }
                        }
                    }

                    if (mallCard == null)
                    {
                        return Json(new { success = false, err = "该会员卡号/手机号不存在" });
                    }

                    //查询到的非本商场会员时，走激活会员操作
                    if (mallCard.MallID != mallId)
                    {
                        var mcRequest = new MallCardGetRequest()
                        {
                            MallID = mallId,
                            IsDynamicCode = false
                        };
                        if (isMobile)
                        {
                            mcRequest.Mobile = cardNoMobile;
                        }
                        else
                        {
                            mcRequest.CardNO = cardNoMobile;
                        }

                        var mcRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mcRequest);
                        if (mcRes.Code != CodeEnum.Success.GetValue() || mcRes.Data == null)
                        {
                            return Json(new { success = false, err = "该会员卡号/手机号不存在" });
                        }

                        mallCard.ID = mcRes.Data.ID;
                        mallCard.Bonus = mcRes.Data.Bonus;
                        mallCard.UID = mcRes.Data.UID;
                        mallCard.CardTitle = mcRes.Data.CardTitle;
                        mallCard.Mobile = mcRes.Data.Mobile;
                        mallCard.CardNo = mcRes.Data.CardNo;
                        mallCard.CreateTime = mcRes.Data.CreateTime;
                        mallCard.ApplyTime = mcRes.Data.ApplyTime;
                        mallCard.MallID = mcRes.Data.MallID;
                    }

                    var userInfo = await userInfoRepo.GetAsync(t => t.UID == mallCard.UID, readPreference: ReadPreference.PrimaryPreferred);
                    return Json(new
                    {
                        success = true,
                        cardID = mallCard.ID,
                        bonus = Math.Round(mallCard.Bonus, 3, MidpointRounding.AwayFromZero),
                        userID = mallCard.UID,
                        mallCard.CardTitle,
                        mallCard.Mobile,
                        mallCardID = mallCard.ID,
                        mallCard.CardNo,
                        CreateTime = mallCard.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        ApplyTime = mallCard.ApplyTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        mallCard.MallID,
                        UserName = userInfo != null ? userInfo.UserName : ""
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }

        /// <summary>
        /// 会员积分
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> DoUserBonusAdd(string postData)
        {
            var flag = false;
            string msg = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<BonusHistoryUser>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }

                    if (model.Bonus == 0)
                    {
                        return Json(new { success = false, err = "增减积分为0，无法进行操作" });
                    }
                    else if (model.MallID == 0)
                    {
                        return Json(new { success = false, err = "商场编号为0，无法进行操作" });
                    }

                    if (model.BonusTime > DateTime.MinValue && model.BonusTime > DateTime.Now)
                    {
                        return Json(new { success = false, err = "积分时间不能大于当前时间" });
                    }

                    var incid = await autoIncrementedRepo.GetIncValue(model.MallID, "BonusHistoryUser_Manual", "RefID");

                    model.CreateTime = DateTime.Now;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.Creator = Identity.CMSUser.Name;

                    Mc.ClientUser.Service.ContractModel.BonusPostRequest request = new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        Bonus = model.Bonus,
                        BonusAction = BonusAction.Manual,//默认手工调整
                        Reason = model.Desc,
                        KfDesc = model.KfDesc,
                        UserID = model.UserID,
                        MallID = model.MallID,
                        RefID = incid.ToString(),
                        BonusTime = model.BonusTime,
                        Creator = Identity.CMSUser.Name,
                        CreatorID = Identity.CMSUser.ID,
                        BusinessSourceID = 204
                    };

                    var response = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(request);
                    if (response.Code == 1)
                    {
                        object oldomcc = Newtonsoft.Json.JsonConvert.SerializeObject(model);
                        await operationLogRepo.AddLog(model.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name, "BonusHistoryUser", 1, "", oldomcc);
                        //成功
                        flag = true;
                    }
                    else
                    {
                        return Json(new { success = false, err = "积分操作失败，" + response.Message });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
        #endregion

        #region 积分清除
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ActionResult BonusClearHistoryList(long? mallID)
        {
            return View();
        }

        /// <summary>
        /// 积分清除历史
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> BonusClearHistoryListView(long? mallId, string batchID, DateTime? bonusStartTime, DateTime? bonusEndTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            List<BonusClearHistory> bonusClearHistoryList = null;
            count = await bonusClearHistoryRepo.GetCount(mallId: mallId, batchID: batchID, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime);
            bonusClearHistoryList = await bonusClearHistoryRepo.GetList(mallId: mallId, batchID: batchID, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, pageIndex: pageIndex, pageSize: pageSize);

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.bonusClearHistoryList = bonusClearHistoryList;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 积分清除历史导出
        /// </summary>
        /// <returns></returns>
        public async Task BonusClearHistoryExport(long? mallId, string batchID, DateTime? bonusStartTime, DateTime? bonusEndTime)
        {
            long count = 0;
            List<BonusClearHistory> bonusClearHistoryList = null;
            count = await bonusClearHistoryRepo.GetCount(mallId: mallId, batchID: batchID, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime);
            bonusClearHistoryList = await bonusClearHistoryRepo.GetList(mallId: mallId, batchID: batchID, bonusStartTime: bonusStartTime, bonusEndTime: bonusEndTime, pageIndex: 1, pageSize: 50000);

            if (bonusClearHistoryList != null && bonusClearHistoryList.Count() > 0)
            {
                var title = "积分清除历史列表";

                //导出Excel文件
                string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                Mc.ClientUser.Util.ExcelUtil.ExportDownload(DownExcelBLL.GetBonusClearHistoryDataTable(bonusClearHistoryList), fileName);
            }
            else
            {
                // TODO: TEST
                System.Web.HttpContext.Current.Response.Write("<script>alert('没有可以导出的数据')</script>");
                System.Web.HttpContext.Current.Response.End();
            }
        }


        #endregion

        #region 积分清零
        [ThirdCrm]
        [CheckPermission(PermissionList.BonusClearRule)]
        public async Task<ActionResult> BonusClearRule(long? mallID)
        {
            if (mallID.HasValue)
            {
                var bonusClearRuleList = await bonusClearRuleRepo.GetListAsync(x => x.MallID == mallID.Value && x.Status == Status.Normal);
                ViewBag.bonusClearRuleList = bonusClearRuleList;
                ViewBag.mallID = mallID.Value;
            }
            return View();
        }
        #region 退货退积分

        /// <summary>
        /// 退货退积分规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [ThirdCrm]
        [CheckPermission(PermissionList.ReturnBonusRule)]
        public async Task<ActionResult> ReturnBonusRule(long? mallID)
        {
            if (mallID.HasValue)
            {
                var returnBonusRule = await returnBonusRuleRepo.GetAsync(x => x.MallID == mallID.Value);
                ViewBag.returnBonusRule = returnBonusRule;
                ViewBag.MallID = mallID.Value;
            }
            return View();
        }
        [HttpPost]
        [ThirdCrm]
        [CheckPermission(PermissionList.BonusClearRuleEdit)]
        public async Task<JsonResult> DoEditBonusClearRuleVerify(string formdata)
        {
            string err = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty(formdata))
                {
                    var list = JsonConvert.DeserializeObject<List<BonusClearRule>>(formdata, settings);

                    if (list != null && list.Count > 0)
                    {
                        var mallId=list.Select(x => x.MallID).FirstOrDefault();
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mallId, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }

                        var count = list.Select(x => x.ClearTime).Distinct().Count();
                        if (count < list.Count)
                        {
                            return Json(new { code = 500, err = "清零日期不能相同！" });
                        }
                        foreach (var item in list)
                        {
                            var clearEndTime = item.ClearEndTime.Date.AddYears(-(int)item.ClearYear).AddDays(+7);

                            if (item.ClearTime <= clearEndTime)
                            {
                                return Json(new { code = 500, err = "不得清除清零日期7天以内的积分！" });
                            }

                            var clearEndTime2 = item.ClearEndTime.Date.AddYears(-(int)item.ClearYear).AddDays(+31);

                            if (item.ClearTime <= clearEndTime2)
                            {
                                return Json(new { code = 201, err = "您设置的清零时间间隔小于31天，请确认已了解可能导致的问题？" });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
                if (ex.HResult == -2146233088)
                {
                    err = "\"" + err.Substring(38, 5) + "\" 日期格式有误，请重新输入！";
                }
                return Json(new { code = 500, err = err });
            }
            return Json(new { code = 200, err = err });
        }

        [HttpPost]
        [ThirdCrm]
        [CheckPermission(PermissionList.BonusClearRuleEdit)]
        public async Task<JsonResult> DoEditBonusClearRule(string formdata)
        {
            bool success = false;
            string err = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(formdata))
                {
                    var list = JsonConvert.DeserializeObject<List<BonusClearRule>>(formdata, settings);

                    if (list != null && list.Count > 0)
                    {
                        var mallId = list.Select(x => x.MallID).FirstOrDefault();
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mallId, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }

                        var count = list.Select(x => x.ClearTime).Distinct().Count();
                        if (count < list.Count)
                        {
                            return Json(new { success = success, err = "清零日期不能相同！" });
                        }
                        foreach (var item in list)
                        {
                            //var clearEndTime = item.ClearEndTime.Date.AddYears(-(int)item.ClearYear).AddDays(+31);
                            var clearEndTime = item.ClearEndTime.Date.AddYears(-(int)item.ClearYear).AddDays(+7);
                            if (item.ClearTime <= clearEndTime)
                            {
                                return Json(new { success = success, err = "不得清除清零日期7天以内的积分！" });
                            }
                        }

                        foreach (var item in list)
                        {
                            if (item.ID < 1)
                            {
                                item.Creator = Identity.CMSUser.Name;
                                item.CreatorID = Identity.CMSUser.ID;
                                item.CreateTime = DateTime.Now;
                                item.Updator = Identity.CMSUser.Name;
                                item.UpdatorID = Identity.CMSUser.ID;
                                item.UpdateTime = DateTime.Now;

                                await bonusClearRuleRepo.InsertAsync(item);
                            }
                            else
                            {
                                var entity = await bonusClearRuleRepo.GetAsync(x => x.ID == item.ID && x.MallID == item.MallID);

                                var oldentity = entity.ToBsonDocument();
                                if (entity != null)
                                {
                                    entity.ClearTime = item.ClearTime;
                                    entity.ClearYear = item.ClearYear;
                                    entity.ClearEndTime = item.ClearEndTime;
                                    entity.Updator = Identity.CMSUser.Name;
                                    entity.UpdatorID = Identity.CMSUser.ID;
                                    entity.UpdateTime = DateTime.Now;

                                    await bonusClearRuleRepo.UpdateAsync(x => x.ID == item.ID, entity, oldentity);
                                }
                                else
                                {
                                    return Json(new { success = success, err = "参数错误，不存在该数据" });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
                if (ex.HResult == -2146233088)
                {
                    //var checkErr = err.Substring(38, 1);
                    //if (checkErr == "0")
                    //{
                    //    err = err.Substring(39, 1) + "月没有" + err.Substring(41, 2) + "日！";
                    //}
                    //else {
                    //    err = err.Substring(38, 2) + "月没有" + err.Substring(41, 2) + "日！";
                    //}
                    err = "\"" + err.Substring(38, 5) + "\" 日期格式有误，请重新输入！";
                }
                return Json(new { success = success, err = err });
            }

            success = true;
            return Json(new { success = success, err = err });
        }

        [HttpPost]
        [ThirdCrm]
        [CheckPermission(PermissionList.BonusClearRuleEdit)]
        public async Task<JsonResult> UpdateStatusBonusClearRule(long id, int status)
        {
            bool success = false;
            string err = "错误，操作失败！";

            if ((status > -2 && status < 2))
            {
                var entity = await bonusClearRuleRepo.GetAsync(x => x.ID == id);
               
                var oldentity = entity.ToBsonDocument();
                if (entity != null)
                {
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(entity.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }

                    entity.Status = (Status)status;
                    entity.Updator = Identity.CMSUser.Name;
                    entity.UpdatorID = Identity.CMSUser.ID;
                    entity.UpdateTime = DateTime.Now;

                    await bonusClearRuleRepo.UpdateAsync(x => x.ID == entity.ID, entity, oldentity);
                    success = true;
                }
            }

            return Json(new { success = success, err = err });
        }
        #endregion

        /// <summary>
        /// 退货退积分规则编辑
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [ThirdCrm]
        [CheckPermission(PermissionList.ReturnBonusRule)]
        public async Task<ActionResult> DoEditReturnBonusRule(string postData)
        {
            var flag = false;
            string msg = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<ReturnBonusRule>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }

                    if (model.ID > 0)
                    {
                        var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.ID == model.ID && t.MallID == model.MallID);

                        if (returnBonusRule != null)
                        {
                            var oldomcc = returnBonusRule.ToBsonDocument();

                            returnBonusRule.MallID = model.MallID;
                            returnBonusRule.CanByReturnDay = model.CanByReturnDay;
                            returnBonusRule.LowerLimitBonus = model.LowerLimitBonus;
                            returnBonusRule.IsOpenReturnCoupon = model.IsOpenReturnCoupon;
                            returnBonusRule.UpdatorID = Identity.CMSUser.ID;
                            returnBonusRule.Updator = Identity.CMSUser.Name;
                            returnBonusRule.UpdateTime = DateTime.Now;

                            await returnBonusRuleRepo.UpdateAsync(x => x.ID == returnBonusRule.ID, returnBonusRule, oldomcc);
                            flag = true;
                        }
                        else{
                            return Json(new { success = false, err = "参数异常，无法获取数据" });
                        }
                    }
                    else
                    {
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;

                        await returnBonusRuleRepo.InsertAsync(model);
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 退积分历史记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        //[ThirdCrm]
        [CheckPermission(PermissionList.ReturnBonusHistoryList)]
        public ActionResult ReturnBonusHistoryList(long? mallID)
        {
            if (!mallID.HasValue || mallID.Value == 0)
            {
                mallID = Identity.MallID;
            }
            #region old 判断第三方是否有权限
            //判断第三方是否有权限
            //var userContext = await ThirdPartContext.GetUserHelper(mallID.Value);
            //bool isThirdCRM = userContext.IsThirdCRM();
            //if (isThirdCRM)
            //{
            //    var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.MallID == mallID.Value && t.Status == Status.Normal);
            //    if (returnBonusRule == null || !returnBonusRule.IsOpenThirdCRMReturn)
            //    {
            //        string PermissionMsg = "登录超时或没有此权限！";
            //        Util.CommonBLL.GotoError(1, PermissionMsg, mallID.Value.ToString());
            //    }
            //}
            #endregion
            return View();
        }

        /// <summary>
        /// 退积分历史记录View
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <param name="returnBonusStartTime"></param>
        /// <param name="returnBonusEndTime"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="tradeSerialNo"></param>
        /// <param name="shopName"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        //[ThirdCrm]
        [CheckPermission(PermissionList.ReturnBonusHistoryList)]
        public async Task<ActionResult> ReturnBonusHistoryListView(long? mallId, DateTime? tradeStartTime, DateTime? tradeEndTime, DateTime? returnBonusStartTime, DateTime? returnBonusEndTime, string mobile, string cardNo, string tradeSerialNo, string shopName,bool? bonusNeedDifference,SyncState? bonusSyncState,Status? status, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }

            #region old 判断第三方是否有权限
            //判断第三方是否有权限
            //var userContext = await ThirdPartContext.GetUserHelper(mallId.Value);
            //bool isThirdCRM = userContext.IsThirdCRM();
            //if (isThirdCRM)
            //{
            //    var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.MallID == mallId.Value && t.Status == Status.Normal);
            //    if (returnBonusRule == null || !returnBonusRule.IsOpenThirdCRMReturn)
            //    {
            //        string PermissionMsg = "登录超时或没有此权限！";
            //        Util.CommonBLL.GotoError(1, PermissionMsg, mallId.Value.ToString());
            //    }
            //}
            #endregion

            Tuple<List<ReturnBonusHistory>, long> data = null;
            bool openEs = System.Configuration.ConfigurationManager.AppSettings["EsData_ReturnBonusHistory"] == null ? false : bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_ReturnBonusHistory"]);
            if (openEs)
            {
                data = await returnBonusHistoryRepoEs.GetList(mallId: mallId, tradeStartTime: tradeStartTime, tradeEndTime: tradeEndTime, returnBonusStartTime: returnBonusStartTime, returnBonusEndTime: returnBonusEndTime, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, bonusNeedDifference: bonusNeedDifference, bonusSyncState: bonusSyncState, status: status, pageIndex: pageIndex, pageSize: pageSize);
            }
            else
            {
                data = await returnBonusHistoryRepo.GetTupleList(mallId: mallId, tradeStartTime: tradeStartTime, tradeEndTime: tradeEndTime, returnBonusStartTime: returnBonusStartTime, returnBonusEndTime: returnBonusEndTime, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, bonusNeedDifference: bonusNeedDifference, bonusSyncState: bonusSyncState, status: status, pageIndex: pageIndex, pageSize: pageSize);
            }
            var returnBonusHistoryList = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.returnBonusHistoryList = returnBonusHistoryList;
            ViewBag.pager = pager;

            //获取CMSUser信息
            //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;

            return View();
        }

        /// <summary>
        /// 退积分历史详情
        /// </summary>
        /// <param name="rid"></param>
        /// <returns></returns>
        //[ThirdCrm]
        [CheckPermission(PermissionList.ReturnBonusHistoryList)]
        public async Task<ActionResult> ReturnBonusHistoryDetail(long? rid,long mallID)
        {
            //判断第三方是否有权限
            //var userContext = await ThirdPartContext.GetUserHelper(mallID);

            bool IsThirdCRM = false;
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);

            if (mallCardSetting != null)
            {
                if (mallCardSetting.CRMType == 2)
                {
                    IsThirdCRM = true;
                }
            }

            bool isThirdCRM = IsThirdCRM;
            if (isThirdCRM)
            {
                var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                if (returnBonusRule == null || !returnBonusRule.IsOpenThirdCRMReturn)
                {
                    string PermissionMsg = "登录超时或没有此权限！";
                    return Util.CommonBLL.GotoError(1, PermissionMsg, mallID.ToString());
                }
            }
            if (rid.HasValue)
            {
                var returnBonusHistory = await returnBonusHistoryRepo.GetAsync(x => x.ID == rid.Value && x.MallID== mallID);
                if (returnBonusHistory != null)
                {
                    var returnConsumeRewardList = await returnConsumeRewardHistoryRepo.GetListAsync(t => t.CurrentReturnID == returnBonusHistory.CurrentReturnID && t.MallID == returnBonusHistory.MallID && t.ConsBonusHistoryID == returnBonusHistory.ConsBonusHistoryID);
                    ViewBag.returnConsumeRewardList = returnConsumeRewardList;
                }
                ViewBag.returnBonusHistory = returnBonusHistory;
            }

            return View();
        }

        /// <summary>
        /// 退货退积分记录补差价(AliPay 专用)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cid"></param>
        /// <param name="returnAmountDifference"></param>
        /// <returns></returns>
        [ThirdCrm]
        [CheckPermission(PermissionList.ReturnBonusHistoryList)]
        public async Task<JsonResult> ReturnBonusDifference(long? mallID, long cid, double returnAmountDifference)
        {
            if (!mallID.HasValue)
            {
                mallID = Identity.MallID;
            }

            var update = ReturnBonusHistoryRepo.Update.Set(t => t.IsAmountDifference, true)
                .Set(t => t.BonusAmountDifference, returnAmountDifference)
                .Set(t => t.IsBonusNeedDifference, false)
                .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                .Set(t => t.Updator, Identity.CMSUser.Name)
                .Set(t => t.UpdateTime, DateTime.Now);

            await returnBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == cid && t.IsBonusNeedDifference == true && t.IsAmountDifference == false, update);

            return JsonResult(new { success = true });
        }

        /// <summary>
        /// 导出退积分历史列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <param name="returnBonusStartTime"></param>
        /// <param name="returnBonusEndTime"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="tradeSerialNo"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        //[ThirdCrm]
        //[CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.ReturnBonusHistoryListExcel)]
        public async Task<JsonResult> ExportReturnBonusHistoryByCondition(long? mallId, DateTime? tradeStartTime, DateTime? tradeEndTime, DateTime? returnBonusStartTime, DateTime? returnBonusEndTime, string mobile, string cardNo, string tradeSerialNo, string shopName, bool? bonusNeedDifference, SyncState? bonusSyncState, Status? status, int exportCount = 200000)
        {
            if (!mallId.HasValue)
            {
                mallId = Identity.MallID;
            }

            long count = 0;
            bool openEs = System.Configuration.ConfigurationManager.AppSettings["EsData_ReturnBonusHistory"] == null ? false : bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_ReturnBonusHistory"]);
            if (openEs)
            {
                var esData = await returnBonusHistoryRepoEs.GetListExport(mallId: mallId, tradeStartTime: tradeStartTime, tradeEndTime: tradeEndTime, returnBonusStartTime: returnBonusStartTime, returnBonusEndTime: returnBonusEndTime, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, bonusNeedDifference: bonusNeedDifference, bonusSyncState: bonusSyncState, status: status, pageSize: 1, id: null);
                count = esData.Item2;
            }
            else
            {
                count = await returnBonusHistoryRepo.GetCount(mallId: mallId, tradeStartTime: tradeStartTime, tradeEndTime: tradeEndTime, returnBonusStartTime: returnBonusStartTime, returnBonusEndTime: returnBonusEndTime, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName,bonusNeedDifference:bonusNeedDifference,bonusSyncState:bonusSyncState,status:status);
            }
            if (count > 0)
            {
                SearchReturnBonusHistoryViewModel vm = new SearchReturnBonusHistoryViewModel()
                {
                    MallID = mallId.Value,
                    TradeStartTime = tradeStartTime.HasValue ? tradeStartTime.Value.ToString() : "",
                    TradeEndTime = tradeEndTime.HasValue ? tradeEndTime.Value.ToString() : "",
                    ReturnBonusStartTime = returnBonusStartTime.HasValue ? returnBonusStartTime.Value.ToString() : "",
                    ReturnBonusEndTime = returnBonusEndTime.HasValue ? returnBonusEndTime.Value.ToString() : "",
                    Mobile = mobile,
                    CardNo = cardNo,
                    TradeSerialNo = tradeSerialNo,
                    ShopName = shopName
                };

                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = mallId.Value;
                exportexcel.ExportExcelType = ExportExcelType.ReturnBonusHistoryList;
                exportexcel.FilterExp = vm.ToJson();
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                try
                {
                    int pagesize = 2000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                    List<ReturnBonusHistory> list;
                    if (openEs)
                    {
                        var esListData = await returnBonusHistoryRepoEs.GetListExport(mallId: mallId.Value, tradeStartTime: tradeStartTime, tradeEndTime: tradeEndTime, returnBonusStartTime: returnBonusStartTime, returnBonusEndTime: returnBonusEndTime, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, bonusNeedDifference: bonusNeedDifference, bonusSyncState: bonusSyncState, status: status, pageSize: pagesize, id: null);
                        list = esListData.Item1;
                    }
                    else
                    {
                        list = await returnBonusHistoryRepo.GetListExport(mallId.Value, tradeStartTime, tradeEndTime, returnBonusStartTime, returnBonusEndTime, mobile, cardNo, tradeSerialNo, shopName,bonusNeedDifference,bonusSyncState,status, pagesize, null);
                    }
                    DataTable filedt = new DataTable();
                    if (list != null && list.Count > 0)
                    {
                        //获取CMSUser信息
                        //var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(Identity.CMSUser.ID);
                        var cmsUser = Identity.CMSUser;

                        //导出Excel文件
                        var title = "退积分历史列表";
                        DateTime dt = DateTime.Now;
                        string filePath = Request.GetServerMapPath("~/Temp/ReturnBonusHistory/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
                        if (list.Count < pagesize)
                        {
                            string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetReturnBonusHistoryDataTable(list, cmsUser), filePath, fileName);
                        }
                        else
                        {
                            var firstdt = DownExcelBLL.GetReturnBonusHistoryDataTable(list, cmsUser);
                            filedt.Merge(firstdt);
                            var tempid = list[list.Count - 1].ID;
                            int fileindex = 1;
                            for (int i = 1; i < pagecount; i++)
                            {
                                List<ReturnBonusHistory> _list;
                                if (openEs)
                                {
                                    var _esListData = await returnBonusHistoryRepoEs.GetListExport(mallId: mallId.Value, tradeStartTime: tradeStartTime, tradeEndTime: tradeEndTime, returnBonusStartTime: returnBonusStartTime, returnBonusEndTime: returnBonusEndTime, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, bonusNeedDifference: bonusNeedDifference, bonusSyncState: bonusSyncState, status: status, pageSize: pagesize, id: tempid);
                                    _list = _esListData.Item1;
                                }
                                else
                                {
                                    _list = await returnBonusHistoryRepo.GetListExport(mallId.Value, tradeStartTime, tradeEndTime, returnBonusStartTime, returnBonusEndTime, mobile, cardNo, tradeSerialNo, shopName, bonusNeedDifference, bonusSyncState, status, pagesize, tempid);
                                }
                                if (_list != null && _list.Count() > 0)
                                {
                                    tempid = _list[_list.Count() - 1].ID;
                                    var tempdt = DownExcelBLL.GetReturnBonusHistoryDataTable(_list, cmsUser);
                                    filedt.Merge(tempdt);

                                    if (filedt.Rows.Count == exportCount)
                                    {
                                        string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                        fileindex++;
                                        filedt.Clear();
                                    }
                                }
                                else
                                {
                                    break;
                                }
                            }
                            if (filedt.Rows.Count > 0)
                            {
                                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                filedt.Clear();
                            }
                        }
                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                        {
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/ReturnBonusHistory/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                            if (!issure)
                            {
                                var itemDesc = "压缩文件出错";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //删除临时导出目录
                            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                            {
                                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                            }

                            var path = Request.GetServerMapPath("~/Temp/ReturnBonusHistory/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                            //var dpath = "ReturnBonusHistory/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            var uploadUrl = WebConfig.Site_Upload;
                            //var ossUrl = WebConfig.Site_Oss;
                            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "ReturnBonusHistory", path);
                            if (System.IO.File.Exists(path))
                            {
                                System.IO.File.Delete(path);
                            }
                            if (string.IsNullOrEmpty(uploadResult.Item1))
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                                .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            }
                            else
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                                .Set(x => x.Desc, "文件上传OSS失败"));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //if (isFlag)
                            //{
                            //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
                            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
                            //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            //}
                            //else
                            //{
                            //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                            //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            //}
                        }
                        else
                        {
                            var itemDesc = "生成失败，异常原因：【服务器异常】";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                    }
                    else
                    {
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                catch (Exception ex)
                {
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            else
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }
        }

        /// <summary>
        /// 退货退积分操作页面
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        //[ThirdCrm]
        [CheckPermission(PermissionList.ReturnCommodityBonus)]
        public async Task<ActionResult> ReturnCommodityBonus(long? id, long? mallID, long? currentReturnID, string tradeID)
        {
            if (id.HasValue || !string.IsNullOrWhiteSpace(tradeID))
            {
                if (!mallID.HasValue)
                    mallID = Identity.MallID;

                ConsBonusHistory consBonusHistory = null;
                if (id.HasValue && id.Value > 0)
                {
                    //消费积分历史记录
                    consBonusHistory = await consBonusHistoryRepo.GetAsync(t => t.ID == id.Value && t.MallID == mallID && t.DataStatus != DataStatus.Invalid);
                }
                else if (!string.IsNullOrWhiteSpace(tradeID))
                {
                    //消费积分历史记录
                    consBonusHistory = await consBonusHistoryRepo.GetAsync(t => t.MallID == mallID.Value && t.TradeID == tradeID && t.DataStatus != DataStatus.Invalid);
                }

                if (consBonusHistory == null)
                {
                    return View();
                }

                //积分审核状态为关闭||待审核
                if (consBonusHistory.AuditStatus.HasValue
                && (consBonusHistory.AuditStatus.Value == BonusVerifyStatus.Closed || consBonusHistory.AuditStatus == BonusVerifyStatus.WaitVerify))
                {
                    return View();
                }
                //退货退积分历史记录
                var list = await returnBonusHistoryRepo.GetListAsync(t => t.ConsBonusHistoryID == consBonusHistory.ID && t.Status == Status.Normal, sortExp: x => x.CreateTime, sortType: SortType.Descending);
                //退货退积分历史记录(处理中)
                var returnBonusHistory = list.FirstOrDefault(t => t.SyncState == SyncState.Processing);
                //退货退积分历史记录(成功||失败)
                var returnBonusHistoryList = list.Where(t => t.SyncState == SyncState.Success || t.SyncState == SyncState.Fail).ToList();
                //退货退券历史记录(成功)
                //var returnCouponHistoryList = await returnCouponHistoryRepo.GetListAsync(t => t.ConsBonusHistoryID == id.Value && t.Status == Status.Normal, sortExp: x => x.CreateTime, sortType: SortType.Descending);
                List<ReturnBonusViewModel> rbList = new List<ReturnBonusViewModel>();
                if (returnBonusHistoryList != null && returnBonusHistoryList.Count > 0)
                {
                    foreach (var item in returnBonusHistoryList)
                    {
                        ReturnBonusViewModel entity = new ReturnBonusViewModel()
                        {
                            CreateTime = item.CreateTime,
                            ReturnAmount = item.ReturnAmount,
                            Creator = item.Creator,
                            ComsumeBonus = item.ComsumeBonus,
                            RealBonus = item.RealBonus,
                            BonusAmountDifference = item.BonusAmountDifference,
                            SyncState = item.SyncState,
                            ErrMsg = item.BonusErrMsg,
                            IsRewardDifference = item.IsRewardDifference,
                            RewardDifference = item.RewardDifference,
                            Remarks = item.Remarks
                        };

                        var rcrModelList = await returnConsumeRewardHistoryRepo.GetListAsync(t => t.ConsBonusHistoryID == consBonusHistory.ID && t.CurrentReturnID == item.CurrentReturnID, readPreference: ReadPreference.PrimaryPreferred);
                        if (rcrModelList?.Count > 0)
                        {
                            entity.RewardList = Mc.ClientUser.Util.ModelConverter.ConvertObject<List<ReturnConsumeRewardHistory>, List<ReturnConsumeRewardViewModel>>(rcrModelList);// rcrModelList;
                        }
                        //var coupon = returnCouponHistoryList.FirstOrDefault(t => t.CurrentReturnID == item.CurrentReturnID);
                        //if (coupon != null)
                        //{
                        //    entity.CouponDifference = coupon.CouponDifference;
                        //}
                        rbList.Add(entity);
                    }
                }

                var tab = 0;
                var isBonusDifference = false;
                var isComplete = 0;
                if (consBonusHistory != null)
                {
                    var mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID.Value && t.UID == consBonusHistory.UserID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);

                    //获取用户实时可用积分
                    if (mallCard != null)
                        consBonusHistory.Bonus = mallCard.Bonus;

                    var amount = consBonusHistory.Amount - consBonusHistory.ReturnAmount;
                    //退货退积分处理中
                    if (amount > 0 && returnBonusHistory != null)
                    {
                        //if (returnBonusHistory.BonusErrCode == ConsumeCodeEnum.HasNoEndReturnOrder.GetValue())
                        //{
                        //    tab = 1;
                        //}
                        tab = 1;
                        //积分补差价步骤
                        if (returnBonusHistory.BonusErrCode == ConsumeCodeEnum.BonusNeedDifference.GetValue())
                        {
                            //tab = 1;
                            isBonusDifference = true;
                        }

                    }
                    //处理成功步骤
                    else if (amount <= 0 && returnBonusHistory == null)
                    {
                        tab = 2;
                        isComplete = 1;
                    }

                    if (currentReturnID.HasValue && currentReturnID.Value > 0)
                    {
                        tab = 2;
                        isComplete = 0;
                        var successRBHistory = returnBonusHistoryList.FirstOrDefault(t => t.CurrentReturnID == currentReturnID.Value && t.Status == Status.Normal);
                        ViewBag.successRBHistory = successRBHistory;
                        //var successRCHistory = await returnCouponHistoryRepo.GetAsync(t => t.CurrentReturnID == currentReturnID.Value && t.MallID == mallID && t.ConsBonusHistoryID == id.Value);
                        //ViewBag.successRCHistory = successRCHistory;
                        var successRCRewardList = await returnConsumeRewardHistoryRepo.GetListAsync(t => t.CurrentReturnID == currentReturnID.Value && t.MallID == mallID && t.ConsBonusHistoryID == consBonusHistory.ID);
                        ViewBag.successRCRewardList = successRCRewardList;
                    }

                    if (consBonusHistory.ReturnLock && consBonusHistory.UpdatorID != Identity.CMSUser.ID)
                    {
                        tab = 3;
                    }

                }

                var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.MallID == mallID.Value && t.Status == Status.Normal);
                if (returnBonusRule != null)
                {
                    #region 查询BI任务券信息
                    //var url = System.Configuration.ConfigurationManager.AppSettings["BIApi"];
                    //string requesturl = "/query/GetOrderSendRes";
                    var url = System.Configuration.ConfigurationManager.AppSettings["IMSApi"];
                    string requesturl = "api/TrackApi/GetOrderSendRes";
                    string postUrl = url + requesturl;
                    //string postparam = "tradeID=test128737823&mallID=10057";//"tradeID=comsume_737";// + consBonusHistory.TradeID;
                    string postparam = "tradeID=" + consBonusHistory.TradeID + "&mallID=" + consBonusHistory.MallID + "&userID=" + consBonusHistory.UserID;//"tradeID=comsume_737";// + consBonusHistory.TradeID;

                    string result = ClientUser.Util.Common.GetReponseByURL(postUrl, postparam, "POST");
                    if (!string.IsNullOrEmpty(result))
                    {
                        JObject jodetail = JObject.Parse(result);
                        if (!string.IsNullOrEmpty(jodetail["Code"].ToString()))
                        {
                            if (jodetail["Code"].ToString() == "1" && !string.IsNullOrEmpty(jodetail["result"].ToString()) && jodetail["result"].ToString() != "[]")//成功
                            {
                                var biList = JsonConvert.DeserializeObject<List<BIOrder>>(jodetail["result"].ToString());
                                if (biList != null && biList.Count > 0)
                                {
                                    List<ReturnIMSViewModel> returnIMSList = new List<ReturnIMSViewModel>();
                                    //IMS营销积分
                                    var imsBonusList = biList.Where(t => t.Type == "bonus").ToList();
                                    if (imsBonusList?.Count > 0)
                                    {
                                        foreach (var b in imsBonusList)
                                        {
                                            var returnImsModel = new ReturnIMSViewModel
                                            {
                                                PlanID = b.PlanID,
                                                PlanName = b.PlanName,
                                                RewardType = 2,
                                                BussinessID = b.BussinessID,
                                                Bonus = b.BonusNum,
                                                BonusAction = b.BonusAction,
                                                EventSerialNo = b.EventSerialNo
                                            };
                                            ///判断这笔奖励(积分)是否是这笔消费积分单退过的
                                            var rcrModel = await returnConsumeRewardHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == consBonusHistory.ID && t.DistributionChannel == DistributionChannel.IMS && t.RewardType == ReturnRewardType.Bonus && t.BonusBussinessID == returnImsModel.BussinessID && t.Bonus == returnImsModel.Bonus, readPreference: ReadPreference.PrimaryPreferred);
                                            if (rcrModel != null)
                                            {
                                                returnImsModel.IsReturn = true;
                                            }
                                            //判断这笔奖励(积分)是否是其他消费积分单退过的 (多笔消费积分单触发的营销奖励)EventSerialNo 事件ID唯一
                                            var rcrNoModel = await returnConsumeRewardHistoryRepo.GetAsync(t => t.MallID == mallID && t.EventSerialNo == b.EventSerialNo && t.DistributionChannel == DistributionChannel.IMS && t.RewardType == ReturnRewardType.Bonus && t.BonusBussinessID == returnImsModel.BussinessID && t.Bonus == returnImsModel.Bonus, readPreference: ReadPreference.PrimaryPreferred);
                                            if (rcrNoModel != null)
                                            {
                                                returnImsModel.IsReturn = true;
                                            }

                                            if (!returnImsModel.IsNotReturn && !returnImsModel.IsReturn && isComplete == 1)
                                            {
                                                tab = 0;
                                                isComplete = 0;
                                            }

                                            returnIMSList.Add(returnImsModel);
                                        }
                                    }
                                    //券三级渠道ID集合
                                    var bussinessIDList = biList.Where(t => t.Type == "coupon" && !string.IsNullOrEmpty(t.BussinessID)).Select(t => t.BussinessID).ToList();
                                    if (bussinessIDList != null && bussinessIDList.Count > 0)
                                    {
                                        var couponRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDs(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam() { BusinessIDList = bussinessIDList, MallID = consBonusHistory.MallID, UID = consBonusHistory.UserID });
                                        if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success && couponRes.Data != null && couponRes.Data.GetCouponListByBusinessIDsDic != null && couponRes.Data.GetCouponListByBusinessIDsDic.Count > 0)
                                        {
                                            //卡券是否需要补差价（0:不需要，1:需要）
                                            //var isCouponDifference = 0;
                                            //是否需要退券
                                            //var isReturnCoupon = 0;
                                            List<ReturnCouponViewModel> returnCouponList = new List<ReturnCouponViewModel>();
                                            List<long> couponIDList = new List<long>();
                                            foreach (var item in couponRes.Data.GetCouponListByBusinessIDsDic)
                                            {
                                                var biOrder = biList.FirstOrDefault(t => t.Type == "coupon" && t.BussinessID == item.Key);
                                                if (item.Value != null && item.Value.Count > 0)
                                                {
                                                    //已使用的券
                                                    //var couponUsed = item.Value.FirstOrDefault(t => t.UseState == Mc.CouponCenter.Enum.UseCouponState.Used);
                                                    //if (couponUsed != null)
                                                    //{
                                                    //    //isReturnCoupon = 1;
                                                    //    isCouponDifference = 1;
                                                    //}
                                                    //未使用的券
                                                    //var couponNormal = item.Value.FirstOrDefault(t => t.UseState == CardVoucher.Enum.UseCouponState.Normal);
                                                    //if (couponNormal != null)
                                                    //{
                                                    //    isReturnCoupon = 1;
                                                    //}

                                                    foreach (var cp in item.Value)
                                                    {
                                                        var returnImsModel = new ReturnIMSViewModel
                                                        {
                                                            PlanID = biOrder.PlanID,
                                                            PlanName = biOrder.PlanName,
                                                            RewardType = 1,
                                                            BussinessID = biOrder.BussinessID,
                                                            CodeUrl = cp.CodeUrl,
                                                            CouponID = cp.CouponID,
                                                            Name = cp.Name,
                                                            ShowType = cp.ShowType,
                                                            State = cp.State,
                                                            Type = cp.Type,
                                                            UseState = cp.UseState,
                                                            ValidityPeriodDesc = cp.ValidityPeriodDesc,
                                                            VCode = cp.VCode,
                                                            EventSerialNo = biOrder.EventSerialNo
                                                        };

                                                        ///根据券状态判断是否是不可退的券
                                                        if (cp.State == CouponCenter.Enum.State.Deleted || (cp.UseState != CouponCenter.Enum.UseCouponState.Normal && cp.UseState != CouponCenter.Enum.UseCouponState.Expire))
                                                        {
                                                            returnImsModel.IsNotReturn = true;
                                                        }
                                                        ///判断这笔奖励(券)是否是这笔消费积分单退过的
                                                        var rcrModel = await returnConsumeRewardHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == consBonusHistory.ID && t.DistributionChannel == DistributionChannel.IMS && t.RewardType == ReturnRewardType.Coupon && t.CouponBussinessID == returnImsModel.BussinessID && t.CouponVCode == returnImsModel.VCode, readPreference: ReadPreference.PrimaryPreferred);
                                                        if (rcrModel != null)
                                                        {
                                                            returnImsModel.IsReturn = true;
                                                        }
                                                        //判断这笔奖励(券)是否是其他消费积分单退过的 (多笔消费积分单触发的营销奖励)EventSerialNo 事件ID唯一
                                                        var rcrNoModel = await returnConsumeRewardHistoryRepo.GetAsync(t => t.MallID == mallID && t.EventSerialNo == biOrder.EventSerialNo && t.DistributionChannel == DistributionChannel.IMS && t.RewardType == ReturnRewardType.Coupon && t.BonusBussinessID == returnImsModel.BussinessID && t.CouponVCode == returnImsModel.VCode, readPreference: ReadPreference.PrimaryPreferred);
                                                        if (rcrNoModel != null)
                                                        {
                                                            returnImsModel.IsReturn = true;
                                                        }

                                                        if (!returnImsModel.IsNotReturn && !returnImsModel.IsReturn && isComplete == 1)
                                                        {
                                                            tab = 0;
                                                            isComplete = 0;
                                                        }
                                                        returnIMSList.Add(returnImsModel);

                                                        //returnCouponList.Add(new ReturnCouponViewModel
                                                        //{
                                                        //    PlanID = biOrder.PlanID,
                                                        //    PlanName = biOrder.PlanName,
                                                        //    CodeUrl = cp.CodeUrl,
                                                        //    CouponID = cp.CouponID,
                                                        //    Name = cp.Name,
                                                        //    ShowType = cp.ShowType,
                                                        //    State = cp.State,
                                                        //    Type = cp.Type,
                                                        //    UseState = cp.UseState,
                                                        //    ValidityPeriodDesc = cp.ValidityPeriodDesc,
                                                        //    VCode = cp.VCode
                                                        //});

                                                        couponIDList.Add(cp.CouponID);
                                                    }
                                                }
                                            }

                                            ViewBag.returnCouponList = returnCouponList;
                                            //ViewBag.isCouponDifference = isCouponDifference;
                                            //ViewBag.isReturnCoupon = isReturnCoupon;
                                            ViewBag.couponIDList = couponIDList;
                                        }
                                        ViewBag.bussinessIDList = bussinessIDList;
                                    }
                                    ViewBag.returnIMSList = returnIMSList;
                                }
                            }
                        }
                    }
                    #endregion
                }

                ViewBag.consBonusHistory = consBonusHistory;
                ViewBag.returnBonusHistory = returnBonusHistory;
                ViewBag.returnBonusHistoryList = returnBonusHistoryList;
                ViewBag.tab = tab;
                ViewBag.isBonusDifference = isBonusDifference;
                ViewBag.isComplete = isComplete;
                //ViewBag.returnCouponHistoryList = returnCouponHistoryList;
                ViewBag.rbList = rbList;
            }
            return View();
        }
        /// <summary>
        /// 设置处理中的退货退积分记录为失败
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="curReturnID"></param>
        /// <param name="rewardDifference"></param>
        /// <returns></returns>
        public async Task<JsonResult> SetFailReturnBonusHistory(long mallID, long uid, long curReturnID, long cid)
        {
            await returnBonusHistoryRepo.FindOneAndUpdateAsync(t => t.MallID == mallID && t.UID == uid && t.CurrentReturnID == curReturnID && t.SyncState == SyncState.Processing,
                ReturnBonusHistoryRepo.Update
                .Set(t => t.SyncState, SyncState.Fail)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                .Set(t => t.Updator, Identity.CMSUser.Name));

            ///解锁消费积分记录表
            await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == cid && t.ReturnLock == true, ConsBonusHistoryRepo.Update.Set(t => t.ReturnLock, false).Set(t => t.CurrentReturnID, 0).Set(t => t.ConsRefundType, ConsRefundType.UnRefund).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
            return Json(new { success = true });
        }
        /// <summary>
        /// 设置奖励差价
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="curReturnID"></param>
        /// <param name="rewardDifference"></param>
        /// <returns></returns>
        public async Task<JsonResult> SetRewardDifference(long mallID, long uid, long curReturnID, double rewardDifference)
        {
            await returnBonusHistoryRepo.FindOneAndUpdateAsync(t => t.MallID == mallID && t.UID == uid && t.CurrentReturnID == curReturnID,
                ReturnBonusHistoryRepo.Update
                .Set(t => t.IsRewardDifference, true)
                .Set(t => t.RewardDifference, rewardDifference)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                .Set(t => t.Updator, Identity.CMSUser.Name));
            return Json(new { success = true });
        }

        /// <summary>
        /// 退货退积分奖励数据处理
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="cid"></param>
        /// <param name="curReturnID"></param>
        /// <param name="rcrList"></param>
        /// <returns></returns>
        private async Task SetReturnConsumeReward(long mallID, long uid, long cid, long curReturnID, List<ReturnConsumeRewardHistory> rcrList)
        {
            if (rcrList?.Count > 0)
            {
                //当前退货退积分单
                var curReturnBonusHistory = await returnBonusHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == cid && t.MallID == mallID && t.CurrentReturnID == curReturnID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                var curRBHID = curReturnBonusHistory != null ? curReturnBonusHistory.ID : 0;
                //券奖励
                var couponRewardList = rcrList.Where(t => t.RewardType == ReturnRewardType.Coupon).ToList();
                //积分奖励
                var bonusRewardList = rcrList.Where(t => t.RewardType == ReturnRewardType.Bonus).ToList();
                #region 券奖励
                if (couponRewardList?.Count > 0)
                {
                    var vCodes = couponRewardList.Select(t => t.CouponVCode).ToList();
                    List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDModel> cancelByBusinessIDModels = null;
                    var couponCode = 0;
                    var couponMessage = "";
                    try
                    {
                        //券作废接口
                        var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByVCodesAsync(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByVCodesParam()
                        {
                            MallID = mallID,
                            UID = uid,
                            VCodes = vCodes,
                            ChangePeople = Identity.CMSUser.Name,
                            ChangePeopleID = Identity.CMSUser.ID,
                            ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.UserSystem,
                            ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
                        });
                        couponCode = (int)couponRes.Code;
                        couponMessage = couponRes.Message;
                        cancelByBusinessIDModels = couponRes.Data;

                    }
                    catch (Exception ex)
                    {
                        couponCode = -1;
                        couponMessage = "超时";
                    }
                    List<ReturnConsumeRewardHistory> rcrModelList = new List<ReturnConsumeRewardHistory>();
                    foreach (var item in couponRewardList)
                    {
                        if (couponCode == 1 && cancelByBusinessIDModels?.Count > 0)
                        {
                            var cbModel = cancelByBusinessIDModels.FirstOrDefault(t => t.BussinessID == item.CouponBussinessID && t.VCode == item.CouponVCode);
                            if (cbModel != null)
                            {
                                if (cbModel.Code == Coupon.API.ClientCode.APIClientCode.Success || cbModel.Code == Coupon.API.ClientCode.APIClientCode.CancelCouponAgain)
                                {
                                    item.ReturnResult = ReturnResult.Success;
                                    item.FailReason = "";
                                }
                                else
                                {
                                    item.ReturnResult = ReturnResult.Fail;
                                    item.FailReason = cbModel.CodeMsg;
                                }
                            }
                            else
                            {
                                item.ReturnResult = ReturnResult.Fail;
                                item.FailReason = "券退还失败";
                            }
                        }
                        else
                        {
                            item.ReturnResult = ReturnResult.Fail;
                            item.FailReason = string.IsNullOrEmpty(couponMessage) ? "券退还失败" : couponMessage;
                        }

                        item.UpdateTime = DateTime.Now;
                        item.UpdatorID = Identity.CMSUser.ID;
                        item.Updator = Identity.CMSUser.Name;

                        if (item.ID > 0)
                        {
                            await returnConsumeRewardHistoryRepo.FindOneAndUpdateAsync(t => t.ID == item.ID,
                                    ReturnConsumeRewardHistoryRepo.Update.Set(t => t.ReturnResult, item.ReturnResult)
                                    .Set(t => t.FailReason, item.FailReason)
                                    .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                                    .Set(t => t.Updator, Identity.CMSUser.Name)
                                    .Set(t => t.UpdateTime, DateTime.Now));
                        }
                        else
                        {
                            item.ReturnBonusHistoryID = curRBHID;
                            item.CurrentReturnID = curReturnID;
                            item.CreateTime = DateTime.Now;
                            item.CreatorID = Identity.CMSUser.ID;
                            item.Creator = Identity.CMSUser.Name;

                            rcrModelList.Add(item);
                        }
                    }

                    if (rcrModelList?.Count > 0)
                    {
                        await returnConsumeRewardHistoryRepo.InsertBatchAsync(rcrModelList);
                    }
                }

                #endregion
                #region 积分奖励
                //积分奖励列表
                if (bonusRewardList?.Count > 0)
                {
                    List<ReturnConsumeRewardHistory> rcrModelList = new List<ReturnConsumeRewardHistory>();
                    foreach (var item in bonusRewardList)
                    {
                        Mc.ClientUser.Service.ContractModel.ModifyVipBonusRevokeResponse bonusRes = new Mc.ClientUser.Service.ContractModel.ModifyVipBonusRevokeResponse();
                        try
                        {
                            var rollBackRefID = string.Format("{0}{1}", item.BonusBussinessID, (item.CurrentReturnID > 0 ? item.CurrentReturnID : curReturnID).ToString());
                            bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new Service.ContractModel.ModifyVipBonusRevokeRequest()
                            {
                                MallID = mallID,
                                UserID = uid,
                                RefID = item.BonusBussinessID,
                                BonusAction = item.BonusAction,
                                RollBackRefID = rollBackRefID
                            });
                        }
                        catch (Exception ex)
                        {
                            bonusRes.Code = -1;
                            bonusRes.Message = "超时";
                        }

                        if (bonusRes != null)
                        {
                            if (bonusRes.Code == 1)
                            {
                                item.ReturnResult = ReturnResult.Success;
                                item.FailReason = "";
                            }
                            else
                            {
                                item.ReturnResult = ReturnResult.Fail;
                                item.FailReason = bonusRes.Message;
                            }
                        }
                        else
                        {
                            item.ReturnResult = ReturnResult.Fail;
                            item.FailReason = "超时";
                        }

                        if (item.ID > 0)
                        {
                            await returnConsumeRewardHistoryRepo.FindOneAndUpdateAsync(t => t.ID == item.ID,
                                    ReturnConsumeRewardHistoryRepo.Update.Set(t => t.ReturnResult, item.ReturnResult)
                                    .Set(t => t.FailReason, item.FailReason)
                                    .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                                    .Set(t => t.Updator, Identity.CMSUser.Name)
                                    .Set(t => t.UpdateTime, DateTime.Now));
                        }
                        else
                        {
                            item.ReturnBonusHistoryID = curRBHID;
                            item.CurrentReturnID = curReturnID;
                            item.CreateTime = DateTime.Now;
                            item.CreatorID = Identity.CMSUser.ID;
                            item.Creator = Identity.CMSUser.Name;

                            rcrModelList.Add(item);
                        }
                    }

                    if (rcrModelList?.Count > 0)
                    {
                        await returnConsumeRewardHistoryRepo.InsertBatchAsync(rcrModelList);
                    }
                }
                #endregion

            }
        }

        /// <summary>
        /// 退奖励重试
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<JsonResult> ReReturnConsumeReward(long id,long mallID)
        {
            var reward = await returnConsumeRewardHistoryRepo.GetAsync(t => t.ID == id && t.MallID== mallID, readPreference: ReadPreference.PrimaryPreferred);
            if (reward != null)
            {
                #region 券奖励
                if (reward.RewardType == ReturnRewardType.Coupon && !string.IsNullOrEmpty(reward.CouponVCode))
                {
                    var vCodes = new List<string>() { reward.CouponVCode };
                    List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDModel> cancelByBusinessIDModels = null;
                    var couponCode = 0;
                    var couponMessage = "";
                    try
                    {
                        //退券
                        var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByVCodesAsync(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByVCodesParam()
                        {
                            MallID = reward.MallID,
                            UID = reward.UserID,
                            VCodes = vCodes,
                            ChangePeople = Identity.CMSUser.Name,
                            ChangePeopleID = Identity.CMSUser.ID,
                            ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.UserSystem,
                            ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
                        });
                        couponCode = (int)couponRes.Code;
                        couponMessage = couponRes.Message;
                        cancelByBusinessIDModels = couponRes.Data;

                    }
                    catch (Exception ex)
                    {
                        couponCode = -1;
                        couponMessage = "超时";
                    }

                    if (couponCode == 1 && cancelByBusinessIDModels?.Count > 0)
                    {
                        var cbModel = cancelByBusinessIDModels.FirstOrDefault(t => t.BussinessID == reward.CouponBussinessID && t.VCode == reward.CouponVCode);
                        if (cbModel != null)
                        {
                            if (cbModel.Code == Coupon.API.ClientCode.APIClientCode.Success || cbModel.Code == Coupon.API.ClientCode.APIClientCode.CancelCouponAgain)
                            {
                                reward.ReturnResult = ReturnResult.Success;
                                reward.FailReason = "";
                            }
                            else
                            {
                                reward.ReturnResult = ReturnResult.Fail;
                                reward.FailReason = cbModel.CodeMsg;
                            }
                        }
                        else
                        {
                            reward.ReturnResult = ReturnResult.Fail;
                            reward.FailReason = "券退还失败";
                        }
                    }
                    else
                    {
                        reward.ReturnResult = ReturnResult.Fail;
                        reward.FailReason = string.IsNullOrEmpty(couponMessage) ? "券退还失败" : couponMessage;
                    }

                    await returnConsumeRewardHistoryRepo.FindOneAndUpdateAsync(t => t.ID == reward.ID,
                        ReturnConsumeRewardHistoryRepo.Update
                        .Set(t => t.ReturnResult, reward.ReturnResult)
                        .Set(t => t.FailReason, reward.FailReason)
                        .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                        .Set(t => t.Updator, Identity.CMSUser.Name)
                        .Set(t => t.UpdateTime, DateTime.Now));
                }
                #endregion
                #region 积分奖励
                if (reward.RewardType == ReturnRewardType.Bonus && reward.Bonus > 0 && !string.IsNullOrEmpty(reward.BonusRefID))
                {
                    Mc.ClientUser.Service.ContractModel.ModifyVipBonusRevokeResponse bonusRes = new Mc.ClientUser.Service.ContractModel.ModifyVipBonusRevokeResponse();
                    try
                    {
                        var rollBackRefID = string.Format("{0}{1}", reward.BonusBussinessID, reward.CurrentReturnID.ToString());
                        bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new Service.ContractModel.ModifyVipBonusRevokeRequest()
                        {
                            MallID = reward.MallID,
                            UserID = reward.UserID,
                            RefID = reward.BonusBussinessID,
                            BonusAction = reward.BonusAction,
                            RollBackRefID = rollBackRefID
                        });
                    }
                    catch (Exception ex)
                    {
                        bonusRes.Code = -1;
                        bonusRes.Message = "超时";
                    }

                    if (bonusRes != null)
                    {
                        if (bonusRes.Code == 1)
                        {
                            reward.ReturnResult = ReturnResult.Success;
                            reward.FailReason = "";
                        }
                        else
                        {
                            reward.ReturnResult = ReturnResult.Fail;
                            reward.FailReason = bonusRes.Message;
                        }
                    }
                    else
                    {
                        reward.ReturnResult = ReturnResult.Fail;
                        reward.FailReason = "超时";
                    }

                    await returnConsumeRewardHistoryRepo.FindOneAndUpdateAsync(t => t.ID == reward.ID,
                        ReturnConsumeRewardHistoryRepo.Update
                        .Set(t => t.ReturnResult, reward.ReturnResult)
                        .Set(t => t.FailReason, reward.FailReason)
                        .Set(t => t.UpdatorID, Identity.CMSUser.ID)
                        .Set(t => t.Updator, Identity.CMSUser.Name)
                        .Set(t => t.UpdateTime, DateTime.Now));
                }
                #endregion
            }
            return Json(new { success = true });
        }

        /// <summary>
        /// 退货退积分
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="cid"></param>
        /// <param name="returnAmount"></param>
        /// <param name="returnAmountDifference"></param>
        /// <param name="currentReturnID"></param>
        /// <param name="isAmountDifference"></param>
        /// <returns></returns>
        //[ThirdCrm]
        [CheckPermission(PermissionList.ReturnCommodityBonus)]
        public async Task<JsonResult> ReturnConsume(long mallID, long uid, long cid, double returnAmount, double returnAmountDifference, long currentReturnID, bool isAmountDifference, string tradeID, string selRewardList, string remarks)
        {
            //List<long> couponIDList = couponStr.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
            //List<string> bussinessIDList = new List<string>(bussinessStr.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
            var rewardList = JsonConvert.DeserializeObject<List<ReturnConsumeRewardHistory>>(selRewardList, settings);
            //var rewardList = JsonConvert.DeserializeObject<List<SelReturnReward>>(selRewardList, settings);
            var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.MallID == mallID && t.Status == Status.Normal);

            ReturnConsumeRequest request = new ReturnConsumeRequest()
            {
                MallID = mallID,
                UID = uid,
                ConsumeBonusHistoryID = cid,
                ReturnAmount = returnAmount,
                BonusAmountDifference = returnAmountDifference,
                CurrentReturnID = currentReturnID,
                IsAmountDifference = isAmountDifference,
                UpdatorID = Identity.CMSUser.ID,
                Updator = Identity.CMSUser.Name,
                Remarks = remarks
            };

            ReturnConsumeResponse res = new ReturnConsumeResponse();
            res.Data = new Service.ContractModel.ReturnConsume();

            try
            {
                ///
                if (returnAmount > 0 || isAmountDifference)
                {
                    res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeAsync(request);
                }
                else
                {
                    res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeRewardAsync(request);
                }
            }
            catch (Exception ex)
            {
                ///修改退券单的状态为成功
                return Json(new { success = false, message = "处理异常，请重试" });
            }
            if (res.Code == CodeEnum.Success.GetValue())
            {
                //退货退积分补差价
                if (currentReturnID > 0)
                {
                    //获取退失败的奖励列表
                    var rcrModelList = await returnConsumeRewardHistoryRepo.GetListAsync(t => t.ConsBonusHistoryID == cid && t.CurrentReturnID == currentReturnID && t.ReturnResult == ReturnResult.Fail, readPreference: ReadPreference.PrimaryPreferred);
                    await SetReturnConsumeReward(mallID, uid, cid, currentReturnID, rcrModelList);
                }
                else
                {
                    var curReturnID = res.Data != null ? res.Data.CurrentReturnID : 0;
                    await SetReturnConsumeReward(mallID, uid, cid, curReturnID, rewardList);
                }
                return Json(new { success = true, data = res.Data });
            }
            else
            {
                if (res.Code == ConsumeCodeEnum.BonusNeedDifference.GetValue())
                {
                    var curReturnID = res.Data != null ? res.Data.CurrentReturnID : 0;
                    //当前退货退积分单
                    var curReturnBonusHistory = await returnBonusHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == cid && t.MallID == mallID && t.CurrentReturnID == curReturnID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    var curRBHID = curReturnBonusHistory != null ? curReturnBonusHistory.ID : 0;
                    if (rewardList?.Count > 0)
                    {
                        //List<ReturnConsumeRewardHistory> rcrList = new List<ReturnConsumeRewardHistory>();

                        foreach (var item in rewardList)
                        {
                            //var rcrEntity = new ReturnConsumeRewardHistory()
                            //{
                            //    MallID = mallID,
                            //    UserID = uid,
                            //    ConsBonusHistoryID = cid,
                            //    ReturnBonusHistoryID = curRBHID,
                            //    CurrentReturnID = curReturnID,
                            //    TradeID = tradeID,
                            //    RewardID = item.RewardID,
                            //    RewardName = item.RewardName,
                            //    RewardType = item.RewardType,
                            //    CouponVCode = item.CouponVCode,
                            //    CouponBussinessID = item.CouponBussinessID,
                            //    DistributionChannel = DistributionChannel.IMS,
                            //    ReturnChannel = ReturnChannelType.Backstage,
                            //    ReturnResult = ReturnResult.Fail,
                            //    FailReason = "退货退积分需补差价",
                            //    Creator = Identity.CMSUser.Name,
                            //    CreatorID = Identity.CMSUser.ID,
                            //    Updator = Identity.CMSUser.Name,
                            //    UpdatorID = Identity.CMSUser.ID,
                            //    Status = Status.Normal
                            //};

                            item.ReturnBonusHistoryID = curRBHID;
                            item.CurrentReturnID = curReturnID;
                            item.ReturnResult = ReturnResult.Fail;
                            item.FailReason = "退货退积分需补差价";
                            item.Creator = Identity.CMSUser.Name;
                            item.CreatorID = Identity.CMSUser.ID;
                            item.Updator = Identity.CMSUser.Name;
                            item.UpdatorID = Identity.CMSUser.ID;
                            item.Status = Status.Normal;

                            // rcrList.Add(rcrEntity);
                        }

                        //if (rcrList?.Count > 0)
                        //{
                        //    await returnConsumeRewardHistoryRepo.InsertBatchAsync(rcrList);
                        //}

                        await returnConsumeRewardHistoryRepo.InsertBatchAsync(rewardList);

                    }
                }
                return Json(new { success = false, code = res.Code, message = res.Message });
            }

            #region old
            //if (res.Code == CodeEnum.Success.GetValue())
            //{
            //    if (returnBonusRule != null && returnBonusRule.IsOpenReturnCoupon && bussinessIDList != null && bussinessIDList.Count > 0)
            //    {
            //        foreach (var item in bussinessIDList)
            //        {
            //            await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDParam()
            //            {
            //                BussinessID = item,
            //                MallID = mallID,
            //                UID = uid,
            //                ChangePeople = Identity.CMSUser.Name,
            //                ChangePeopleID = Identity.CMSUser.ID,
            //                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.UserSystem,
            //                ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
            //                IsAllSuccess = false
            //            });
            //        }

            //        var returnCoupon = await returnCouponHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == cid && t.CurrentReturnID == res.Data.CurrentReturnID && t.MallID == mallID && t.UID == uid && t.Status == Status.Normal);
            //        if (returnCoupon == null)
            //        {
            //            ///生成退券单
            //            ReturnCouponHistory entity = new ReturnCouponHistory()
            //            {
            //                MallID = mallID,
            //                UID = uid,
            //                ConsBonusHistoryID = cid,
            //                ReturnBonusHistoryID = res.Data != null ? res.Data.CurrentReturnID : 0,
            //                CurrentReturnID = res.Data != null ? res.Data.CurrentReturnID : 0,
            //                BussinessIDList = bussinessIDList,
            //                CouponIDList = couponIDList,
            //                CouponDifference = couponDifference,
            //                TradeID = tradeID,
            //                Channel = ReturnChannelType.Backstage,
            //                Creator = Identity.CMSUser.Name,
            //                CreatorID = Identity.CMSUser.ID,
            //                Updator = Identity.CMSUser.Name,
            //                UpdatorID = Identity.CMSUser.ID,
            //                Status = Status.Normal
            //            };

            //            await returnCouponHistoryRepo.InsertAsync(entity);
            //        }
            //    }

            //    return Json(new { success = true, data = res.Data });
            //}
            //else
            //{
            //    if (res.Code == ConsumeCodeEnum.BonusNeedDifference.GetValue())
            //    {
            //        if (returnBonusRule != null && returnBonusRule.IsOpenReturnCoupon && bussinessIDList != null && bussinessIDList.Count > 0)
            //        {
            //            var returnCoupon = await returnCouponHistoryRepo.GetAsync(t => t.ConsBonusHistoryID == cid && t.CurrentReturnID == res.Data.CurrentReturnID && t.MallID == mallID && t.UID == uid && t.Status == Status.Normal);
            //            if (returnCoupon == null)
            //            {
            //                ///生成退券单
            //                ReturnCouponHistory entity = new ReturnCouponHistory()
            //                {
            //                    MallID = mallID,
            //                    UID = uid,
            //                    ConsBonusHistoryID = cid,
            //                    ReturnBonusHistoryID = res.Data != null ? res.Data.CurrentReturnID : 0,
            //                    CurrentReturnID = res.Data != null ? res.Data.CurrentReturnID : 0,
            //                    BussinessIDList = bussinessIDList,
            //                    CouponIDList = couponIDList,
            //                    CouponDifference = couponDifference,
            //                    TradeID = tradeID,
            //                    Channel = ReturnChannelType.Backstage,
            //                    Creator = Identity.CMSUser.Name,
            //                    CreatorID = Identity.CMSUser.ID,
            //                    Updator = Identity.CMSUser.Name,
            //                    UpdatorID = Identity.CMSUser.ID,
            //                    Status = Status.Normal
            //                };

            //                await returnCouponHistoryRepo.InsertAsync(entity);
            //            }
            //        }
            //    }
            //    return Json(new { success = false, code = res.Code, message = res.Message });
            //}
            #endregion
        }

        #endregion

        #region 异常积分
        [CheckPermission(PermissionList.AnomalousBonus)]
        public ActionResult AnomalousBonus(long mallID, long groupID)
        {
            string PermissionMsg = "登录超时或没有此权限！";
            if (mallID == 0)
            {
                return Util.CommonBLL.GotoError(1, PermissionMsg, mallID.ToString(), groupID.ToString());
            }
            bool isThirdCRM = true;
            Service.ContractModel.MallCardSettingGetRequest request = new Service.ContractModel.MallCardSettingGetRequest()
            {
                MallID = mallID
            };
            var res = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSetting(request);
            if (res != null && res.Code == 1)
            {
                isThirdCRM = res.Data.IsThirdCRM;
            }
            else
            {
                return Util.CommonBLL.GotoError(1, PermissionMsg, mallID.ToString(), groupID.ToString());
            }
            string code = isThirdCRM ? WebConfig.ThirdCode_CRM : WebConfig.MallcooCode_CRM;

            //AddProjectModel model = new AddProjectModel
            //{
            //    MallID = mallID,
            //    ContentType = ContentType.CRM,
            //    Code = code,
            //    TargetSite = TargetSite.Web,
            //};
            //string secretKey = WebConfig.SecretKey_BI;

            //Mallcoo.Analytics.Api.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_BIApi));

            //try
            //{
            //    Mallcoo.BI.API.ContractModel.ResponseModel<string> result = Mallcoo.Analytics.Api.Client.APIClient.GetInstance.AddProject(model, secretKey);

            //    if (result != null && result.Code == 1)
            //    {
            //        return Redirect(result.Data);
            //    }
            //    else
            //    {
            //        Util.CommonBLL.GotoError(1, PermissionMsg, mallID.ToString(), groupID.ToString());
            //    }
            //}
            //catch
            //{
            //    Util.CommonBLL.GotoError(1, PermissionMsg, mallID.ToString(), groupID.ToString());
            //}

            try
            {
                var biUrl = string.Format("{0}biapi/api/mall/redirect/to/dashboard?mallID={1}&code={2}", WebConfig.SiteDomain_BIMp, mallID, code);
                return Redirect(biUrl);
            }
            catch (Exception ex)
            {
                return Util.CommonBLL.GotoError(1, PermissionMsg, mallID.ToString(), groupID.ToString());
            }

            return null;
        }
        #endregion

        #region 
        [CheckPermission(PermissionList.BonusClearConfig)]
        public async Task<ActionResult> BonusClearConfig(long? mallID)
        {
            if (mallID.HasValue)
            {
                var bonusClearConfig = await bonusClearConfigRepo.GetAsync(x => x.MallID == mallID.Value && x.Status == Status.Normal);
                ViewBag.BonusClearConfig = bonusClearConfig;
                ViewBag.MallID = mallID.Value;
            }

            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID.Value);
            if (mallCardSetting != null)
            {
                ViewBag.CRMType = mallCardSetting.CRMType;
            }

            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                ViewBag.IsInnerUser = 1;
            }

            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BonusClearConfig)]
        [HttpPost]
        public async Task<JsonResult> DoEditBonusClearConfig(string postData)
        {
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<BonusClearConfig>(postData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }

                    if (model.ID > 0)
                    {
                        var bonusClearConfig = await bonusClearConfigRepo.GetAsync(t => t.ID == model.ID);
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(bonusClearConfig.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }
                        var oldomcc = bonusClearConfig.ToBsonDocument();

                        bonusClearConfig.DisplayMonthCount = model.DisplayMonthCount;
                        bonusClearConfig.UpdatorID = Identity.CMSUser.ID;
                        bonusClearConfig.Updator = Identity.CMSUser.Name;
                        bonusClearConfig.UpdateTime = DateTime.Now;

                        await bonusClearConfigRepo.UpdateAsync(x => x.ID == bonusClearConfig.ID, bonusClearConfig, oldomcc);
                    }
                    else
                    {
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;

                        await bonusClearConfigRepo.InsertAsync(model);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
            return Json(new { success = true });
        }
        #endregion


        /// <summary>
        /// 招商荟豆详情页面
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="mallid"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.BonusHistoryUserList)]
        public async Task<ActionResult> ZsskHuiDouListView(long? userid, long? mallid, DateTime? startTime, DateTime? endTime,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            ViewBag.mallID = Identity.MallID;
            if (!mallid.HasValue || mallid.Value <= 0 || !userid.HasValue || userid.Value <= 0)
            {
                return View();
            }
            //最多三个月跨度
            if (startTime.HasValue && endTime.HasValue)
            {
                endTime = endTime.Value.AddDays(1).AddSeconds(-1);
                if(startTime.Value.AddMonths(3) < endTime.Value)
                {
                    startTime = endTime.Value.AddMonths(-3);
                }
            }
            else if (!startTime.HasValue && endTime.HasValue)
            {
                endTime = endTime.Value.AddDays(1).AddSeconds(-1);
                startTime = endTime.Value.AddMonths(-3);
            }
            else if (startTime.HasValue && !endTime.HasValue)
            {
                endTime = startTime.Value.AddMonths(3);
                endTime = endTime.Value.AddDays(1).AddSeconds(-1);
            }
            else
            {
                endTime = DateTime.Now;
                startTime = endTime.Value.AddMonths(-3);
            }

            //调用招商荟豆明细定制接口
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ZsskGetHuiDouListAsync(new Service.ContractModel.GetZsskHuiDouListRequest()
            {
                MallID = mallid.Value,
                UserID = userid.Value,
                StartTime=startTime,
                EndTime=endTime,
                PageIndex = pageIndex,
                PageSize = pageSize
            });

            if (res.Code != CodeEnum.Success.GetValue())
            {
                return View();
            }

            if (res.Data == null)
            {
                return View();
            }

            var list = res.Data.List;

            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, res.Data.TotalCount, jsFunc + "({0})");

            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }
    }
}