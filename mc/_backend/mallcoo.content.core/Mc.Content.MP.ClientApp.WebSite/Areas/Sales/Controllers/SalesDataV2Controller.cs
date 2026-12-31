using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.Content.Entity;
using Mc.Content.MP.Business.Sales;
using Mc.Content.MP.ClientApp.WebSite.Util;
using Mc.Content.MP.Repository;
using Mc.Content.MP.Repository.Base;
using Mc.Content.MP.Repository.Shop;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Mc.Content.ViewModel.Sales;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Mc.Content.MP.WebSite.Areas.Sales.Controllers
{
    [Area("Sales")]
    public class SalesDataV2Controller : BaseController
    {
        private static ShopRepo shopRepository
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        } 
        private static ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }
        private static SPMallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SPMallConfigRepo>();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.SalesDataV2List)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public ActionResult List()
        {

            return View();
        }

        /// <summary>
        /// 获取商户上报状态统计数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<PartialViewResult> ListView(long mallID, DateTime startTime, DateTime endTime, string jsFunc, int? reportStatus, int pageIndex = 1, int pageSize = 10)
        {
            var res = await SalesDataBusiness.GetReportedShop(mallID, startTime, endTime, reportStatus, pageIndex, pageSize);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)res.Item2, jsFunc + "({0})");
            return PartialView(res.Item1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.SalesDataV2DataList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> DataList(long mallID)
        {
            var shopGroupList = await SalesShopGroupBusiness.GetListAsync(mallID, 1, 99999);
            var mallConfig = await mallConfigRepo.GetAsync(mallID);
            ViewBag.ShopGroupList = shopGroupList;
            ViewBag.IsSalesShopGroup = mallConfig != null ? mallConfig.IsSalesShopGroup : false;

            return View();
        }

        /// <summary>
        /// 上报状态总览数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<PartialViewResult> DataListView(long mallID, DateTime startTime, DateTime endTime, string jsFunc, long? shopID, long? shopGroupID, int pageIndex = 1, int pageSize = 10)
        {
            List<long> shopIDList = null;
            if (shopGroupID.HasValue)
            {
                shopIDList = await SalesShopGroupBusiness.GetShopIDList(shopGroupID.Value);
            }
            var shopRes = await shopRepository.GetShopListAsync(mallID, shopID, shopIDList,pageIndex, pageSize);
            var res = await SalesDataBusiness.GetReportedShopByIncomeDate(mallID, shopID, startTime, endTime, shopIDList);
            ViewBag.StartTime = startTime;
            ViewBag.EndTime = endTime;
            ViewBag.SalesDatas = res;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)shopRes.Item2, jsFunc + "({0})");

            return PartialView(shopRes.Item1);
        }

        #region 导出

        /// <summary>
        /// 上报状态统计数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="reportStatus"></param>
        /// <returns></returns>
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<JsonResult> ExportSalesDataV2List(long mallID,DateTime startTime, DateTime endTime, int? reportStatus)
        {
            var res = await SalesDataBusiness.GetReportedShop(mallID, startTime, endTime, reportStatus, 1, 99999999);

            if (res.Item2 > 0)
            {
                SalesDataViewModel vm = new SalesDataViewModel
                {
                    MallID = mallID,
                    StartTime = startTime,
                    EndTime = endTime,
                };

                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = mallID;
                exportexcel.ExportExcelType = ExportExcelType.SalesDataList;
                exportexcel.FilterExp = vm.ToJson();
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
                        string filePath = Server.MapPath("~" + folder + title + dt.ToString("yyyyMMddHHmmss") + "/");

                        string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetSalesDataV2ListDataTable(list), filePath, fileName);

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

        public async Task<JsonResult> ExportSalesDataV2DataList(long mallID,int type, DateTime startTime, DateTime endTime, long? shopGroupID, long? shopID)
        {
            List<long> shopIDList = null;
            if (shopGroupID.HasValue)
            {
                shopIDList = await SalesShopGroupBusiness.GetShopIDList(shopGroupID.Value);
            }
            var shopRes = await shopRepository.GetShopListAsync(mallID, shopID, shopIDList, 1, 9999999);
            var saleData = await SalesDataBusiness.GetReportedShopByIncomeDate(mallID, shopID, startTime, endTime, shopIDList);

            if (shopRes.Item2 > 0)
            {
                SalesDataViewModel vm = new SalesDataViewModel
                {
                    MallID = mallID,
                    StartTime = startTime,
                    EndTime = endTime,
                };

                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = mallID;
                exportexcel.ExportExcelType = ExportExcelType.SalesDataList;
                exportexcel.FilterExp = vm.ToJson();
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                try
                {
                    string folder = "Temp/Sales/";
                    int pagesize = 10000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(shopRes.Item2) / pagesize));
                    var list = shopRes.Item1;
                    if (list != null && list.Any())
                    {
                        //导出Excel文件
                        var title = "销售数据上报状态统计";
                        DateTime dt = DateTime.Now;
                        string filePath = Server.MapPath("~" + folder + title + dt.ToString("yyyyMMddHHmmss") + "/");

                        string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetSalesDataV2DataListDataTable(list, saleData, startTime, endTime, type), filePath, fileName);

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

                            var url =  uploadResult.Item2;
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
    }
}