using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.Enum;
using Mc.Content.MP.Business.Sales;
using Mc.Content.MP.ClientApp.WebSite.Util;
using Mc.Content.MP.Repository;
using Mc.Content.MP.Repository.Base;
using Mc.Content.MP.Repository.Sales;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using NPOI.SS.Formula.Functions;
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
            var res = await SalesDataBusiness.GetListV2Async(mallID, shopID, createStartTime, createEndTime, incomeStartTime, incomeEndTime, status, shopGroupID,  pageIndex: 1, pageSize: 999999999);

            if (res.Item2 > 0)
            {
                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = mallID;
                exportexcel.ExportExcelType = ExportExcelType.SalesDataList;
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                var index = 1;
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
                        if (!System.IO.Directory.Exists(filePath))
                        {
                            System.IO.Directory.CreateDirectory(filePath);
                        }
                        index = 2;
                        string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetSalesDataDailyV2ListDataTable(list), filePath, fileName);

                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                        {
                            index = 3;
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath(folder) + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                            if (!issure)
                            {
                                var itemDesc = "压缩文件出错";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            index = 4;
                            //删除临时导出目录
                            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                            {
                                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                            }
                            var downloadurl = AppDomain.CurrentDomain.BaseDirectory + folder + title + dt.ToString("yyyyMMddHHmmss") + ".zip";

                            //上传Oss
                            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(CommonBLL.UploadBasePath, "public", downloadurl);
                            index = 5;
                            if (System.IO.File.Exists(downloadurl))
                            {
                                System.IO.File.Delete(downloadurl); //上传成功后删除本地zip文件  
                            }
                            index = 6;
                            var url =uploadResult.Item2;
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, url));
                            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        }
                        else
                        {
                            index = 7;
                            var itemDesc = "生成失败，异常原因：【服务器异常】";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = itemDesc });
                        }
                    }
                    else
                    {
                        index = 8;
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                catch (Exception ex)
                {
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                    return JsonResult(new { success = false, mess = index + "导出失败，请重试"+ex.Message });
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
    }
}