using MallCoo.Framework.MongoDB;
using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.Enum;
using Mc.Content.MP.Business.Sales;
using Mc.Content.MP.ClientApp.WebSite.Util;
using Mc.Content.MP.Repository.Base;
using Mc.Content.MP.Repository.Sales;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Mc.Content.ViewModel.Sales;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.MP.WebSite.Areas.Sales.Controllers
{
    /// <summary>
    /// 销售-销售数据
    /// </summary>
   [Area("Sales")]
    public class SalesDataController : BaseController
    {
        private ExportExcelRepo exportExcelRepo = RepositoryContainer.Resolve<ExportExcelRepo>();

        private static SalesDataRepo SalesDataRepository
        {
            get
            {
                return RepositoryContainer.Resolve<SalesDataRepo>();
            }
        }
        private static SalesDataRecordRepo salesDataRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SalesDataRecordRepo>();
            }
        }

        #region for test

        public async Task<ActionResult> Add()
        {
            var flag=await SalesDataBusiness.InsertAsync();

            return Content(flag?"success":"failure");
        }

        #endregion


        /// <summary>
        /// 商户数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SalesDataList)]
        public ActionResult List(long mallID)
        {

            return View();
        }

        /// <summary>
        /// 商户数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SalesDataList)]
        public PartialViewResult ListView(long mallID, long shopID,string shopName, DateTime startTime, DateTime endTime)
        {
            var list = SalesDataBusiness.GetListByShop(mallID, shopID, startTime, endTime);

            ViewBag.ShopID = shopID;
            ViewBag.ShopName = shopName;

            return PartialView(list);
        }

        [CheckPermission(PermissionList.SalesDataList)]
        public ActionResult ListDetal(long mallId, long shopId,DateTime ?incomeDate)
        {
            Tuple<long, DateTime,long> tu = new Tuple<long, DateTime,long>( mallId,  incomeDate.Value, shopId);
            return View(tu);
        }

        [HttpPost]
        [CheckPermission(PermissionList.SalesDataList)]
        public async Task<ActionResult> ListDetallView(long mallId, long ?shopID, DateTime ?incomeDate, int pageIndex, int pageSize,string jsFunc = "")
        {
            var list = SalesDataBusiness.GetListAsync(mallId, shopID, incomeDate, incomeDate, pageIndex:pageIndex, pageSize:pageSize);
            var count = SalesDataBusiness.GetCountAsync(mallId, shopID, incomeDate, incomeDate);
            await Task.WhenAll(list, count);
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
            return PartialView(list.Result);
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
        [CheckPermission(PermissionList.SalesDataList)]
        public async Task<PartialViewResult> ListViewV1(long mallID, long? shopID, DateTime? startTime, DateTime? endTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = SalesDataBusiness.GetListAsync(mallID, shopID, startTime, endTime, pageIndex: pageIndex, pageSize: pageSize);
            var count = SalesDataBusiness.GetCountAsync(mallID, shopID, startTime, endTime);

            await Task.WhenAll(list, count);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");

            return PartialView(list.Result);
        }


        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataApprove)]
        public async Task<JsonResult> Approve(long mallId, string mallName,long shopId, DateTime incomeDate,ApproveStatus status,string reason)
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

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataEdit)]
        public async Task<JsonResult> Delete(long mallId,long shopId,DateTime incomeDate)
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
        /// 下载销售数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<JsonResult> ExportSalesData(long mallId, long ?shopId, DateTime? startTime, DateTime? endTime, ApproveStatus? status = null)
        {
            long count = await SalesDataBusiness.GetCountAsync(mallId, shopId, startTime, endTime, status: status);

            if (count > 0)
            {
                SalesDataViewModel vm = new SalesDataViewModel
                {
                    MallID = mallId,
                    ShopID = shopId,
                    StartTime = startTime,
                    EndTime = endTime,
                };

                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = mallId;
                exportexcel.ExportExcelType = ExportExcelType.SalesDataList;
                exportexcel.FilterExp = vm.ToJson();
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                try
                {
                    string folder = "Temp/Sales/";
                    int pagesize = 10000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                    var list = await SalesDataBusiness.GetListExportAsync(mallId, shopId, startTime, endTime,pageSize: pagesize, status: status);
                    if (list != null && list.Any())
                    {
                        //导出Excel文件
                        var title = "销售数据明细";
                        DateTime dt = DateTime.Now;
                        string filePath = Server.MapPath(folder + title + dt.ToString("yyyyMMddHHmmss") + "/");

                        string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetSalesDataDataTable(list), filePath, fileName);

                        var tempid = list[list.Count - 1].ID;

                        for (int i = 1; i < pagecount; i++)
                        {
                            var _list = await SalesDataBusiness.GetListExportAsync(mallId, shopId, startTime, endTime, pagesize, tempid);
                            if (_list != null && _list.Count() > 0)
                            {
                                var _uidlist = list.Select(x => x.ID).ToList();
                                int index = i + 1;
                                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + index + "].xls";
                                Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetSalesDataDataTable(_list), filePath, _fileName);

                                tempid = _list[_list.Count() - 1].ID;
                            }
                            else
                            {
                                break;
                            }
                        }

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
                                       
                            var url = uploadResult.Item2;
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


        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyList)]
        public async Task<JsonResult> GetListDetallsSales(long mallId, long Id)
        {
            if (mallId <= 0 || Id <= 0)
            {
                return Json(new { code = -1, msg = "参数错误" });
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
            return Json(new { code = 1, msg = "获取成功", data = phonts });
        }

        #region 同步上报数据
        [HttpPost]
        public async Task<JsonResult> UpdateSalesDataRecord()
        {
            var salesDataList = new List<SalesData>();
            var salesDataRecord = await salesDataRecordRepo.GetListAsync(sortExp:t=>t.SalesDataID, sortType:SortType.Descending,limit:3);

            int pageSize = 1000;
            for (int i = 1; i <= 9999999; i++)
            {
                if (salesDataRecord != null && salesDataRecord.Count > 0)
                {
                    salesDataList = await SalesDataRepository.GetListAsync(t => t.ID > 2431801, limit: pageSize, skip: (i - 1) * pageSize);
                }
                else
                {
                    salesDataList = await SalesDataRepository.GetListAsync(limit: pageSize, skip: (i - 1) * pageSize);
                }

                if (salesDataList != null && salesDataList.Count > 0)
                {
                    foreach (var item in salesDataList)
                    {
                        var entity = new SalesDataRecord()
                        {
                            SalesDataID = item.ID,
                            IncomeDate = item.IncomeDate,
                            IncomeAmount = item.IncomeAmount,
                            IncomeCount = item.IncomeCount,
                            CashTypeID = item.CashTypeID,
                            CashType = item.CashType,
                            ShopID = item.ShopID,
                            ShopName = item.ShopName,
                            MallID = item.MallID,
                            MallName = item.MallName,
                            Photos = item.Photos,
                            Status = item.Status,
                            ApproveStatus = item.ApproveStatus,
                            CreatorID = item.CreatorID,
                            Creator = item.Creator,
                            CreateTime = item.CreateTime,
                            ApproveTime = item.ApproveTime,
                            ApproverID = item.ApproverID,
                            Approver = item.Approver,
                            Reason = item.Reason,
                            UpdatorID = item.UpdatorID,
                            Updator = item.Updator,
                            UpdateTime = item.UpdateTime,
                            Remark = item.Remark,
                            BusinessStartTime = item.BusinessStartTime,
                            BusinessEndTime = item.BusinessEndTime
                        };
                        await salesDataRecordRepo.InsertAsync(entity);

                    }
                    

                }
                else {
                    break;
                }
            }
            
            

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateSalesDataRecordV2()
        {
            var salesDataList = new List<SalesData>();

            int pageSize = 1000;
            for (int i = 1; i <= 9999999; i++)
            {
                salesDataList = await SalesDataRepository.GetListAsync(t=>t.IncomeDate>= new DateTime(2021,3,1), limit: pageSize, skip: (i - 1) * pageSize);
                if (salesDataList != null && salesDataList.Count > 0)
                {
                    foreach (var item in salesDataList)
                    {
                        var entity = new SalesDataRecord()
                        {
                            SalesDataID = item.ID,
                            IncomeDate = item.IncomeDate,
                            IncomeAmount = item.IncomeAmount,
                            IncomeCount = item.IncomeCount,
                            CashTypeID = item.CashTypeID,
                            CashType = item.CashType,
                            ShopID = item.ShopID,
                            ShopName = item.ShopName,
                            MallID = item.MallID,
                            MallName = item.MallName,
                            Photos = item.Photos,
                            Status = item.Status,
                            ApproveStatus = item.ApproveStatus,
                            CreatorID = item.CreatorID,
                            Creator = item.Creator,
                            CreateTime = item.CreateTime,
                            ApproveTime = item.ApproveTime,
                            ApproverID = item.ApproverID,
                            Approver = item.Approver,
                            Reason = item.Reason,
                            UpdatorID = item.UpdatorID,
                            Updator = item.Updator,
                            UpdateTime = item.UpdateTime,
                            Remark = item.Remark,
                            BusinessStartTime = item.BusinessStartTime,
                            BusinessEndTime = item.BusinessEndTime
                        };
                        await salesDataRecordRepo.InsertAsync(entity);

                    }


                }
                else
                {
                    break;
                }
            }



            return Json(new { success = true });
        }

        #endregion

    }
}