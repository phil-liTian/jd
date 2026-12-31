using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.Enum;
using Mc.Content.MP.Business.Sales;
using Mc.Content.MP.ClientApp.WebSite.Models;
using Mc.Content.MP.ClientApp.WebSite.Util;
using Mc.Content.MP.Repository;
using Mc.Content.MP.Repository.Base;
using Mc.Content.MP.Repository.Sales;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.GeneralEntity;
using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.MP.WebSite.Areas.Sales.Controllers
{
    [Area("Sales")]
    public class SalesDataDailyV2Controller : BaseController
    {
        #region 实例化
        /// <summary>
        /// 销售数据
        /// </summary>
        private static SalesDataRepo SalesDataRepository
        {
            get
            {
                return RepositoryContainer.Resolve<SalesDataRepo>();
            }
        }
        private static SalesCashTypeRepo salesCashTypeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SalesCashTypeRepo>();
            }
        }
        private static ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }
        /// <summary>
        /// 商场配置
        /// </summary>
        private static SPMallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPMallConfigRepo>();
            }
        }

        private static SalesAuditSettingRepo salesAuditSettingRepository
        {
            get
            {
                return RepositoryContainer.Resolve<SalesAuditSettingRepo>();
            }
        }
        private static SalesAuditSettingLogRepo salesAuditSettingLogReop
        {
            get
            {
                return RepositoryContainer.Resolve<SalesAuditSettingLogRepo>();
            }
        }
        private static SalesAuditGroupItemRepo auditGroupItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SalesAuditGroupItemRepo>();
            }
        }
        private static SalesAuditGroupItemLogRepo auditGroupItemLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SalesAuditGroupItemLogRepo>();
            }
        }
        #endregion

        #region 商户数据明细

        /// <summary>
        /// 商户数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="incomeDate"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ApproveList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> DataList(long mallID)
        {
            var mallConfig = await mallConfigRepo.GetAsync(mallID);
            var shopGroupList = await SalesShopGroupBusiness.GetListAsync(mallID, 1, 99999);

            ViewBag.ShopGroupList = shopGroupList;
            ViewBag.IsSalesShopGroup = mallConfig != null ? mallConfig.IsSalesShopGroup : false;
    
            return View();
        }


        /// <summary>
        /// 商户数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [IgnoreCheckMall]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<PartialViewResult> DataListView(long mallID, long? shopID, ApproveStatus? status, DateTime? createStartTime, DateTime? createEndTime, DateTime? incomeStartTime, DateTime? incomeEndTime, long? shopGroupID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var auditSettingEn = await salesAuditSettingRepository.getNewByMallID(mallID);
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.MallUser)
            {
                var mallConfig = await mallConfigRepo.GetAsync(mallID);
                if (auditSettingEn != null && auditSettingEn.ID > 0 && auditSettingEn.IsOpenAuditGroup)
                {
                    if (mallConfig != null && mallConfig.IsSaleDataNeedApprove)
                    {
                        List<long> shopIdList = new List<long>();
                        // 开启审核分组  获取用户管理的列表数据
                        var userAuditList = await auditGroupItemRepo.GetUserManageShopList(mallID: mallID, userID: Identity.CMSUser.ID);
                        if (userAuditList != null && userAuditList.Count > 0)
                        {
                            foreach (var item in userAuditList)
                            {
                                shopIdList.AddRange(item.ShopIdList);
                            }
                        }
                        else
                        {
                            shopIdList.Add(0);
                        }

                        var resAudit = await SalesDataBusiness.GetListV2Async(mallID, shopID, createStartTime, createEndTime, incomeStartTime, incomeEndTime, status, shopGroupID, pageIndex: pageIndex, pageSize: pageSize, searchShopIdList: shopIdList);

                        ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)resAudit.Item2, jsFunc + "({0})");

                        return PartialView("AuditDataListView", resAudit.Item1);
                    }
                }
            }
            //
            var res = await SalesDataBusiness.GetListV2Async(mallID, shopID, createStartTime, createEndTime, incomeStartTime, incomeEndTime, status, shopGroupID, pageIndex: pageIndex, pageSize: pageSize);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");

            return PartialView(res.Item1);
        }

        /// <summary>
        /// 商户数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="incomeDate"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ApproveList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> ApprovedDataList(long mallID)
        {
            var mallConfig = await mallConfigRepo.GetAsync(mallID);
            var shopGroupList = await SalesShopGroupBusiness.GetListAsync(mallID, 1, 99999);
            var cashTypeIDList = await salesCashTypeRepo.GetAllListAsync(mallID);

            ViewBag.ShopGroupList = shopGroupList;
            ViewBag.IsSalesShopGroup = mallConfig != null ? mallConfig.IsSalesShopGroup : false;
            ViewBag.CashTypeIDList = cashTypeIDList;
            return View();
        }


        /// <summary>
        /// 商户数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [IgnoreCheckMall]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<PartialViewResult> ApprovedDataListView(long mallID, long? shopID, ApproveStatus? status, DateTime? createStartTime, DateTime? createEndTime, DateTime? incomeStartTime, DateTime? incomeEndTime, long? shopGroupID, string jsFunc, long? cashTypeID = null, long? sortType = null, int pageIndex = 1, int pageSize = 10)
        {
            var res = await SalesDataBusiness.GetListV2Async(mallID, shopID, createStartTime, createEndTime, incomeStartTime, incomeEndTime, status, shopGroupID, cashTypeID: cashTypeID, sortType: sortType, pageIndex: pageIndex, pageSize: pageSize);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");

            return PartialView(res.Item1);
        }

        /// <summary>
        /// 删除商户数据
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyEdit)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<JsonResult> DataDelete(long mallId,long shopId, DateTime incomeDate)
        {
            try
            {
                await SalesDataBusiness.DeleteByDayAsync(mallId,shopId, incomeDate);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 重新计算
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyReCount)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<JsonResult> ReCount(long mallId,string mallName,DateTime incomeDate)
        {
            try
            {
                var msg=await SalesDataBusiness.ReCountByDayAsync(mallId, mallName,incomeDate);
                if (msg.Equals("SUCCESS"))
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false,err=msg });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<JsonResult> GetSalesOrder(long mallId,long Id)
        {
            if(mallId<=0 || Id<=0)
            {
                return Json(new {code=-1,msg="参数错误"});
            }
            var res = await SalesDataRepository.GetAsync(o => o.ID == Id && o.MallID == mallId && o.Status == Mc.Mall.Enum.Status.Normal);
            if (res.Photos.Count <= 0)
            {
                return Json(new { code = 1, msg = "获取成功" });
            }
            List<string> phonts = new List<string>();
            foreach (var item in res.Photos)
            {
                phonts.Add(Mc.Web.Util.ImageUtility.GetPhotoByUrl(item, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase));
            }
            return Json(new { code=1,msg="获取成功",data= phonts });
        }



        #endregion

        #region 商户数据审核

        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataApprove)]
        public async Task<JsonResult> Approve(long mallId, string mallName, long shopId, DateTime incomeDate, ApproveStatus status, string reason)
        {
            try
            {
                await SalesDataBusiness.ApproveByDayAsync(mallId, mallName, shopId, incomeDate, status, reason, Identity.CMSUser.ID, Identity.CMSUser.Name);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        #endregion

        #region 导出

        /// <summary>
        /// 审核管理
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="status"></param>
        /// <param name="createStartTime"></param>
        /// <param name="createEndTime"></param>
        /// <param name="incomeStartTime"></param>
        /// <param name="incomeEndTime"></param>
        /// <param name="shopGroupID"></param>
        /// <param name="sortType"></param>
        /// <returns></returns>
        public async Task<JsonResult> ExportSalesDataDailyV2List(long mallID, long? shopID, ApproveStatus? status, DateTime? createStartTime, DateTime? createEndTime, DateTime? incomeStartTime, DateTime? incomeEndTime, long? shopGroupID)
        {
            List<long> shopIdList = new List<long>();
            if (Identity.CMSUser.IdentityType == MPUserIdentity.Enum.CMSUserType.MallUser)
            {
                var auditSettingEn = await salesAuditSettingRepository.getNewByMallID(mallID);
                if (auditSettingEn != null && auditSettingEn.ID > 0 && auditSettingEn.IsOpenAuditGroup)
                {
                    var mallConfig = await mallConfigRepo.GetAsync(mallID);
                    if (mallConfig != null && mallConfig.IsSaleDataNeedApprove)
                    {
                        // 开启审核分组  获取用户管理的列表数据
                        var userAuditList = await auditGroupItemRepo.GetUserManageShopList(mallID: mallID, userID: Identity.CMSUser.ID);
                        if (userAuditList != null && userAuditList.Count > 0)
                        {
                            foreach (var item in userAuditList)
                            {
                                shopIdList.AddRange(item.ShopIdList);
                            }
                        }
                        else
                        {
                            shopIdList.Add(0);
                        }
                    }
                }
            }

            var res = await SalesDataBusiness.GetListV2Async(mallID, shopID, createStartTime, createEndTime, incomeStartTime, incomeEndTime, status, shopGroupID,  pageIndex: 1, pageSize: 999999999,searchShopIdList: shopIdList);

            if (res.Item2 > 0)
            {
                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = mallID;
                exportexcel.ExportExcelType = ExportExcelType.SalesDataList;
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                try
                {
                    string folder = "Temp/Sales/";
                    int pagesize = 10000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(res.Item2) / pagesize));
                    var list = res.Item1;
                    if (list != null && list.Any())
                    {
                        //导出Excel文件
                        var title = "销售数据上报状态统计";
                        DateTime dt = DateTime.Now;
                        string filePath = Server.MapPath( folder + title + dt.ToString("yyyyMMddHHmmss") + "/");

                        string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetSalesDataDailyV2ListDataTable(list), filePath, fileName);

                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                        {
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath(folder) + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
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
                            var downloadurl = AppDomain.CurrentDomain.BaseDirectory + folder + title + dt.ToString("yyyyMMddHHmmss") + ".zip";

                            //上传Oss
                            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(CommonBLL.UploadBasePath, "public", downloadurl);

                            if (System.IO.File.Exists(downloadurl))
                            {
                                System.IO.File.Delete(downloadurl); //上传成功后删除本地zip文件  
                            }

                            var url =uploadResult.Item2;
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, url));
                            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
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

        public async Task<JsonResult> ExportApprovedDataList(long mallID, long? shopID, ApproveStatus? status, DateTime? createStartTime, DateTime? createEndTime, DateTime? incomeStartTime, DateTime? incomeEndTime, long? shopGroupID,long? cashTypeID = null, long? sortType = null)
        {
            var res = await SalesDataBusiness.GetListV2Async(mallID, shopID, createStartTime, createEndTime, incomeStartTime, incomeEndTime, status, shopGroupID, cashTypeID: cashTypeID, sortType: sortType, pageIndex: 1, pageSize: 999999999);

            if (res.Item2 > 0)
            {
                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = mallID;
                exportexcel.ExportExcelType = ExportExcelType.SalesDataList;
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                try
                {
                    string folder = "Temp/Sales/";
                    int pagesize = 10000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(res.Item2) / pagesize));
                    var list = res.Item1;
                    if (list != null && list.Any())
                    {
                        //导出Excel文件
                        var title = "销售数据上报状态统计";
                        DateTime dt = DateTime.Now;
                        string filePath = Server.MapPath( folder + title + dt.ToString("yyyyMMddHHmmss") + "/");

                        string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetApprovedDataListDataTable(list), filePath, fileName);

                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                        {
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath(folder) + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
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
                            var downloadurl = AppDomain.CurrentDomain.BaseDirectory + folder + title + dt.ToString("yyyyMMddHHmmss") + ".zip";

                            //上传Oss
                            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(CommonBLL.UploadBasePath, "public", downloadurl);

                            if (System.IO.File.Exists(downloadurl))
                            {
                                System.IO.File.Delete(downloadurl); //上传成功后删除本地zip文件  
                            }

                            var url =  uploadResult.Item2 ;
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, url));
                            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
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
        #endregion

        #region 清理数据
        [CheckPermission(PermissionList.SalesDataDailyEdit)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<JsonResult> ClearData(long mallId,long shopId,long id)
        {
            await SalesDataBusiness.ClearData(mallId, shopId, id);

            return Json(new { success = true });
        }
        #endregion

        #region 销售数据审核
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SaleAuditSetting, PermissionList.SaleAuditSearch)]

        public async Task<ActionResult> AuditSetting(long mallID)
        {
            ViewBag.IsSaleDataNeedApprove = false;
            if (mallID > 0)
            {
                var auditSettingEn = await salesAuditSettingRepository.getByMallID(mallID);
                if(auditSettingEn != null && auditSettingEn.ID > 0)
                {
                    ViewBag.IsOpenAuditGroup = auditSettingEn.IsOpenAuditGroup;
                }
                else
                {
                    ViewBag.IsOpenAuditGroup = false;
                }
                var mallConfig = await mallConfigRepo.GetAsync(mallID);
                ViewBag.IsSaleDataNeedApprove = mallConfig != null ? mallConfig.IsSaleDataNeedApprove : false;
            }
            else
            {
                ViewBag.IsOpenAuditGroup = false;
            }
            List<CmsUserItem> userItemList = new List<CmsUserItem>();
            var cmsUserResult = AuthAPIClient.GetInstance.GetUserListByMID(new MPUserIdentity.ContractModel.GetUserListByMIDParam()
            {
                MallID = mallID,
                identityType = new List<int>() {2 },
                Status = 1,
                PageIndex=1,
                PageSize = 99999
            });
            if(cmsUserResult.Code == MPUserIdentity.Code.CodeEnum.Success && cmsUserResult.Data != null && cmsUserResult.Data.TotalCount > 0)
            {
                foreach(var item in cmsUserResult.Data.DataList)
                {
                    userItemList.Add(new CmsUserItem()
                    {
                        CmsUserID = item.ID,
                        UserName = item.Name
                    });
                }
            }
            ViewBag.CMSUserList = userItemList;
            return View();
        }
        /// <summary>
        /// 开关配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="isOpenAdsMask"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SaleAuditSetting)]
        public async Task<ActionResult> IsOpenAuditGroup(long mallID, bool isOpenAuditGroup)
        {
            try
            {
                var userID = Identity.CMSUser.ID;
                var userName = Identity.CMSUser.Name;

                var auditSettingEn = await salesAuditSettingRepository.getNewByMallID(mallID);
                if(auditSettingEn != null && auditSettingEn.ID > 0)
                {
                    await salesAuditSettingRepository.updateAuditSettingConfig(mallID, isOpenAuditGroup, userID, userName);
                    var settingJson = auditSettingEn.ToJson();
                    await salesAuditSettingLogReop.InsertAsync(new SalesAuditSettingLog(mallID,auditSettingEn.ID,settingJson, userID, userName));
                }
                else
                {
                    await salesAuditSettingRepository.InsertAsync(new SalesAuditSetting(mallID, isOpenAuditGroup, userID, userName));
                }
            }
            catch (Exception ex) { return Json(new { success = false, err = ex.Message }); }

            return Json(new { success = true });
        }

        [CheckPermission(PermissionList.SaleAuditSearch)]
        public async Task<ActionResult> AuditGroupListView(AuditGroupRequest request)
        {
            var tuple = await auditGroupItemRepo.GetPageList(mallID: request.MallID, name: request.KeyWords, pageIndex: request.PageIndex, pageSize: request.PageSize);
            ViewBag.GroupItemList = tuple.Item1;
            ViewBag.pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, (int)tuple.Item2, request.JsFunc + "({0})");
            return View();
        }

        /// <summary>
        /// 编辑获取数据展示
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SaleAuditEdit)]
        public async Task<ActionResult> GetData(long id,long mallID)
        {
            var entity = await auditGroupItemRepo.GetAsync(id);

            return JsonResult(new { data = entity });
        }

        /// <summary>
        /// 分组新增-编辑
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SaleAuditEdit)]
        public async Task<JsonResult> SalesAuditGroupEdit(SalesAuditGroupEditRequest request)
        {
            if(request == null || string.IsNullOrEmpty(request.GroupName) || request.MallID < 1)
            {
                return Json(new { success = false, mess = "参数错误" });
            }
            if(request.ShopIdList == null || request.ShopIdList.Count == 0)
            {
                return Json(new { success = false, mess = "请选择商户名单" });
            }
            if(request.CmsUserIdList == null || request.CmsUserIdList.Count < 1)
            {
                return Json(new { success = false, mess = "请选择审核人员信息" });
            }
            var isExists = await auditGroupItemRepo.NameIsExists(mallID:request.MallID,name:request.GroupName,groupID:request.GroupID);
            if (isExists)
            {
                return Json(new { success = false, mess = "分组名称已存在" });
            }
            List<ShopItem> shopItems = new List<ShopItem>();
            List<GroupCmsUserItem> groupCmsUserItems = new List<GroupCmsUserItem>();
            #region id集合转ID+名称集合
            try
            {
                var shopResult = await Mc.Mall.Client.APIClient.GetInstance.GetShopListByIDsAsync(new Mall.Service.ContractModel.GetShopListByIDsRequest()
                {
                    shopIds = request.ShopIdList,
                    MallID = request.MallID
                });
                if(shopResult.Code == 1 && shopResult.Data != null && shopResult.Data.ShopList != null)
                {
                    foreach(var shopId in request.ShopIdList)
                    {
                        var shopItem = shopResult.Data.ShopList.Find(x => x.ShopID == shopId);
                        if (shopItem != null)
                        {
                            shopItems.Add(new ShopItem()
                            {
                                ShopID = shopItem.ShopID,
                                ShopName = shopItem.Name
                            });
                        }
                    }
                }
            }
            catch
            {

            }
            try
            {
                var cmsUserResult = AuthAPIClient.GetInstance.GetUserListByMID(new MPUserIdentity.ContractModel.GetUserListByMIDParam()
                {
                    MallID = request.MallID,
                    identityType = new List<int>() { 2 },
                    Status = 1,
                    PageIndex = 1,
                    PageSize = 99999
                });
                if (cmsUserResult.Code == MPUserIdentity.Code.CodeEnum.Success && cmsUserResult.Data != null && cmsUserResult.Data.TotalCount > 0)
                {
                    foreach(var cmsId in request.CmsUserIdList)
                    {
                        var cmsUser = cmsUserResult.Data.DataList.Find(x => x.ID == cmsId);
                        if(cmsUser != null)
                        {
                            groupCmsUserItems.Add(new GroupCmsUserItem()
                            {
                                CMSUserID = cmsUser.ID,
                                CMSUserName = cmsUser.Name
                            });
                        }
                    }
                }
            }
            catch
            {

            }
            #endregion

            var groupItem = new SalesAuditGroupItem()
            {
                ID = request.GroupID,
                MallID = request.MallID,
                GroupName = request.GroupName,
                ShopIdList = request.ShopIdList,
                ShopItemList = shopItems,
                CmsUserIdList = request.CmsUserIdList,
                CmsUserItemList = groupCmsUserItems,
                Status = 1,
                Remark = "",
                CreateTime = DateTime.Now,
                Creator = Identity.CMSUser.Name,
                CreatorID = Identity.CMSUser.ID,
                UpdateTime = DateTime.Now,
                Updator = Identity.CMSUser.Name,
                UpdatorID = Identity.CMSUser.ID
            };
            if (request.GroupID > 0)
            {
                var groupModel = await auditGroupItemRepo.GetAsync(request.GroupID);
                if (groupModel != null )
                {
                    if (groupModel.MallID != request.MallID)
                    {
                        return Json(new { success = false, mess = "分组与商场不匹配" });
                    }
                    var updateItem = await auditGroupItemRepo.SalesAuditGroupEdit(item: groupItem);
                    if(updateItem != null && updateItem.ID > 0)
                    {
                        await auditGroupItemLogRepo.InsertAsync(new SalesAuditGroupItemLog()
                        {
                            ItemID = updateItem.ID,
                            MallID = updateItem.MallID,
                            CreateTime = DateTime.Now,
                            Creator = Identity.CMSUser.Name,
                            CreatorID = Identity.CMSUser.ID,
                            GoupJson = groupModel.ToJson()
                        });

                        return Json(new { success = true, mess = "修改成功" });
                    }
                    return Json(new { success = false, mess = "修改失败" });
                }
                else
                {
                    return Json(new { success = false, mess = "分组ID不正确" });
                }
            }
            else
            {
                await auditGroupItemRepo.InsertAsync(groupItem);
                return Json(new { success = true, mess = "新增成功" });
            }
        }

        public async Task<JsonResult> SalesGroupDel(SalesAuditGroupDelRequest request)
        {
            var groupModel = await auditGroupItemRepo.GetAsync(request.GroupID);
            if(groupModel == null || groupModel.ID < 1)
            {
                return Json(new { success = false, mess = "分组数据不存在" });
            }
            if (groupModel.MallID != request.MallID)
            {
                return Json(new { success = false, mess = "分组与商场不匹配" });
            }
            var updateItem = await auditGroupItemRepo.SalesAuditGroupDel(request.GroupID);
            if (updateItem != null && updateItem.ID > 0)
            {
                await auditGroupItemLogRepo.InsertAsync(new SalesAuditGroupItemLog()
                {
                    ItemID = updateItem.ID,
                    MallID = updateItem.MallID,
                    CreateTime = DateTime.Now,
                    Creator = Identity.CMSUser.Name,
                    CreatorID = Identity.CMSUser.ID,
                    GoupJson = groupModel.ToJson()
                });

                return Json(new { success = true, mess = "删除成功" });
            }
            return Json(new { success = false, mess = "修改失败" });
        }

        [HttpPost]
        public async Task<ActionResult> GetDataByIds(string ids,long mallID,long shopID)
        {
            if (string.IsNullOrEmpty(ids))
            {
                return Json(new { success = false, err = "请选择数据" });
            }
            List<long> idlist = new List<long>();

            try
            {
                idlist = ids.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
            }
            catch
            {
                return Json(new { success = false, err = "请选择数据" });
            }
            var list = await SalesDataBusiness.GetSalesDataModels(mallID: mallID, shopId: shopID, idList: idlist);
            ViewBag.SalesDataList = list;
            return PartialView("AuditManageListView",list);
        }

        [HttpPost]
        public async Task<JsonResult> GetDataById(long id,long mallID, long shopID)
        {
            var data =await SalesDataBusiness.GetSalesDataModel(shopId: shopID, id: id);
            if(data == null || data.ID < 1)
            {
                return Json(new { success = false, mess = "审核数据不存在" });
            }
            if(data.MallID != mallID)
            {
                return Json(new { success = false, mess = "审核数据商场不匹配" });
            }
            if (data.ShopID != shopID)
            {
                return Json(new { success = false, mess = "审核数据商场不匹配" });
            }
            return Json(new { success = true, data = data });
        }
        /// <summary>
        /// 批量审核
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mallName"></param>
        /// <param name="shopId"></param>
        /// <param name="incomeDate"></param>
        /// <param name="status"></param>
        /// <param name="reason"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataApprove)]
        public async Task<JsonResult> AuditApprove(long mallId, string mallName, long shopId, DateTime incomeDate, ApproveStatus status, string reason)
        {
            try
            {
                await SalesDataBusiness.ApproveByDayAsync(mallId, mallName, shopId, incomeDate, status, reason, Identity.CMSUser.ID, Identity.CMSUser.Name);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        #endregion

    }
}