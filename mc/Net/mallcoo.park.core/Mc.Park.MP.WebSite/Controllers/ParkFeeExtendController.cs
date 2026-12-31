using ICSharpCode.SharpZipLib.Zip;
using Mallcoo.Web.Upload.Lib;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Service.ContractModel;
//using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Mongo;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.Business;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Filter;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class ParkFeeExtendController : BaseController
    {
        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        //private static MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static ParkFeeOrderRepo parkFeeOrderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        private static ParkFeeInvoiceRepo parkFeeInvoiceRepo = RepositoryContainer.Resolve<ParkFeeInvoiceRepo>();
        private static ParkFeeOrderLogRepo parkFeeOrderLogRepo = RepositoryContainer.Resolve<ParkFeeOrderLogRepo>();
        private static ParkFeeOrderLogRepo_Backup parkFeeOrderLogRepo_Backup = RepositoryContainer.Resolve<ParkFeeOrderLogRepo_Backup>();
        private static ParkFeeRefundOrderRepo parkFeeRefundOrderRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderRepo>();
        private static ParkFeeRefundOrderLogRepo parkFeeRefundOrderLogRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderLogRepo>();
        private static ParkFeeRefundOrderLogRepo_Backup parkFeeRefundOrderLogRepo_Backup = RepositoryContainer.Resolve<ParkFeeRefundOrderLogRepo_Backup>();
        private static ParkDiscountSettingRepo parkDiscountSettingRepo = RepositoryContainer.Resolve<ParkDiscountSettingRepo>();
        private static ParkFeeInvoiceSetRepo parkFeeInvoiceSetRepo = RepositoryContainer.Resolve<ParkFeeInvoiceSetRepo>();
        private static VerSionConfigRepo verSionConfigRepo = RepositoryContainer.Resolve<VerSionConfigRepo>();
        private static ParkFeeOrderRepoAsync_ES parkFeeOrderRepoAsync_ES = RepositoryContainer.Resolve<ParkFeeOrderRepoAsync_ES>();
        private string connStringHidden = DBConfig.ParkHidden.ConnString;
        private static UserAuthInfoRepo userAuthInfoRepo = RepositoryContainer.Resolve<UserAuthInfoRepo>();
        private static DiscountSettingRepo discountSettingRepo = RepositoryContainer.Resolve<DiscountSettingRepo>();
        private static UserAuthInfoHiddenRepo userAuthInfooHiddenRepo = RepositoryContainer.Resolve<UserAuthInfoHiddenRepo>();
        private static MainParkFeeOrderRepo mainParkFeeOrderRepo = RepositoryContainer.Resolve<MainParkFeeOrderRepo>();
        private static ParkInvoiceCenterRepo parkInvoiceCenterRepo = RepositoryContainer.Resolve<ParkInvoiceCenterRepo>();
        private string connStringHistory = DBConfig.ParkHistory.ConnString;

        private readonly int MaxYear = 2019;
        private async Task<Dictionary<string, ParkDiscountSetting>> GetDiscountSetting()
        {
            Dictionary<string, ParkDiscountSetting> dic = new Dictionary<string, ParkDiscountSetting>();
            try
            {
                List<string> parkIDList = new List<string>();
                var parkList = await parkRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Enum.Status.Normal);
                if (parkList != null)
                {
                    parkIDList = parkList.Select(x => x.ID.ToString()).ToList();
                }
                #region 获取优惠核心相关配置，数据库访问

                List<GetDiscountSettingListModel> discountSettingModelList = new List<GetDiscountSettingListModel>();
                var discountSettingList = await discountSettingRepo.GetListForOrder(Identity.MallID, 0, "", true);
                if (discountSettingList?.Count > 0)
                {
                    discountSettingList.ForEach(item =>
                    {
                        discountSettingModelList.Add(new GetDiscountSettingListModel()
                        {
                            IsStandard = item.IsStandard,
                            DiscountName = item.DiscountName,
                            QueryUrl = item.QueryUrl,
                            DeductUrl = item.DeductUrl,
                            RollbackUrl = item.RollbackUrl,
                            IsOpen = item.IsOpen,
                            OrderRecord = item.OrderRecord,
                            SortWeight = item.SortWeight,
                            BackUrl = item.BackUrl,
                            BusiType = item.BusiType,
                            BusiID = item.BusiID,
                            DiscountType = item.DiscountType
                        });
                    });
                    foreach (var item in discountSettingModelList.OrderByDescending(x => x.IsStandard).ThenByDescending(x => x.SortWeight))
                    {
                        if (item.OrderRecord != null && !dic.Keys.Contains(item.OrderRecord) && parkIDList.Contains(item.BusiID))
                        {
                            dic[item.OrderRecord] = new ParkDiscountSetting()
                            {
                                OrderRecord = item.OrderRecord,
                                DiscountName = item.DiscountName,
                                IsStandard = item.IsStandard,
                                PID = (string.IsNullOrWhiteSpace(item.BusiID) ? 0 : long.Parse(item.BusiID)),
                                DiscountType = item.DiscountType
                            };
                        }
                    }
                }

                #endregion

                #region 客户端访问

                //var res = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.GetDiscountSettingList(new GetDiscountSettingListRequest
                //{
                //    MallID = Identity.MallID,
                //    BusiType = 0,
                //    BusiID = ""
                //});
                //if (res.Code == 1)
                //{
                //    var data = res.Data.Where(x => x.IsOpen);
                //    foreach (var item in data.OrderByDescending(x => x.IsStandard).ThenByDescending(x => x.SortWeight))
                //    {
                //        if (item.OrderRecord != null && !dic.Keys.Contains(item.OrderRecord) && parkIDList.Contains(item.BusiID))
                //        {
                //            dic[item.OrderRecord] = new ParkDiscountSetting()
                //            {
                //                OrderRecord = item.OrderRecord,
                //                DiscountName = item.DiscountName,
                //                IsStandard = item.IsStandard,
                //                PID = (string.IsNullOrWhiteSpace(item.BusiID) ? 0 : long.Parse(item.BusiID))
                //            };
                //        }
                //    }
                //}

                #endregion
            }
            catch (Exception ex)
            {

            }
            return dic;
        }

        public const string ExportFail = "ExportFail";

        /// <summary>
        /// 停车场缴费订单列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [MallPermission]
        public async Task<ActionResult> List()
        {
            //获取版本信息            
            //var verSionConfig = await verSionConfigRepo.GetAsync(x => x.MallID == Identity.MallID);
            //if (verSionConfig != null && verSionConfig.OpenEs)
            //{
            //    var data = new { MallID = Identity.MallID, GroupID = 6 };
            //    Response.Redirect(Url.Action("List_ES", "ParkFeeExtend", data));
            //}
            //var mall = mallRepo.Get(Identity.MallID);
            //ViewData["isGroup"] = mall != null && mall.GroupID.HasValue; //判断是否是集团
            //ViewBag.ParkList = await parkRepo.GetListAsync(x => x.MallID == Identity.MallID);


            //获取版本信息            
            var isOpenES = await ConfigController.getGlobalESOpenStatus();
            ViewBag.isOpenES = isOpenES;

            ViewBag.dic = await GetDiscountSetting();

            ViewBag.Message = (HttpContext.Request.Cookies[ExportFail] == null ? "" : HttpContext.Request.Cookies[ExportFail]);
            HttpContext.Response.Cookies.Delete(ExportFail,new CookieOptions { Expires= DateTime.Now.AddYears(-30) });

            return View();
        }

        /// <summary>
        /// 停车场订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="plateNo"></param>
        /// <param name="phoneNo"></param>
        /// <param name="OrderTradeNo"></param>
        /// <param name="PaymentPlatformTradeNo"></param>
        /// <param name="FeeID"></param>
        /// <param name="PayChannel"></param>
        /// <param name="PayType"></param>
        /// <param name="OrderStatus"></param>
        /// <param name="ParkDiscountStatus"></param>
        /// <param name="ParkRefundStatus"></param>
        /// <param name="ParkOrderStatus"></param>
        /// <param name="rights"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task<ActionResult> ListView(long? mallID, DateTime? startTime, DateTime? endTime, string plateNo = "", string barcode = "", string phoneNo = "", string OrderTradeNo = ""
            , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
            , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            if (mallID.HasValue && !CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID.Value, Identity.CMSUser))
            {
                ViewBag.dic = await GetDiscountSetting();
                return View();
            }
            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            //var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = phoneNo });
            //if (userList.Code == 1 && userList.Data != null)
            //{
            //    userId = userList.Data.ID;
            //}
            if (!(startTime.HasValue && endTime.HasValue))
            {
                //两个时间必须都得有值
                ViewBag.ParkFeeOrderList = null;
                ViewBag.pager = "";
                ViewBag.pageSize = 0;

                ViewBag.dic = await GetDiscountSetting();
                return View();
            }
            //因为一年一个表，所以最多只需要查两张表，需要确定查哪两张表。
            //如果只要查一张，则用原来的接口即可支持
            List<string> yearList = new List<string>();
            bool isOneCollection = false;
            GetCollectionName(startTime.Value, endTime.Value, out yearList, out isOneCollection);
            string tablePre = "ParkFeeOrder";
            if (yearList == null || yearList.Count == 0)
            {
                //两个时间必须都得有值
                ViewBag.ParkFeeOrderList = null;
                ViewBag.pager = "";
                ViewBag.pageSize = 0;

                ViewBag.dic = await GetDiscountSetting();
                return View();
            }
            List<ParkFeeOrder> parkFeeOrderListHandle = new List<ParkFeeOrder>();
            if (isOneCollection)
            {//如果只有一张表的话,和原先的逻辑相同，其实大部分的查询都是一张表
                ParkFeeOrderNewRepo newParkFeeOrderRepo = new ParkFeeOrderNewRepo(tablePre + yearList[0]);
                var parkFeeOrderList = await newParkFeeOrderRepo.GetList_Extend(mallIds: mallIds, startTime: startTime, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                    , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                    , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId, pageIndex: pageIndex, pageSize: pageSize);
                var count = await newParkFeeOrderRepo.GetCount_Extend(mallIds: mallIds, startTime: startTime, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                    , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                    , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId);
                var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

                ViewBag.ParkFeeOrderList = parkFeeOrderList;
                ViewBag.pager = pager;
                ViewBag.pageSize = pageSize;
                parkFeeOrderListHandle = parkFeeOrderList;
            }
            else if (yearList.Count >= 2)
            {
                //如果是两张表，则需要分为三种情况
                //1、只需要查第一张表
                //2、两张表各一半
                ParkFeeOrderNewRepo newParkFeeOrderRepo1 = new ParkFeeOrderNewRepo(tablePre + yearList[1]);//大年份,大年份的开始时间需要修改，因为跨年了
                ParkFeeOrderNewRepo newParkFeeOrderRepo2 = new ParkFeeOrderNewRepo(tablePre + yearList[0]);//小年份，小年份的结束时间需要修改，因为跨年了
                //注意开始和结束时间改变了
                DateTime firstStart = DateTime.Parse(string.Format("{0}-01-01 00:00:00", yearList[1] == "" ? MaxYear.ToString() : yearList[1]));
                DateTime sendcondEnd = DateTime.Parse(string.Format("{0}-12-31 23:59:59", yearList[0] == "" ? MaxYear.ToString() : yearList[0]));
                var count1 = await newParkFeeOrderRepo1.GetCount_Extend(mallIds: mallIds, startTime: firstStart, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                    , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                    , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId);
                var count2 = await newParkFeeOrderRepo2.GetCount_Extend(mallIds: mallIds, startTime: startTime, endTime: sendcondEnd, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                    , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                    , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId);

                var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count1 + (int)count2, jsFunc + "({0})");

                int currentCount = pageSize * pageIndex;
                int diffrence = 0;
                int status = GetPageStatus(currentCount, (int)count1, (int)count2, pageSize, out diffrence);
                List<ParkFeeOrder> parkFeeOrderList = new List<ParkFeeOrder>();
                switch (status)
                {
                    case 0:
                        parkFeeOrderList = await newParkFeeOrderRepo1.GetList_Extend(mallIds: mallIds, startTime: firstStart, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                    , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                    , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId, pageIndex: pageIndex, pageSize: pageSize);

                        break;
                    case 1:
                        parkFeeOrderList = await newParkFeeOrderRepo1.GetList_Extend(mallIds: mallIds, startTime: firstStart, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                    , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                    , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId, pageIndex: pageIndex, pageSize: pageSize);

                        if (diffrence > 0)
                        {
                            //第二张需要修改pageindex ,pagesize来达到目的
                            var parkFeeOrderListSencond = await newParkFeeOrderRepo2.GetList_Extend(mallIds: mallIds, startTime: startTime, endTime: sendcondEnd, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                        , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                        , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId, pageIndex: 1, pageSize: diffrence);
                            if (parkFeeOrderListSencond != null && parkFeeOrderListSencond.Count > 0)
                            {
                                parkFeeOrderList.AddRange(parkFeeOrderListSencond);
                            }
                        }

                        break;
                    case 2:
                        int newPageIndex = pageIndex - (int)count1 / pageSize;//其实PageIndex不重要，PageIndex是为了计算Skip的，所以只要计算Skip就行
                        int skip = ((newPageIndex - 2) <= 0 ? 0 : (newPageIndex - 2)) * pageSize + diffrence;//因为diffrence本身就占一页，所以前面要减2,但得防止前面正好整页的情况 ，这种情况是diffrence=0,newPageIndex=1
                        parkFeeOrderList = await newParkFeeOrderRepo2.GetListBySkip(mallIds: mallIds, startTime: startTime, endTime: sendcondEnd, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                    , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                    , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId, pageIndex: newPageIndex, pageSize: pageSize, skip: skip);

                        break;
                }
                ViewBag.ParkFeeOrderList = parkFeeOrderList;
                ViewBag.pager = pager;
                ViewBag.pageSize = pageSize;
                parkFeeOrderListHandle = parkFeeOrderList;
            }
            // 获取发票配置
            var set = await parkFeeInvoiceSetRepo.GetModel(Identity.MallID);
            #region 处理
            if (parkFeeOrderListHandle.Count > 0)
            {
              
                if (set != null && set.InvoiceType == InvoiceType.Electronic)
                {
                    for (int i = 0; i < parkFeeOrderListHandle.Count; i++)
                    {
                        var itemOrder = parkFeeOrderListHandle[i];
                        if (itemOrder.InvoiceStatus.HasValue && itemOrder.InvoiceStatus.Value == InvoiceStatesType.Success)
                        {
                            continue;
                        }
                        try
                        {
                            if (!string.IsNullOrWhiteSpace(itemOrder.InvoiceOrderNo))
                            {
                                var request = new InvoiceCenter.ClientApp.Service.ContractModel.QueryInvoiceOrderRequest()
                                {
                                    MallID = itemOrder.MallID,
                                    UID = itemOrder.UID,
                                    InvoiceOrderNo = itemOrder.InvoiceOrderNo
                                };
                                var res = await Mc.InvoiceCenter.Client.APIClient.GetInstance.QueryInvoiceOrderAsync(request);
                                if (res.Code == 1)
                                {
                                    var tempStatus = res.Data.InvoiceStatus;
                                    int status = (int)tempStatus;
                                    if (itemOrder.InvoiceStatus != (Enum.InvoiceStatesType)status)
                                    {
                                        itemOrder.InvoiceStatus = (Enum.InvoiceStatesType)status;
                                        // 对应订单进行更新
                                        try
                                        {
                                            await mainParkFeeOrderRepo.FindOneAndUpdateAsync(y => y.ID == itemOrder.ID, y => y.Set(m => m.InvoiceStatus, itemOrder.InvoiceStatus), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                        }
                                        catch (Exception ex) { ViewBag.ErrorMessage = ex.Message; }
                                        // 发票订单需要更新,需要加索引后开启
                                        //try
                                        //{
                                        //    await parkInvoiceCenterRepo.FindOneAndUpdateAsync(y => y.MallID == itemOrder.MallID && y.InvoiceOrderNo == itemOrder.InvoiceOrderNo, y => y.Set(m => m.InvoiceStatus, itemOrder.InvoiceStatus), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                        //}
                                        //catch {  }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    ViewBag.ParkFeeOrderList = parkFeeOrderListHandle;
                }
            }
            #endregion
            ViewBag.invoiceSet = set;

            ViewBag.dic = await GetDiscountSetting();
            return View();
        }

        /// <summary>
        /// 
        /// <summary>
        /// 0|只从第一张表中查，1|两张表合并，2|从第二张表中查
        /// 获取当前页码的状态，只从两张表合并的情况来判断
        /// </summary>
        /// <param name="currentCount">当前页面情况</param>
        /// <param name="firstTableCount">第一张表查出的条数</param>
        /// <param name="secondTableCount">第二张表查出的条数</param>
        /// <param name="pageCount">页码数</param>
        /// <param name="difference">第二张表需要补充的差值</param>
        /// <returns></returns>
        public int GetPageStatus(int currentCount ,int firstTableCount , int secondTableCount, int pageCount,out int difference)
        {
            int status = 0;
            difference = pageCount - firstTableCount % pageCount;
            if (currentCount <= firstTableCount)
            {
                status = 0;
            }
            else if (currentCount < firstTableCount + pageCount)
            {
                status = 1;
            }
            else
            {
                status = 2;
            }
            return status;
        }
        /// <summary>
        /// 获取CollectionName，同时确定是否是只有一个表名
        /// 因为最新的表是包含2019和2020年数据，所以等以后如果2019年数据备份出去以后只需要更改该函数即可
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="yearList"></param>
        /// <param name="IsOneCollection"></param>
        public void GetCollectionName(DateTime startTime,DateTime endTime,out List<string> yearList,out bool IsOneCollection)
        {
            yearList = new List<string>();
            IsOneCollection = true;
            if (startTime > endTime)
            {
                return;
            }
            int yearMin = startTime.Year;
            int yearMax = endTime.Year;
            if (yearMin == yearMax || yearMin >= MaxYear)
            {
                IsOneCollection = true;
            }
            else
            {
                IsOneCollection = false;
            }
            for (int i = yearMin; i <= yearMax; i++)
            {
                if (i >= MaxYear)
                {
                    if (!yearList.Exists(x => x == ""))
                    {
                        yearList.Add("");//最新的表是不需要带后缀
                    }
                }
                else
                {
                    yearList.Add(i.ToString());
                }
            }
        }
        /// <summary>
        /// 停车场缴费订单列表 ES
        /// </summary>
        /// <param name="isES">地址加上参数强制不跳转</param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task<ActionResult> List_ES(string isES)
        {
            //获取版本信息            
            var verSionConfig = await verSionConfigRepo.GetAsync(x => x.MallID == Identity.MallID);
            if (!(verSionConfig != null && verSionConfig.OpenEs))
            {
                var data = new { MallID = Identity.MallID, GroupID = 6 };
                if (string.IsNullOrWhiteSpace(isES))
                {
                    Response.Redirect(Url.Action("List", "ParkFeeExtend", data));
                }
            }
            ViewBag.dic = await GetDiscountSetting();

            ViewBag.Message = (HttpContext.Request.Cookies[ExportFail] == null ? "" : HttpContext.Request.Cookies[ExportFail]);
            HttpContext.Response.Cookies.Delete(ExportFail,new CookieOptions { Expires= DateTime.Now.AddYears(-30) });

            return View();
        }

        /// <summary>
        /// 停车场订单列表 ES 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="plateNo"></param>
        /// <param name="phoneNo"></param>
        /// <param name="OrderTradeNo"></param>
        /// <param name="PaymentPlatformTradeNo"></param>
        /// <param name="FeeID"></param>
        /// <param name="PayChannel"></param>
        /// <param name="PayType"></param>
        /// <param name="OrderStatus"></param>
        /// <param name="ParkDiscountStatus"></param>
        /// <param name="ParkRefundStatus"></param>
        /// <param name="ParkOrderStatus"></param>
        /// <param name="rights"></param>
        /// <param name="orderRecords"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task<ActionResult> ListView_ES(long? mallID, DateTime? startTime, DateTime? endTime, string plateNo = "", string barcode = "", string phoneNo = "", string OrderTradeNo = ""
           , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
           , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", string jsFunc = "", int pageIndex = 1, int pageSize = 10, long pageID = 0, PageType pageType = PageType.HomePage)
        {
            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            //var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = phoneNo });
            //if (userList.Code == 1 && userList.Data != null)
            //{
            //    userId = userList.Data.ID;
            //}
            long count = 0;
            List<ParkFeeOrder> parkFeeOrderList = new List<ParkFeeOrder>();

            var item = await parkFeeOrderRepoAsync_ES.GetList(mallId: mallIds[0], startTime: startTime, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
               , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
               , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId, pageIndex: pageIndex, pageSize: pageSize, pageID: pageID, pageType: pageType);
            parkFeeOrderList = item.Item1;
            count = item.Item2;

            long prevPageID = 0;
            long nextPageID = 0;
            if (parkFeeOrderList?.Count > 0)
            {
                prevPageID = parkFeeOrderList.Max(x => x.ID);
                nextPageID = parkFeeOrderList.Min(x => x.ID);
            }

            //var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            var pager = new Pager().GetJumperForAjaxNoNumber(pageIndex, pageSize, count
              , prevPageID.ToString(), nextPageID.ToString(), jsFunc + "({0},{1},{2})");

            ViewBag.ParkFeeOrderList = parkFeeOrderList;
            ViewBag.pager = pager;
            ViewBag.pageSize = pageSize;

            ViewBag.invoiceSet = await parkFeeInvoiceSetRepo.GetModel(Identity.MallID);

            ViewBag.dic = await GetDiscountSetting();
            return View();
        }


        OperationLogRepo operationLogRepo = new OperationLogRepo();

        [HttpPost]
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task<JsonResult> ChangeInvoiceStatus(string formData)
        {
            var flag = true;
            try
            {
                string tablePre = "ParkFeeOrder";
                if (!string.IsNullOrEmpty(formData))
                {
                    var order = JsonConvert.DeserializeObject<Entity.ParkFeeOrder>(HttpUtility.UrlDecode(formData), settings);
                    string tableName = "";
                    if (order.CreateTime.Year != DateTime.Now.Year)
                    {
                        tableName = order.CreateTime.ToString("yyyy");
                    }
                    ParkFeeOrderNewRepo newParkFeeOrderRepo = new ParkFeeOrderNewRepo(tablePre + tableName);
                    var item = await newParkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == order.OrderTradeNo);
                    if (item != null)
                    {
                        if (item.InvoiceStatus.HasValue && item.InvoiceStatus == InvoiceStatesType.Success)
                        {
                            return Json(new
                            {
                                success = !flag,
                                err = "数据信息同步中，请稍后再试"
                            });
                        }

                        // 记录一个操作记录
                        await operationLogRepo.InsertAsync(new OperationLog()
                        {
                           ContentBefore = JsonConvert.SerializeObject(item),
                           ContentAfter = InvoiceStatesType.Success,
                           MallID = item.MallID,
                            OperationType = 2,
                            TableName = tablePre + tableName,
                            OperatingID = Identity.CMSUser.ID,
                            OperatingName = Identity.CMSUser.Name,
                            OperatingTime = DateTime.Now,
                        });
                        // 手动开票，GUID
                        string invoiceOrderNo = item.InvoiceOrderNo;
                        // 获取发票配置
                        //var set = await parkFeeInvoiceSetRepo.GetModel(item.MallID);
                        //if (string.IsNullOrWhiteSpace(invoiceOrderNo))
                        //{
                            //invoiceOrderNo = item.ID.ToString();// 用订单id
                            //double totalPrice = item.OrderPrice;
                            //List<long> orderIDs = new List<long>();
                            //orderIDs.Add(item.ID);
                            //List<string> orderList = new List<string>();
                            // 新增开票记录
                        //    if (set.InvoiceType == InvoiceType.Electronic)
                        //    {
                        //        #region
                        //        orderList.Add(item.OrderTradeNo);
                        //        ParkInvoiceCenter model = new ParkInvoiceCenter();
                        //        model.MallID = item.MallID;
                        //        model.OrderIDs = orderIDs;
                        //        model.OrderNos = orderList;
                        //        model.ApplicantID = item.UID;
                        //        model.ApplyUUID = item.UUID;
                        //        model.CreateTime = DateTime.Now;
                        //        model.InvoiceStatus = InvoiceStatesType.Success;
                        //        model.BuisNo = invoiceOrderNo;
                        //        model.Price = totalPrice;
                        //        await parkInvoiceCenterRepo.InsertAsync(model, MongoDB.Driver.WriteConcern.Acknowledged);
                        //        #endregion
                        //    }
                        //    else if (set.InvoiceType == InvoiceType.ServiceDesk)
                        //    {
                        //        #region
                        //        orderList.Add(item.OrderNo);
                        //        ParkFeeInvoice parkFeeInvoice = new ParkFeeInvoice();
                        //        parkFeeInvoice.ApplicantCardNo = (item.MemberInfo != null && !string.IsNullOrWhiteSpace(item.MemberInfo.CardNo)) ? order.MemberInfo.CardNo : "";
                        //        parkFeeInvoice.ApplicantMobile = (item.MemberInfo != null && !string.IsNullOrWhiteSpace(item.MemberInfo.Mobile)) ? order.MemberInfo.Mobile : "";
                        //        parkFeeInvoice.MallID = item.MallID;
                        //        parkFeeInvoice.OrderIDs = orderIDs;
                        //        parkFeeInvoice.OrderNos = orderList;
                        //        parkFeeInvoice.ApplicantID = item.UID;
                        //        parkFeeInvoice.ApplyUUID = item.UUID;
                        //        parkFeeInvoice.CreateTime = DateTime.Now;
                        //        parkFeeInvoice.IsGetInvoice = false;
                        //        parkFeeInvoice.VCode = invoiceOrderNo;
                        //        parkFeeInvoice.Price = totalPrice;
                        //        await parkFeeInvoiceRepo.InsertAsync(parkFeeInvoice, MongoDB.Driver.WriteConcern.Acknowledged);
                        //        #endregion
                        //    }
                        //}
                        //else
                        //{
                        //    // 更新对应的为成功, 不能更新，因为存在多个订单合并的问题
                        //    if (set.InvoiceType == InvoiceType.Electronic)
                        //    {
                        //        await parkInvoiceCenterRepo.FindOneAndUpdateAsync(x => x.InvoiceOrderNo == invoiceOrderNo, x => x.Set(m => m.InvoiceStatus, InvoiceStatesType.Success));
                        //    }
                        //}
                        await newParkFeeOrderRepo.FindOneAndUpdateAsync(x => x.OrderTradeNo == item.OrderTradeNo, x => x.Set(m => m.InvoiceStatus, InvoiceStatesType.Success).Set(m => m.InvoiceOrderNo, invoiceOrderNo));
                    }
                }
                
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }



        #region 订单导出

        private static OrderExportTaskRepo orderExportTaskRepo = RepositoryContainer.Resolve<OrderExportTaskRepo>();

        /// <summary>
        /// 停车订单列表导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [MallPermission]
        public async Task ParkFeeOrderExport(long mallID, DateTime? startTime, DateTime? endTime, string plateNo = "", string barcode = "", string phoneNo = "", string OrderTradeNo = ""
            , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
            , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "")
        {
            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            if (!string.IsNullOrEmpty(phoneNo))
            {
                var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = phoneNo });
                if (userList.Code == 1 && userList.Data != null)
                {
                    userId = userList.Data.ID;
                }
            }
            bool hasPermission = CheckLoginUtil.IsHasPermission(string.Join(",", ParkPermission.SensitiveDataExport), 2);//siteid=2时MP标准版
            //var list = await parkFeeOrderRepo.GetList(mallIds: mallIds, startTime: startTime, endTime: endTime, orderstatus: orderstatus, paystatus: paystatus, parkID: parkID, keyword: keyword, userId: userId, exceptiond: exceptiond, pageIndex: 0, pageSize: 0);

            var listExporting = await orderExportTaskRepo.GetExportList(Identity.MallID, ExportStatus.Exporting, DateTime.Now.AddMinutes(-30));
            if (listExporting != null && listExporting.Count > 0)
            {
                //存在正在导出列表
                HttpContext.Response.Cookies.Append(ExportFail, HttpUtility.UrlEncode("正在导出，请等待"),new CookieOptions { Expires = DateTime.Now.AddYears(30) });
                Response.Redirect("/OrderExport/ExportTaskList?mallID=" + Identity.MallID + "&GroupID=6");
            }
            else
            {
                if (!(startTime.HasValue && endTime.HasValue))
                {
                    HttpContext.Response.Cookies.Append(ExportFail, HttpUtility.UrlEncode("导出失败，必须要选择时间范围"), new CookieOptions { Expires = DateTime.Now.AddYears(30) });
                    Response.Redirect("/ParkFeeExtend/List?mallID=" + Identity.MallID + "&GroupID=6");
                }
                //因为一年一个表，所以最多只需要查两张表，需要确定查哪两张表。
                //如果只要查一张，则用原来的接口即可支持
                List<string> yearList = new List<string>();
                bool isOneCollection = false;
                GetCollectionName(startTime.Value, endTime.Value, out yearList, out isOneCollection);
                string tablePre = "ParkFeeOrder";
                if (yearList == null || yearList.Count == 0)
                {
                    HttpContext.Response.Cookies.Append(ExportFail, HttpUtility.UrlEncode("导出失败，必须要选择时间范围"), new CookieOptions { Expires = DateTime.Now.AddYears(30) });
                    Response.Redirect("/ParkFeeExtend/List?mallID=" + Identity.MallID + "&GroupID=6");
                }
               // TResultData res1 = null;
                //TResultData res2 = null;
                string taskId = "";
                var dic = await GetDiscountSetting();
                if (isOneCollection)
                {
                    //如果只有一张表的话,和原先的逻辑相同，其实大部分的查询都是一张表
                    ParkFeeOrderNewRepo newParkFeeOrderRepo = new ParkFeeOrderNewRepo(tablePre + yearList[0]);
                    taskId = await newParkFeeOrderRepo.Export_Extend(mallIds, startTime, endTime, plateNo, barcode, OrderTradeNo, PaymentPlatformTradeNo, FeeID, PayChannel, PayType, OrderStatus, ParkDiscountStatus, ParkRefundStatus, ParkOrderStatus, rights, orderRecords, userId, Identity.CMSUser.Name, true, phoneNo, connStringHidden, hasPermission, dic);
                   // res1 = OrderExportService.Thrift.Rpc.OrderExportServiceProxy.Export(taskId);
                }
                else
                {
                    //如果是两张表，则需要分为三种情况
                    //1、只需要查第一张表
                    //2、两张表各一半
                    ParkFeeOrderNewRepo newParkFeeOrderRepo1 = new ParkFeeOrderNewRepo(tablePre + yearList[1]);//大年份,大年份的开始时间需要修改，因为跨年了
                    ParkFeeOrderNewRepo newParkFeeOrderRepo2 = new ParkFeeOrderNewRepo(tablePre + yearList[0]);//小年份，小年份的结束时间需要修改，因为跨年了
                                                                                                               //注意开始和结束时间改变了
                    DateTime firstStart = DateTime.Parse(string.Format("{0}-01-01 00:00:00", yearList[1] == "" ? MaxYear.ToString() : yearList[1]));
                    DateTime sendcondEnd = DateTime.Parse(string.Format("{0}-12-31 23:59:59", yearList[0] == "" ? MaxYear.ToString() : yearList[0]));
                    ParkFeeOrderNewRepo newParkFeeOrderRepo = new ParkFeeOrderNewRepo(tablePre + yearList[0]);
                    taskId = await newParkFeeOrderRepo1.Export_Extend(mallIds, firstStart, endTime, plateNo, barcode, OrderTradeNo
                        , PaymentPlatformTradeNo, FeeID, PayChannel, PayType, OrderStatus, ParkDiscountStatus, ParkRefundStatus
                        , ParkOrderStatus, rights, orderRecords, userId, Identity.CMSUser.Name, true, phoneNo
                        , connStringHidden, hasPermission
                        , dic, IsHasTwoCollection: true, SecondCollectionName: tablePre + yearList[0]
                        , secondStartTime: startTime, secondEndTime: sendcondEnd);
                    //res1 = OrderExportService.Thrift.Rpc.OrderExportServiceProxy.Export(taskId);

                    var taskId2 = await newParkFeeOrderRepo2.Export_Extend(mallIds, startTime, sendcondEnd, plateNo, barcode, OrderTradeNo, PaymentPlatformTradeNo, FeeID, PayChannel, PayType, OrderStatus, ParkDiscountStatus, ParkRefundStatus, ParkOrderStatus, rights, orderRecords, userId, Identity.CMSUser.Name, true, phoneNo, connStringHidden, hasPermission, dic);
                    //res2 = OrderExportService.Thrift.Rpc.OrderExportServiceProxy.Export(taskId2);

                }
               try
                {
                    //if (res1.Code != 0)
                    //{
                     //   HttpContext.Response.Cookies.Append(ExportFail, HttpUtility.UrlEncode("导出失败，稍后再试"), new CookieOptions { Expires = DateTime.Now.AddYears(30) });

                      //  Response.Redirect("/ParkFeeExtend/List?mallID=" + Identity.MallID + "&GroupID=6");
                   // }
                   // else
                    //{
                        Response.Redirect("/OrderExport/ExportTaskList?mallID=" + Identity.MallID + "&id=" + taskId + "&GroupID=6");
                   // }
                }
                catch(Exception ex)
                {

                }
            }

        }

        private DataTable GetParkFeeOrderDataTable(List<ParkFeeOrder> list)
        {
            var table = new DataTable();
            table.Columns.Add("停车场", typeof(string));
            table.Columns.Add("卡号", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("缴费编号", typeof(string));
            table.Columns.Add("交易编号", typeof(string));
            table.Columns.Add("对应车牌", typeof(string));
            table.Columns.Add("磁卡/小票", typeof(string));
            table.Columns.Add("停车时长(分钟)", typeof(string));
            table.Columns.Add("缴费时间", typeof(string));
            table.Columns.Add("缴费金额", typeof(string));
            table.Columns.Add("车场结算金额", typeof(string));
            table.Columns.Add("积分", typeof(string));
            table.Columns.Add("积分金额（元）", typeof(string));
            table.Columns.Add("卡劵时长（分钟）", typeof(string));
            table.Columns.Add("卡劵金额（元）", typeof(string));
            table.Columns.Add("补贴时长（分钟）", typeof(string));
            table.Columns.Add("补贴金额（元）", typeof(string));
            table.Columns.Add("权益时长（分钟）", typeof(string));
            table.Columns.Add("权益金额（元）", typeof(string));
            table.Columns.Add("支付方式", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("支付状态", typeof(string));
            table.Columns.Add("订单状态", typeof(string));

            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                row["停车场"] = model.ParkName;
                row["卡号"] = model.MemberInfo == null ? "" : model.MemberInfo.CardNo;
                row["手机号"] = model.MemberInfo == null ? "" : model.MemberInfo.Mobile;
                row["缴费编号"] = model.OrderTradeNo;
                row["交易编号"] = model.PaymentPlatformTradeNo;
                row["对应车牌"] = model.PlateNo;
                row["磁卡/小票"] = model.Barcode;
                row["停车时长（分钟）"] = model.ParkingMinutes.ToString();
                row["缴费时间"] = model.PayTime.HasValue ? model.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["缴费金额"] = (model.OrderPrice / 100.0).ToString();
                row["车场结算金额"] = (model.ParkingFee / 100.0).ToString();
                row["积分"] = model.Bonus;
                row["积分金额（元）"] = (model.BonusAmountOffset / 100.0).ToString();
                row["卡劵时长（分钟）"] = model.CouponTimeOffset;
                row["卡劵金额（元）"] = (model.CouponAmountOffset / 100.0).ToString();
                row["补贴时长（分钟）"] = model.MallTimeOffset;
                row["补贴金额（元）"] = (model.MallAmountOffset / 100.0).ToString();
                row["权益时长（分钟）"] = model.MemberRightTimeOffset;
                row["权益金额（元）"] = (model.MemberRightAmountOffset / 100.0).ToString();
                row["支付方式"] = model.OrderPrice == 0 ? "无" : DataDict.PayTypeDict[model.PayType];
                row["创建时间"] = model.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["支付状态"] = DataDict.PayOrderStatusDict[model.OrderStatus];
                row["订单状态"] = (model.OrderStatus == Enum.PayOrderStatus.Payed && model.ExternCallStatus ==Enum.ExternCallStatus.Success && model.VerifyStatus == Mc.Park.Enum.VerifyStatus.VerifySuccess ? "正常" : "失败");
                table.Rows.Add(row);
            }

            return table;
        }

        #region 处理

        private class ExtensionItem
        {
            /// <summary>
            /// 字段名称
            /// </summary>
            public string Field { get; set; }

            /// <summary>
            /// 字段对应的字典
            /// </summary>
            public Dictionary<string, string> FieldDict { get; set; }

            public string OperateItem { get; set; }
        }

        public async Task<FileResult> OrderExport_1(long mallID, DateTime? startTime, DateTime? endTime, string plateNo = "", string barcode = "", string phoneNo = "", string OrderTradeNo = ""
            , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
            , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", int pageIndex = 1, int pageSize = 10000)
        {
            var title = "导出记录";
            //导出Excel文件
            string fileName = $"{title}({DateTime.Now.ToString("yyyyMMddHHmmss")})";
            var res = await GetDataList_1(mallID: mallID, startTime: startTime, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                   , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                   , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, pageIndex: pageIndex, pageSize: pageSize);
            #region 定义属性
            List<string> FieldNames = new List<string>()
            {
                "ParkName","SerialNumber","OrderTradeNo","PaymentPlatformTradeNo","FeeID","PlateNo","Barcode","ParkingMinutes","MemberInfo.CardNo","MemberInfo.UserMobile"
            };
            List<string> FieldsLast = new List<string>
            {
                "ParkingFee","FreeAmount","OrderPrice","PayChannel","PayType","PayStatus","PayTime","ParkDiscountStatus"
                ,"ParkRefundStatus","ParkOrderStatus" ,"CreateTime"
            };
            List<string> dispalyFieldName = new List<string>()
            {
                "车场名称","车辆流水号","线上车场订单号","支付交易编号","线下车场订单号","车牌号","磁卡/小票","停车时长(分钟)","会员卡号","手机号"
            };
            List<string> DisplayFieldNamesLast = new List<string>
            {
                 "应付金额（分）","总优惠金额","实缴金额（分）","缴费方式","支付方式","支付状态","支付时间","退权益状态","退款状态","订单状态","创建时间"
            };
            #endregion
            #region 动态字段添加
            var dic = await GetDiscountSetting();
            //Dictionary<string, ParkDiscountSetting> dic = new Dictionary<string, ParkDiscountSetting>();
            //List<long> parkIDList = new List<long>();
            //ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
            //var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Enum.Status.Normal);
            //if (parkList != null)
            //{
            //    parkIDList = parkList.Select(x => x.ID).ToList();
            //}
            //List<ParkDiscountSetting> discountSettingList = await parkDiscountSettingRepo.GetListAsync(x => x.MallID == mallID && x.OrderRecord != null);
            //foreach (var item in discountSettingList)
            //{
            //    if (item.OrderRecord != null && !dic.Keys.Contains(item.OrderRecord) && parkIDList.Contains(item.PID))
            //    {
            //        dic[item.OrderRecord] = item;
            //    }
            //}

            foreach (var item in dic)
            {
                string prefix = "CustomFee";
                if (item.Value.IsStandard)
                {
                    prefix = "StandardFee";
                }
                if (item.Value.DiscountName.IndexOf("积分") > -1)
                {
                    dispalyFieldName.Add("积分");
                    FieldNames.Add(prefix + "IDs" + item.Key);
                }

                dispalyFieldName.Add(item.Value.DiscountName + "扣时长（分钟）");
                dispalyFieldName.Add(item.Value.DiscountName + "抵扣金额（分）");

                FieldNames.Add(prefix + "TimeOffset" + item.Key);
                FieldNames.Add(prefix + "AmountOffest" + item.Key);
            }

            #endregion

            FieldNames.AddRange(FieldsLast);
            dispalyFieldName.AddRange(DisplayFieldNamesLast);
            // 扩展项添加
            #region 扩展项添加
            List<ExtensionItem> extensions = new List<ExtensionItem>();
            extensions.Add(new ExtensionItem()
            {
                Field = "PayChannel",
                FieldDict = new Dictionary<string, string>()
                {
                    {"0",  "线上缴费"},
                    {"1",  "线下缴费"},
                    {"2",  "无感停车"},
                    {"3",  "无"}
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "PayType",
                FieldDict = new Dictionary<string, string>()
                {
                    {"1",  "现金"},
                    {"2",  "支付宝"},
                    {"3","银联全渠道"},
                    {"7", "财付通"},
                    {"8",  "微信"},
                    {"9",  "微信"},
                    {"10", "支付宝"},
                    {"99", "无"},
                    {"18", "平安付"},
                    {"89", "支付宝"},
                    {"19", "银联商务"},
                    {"30", "银联商务"},
                    {"0",  "无"},
                    {"5",  "银联全渠道"},
                    {"11", "银联全渠道"},
                    {"12", "百度Wap支付"},
                    {"13", "银联全渠道"},
                    {"104","停车券抵扣"},
                    {"88", "支付宝"},
                    {"20", "支付宝"},
                    {"21", "支付宝"},
                    {"22", "威富通" },
                    {"23", "微信"},
                    {"25", "微信"},
                    {"4", "其他"},
                    {"6", "其他"},
                    {"Cash",  "现金"},
                    {"AliPay",  "支付宝"},
                    {"EBank","银联全渠道"},
                    {"TenPay", "财付通"},
                    {"MpPay",  "微信"},
                    {"WeixinPay",  "微信"},
                    {"AliPayWap", "支付宝"},
                    {"MemberPoint", "无"},
                    {"PaPay", "平安付"},
                    {"AliWapPay", "支付宝"},
                    {"UmsWxPay", "银联商务"},
                    {"NoSelect",  "无"},
                    {"UnionPay",  "银联全渠道"},
                    {"UnionPayControl", "银联全渠道"},
                    {"BaiDuWapPay", "百度Wap支付"},
                    {"UnionPayAllWay", "银联全渠道"},
                    {"CouponPay","停车券抵扣"},
                    {"AliAppPay", "支付宝"},
                    {"AliNoSec", "支付宝"},
                    {"AliJsPay", "支付宝"},
                    {"WftWx", "威富通" },
                    {"WxNoSec", "微信"},
                    {"WxMin", "微信"},
                    {"Mobile", "其他"},
                    {"CinemaCard", "其他"},
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "PayStatus",
                FieldDict = new Dictionary<string, string>()
                {
                    {"1", "未支付"},
                    {"2", "已支付"},
                    {"WaitPay", "未支付"},
                    {"Payed", "已支付"}
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "ParkDiscountStatus",
                FieldDict = new Dictionary<string, string>()
                {
                    {"0","无需退权益"},
                    {"1","待退权益"},
                    {"2","已退权益"},
                    {"3","退权益失败"},
                    {"None","无需退权益"},
                    {"MoneyRefunding","待退权益"},
                    {"RefundSuccess","已退权益"},
                    {"RefundFail","退权益失败"}
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "ParkRefundStatus",
                FieldDict = new Dictionary<string, string>()
                {
                    {"0",  "无需退款"},
                    {"1",  "待退款"},
                    {"2",  "已退款"},
                    {"3",  "退款失败"},
                    {"None",  "无需退款"},
                    {"MoneyRefunding",  "待退款"},
                    {"RefundSuccess",  "已退款"},
                    {"RefundFail",  "退款失败"}
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "ParkOrderStatus",
                FieldDict = new Dictionary<string, string>()
                {
                    {"1", "未支付"},
                    {"2",  "已支付"},
                    {"3",  "交易成功"},
                    {"4",  "交易失败"},
                    {"WaitPay", "未支付"},
                    {"Payed",  "已支付"},
                    {"Success",  "交易成功"},
                    {"Fail",  "交易失败"}
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "OrderStatus",
                FieldDict = new Dictionary<string, string>()
                {
                    {"-1", "撤销"},
                    {"-2", "超时"},
                    {"-3", "退款失败"},
                    {"1",  "待支付"},
                    {"2",  "已支付"},
                    {"3",  "退款中"},
                    {"4",  "已退款"},
                    {"Cencel", "撤销"},
                    {"Out", "超时"},
                    {"RefundFail", "退款失败"},
                    {"WaitPay",  "待支付"},
                    {"Payed",  "已支付"},
                    {"Refunding",  "退款中"},
                    {"RefundSuccess",  "已退款"}
                }
            });


            extensions.Add(new ExtensionItem()
            {
                Field = "FreeAmount",
                OperateItem = "Minus|ParkingFee-OrderPrice"
            });

            #endregion
            if (res != null && res.Count > 0)
            {
                var workbook = GenerateExcelFile_1("ParkFeeOrder", FieldNames, dispalyFieldName, extensions, res);
                // 写入到客户端 
                //System.IO.MemoryStream ms = new System.IO.MemoryStream();
                var ms = new NpoiMemoryStream();
                ms.AllowClose = false;
                workbook.Write(ms);
                ms.Flush();
                ms.Seek(0, SeekOrigin.Begin);
                ms.AllowClose = true;
                //ms.Seek(0, SeekOrigin.Begin);
                return File(ms, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", string.Format("{0}.xlsx", fileName));
                // return File(ms, "application/vnd.ms-excel", string.Format("{0}.xls", title));
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据');history.go(-1);</script>");             
                return null;
            }
        }

        Stopwatch sw = new Stopwatch();

        private async Task<List<ParkFeeOrder>> GetDataList_1(long? mallID, DateTime? startTime, DateTime? endTime, string plateNo = "", string barcode = "", string phoneNo = "", string OrderTradeNo = ""
          , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
           , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", string jsFunc = "", int pageIndex = 1, int pageSize = 10000)
        {
            List<ParkFeeOrder> res = new List<ParkFeeOrder>();
            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = phoneNo });
            if (userList.Code == 1 && userList.Data != null)
            {
                userId = userList.Data.ID;
            }
            long count = 0;
            sw.Start();
            List<ParkFeeOrder> parkFeeOrderList = new List<ParkFeeOrder>();
            long ESMax = 100000;
            long ESMax_Web = 0;
            long.TryParse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ES:ESMax"], out ESMax_Web);
            ESMax = ESMax_Web > 0 ? ESMax_Web : ESMax;
            do
            {
                var item = await parkFeeOrderRepoAsync_ES.GetList(mallId: mallIds[0], startTime: startTime, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                   , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                   , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId, pageIndex: pageIndex, pageSize: pageSize);
                parkFeeOrderList = item.Item1;
                count = item.Item2;
                if (count > 0)
                {
                    res.AddRange(parkFeeOrderList);
                    pageIndex++;
                }
            } while (count == pageSize && res.Count <= ESMax);
            //|| pageIndex < 5
            var a = sw.Elapsed;
            sw.Stop();
            return res;
        }


        private async Task<DataTable> GetDataTable_1(long? mallID, DateTime? startTime, DateTime? endTime, string plateNo = "", string barcode = "", string phoneNo = "", string OrderTradeNo = ""
           , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
           , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", string jsFunc = "", int pageIndex = 1, int pageSize = 10000)
        {

            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = phoneNo });
            if (userList.Code == 1 && userList.Data != null)
            {
                userId = userList.Data.ID;
            }
            long count = 0;
            List<ParkFeeOrder> parkFeeOrderList = new List<ParkFeeOrder>();

            var table = new DataTable();
            table.Columns.Add("停车场", typeof(string));
            table.Columns.Add("卡号", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("缴费编号", typeof(string));
            table.Columns.Add("交易编号", typeof(string));
            table.Columns.Add("对应车牌", typeof(string));
            table.Columns.Add("磁卡/小票", typeof(string));
            table.Columns.Add("停车时长(分钟)", typeof(string));
            table.Columns.Add("缴费时间", typeof(string));
            table.Columns.Add("缴费金额", typeof(string));
            table.Columns.Add("车场结算金额", typeof(string));
            table.Columns.Add("积分", typeof(string));
            table.Columns.Add("积分金额（元）", typeof(string));
            table.Columns.Add("卡劵时长（分钟）", typeof(string));
            table.Columns.Add("卡劵金额（元）", typeof(string));
            table.Columns.Add("补贴时长（分钟）", typeof(string));
            table.Columns.Add("补贴金额（元）", typeof(string));
            table.Columns.Add("权益时长（分钟）", typeof(string));
            table.Columns.Add("权益金额（元）", typeof(string));
            table.Columns.Add("支付方式", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("支付状态", typeof(string));
            table.Columns.Add("订单状态", typeof(string));

            do
            {
                var item = await parkFeeOrderRepoAsync_ES.GetList(mallId: mallIds[0], startTime: startTime, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                   , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                   , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId, pageIndex: 1, pageSize: pageSize);
                parkFeeOrderList = item.Item1;
                count = item.Item2;
                if (count > 0)
                {
                    foreach (var model in parkFeeOrderList)
                    {
                        try
                        {
                            DataRow row = table.NewRow();
                            row["停车场"] = model.ParkName;
                            row["卡号"] = model.MemberInfo == null ? "" : model.MemberInfo.CardNo;
                            row["手机号"] = model.MemberInfo == null ? "" : model.MemberInfo.Mobile;
                            row["缴费编号"] = model.OrderTradeNo;
                            row["交易编号"] = model.PaymentPlatformTradeNo;
                            row["对应车牌"] = model.PlateNo;
                            row["磁卡/小票"] = model.Barcode;
                            row["停车时长（分钟）"] = model.ParkingMinutes.ToString();
                            row["缴费时间"] = model.PayTime.HasValue ? model.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                            row["缴费金额"] = (model.OrderPrice / 100.0).ToString();
                            row["车场结算金额"] = (model.ParkingFee / 100.0).ToString();
                            row["积分"] = model.Bonus;
                            row["积分金额（元）"] = (model.BonusAmountOffset / 100.0).ToString();
                            row["卡劵时长（分钟）"] = model.CouponTimeOffset;
                            row["卡劵金额（元）"] = (model.CouponAmountOffset / 100.0).ToString();
                            row["补贴时长（分钟）"] = model.MallTimeOffset;
                            row["补贴金额（元）"] = (model.MallAmountOffset / 100.0).ToString();
                            row["权益时长（分钟）"] = model.MemberRightTimeOffset;
                            row["权益金额（元）"] = (model.MemberRightAmountOffset / 100.0).ToString();
                            row["支付方式"] = model.OrderPrice == 0 ? "无" : DataDict.PayTypeDict[model.PayType];
                            row["创建时间"] = model.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                            row["支付状态"] = DataDict.PayOrderStatusDict[model.OrderStatus];
                            row["订单状态"] = (model.OrderStatus == Enum.PayOrderStatus.Payed && model.ExternCallStatus == Mc.Park.Enum.ExternCallStatus.Success && model.VerifyStatus == Mc.Park.Enum.VerifyStatus.VerifySuccess ? "正常" : "失败");
                            table.Rows.Add(row);
                        }
                        catch (Exception ex)
                        {

                            throw;
                        }
                    }
                    pageIndex++;
                }
            } while (count == pageSize || pageIndex < 500);

            return table;
        }


        //新建类 重写Npoi流方法
        public class NpoiMemoryStream : MemoryStream
        {
            public NpoiMemoryStream()
            {
                AllowClose = true;
            }

            public bool AllowClose { get; set; }

            public override void Close()
            {
                if (AllowClose)
                    base.Close();
            }
        }

        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public string GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return "";
                return Value;
            }
            catch
            {
                return "";
            }
        }

        private XSSFWorkbook GenerateExcelFile_1(string collectionName, List<string> FieldNames, List<string> DisplayFieldNames, List<ExtensionItem> extensions, List<ParkFeeOrder> data)
        {
            //NPOI.XSSF.Streaming.SXSSFWorkbook
            var workbook = new XSSFWorkbook();
            //var workbook = new HSSFWorkbook();
            var worksheet = workbook.CreateSheet(collectionName);
            worksheet.DefaultColumnWidth = 5 * 4;
            worksheet.DefaultRowHeight = 19 * 20;
            var row = worksheet.CreateRow(0);
            NPOI.SS.UserModel.ICell cell = null;
            FieldNames.ForEach(x =>
            {
                cell = row.CreateCell(FieldNames.IndexOf(x));
                cell.SetCellValue(DisplayFieldNames[FieldNames.IndexOf(x)].Replace("（分）", "（元）"));
            });

            try
            {
                sw.Start();
                data.ForEach(x =>
                {
                    row = worksheet.CreateRow(data.IndexOf(x) + 1);
                    FieldNames.ForEach(y =>
                    {
                        cell = row.CreateCell(FieldNames.IndexOf(y));
                        try
                        {
                            var names = y.Split('.');
                            switch (names.Length)
                            {
                                case 1:
                                    var value = GetModelValue(y, x);
                                    if (DisplayFieldNames[FieldNames.IndexOf(y)].IndexOf("（分）") > -1)
                                    {
                                        cell.SetCellValue((double)(decimal.Parse(value) / (decimal)100.0));
                                    }
                                    else
                                    {
                                        var extension = extensions.Where(e => e.Field == y).FirstOrDefault();
                                        if (extension != null)
                                        {
                                            //相减
                                            if (!string.IsNullOrWhiteSpace(extension.OperateItem))
                                            {
                                                if (extension.OperateItem.StartsWith("Minus|"))
                                                {
                                                    var fieldArr = extension.OperateItem.Split('|', '-');
                                                    decimal val = 0.0m;
                                                    for (int i = 2; i < fieldArr.Length; i++)
                                                    {
                                                        var tempValue = GetModelValue(fieldArr[i], x);
                                                        val += decimal.Parse(tempValue);
                                                    }
                                                    var tempValue1 = GetModelValue(fieldArr[1], x);
                                                    var val1 = (double)(decimal.Parse(tempValue1) - val) / 100.0;
                                                    cell.SetCellValue(val1);
                                                    var c = worksheet.GetRow(0).Cells[FieldNames.IndexOf(y)];
                                                    if (c.StringCellValue.IndexOf("（元）") < 0) { c.SetCellValue(c.StringCellValue + "（元）"); }
                                                }
                                                else
                                                {
                                                    cell.SetCellValue(value);
                                                }
                                            }
                                            else
                                            {
                                                var fieldDic = extension.FieldDict;
                                                cell.SetCellValue(fieldDic.ContainsKey(value) ? fieldDic[value] : value);
                                            }
                                        }
                                        else
                                        {
                                            cell.SetCellValue(value);
                                        }
                                    }
                                    break;
                                case 2:
                                    Type Ts = x.GetType();
                                    object o = Ts.GetProperty(names[0]).GetValue(x, null);
                                    Type Ts1 = o.GetType();
                                    object o1 = Ts1.GetProperty(names[1]).GetValue(o, null);
                                    string Value1 = Convert.ToString(o1);
                                    cell.SetCellValue(string.IsNullOrWhiteSpace(Value1) ? "" : Value1);
                                    break;
                                default:
                                    cell.SetCellValue("");
                                    break;
                            }
                        }
                        catch (Exception)
                        {
                            cell.SetCellValue("");
                        }
                    });
                });
                var a = sw.Elapsed;
                sw.Stop();

                for (int i = 0; i < FieldNames.Count; i++)
                {
                    worksheet.AutoSizeColumn(i);
                    worksheet.SetColumnWidth(i, worksheet.GetColumnWidth(i) * 12 / 10);
                }

            }
            catch (Exception ex)
            {
                throw;
            }

            return workbook;
        }


        #region orderExport_down

        public class ListViewItem
        {
            public long? mallID { get; set; }
            public DateTime? startTime { get; set; }
            public DateTime? endTime { get; set; }
            //public string keyword { get; set; }
            public string plateNo { get; set; }
            public string barcode { get; set; }
            public string phoneNo { get; set; }
            public string OrderTradeNo { get; set; }
            public string PaymentPlatformTradeNo { get; set; }
            public string FeeID { get; set; }
            public int? PayChannel { get; set; }
            public int? PayType { get; set; }
            public int? OrderStatus { get; set; }
            public int? ParkDiscountStatus { get; set; }
            public int? ParkRefundStatus { get; set; }
            public int? ParkOrderStatus { get; set; }
            public string rights { get; set; }
            public string orderRecords { get; set; }
        }

        public async Task<JsonResult> orderExport_down(ListViewItem param)
        {
            DateTime nowTime = DateTime.Now;

            int _minute = Convert.ToInt32(WebConfig.Search_Minute);

            var listExporting = await orderExportTaskRepo.GetExportList(Identity.MallID, ExportStatus.Exporting, DateTime.Now.AddMinutes(-_minute));
            if (false && listExporting != null && listExporting.Count > 0)
            {
                return Json(new { success = true, mess = _minute + "分钟内已下载过" });
            }
            else
            {
                long userId = -1;
                var mallIds = new List<long> { param.mallID.Value };
                if (!string.IsNullOrEmpty(param.phoneNo))
                {
                    var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = param.phoneNo });
                    if (userList.Code == 1 && userList.Data != null)
                    {
                        userId = userList.Data.ID;
                    }
                }
                //获取本次导出数据数量
                var count = await parkFeeOrderRepo.GetCount_Extend(mallIds: mallIds, startTime: param.startTime, endTime: param.endTime, plateNo: param.plateNo, barcode: param.barcode, OrderTradeNo: param.OrderTradeNo
                    , PaymentPlatformTradeNo: param.PaymentPlatformTradeNo, FeeID: param.FeeID, PayChannel: param.PayChannel, PayType: param.PayType, OrderStatus: param.OrderStatus, ParkDiscountStatus: param.ParkDiscountStatus
                    , ParkRefundStatus: param.ParkRefundStatus, ParkOrderStatus: param.ParkOrderStatus, rights: param.rights, orderRecords: param.orderRecords, phoneNo: param.phoneNo, userId: userId);
                var dic = await GetDiscountSetting();
                if (count > WebConfig.OneGetMax)
                {
                    var taskId = await parkFeeOrderRepo.Export_Extend(mallIds, param.startTime, param.endTime, param.plateNo, param.barcode, param.OrderTradeNo, param.PaymentPlatformTradeNo, param.FeeID, param.PayChannel, param.PayType, param.OrderStatus, param.ParkDiscountStatus, param.ParkRefundStatus, param.ParkOrderStatus, param.rights, param.orderRecords, userId, Identity.CMSUser.Name, true, param.phoneNo, dic: dic);
                    //var res = OrderExportService.Thrift.Rpc.OrderExportServiceProxy.Export(taskId);
                    //if (res.Code != 0)
                    //{
                    //    return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
                   // }
                    //else
                    //{
                        return Json(new { success = true, mess = "请等待一段时间后去下载页面下载" });
                    //}
                }
                else
                {
                    var taskId = await parkFeeOrderRepo.Export_Extend(mallIds, param.startTime, param.endTime, param.plateNo, param.barcode, param.OrderTradeNo, param.PaymentPlatformTradeNo, param.FeeID, param.PayChannel, param.PayType, param.OrderStatus, param.ParkDiscountStatus, param.ParkRefundStatus, param.ParkOrderStatus, param.rights, param.orderRecords, userId, Identity.CMSUser.Name, true, param.phoneNo, dic: dic);
                    await orderExportTaskRepo.FindOneAndUpdateAsync(x => x.ID == taskId, x => x.Set(m => m.ExportStatus, ExportStatus.Exporting), writeConcern: WriteConcern.Acknowledged);
                    string result = await OrderExport_down_data(taskId, mallID: param.mallID.Value, startTime: param.startTime, endTime: param.endTime, plateNo: param.plateNo, barcode: param.barcode, OrderTradeNo: param.OrderTradeNo
                   , PaymentPlatformTradeNo: param.PaymentPlatformTradeNo, FeeID: param.FeeID, PayChannel: param.PayChannel, PayType: param.PayType, OrderStatus: param.OrderStatus, ParkDiscountStatus: param.ParkDiscountStatus
                   , ParkRefundStatus: param.ParkRefundStatus, ParkOrderStatus: param.ParkOrderStatus, rights: param.rights, orderRecords: param.orderRecords, phoneNo: param.phoneNo);
                    return Json(new { success = true, mess = result });
                }
            }
        }


        public async Task<string> OrderExport_down_data(string taskId, long mallID, DateTime? startTime, DateTime? endTime, string plateNo = "", string barcode = "", string phoneNo = "", string OrderTradeNo = ""
            , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
            , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", int pageIndex = 1, int pageSize = 10000)
        {
            string result = string.Empty;
            var title = "导出记录";
            //导出Excel文件
            string fileName = $"{title}({DateTime.Now.ToString("yyyyMMddHHmmss")}).xlsx";
            var res = await GetDataList_1(mallID: mallID, startTime: startTime, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                   , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                   , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, pageIndex: pageIndex, pageSize: pageSize);
            #region 定义属性
            List<string> FieldNames = new List<string>()
            {
                "ParkName","SerialNumber","OrderTradeNo","PaymentPlatformTradeNo","FeeID","PlateNo","Barcode","ParkingMinutes","MemberInfo.CardNo","MemberInfo.UserMobile"
            };
            List<string> FieldsLast = new List<string>
            {
                "ParkingFee","FreeAmount","OrderPrice","PayChannel","PayType","PayStatus","PayTime","ParkDiscountStatus"
                ,"ParkRefundStatus","ParkOrderStatus" ,"CreateTime"
            };
            List<string> dispalyFieldName = new List<string>()
            {
                "车场名称","车辆流水号","线上车场订单号","支付交易编号","线下车场订单号","车牌号","磁卡/小票","停车时长(分钟)","会员卡号","手机号"
            };
            List<string> DisplayFieldNamesLast = new List<string>
            {
                 "应付金额（分）","总优惠金额","实缴金额（分）","缴费方式","支付方式","支付状态","支付时间","退权益状态","退款状态","订单状态","创建时间"
            };
            #endregion
            #region 动态字段添加
            Dictionary<string, ParkDiscountSetting> dic = new Dictionary<string, ParkDiscountSetting>();
            List<long> parkIDList = new List<long>();
            ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
            var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Enum.Status.Normal);
            if (parkList != null)
            {
                parkIDList = parkList.Select(x => x.ID).ToList();
            }
            List<ParkDiscountSetting> discountSettingList = await parkDiscountSettingRepo.GetListAsync(x => x.MallID == mallID && x.OrderRecord != null);
            foreach (var item in discountSettingList)
            {
                if (item.OrderRecord != null && !dic.Keys.Contains(item.OrderRecord) && parkIDList.Contains(item.PID))
                {
                    dic[item.OrderRecord] = item;
                }
            }

            foreach (var item in dic)
            {
                string prefix = "CustomFee";
                if (item.Value.IsStandard)
                {
                    prefix = "StandardFee";
                }
                if (item.Value.DiscountName.IndexOf("积分") > -1)
                {
                    dispalyFieldName.Add("积分");
                    FieldNames.Add(prefix + "IDs" + item.Key);
                }

                dispalyFieldName.Add(item.Value.DiscountName + "扣时长（分钟）");
                dispalyFieldName.Add(item.Value.DiscountName + "抵扣金额（分）");

                FieldNames.Add(prefix + "TimeOffset" + item.Key);
                FieldNames.Add(prefix + "AmountOffest" + item.Key);
            }

            #endregion

            FieldNames.AddRange(FieldsLast);
            dispalyFieldName.AddRange(DisplayFieldNamesLast);
            // 扩展项添加
            #region 扩展项添加
            List<ExtensionItem> extensions = new List<ExtensionItem>();
            extensions.Add(new ExtensionItem()
            {
                Field = "PayChannel",
                FieldDict = new Dictionary<string, string>()
                {
                    {"0",  "线上缴费"},
                    {"1",  "线下缴费"},
                    {"2",  "无感停车"},
                    {"3",  "无"}
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "PayType",
                FieldDict = new Dictionary<string, string>()
                {
                    {"1",  "现金"},
                    {"2",  "支付宝"},
                    {"3","银联全渠道"},
                    {"7", "财付通"},
                    {"8",  "微信"},
                    {"9",  "微信"},
                    {"10", "支付宝"},
                    {"99", "无"},
                    {"18", "平安付"},
                    {"89", "支付宝"},
                    {"19", "银联商务"},
                    {"0",  "无"},
                    {"5",  "银联全渠道"},
                    {"11", "银联全渠道"},
                    {"12", "百度Wap支付"},
                    {"13", "银联全渠道"},
                    {"104","停车券抵扣"},
                    {"88", "支付宝"},
                    {"20", "支付宝"},
                    {"21", "支付宝"},
                    {"22", "威富通" },
                    {"23", "微信"},
                    {"25", "微信"},
                    {"4", "其他"},
                    {"6", "其他"},
                    {"Cash",  "现金"},
                    {"AliPay",  "支付宝"},
                    {"EBank","银联全渠道"},
                    {"TenPay", "财付通"},
                    {"MpPay",  "微信"},
                    {"WeixinPay",  "微信"},
                    {"AliPayWap", "支付宝"},
                    {"MemberPoint", "无"},
                    {"PaPay", "平安付"},
                    {"AliWapPay", "支付宝"},
                    {"UmsWxPay", "银联商务"},
                    {"NoSelect",  "无"},
                    {"UnionPay",  "银联全渠道"},
                    {"UnionPayControl", "银联全渠道"},
                    {"BaiDuWapPay", "百度Wap支付"},
                    {"UnionPayAllWay", "银联全渠道"},
                    {"CouponPay","停车券抵扣"},
                    {"AliAppPay", "支付宝"},
                    {"AliNoSec", "支付宝"},
                    {"AliJsPay", "支付宝"},
                    {"WftWx", "威富通" },
                    {"WxNoSec", "微信"},
                    {"WxMin", "微信"},
                    {"Mobile", "其他"},
                    {"CinemaCard", "其他"},
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "PayStatus",
                FieldDict = new Dictionary<string, string>()
                {
                    {"1", "未支付"},
                    {"2", "已支付"},
                    {"WaitPay", "未支付"},
                    {"Payed", "已支付"}
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "ParkDiscountStatus",
                FieldDict = new Dictionary<string, string>()
                {
                    {"0","无需退权益"},
                    {"1","待退权益"},
                    {"2","已退权益"},
                    {"3","退权益失败"},
                    {"None","无需退权益"},
                    {"MoneyRefunding","待退权益"},
                    {"RefundSuccess","已退权益"},
                    {"RefundFail","退权益失败"}
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "ParkRefundStatus",
                FieldDict = new Dictionary<string, string>()
                {
                    {"0",  "无需退款"},
                    {"1",  "待退款"},
                    {"2",  "已退款"},
                    {"3",  "退款失败"},
                    {"None",  "无需退款"},
                    {"MoneyRefunding",  "待退款"},
                    {"RefundSuccess",  "已退款"},
                    {"RefundFail",  "退款失败"}
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "ParkOrderStatus",
                FieldDict = new Dictionary<string, string>()
                {
                    {"1", "未支付"},
                    {"2",  "已支付"},
                    {"3",  "交易成功"},
                    {"4",  "交易失败"},
                    {"WaitPay", "未支付"},
                    {"Payed",  "已支付"},
                    {"Success",  "交易成功"},
                    {"Fail",  "交易失败"}
                }
            });

            extensions.Add(new ExtensionItem()
            {
                Field = "OrderStatus",
                FieldDict = new Dictionary<string, string>()
                {
                    {"-1", "撤销"},
                    {"-2", "超时"},
                    {"-3", "退款失败"},
                    {"1",  "待支付"},
                    {"2",  "已支付"},
                    {"3",  "退款中"},
                    {"4",  "已退款"},
                    {"Cencel", "撤销"},
                    {"Out", "超时"},
                    {"RefundFail", "退款失败"},
                    {"WaitPay",  "待支付"},
                    {"Payed",  "已支付"},
                    {"Refunding",  "退款中"},
                    {"RefundSuccess",  "已退款"}
                }
            });


            extensions.Add(new ExtensionItem()
            {
                Field = "FreeAmount",
                OperateItem = "Minus|ParkingFee-OrderPrice"
            });

            #endregion
            if (res != null && res.Count > 0)
            {
                var workbook = GenerateExcelFile_1("ParkFeeOrder", FieldNames, dispalyFieldName, extensions, res);
                //临时目录，导出完成后会删除
                DateTime nowTime = DateTime.Now;
                string path = AppDomain.CurrentDomain.BaseDirectory + nowTime.Year + "/" + nowTime.Month + "/" + nowTime.Day + "/" + nowTime.ToString("HH_mm_ss_fff") + "/order/" + Identity.CMSUser.ID + "/";
                string pathFile = $"{path}tempDir/";
                if (!Directory.Exists(pathFile))
                {
                    Directory.CreateDirectory(pathFile);
                }
                try
                {
                    FileStream fileStream = new FileStream(pathFile + fileName, FileMode.OpenOrCreate);
                    workbook.Write(fileStream);
                }
                catch (Exception ex)
                {

                }

                #region 生成zip

                string zipName = $"{DateTime.Now.ToString("yyyyMMddHHmmss")}.zip";
                string zipFile = $"{path}{zipName}";
                FastZip fz = new FastZip();
                fz.CreateEmptyDirectories = true;
                fz.CreateZip(zipFile, pathFile, true, "");

                #endregion
                #region 将生成的文件上传到 文件服务器
                string fileKey = WebConfig.UploadBaseKey + "/order/" + Identity.CMSUser.ID;

                Tuple<string, string> uploadResult =PubUtil.UpLoadFilesToOSS(WebConfig.UploadUrl, fileKey, zipFile);
                if (!string.IsNullOrEmpty(uploadResult.Item1))
                {
                    return uploadResult.Item1;
                }
                #endregion

                //导出任务记录（导出成功）
                await orderExportTaskRepo.FindOneAndUpdateAsync(x => x.ID == taskId,
                    x => x.Set(m => m.ExportStatus, ExportStatus.ExportedSuccess)
                    .Set(m => m.DownLoadUrl, uploadResult.Item2)
                    .Set(m => m.FileName, zipName)
                    .Set(m => m.EndTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);

                //删除临时目录
                System.IO.Directory.Delete(path, true);
                return $"导出成功，请去下载页进行下载";
            }
            return result;
        }
        #endregion

        #endregion

        #region 停车订单列表导出(定制， 恒隆)
        /// <summary>
        /// 停车订单列表导出(定制， 恒隆)
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public ActionResult ParkFeeOrderExportV1()
        {
            return View();
        }

        /// <summary>
        /// 停车订单列表导出(定制， 恒隆)
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task<FileResult> DoParkFeeOrderExportV1(DateTime? startTime, DateTime? endTime, bool? orderstatus, int? paystatus, int? paytype, string jsFunc, long parkID, string keyword = "", string phoneNo = "", int? exceptiond = null, bool isUseMallIdFilter = true, string mids = "")
        {
            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            if (!string.IsNullOrWhiteSpace(mids)) mallIds.AddRange(mids.Split(',').ToList().ConvertAll(x => long.Parse(x)));
            var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = phoneNo });
            if (userList.Code == 1 && userList.Data != null)
            {
                userId = userList.Data.ID;
            }

            var list = await parkFeeOrderRepo.GetList(mallIds: mallIds, startTime: startTime, endTime: endTime, orderstatus: orderstatus, paystatus: paystatus, parkID: parkID, keyword: keyword, userId: userId, exceptiond: exceptiond, pageIndex: 0, pageSize: 0);
            if (list != null && list.Count() > 0)
            {
                var title = "停车费订单列表";

                //导出Excel文件
                //string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyyMMddHHmmss"));
                //DataTable dt = GetParkFeeOrderDataTableV1(list);
                //ExcelUtil.ExportDownload(dt, fileName);
                var workbook = GenerateExcelFile("ParkFeeOrder", new List<string>() {
                    "订单号",
                    "支付方式",
                    "票据",
                    "车牌号",
                    "支付类型",
                    "付费时间",
                    "实收金额",
                    "平台订单号",
                    "物业公司",
                    "微信OPEN_ID",
                }, list);
                // 写入到客户端 
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                workbook.Write(ms);
                ms.Seek(0, SeekOrigin.Begin);
                return File(ms, "application/vnd.ms-excel", string.Format("{0}.xls", title));
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据');history.go(-1);</script>");
                return null;
            }
        }

        private DataTable GetParkFeeOrderDataTableV1(List<ParkFeeOrder> list)
        {
            var table = new DataTable();
            table.Columns.Add("订单号", typeof(string));
            table.Columns.Add("支付方式", typeof(string));
            table.Columns.Add("票据", typeof(string));
            table.Columns.Add("车牌号", typeof(string));
            table.Columns.Add("支付类型", typeof(string));
            table.Columns.Add("付费时间", typeof(string));
            table.Columns.Add("实收金额", typeof(decimal));
            table.Columns.Add("平台订单号", typeof(string));
            table.Columns.Add("物业公司", typeof(string));
            table.Columns.Add("微信OPEN_ID", typeof(string));

            //var mall = mallRepo.Get(Identity.MallID);
            var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest() { MallID = Identity.MallID });

            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                row["订单号"] = model.FeeID;
                row["支付方式"] = !string.IsNullOrWhiteSpace(model.Barcode) ? "1.车票" : !string.IsNullOrWhiteSpace(model.PlateNo) ? "2.车牌" : "";
                row["票据"] = !string.IsNullOrWhiteSpace(model.Barcode) ? model.Barcode : "";
                row["车牌号"] = !string.IsNullOrWhiteSpace(model.PlateNo) ? model.PlateNo : "";
                row["支付类型"] = model.OrderPrice == 0 ? "1.微信" : DataDict.PayTypeDict[model.PayType].IndexOf("微信") > -1 ? "1.微信" : DataDict.PayTypeDict[model.PayType].IndexOf("支付宝") > -1 ? "2.支付宝" : "";
                row["付费时间"] = model.PayTime.HasValue ? model.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["实收金额"] = (decimal)model.OrderPrice / (decimal)100.0;
                row["平台订单号"] = !string.IsNullOrWhiteSpace(model.PaymentPlatformTradeNo) ? model.PaymentPlatformTradeNo : "";
                row["物业公司"] = mall.Code == 1 && mall.Data != null ? mall.Data.MallName : "";
                row["微信OPEN_ID"] = !string.IsNullOrWhiteSpace(model.OpenId) ? model.OpenId : "";
                table.Rows.Add(row);
            }

            return table;
        }

        /// <summary>
        /// 生成Excel文件
        /// </summary>
        /// <param name="collectionName"></param>
        /// <param name="FieldNames"></param>
        /// <param name="DisplayFieldNames"></param>
        /// <param name="data"></param>
        /// <param name="fileName"></param>
        private HSSFWorkbook GenerateExcelFile(string collectionName, List<string> FieldNames, List<ParkFeeOrder> data)
        {
            var workbook = new HSSFWorkbook();
            var worksheet = workbook.CreateSheet(collectionName);
            worksheet.DefaultColumnWidth = 5 * 4;
            worksheet.DefaultRowHeight = 19 * 20;

            var row = worksheet.CreateRow(0);
            NPOI.SS.UserModel.ICell cell = null;
            FieldNames.ForEach(x =>
            {
                cell = row.CreateCell(FieldNames.IndexOf(x));
                cell.SetCellValue(x);
            });
            //var mall = mallRepo.Get(Identity.MallID);
            var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest() { MallID = Identity.MallID });

            data.ForEach(x =>
            {
                row = worksheet.CreateRow(data.IndexOf(x) + 1);
                FieldNames.ForEach(y =>
                {
                    cell = row.CreateCell(FieldNames.IndexOf(y));
                    try
                    {
                        switch (FieldNames.IndexOf(y))
                        {
                            case 0:
                                cell.SetCellValue(x.FeeID);
                                break;
                            case 1:
                                cell.SetCellValue(!string.IsNullOrWhiteSpace(x.Barcode) ? "1.车票" : !string.IsNullOrWhiteSpace(x.PlateNo) ? "2.车牌" : "");
                                break;
                            case 2:
                                cell.SetCellValue(!string.IsNullOrWhiteSpace(x.Barcode) ? x.Barcode : "");
                                break;
                            case 3:
                                cell.SetCellValue(!string.IsNullOrWhiteSpace(x.PlateNo) ? x.PlateNo : "");
                                break;
                            case 4:
                                cell.SetCellValue(x.OrderPrice == 0 ? "1.微信" : DataDict.PayTypeDict[x.PayType].IndexOf("微信") > -1 ? "1.微信" : DataDict.PayTypeDict[x.PayType].IndexOf("支付宝") > -1 ? "2.支付宝" : "");
                                break;
                            case 5:
                                cell.SetCellValue(x.PayTime.HasValue ? x.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
                                break;
                            case 6:
                                cell.SetCellValue((double)((decimal)x.OrderPrice / (decimal)100.0));
                                break;
                            case 7:
                                cell.SetCellValue(!string.IsNullOrWhiteSpace(x.PaymentPlatformTradeNo) ? x.PaymentPlatformTradeNo : "");
                                break;
                            case 8:
                                cell.SetCellValue(mall.Code == 1 && mall.Data != null ? mall.Data.MallName : "");
                                break;
                            case 9:
                                cell.SetCellValue(!string.IsNullOrWhiteSpace(x.OpenId) ? x.OpenId : "");
                                break;
                            default:
                                cell.SetCellValue("");
                                break;
                        }
                    }
                    catch (Exception)
                    {
                        cell.SetCellValue("");
                    }
                });
            });

            return workbook;
        }
        #endregion
        #endregion


        #region 停车费发票
        /// <summary>
        /// 发票列表
        /// </summary>
        /// <returns></returns>
        [MallPermission]
        public async Task<ActionResult> InvoiceList(string keyWord)
        {
            var set = await parkFeeInvoiceSetRepo.GetModel(Identity.MallID);
            if (set != null && set.InvoiceType == InvoiceType.Electronic)
            {
                Response.Redirect(WebConfig.SiteDomain_InvoiceCenterMP + $"invoiceorder/invoiceorderlist/?mallID={Identity.MallID}&groupID=3");
            }
            ViewBag.hasPermission = Util.CheckLoginUtil.IsHasPermission(ParkPermission.DiscountManage.ToString());
            ViewBag.keyWord = keyWord;
            return View();
        }

        /// <summary>
        /// 发票验证-快捷方式
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.InvoiceParticipationAudit)]
        public ActionResult InvoiceVerifyFast()
        {
            return View();
        }

        [CheckPermission(ParkPermission.InvoiceType)]
        [MallPermission]
        public async Task<ActionResult> InvoiceSet()
        {
            ViewBag.dic = Util.CommonBLL.GetInvoiceType();
            ViewBag.set = await parkFeeInvoiceSetRepo.GetModel(Identity.MallID);
            var parkList = await parkRepo.GetListAsync(x => x.MallID == Identity.MallID && x.Status == Enum.Status.Normal);
            ViewBag.parkList = parkList;
            return View();
        }

        [CheckPermission(ParkPermission.InvoiceType)]
        [HttpPost]
        public async Task<JsonResult> DoEditInvoiceSet(string formData, int type)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.ParkFeeInvoiceSet>(formData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new
                        {
                            success = false,
                            err = CommonBLL.GetErrorMallIDRoleText()
                        });
                    }
                    model.InvoiceType = (InvoiceType)type;
                    if (!string.IsNullOrWhiteSpace(model.ID))//编辑
                    {
                        var entity = await parkFeeInvoiceSetRepo.GetAsync(model.ID);
                        var oldEntity = entity.ToBsonDocument();
                        entity.MallID = model.MallID;
                        entity.InvoiceType = model.InvoiceType;
                        entity.Operator = Identity.CMSUser.Name;
                        entity.OperatorID = Identity.CMSUser.ID;
                        if (model.InvoiceType == InvoiceType.Electronic)
                        {
                            entity.ClassificationCode = model.ClassificationCode;
                            entity.GoodsCode = model.GoodsCode;
                            entity.Name = model.Name;
                            entity.TaxRate = (model.TaxRate / 100.0);
                            entity.IsParkInvoice = model.IsParkInvoice;
                            entity.Unit = model.Unit;
                            entity.Specs = model.Specs;
                            model.invoiceSetSplitInfo.ForEach(item =>
                            {
                                item.TaxRate = (item.TaxRate / 100.0);
                            });
                            entity.invoiceSetSplitInfo = model.invoiceSetSplitInfo;
                        }
                        else
                        {
                            entity.ClassificationCode = "30405020202";
                            entity.GoodsCode = 3040502020200000000;
                            entity.Name = "车辆停放服务";
                            entity.TaxRate = 0.03;
                            entity.IsParkInvoice = 0;
                            entity.Unit = "次";
                            entity.Specs = "";
                        }
                        await parkFeeInvoiceSetRepo.UpdateAsync(entity.ID, entity, oldEntity);
                    }
                    else
                    {
                        model.TaxRate = model.TaxRate / 100.0;
                        model.Operator = Identity.CMSUser.Name;
                        model.OperatorID = Identity.CMSUser.ID;
                        await parkFeeInvoiceSetRepo.InsertAsync(model);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }

        /// <summary>
        /// 发票列表集合
        /// </summary>
        /// <param name="applyStartTime">申领时间（start）</param>
        /// <param name="applyEndTime">申领时间（end）</param>
        /// <param name="getStartTime">领取时间（start）</param>
        /// <param name="getEndTime">领取时间（end）</param>
        /// <param name="isGetInvoice"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.InvoiceParticipationAudit)]
        [HttpPost]
        public async Task<ActionResult> InvoiceListView(DateTime? applyStartTime, DateTime? applyEndTime, DateTime? getStartTime, DateTime? getEndTime, bool? isGetInvoice, string keyword, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var parkFeeInvoiceList = await parkFeeInvoiceRepo.GetList(mallID: Identity.MallID, applyStartTime: applyStartTime, applyEndTime: applyEndTime, getStartTime: getStartTime, getEndTime: getEndTime, isGetInvoice: isGetInvoice, keyword: keyword, pageIndex: pageIndex, pageSize: pageSize);
            var count = await parkFeeInvoiceRepo.GetCount(mallID: Identity.MallID, applyStartTime: applyStartTime, applyEndTime: applyEndTime, getStartTime: getStartTime, getEndTime: getEndTime, isGetInvoice: isGetInvoice, keyword: keyword);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.ParkFeeInvoiceList = parkFeeInvoiceList;
            ViewBag.pager = pager;

            return View();
        }

        /// <summary>
        /// 发票列表集合
        /// </summary>
        /// <param name="applyStartTime">申领时间（start）</param>
        /// <param name="applyEndTime">申领时间（end）</param>
        /// <param name="getStartTime">领取时间（start）</param>
        /// <param name="getEndTime">领取时间（end）</param>
        /// <param name="isGetInvoice"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.InvoiceParticipationAudit)]
        [MallPermission]
        public async Task InvoiceExport(long mallID, DateTime? applyStartTime, DateTime? applyEndTime, DateTime? getStartTime, DateTime? getEndTime, bool? isGetInvoice, string keyword)
        {
            var list = await parkFeeInvoiceRepo.GetList(mallID: Identity.MallID, applyStartTime: applyStartTime, applyEndTime: applyEndTime, getStartTime: getStartTime, getEndTime: getEndTime, isGetInvoice: isGetInvoice, keyword: keyword, pageIndex: 0, pageSize: 0);
            if (list != null && list.Count() > 0)
            {
                var title = "发票领取记录";

                //导出Excel文件
                string fileName = string.Format("{0}({1})", title, DateTime.Now.ToString("yyyyMMddHHmmss"));
                DataTable dt = GetDataTable(list);
                ExcelUtil.ExportDownload(dt, fileName);
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据');history.go(-1);</script>");
                return;
            }
        }
        private DataTable GetDataTable(List<ParkFeeInvoice> list)
        {
            var table = new DataTable();
            table.Columns.Add("发票编号", typeof(string));
            table.Columns.Add("发票金额(元)", typeof(string));
            table.Columns.Add("申领时间", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("领取时间", typeof(string));
            table.Columns.Add("状态", typeof(string));

            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                row["发票编号"] = model.VCode;
                row["发票金额(元)"] = model.Price / 100.0;
                row["申领时间"] = model.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["会员卡号"] = model.ApplicantCardNo;
                row["手机号"] = model.ApplicantMobile;
                row["领取时间"] = model.GetInvoiceTime.HasValue ? model.GetInvoiceTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["状态"] = model.IsGetInvoice ? "已领取" : "未领取";
                table.Rows.Add(row);
            }
            return table;
        }


        /// <summary>
        /// 普通验证
        /// </summary>
        /// <param name="vcode"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.InvoiceParticipationAudit)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> SPDoInvoiceVerify(long mallID, string vcode)
        {
            var parkFeeInvoice = await parkFeeInvoiceRepo.GetByMallDAndVCode(mallID, vcode);
            if (parkFeeInvoice != null)
            {
                if (parkFeeInvoice.IsGetInvoice)
                {
                    return Json(new { success = false, err = string.Format("该发票已被领取") });
                }

                //更新发票
                parkFeeInvoice.GetInvoiceTime = DateTime.Now;
                parkFeeInvoice.Operator = Identity.CMSUser.Name;
                parkFeeInvoice.OperatorID = Identity.CMSUser.ID;
                parkFeeInvoice.IsGetInvoice = true;

                await parkFeeInvoiceRepo.UpdateOneAsync(x => x.ID == parkFeeInvoice.ID, parkFeeInvoice);
                return Json(new { success = true, invoice = parkFeeInvoice, err = "领取成功" });
            }

            return Json(new { success = false, err = "发票领取异常" });
        }

        /// <summary>
        /// 发票验证(快捷验证/二维码)
        /// </summary>
        /// <param name="shopid"></param>
        /// <param name="vcode"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.InvoiceParticipationAudit)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> DoInvoiceVerify(long mallId, string vcode)
        {
            string type = string.Empty;
            vcode = QrCodeBLL.GetCodeFromQr(vcode, out type);

            var parkFeeInvoice = await parkFeeInvoiceRepo.GetByMallDAndVCode(mallId, vcode);

            if (parkFeeInvoice != null)
            {
                if (parkFeeInvoice.IsGetInvoice == true)
                {
                    return Json(new { success = false, err = string.Format("该发票已被领取") });
                }

                //更新发票
                parkFeeInvoice.GetInvoiceTime = DateTime.Now;
                parkFeeInvoice.Operator = Identity.CMSUser.Name;
                parkFeeInvoice.OperatorID = Identity.CMSUser.ID;
                parkFeeInvoice.IsGetInvoice = true;

                await parkFeeInvoiceRepo.UpdateOneAsync(x => x.ID == parkFeeInvoice.ID, parkFeeInvoice);

                return Json(new { success = true, invoice = parkFeeInvoice, err = "领取成功" });
            }

            return Json(new { success = false, err = "请输入正确的验证码" });
        }

        /// <summary>
        /// 获取日志
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <returns></returns>
        public async Task<ActionResult> LogView(string orderTradeNo, DateTime? date = null)
        {
            //DateTime deadline = DateTime.Parse("2019-03-07 00:00:00");//订单日志备份出去了一部分，时间就是2019-03-07 00：00：00，所以老的日志要从备份库中获取
            //if(date.HasValue && date >= deadline)
            //{
            //    ViewBag.OrderLogList = await parkFeeOrderLogRepo.GetListAsync(x => x.OrderTradeNo == orderTradeNo, sortExp: x => x.CreateTime, sortType: SortType.Ascending);
            //}
            //else
            //{//该日期之前的从备份中取
            //    ViewBag.OrderLogList = await parkFeeOrderLogRepo_Backup.GetListAsync(x => x.OrderTradeNo == orderTradeNo, sortExp: x => x.CreateTime, sortType: SortType.Ascending);
            //}

            //改成全部从备份库中取数据
            ViewBag.OrderLogList = await parkFeeOrderLogRepo_Backup.GetListAsync(x => x.OrderTradeNo == orderTradeNo, sortExp: x => x.CreateTime, sortType: SortType.Ascending);
            return View();
        }

        public async Task<ActionResult> RefundView(string orderTradeNo)
        {
            var temp = await parkFeeRefundOrderRepo.GetListAsync(x => x.OrderTradeNo == orderTradeNo);
            var refundOrder = temp.OrderBy(x => x.CreateTime).First();
            ViewBag.RefundOrder = refundOrder;
            ViewBag.PayLink = string.Format("https://pay.mp{0}.mallcoo.cn/RefundOrder/List/?mallID={1}&groupID=3&orderno={2}", GetPlaceHolder(), refundOrder.MallID, orderTradeNo);
            //ViewBag.RefundOrderLog = await parkFeeRefundOrderLogRepo.GetListAsync(x => x.RefundOrderID == refundOrder.ID && x.MallID == refundOrder.MallID, sortExp: x => x.CreateTime, sortType: SortType.Ascending);

            //edit by wulefu 20190515
            ViewBag.RefundOrderLog = await parkFeeRefundOrderLogRepo_Backup.GetListAsync(x => x.RefundOrderID == refundOrder.ID && x.MallID == refundOrder.MallID, sortExp: x => x.CreateTime, sortType: SortType.Ascending);
            return View();
        }
        #endregion

        #region 服务台缴费
        /// <summary>
        /// 服务台缴费
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [MallPermission]
        public async Task<ActionResult> PaymentService(long id)
        {
            var park = await parkRepo.GetAsync(id);
            ViewBag.Park = park;
            return View();
        }

        /// <summary>
        /// 服务台缴费详情
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> PaymentServiceView(long? mallID, long parkID, string plateNo, string cardNo = "", string mobile = "")
        {
            //获取停车费信息
            var parkFeeDetails = await Mc.Park.Service.Client.ServiceClient.GetInstance.GetParkFeeBackStageAsync(new Service.ContractModel.GetParkFeeRequest()
            {
                MallID = Identity.MallID,
                ParkID = parkID,
                PlateNo = plateNo,
                CardNo = cardNo,
                Mobile = mobile,
                PayType = (int)Park.Enum.PayType.CustomerPayment,
            });
            if (parkFeeDetails.Data == null || parkFeeDetails.Code != 1)
                return Json(new { success = false, code = parkFeeDetails.Code });
            ViewBag.parkFeeDetails = parkFeeDetails;
            return View();
        }

        /// <summary>
        /// 服务台支付
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <param name="totalFee"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [HttpPost]
        [MallPermission]
        public async Task<ActionResult> Payment(long? mallID, long parkID, string plateNo, double totalFee, string cardNo = "", string mobile = "")
        {
            //支付生成订单
            var parkOrder = await Mc.Park.Service.Client.ServiceClient.GetInstance.PayParkFeeBackStageAsync(new Service.ContractModel.GetParkOrderRequest()
            {
                MallID = Identity.MallID,
                CardNo = cardNo,
                Mobile = mobile,
                ParkID = parkID,
                PayType = (int)Park.Enum.PayType.CustomerPayment,
                PlateNo = plateNo,
                Barcode = "",
            });

            var parkingTotalFee = parkOrder.Data.ParkingTotalFee;//总车费
            var needPayAmount = parkOrder.Data.NeedPayAmount;//当前应付车费
            var orderTradeNo = parkOrder.Data.OrderTradeNo;//订单编号

            if (parkingTotalFee != totalFee)
                return Json(new { success = true, parkingTotalFee = parkingTotalFee, needPayAmount = needPayAmount, err = "总停车费有变动" });

            //支付回调
            var PayParkFeeNotify = await Mc.Park.Service.Client.ServiceClient.GetInstance.PayParkFeeNotifyAsync(new Service.ContractModel.GetPayParkFeeRequest()
            {
                OrderTradeNo = orderTradeNo,
                OrderPrice = needPayAmount,
                PayType = (int)Park.Enum.PayType.CustomerPayment,
                PaymentPlatformTradeNo = ""
            });
            if (PayParkFeeNotify.Code != 1)
                return Json(new { success = false, err = PayParkFeeNotify.Message });
            return Json(new { success = false, err = "完成,该车辆可以出场" });
        }
        #endregion

        #region 出错订单导出处理

        DateTime? startTime_O = DateTime.Parse("2018-08-24 18:00:00");
        DateTime? endTime_O = DateTime.Parse("2018-08-24 23:59:59");

        public async Task OrderExport(string test = "")
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            else
            {
                //var parkList = await parkRepo.GetList(0, null, null, Mc.Enum.Status.Normal, "", 1, 10000);
                //var mallIDList = parkList.GroupBy(x => x.MallID).Select(g => g.First().MallID).ToList();
                //foreach(var item in mallIDList)
                //{
                //    await OrderExportItem(item);
                //}
                await OrderExportItem();
            }
        }

        public async Task OrderExportItem(long MallID = 0)
        {

            var list = await parkFeeOrderRepo.GetList_Temp(MallID: MallID, startTime: startTime_O, endTime: endTime_O, ParkOrderStatus: 3);
            var temp = list.GroupBy(x => new { x.PlateNo, x.OrderPrice }).Where(g => g.Count() > 1)
                .Select(g => new ExportItem
                {
                    MallID = g.First().MallID,
                    OrderTradeNo = g.First().OrderTradeNo,
                    PlateNo = g.First().PlateNo,
                    OrderPrice = g.First().OrderPrice,
                    Barcode = g.First().Barcode
                }).ToList();
            if (temp != null && temp.Count() > 0)
            {
                var title = "导出记录";

                //导出Excel文件
                string fileName = $"{title}({DateTime.Now.ToString("yyyyMMddHHmmss")})";
                DataTable dt = GetDataTableItem(temp);
                ExcelUtil.ExportDownload(dt, fileName);
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据');history.go(-1);</script>");
                return;
            }
        }

        public class ExportItem
        {
            public long MallID { get; set; }
            public string OrderTradeNo { get; set; }
            public string PlateNo { get; set; }

            public double OrderPrice { get; set; }

            public string Barcode { get; set; }
        }

        private DataTable GetDataTableItem(List<ExportItem> list)
        {
            var table = new DataTable();
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("订单编号", typeof(string));
            table.Columns.Add("车牌号", typeof(string));
            table.Columns.Add("小票号", typeof(string));
            table.Columns.Add("订单金额(元)", typeof(string));

            foreach (var model in list)
            {
                DataRow row = table.NewRow();
                row["商场ID"] = model.MallID;
                row["订单编号"] = model.OrderTradeNo;
                row["车牌号"] = model.PlateNo;
                row["小票号"] = model.PlateNo;
                row["订单金额(元)"] = model.OrderPrice / 100.0;
                table.Rows.Add(row);
            }
            return table;
        }

        #endregion

        #region 无感停车用户授权权益

        [CheckPermission(ParkPermission.PlateNoManage)]
        [MallPermission]
        public async Task<ActionResult> UserAuthInfoList()
        {
            ViewBag.dic = await GetDiscountSetting();
            return View();
        }

        [HttpPost]
        [CheckPermission(ParkPermission.PlateNoManage)]
        [MallPermission]
        public async Task<ActionResult> UserAuthInfoListView(long mallID, long? uid, string cardNo = "", string mobile = "", string orderRecords = "", string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            long? userId = null;
            if (!string.IsNullOrEmpty(cardNo) || !string.IsNullOrEmpty(mobile))
            {
                userId = -1;
                var mallcardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, Mobile = mobile, CardNO = cardNo });
                if (mallcardRes.Code == 1 && mallcardRes.Data != null)
                {
                    userId = mallcardRes.Data.UID;
                }
            }
            var list = await userAuthInfoRepo.GetList(mallID: mallID, uid: (userId ?? uid), orderRecords: orderRecords, pageIndex: pageIndex, pageSize: pageSize);
            var count = await userAuthInfoRepo.GetCount(mallID: mallID, uid: (userId ?? uid), orderRecords: orderRecords);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.userAuthInfoList = list;
            ViewBag.pager = pager;
            ViewBag.pageSize = pageSize;

            Dictionary<string, UserBatchCModel> userModelDic = new Dictionary<string, UserBatchCModel>();
            if (list?.Count > 0)
            {
                List<GetUserBatchModel> userBatchModel = new List<GetUserBatchModel>();
                foreach (var item in list)
                {
                    userBatchModel.Add(new GetUserBatchModel { MallID = mallID, ParaType = 1, ParaValue = item.UID.ToString(), RefID = item.UID.ToString() });
                }
                var getUserBatchRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new GetUserBatchRequest { GetList = userBatchModel });
                if (getUserBatchRes.Code == 1 && getUserBatchRes.Data != null)
                {
                    userModelDic = getUserBatchRes.Data.UserBatchDic;
                }
            }
            ViewBag.userModelDic = userModelDic;
            ViewBag.dic = await GetDiscountSetting();
            return View();
        }

        #region 导出

        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [MallPermission]
        public async Task<FileResult> UserAuthInfoOrderExport(long mallID, long? uid, string mobile, string id, string orderRecords = "", int pageIndex = 1, int pageSize = 5000)
        {
            long? userId = null;
            if (!string.IsNullOrEmpty(mobile))
            {
                userId = -1;
                var mallcardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, Mobile = mobile });
                if (mallcardRes.Code == 1 && mallcardRes.Data != null)
                {
                    userId = mallcardRes.Data.UID;
                }
            }
            var count = await userAuthInfooHiddenRepo.GetCount(mallID: mallID, uid: (userId ?? uid), orderRecords: orderRecords);
            if (count > 0 && count > (pageIndex -1) * pageSize)
            {
                List<UserAuthInfo> list = new List<UserAuthInfo>();
                Dictionary<string, UserBatchCModel> userModelDic = new Dictionary<string, UserBatchCModel>();
                long totalCount = 0;
                // 计算当前开始页面
                int pageSizeT = 500;
                int pageIndexT = (((pageIndex - 1) * pageSize) / pageSizeT) + 1;
                int maxPageIndex = pageSize / pageSizeT + pageIndexT - 1;
                do
                {
                    var listT = await userAuthInfooHiddenRepo.GetList(mallID: mallID, uid: (userId ?? uid), orderRecords: orderRecords, pageIndex: pageIndexT++, pageSize: pageSizeT);

                    if (listT?.Count > 0)
                    {
                        list.AddRange(listT);
                        totalCount += listT.Count;
                        List<GetUserBatchModel> userBatchModel = new List<GetUserBatchModel>();
                        foreach (var item in list)
                        {
                            userBatchModel.Add(new GetUserBatchModel { MallID = mallID, ParaType = 1, ParaValue = item.UID.ToString(), RefID = item.UID.ToString() });
                        }
                        var getUserBatchRes = await ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new GetUserBatchRequest { GetList = userBatchModel });
                        if (getUserBatchRes.Code == 1 && getUserBatchRes.Data != null)
                        {
                            //userModelDic = getUserBatchRes.Data.UserBatchDic;
                            foreach (var item in getUserBatchRes.Data.UserBatchDic)
                            {
                                if (!userModelDic.ContainsKey(item.Key))
                                {
                                    userModelDic.Add(item.Key, item.Value);
                                }
                            }
                        }
                    }
                } while (pageIndexT <= maxPageIndex);

                List<string> fieldName = new List<string>() {
                    "用户id",
                    "会员卡号",
                    "姓名",
                    "手机号",
                };
                var dic = await GetDiscountSetting();
                foreach (var item in dic)
                {
                    fieldName.Add(item.Value.DiscountName);
                }
                fieldName.Add("最近权益授权修改");
                var workbook = GenerateUserInfoExcelFile("UserAuthInfo", fieldName, list, userModelDic, dic);

                // 写入到客户端 
                System.IO.MemoryStream ms = new System.IO.MemoryStream();
                workbook.Write(ms);
                ms.Seek(0, SeekOrigin.Begin);
                return File(ms, "application/vnd.ms-excel", string.Format("{0}.xls", "用户授权_" + pageIndex));
            }
            else
            {
                await Response.WriteAsync("<script>alert('没有可以导出的数据"+ count + "');history.go(-1);</script>");
                return null;
            }
        }


        private HSSFWorkbook GenerateUserInfoExcelFile(string collectionName, List<string> FieldNames, List<UserAuthInfo> data, Dictionary<string, UserBatchCModel> userModelDic, Dictionary<string, ParkDiscountSetting> DiscountDic)
        {
            var workbook = new HSSFWorkbook();
            
            var worksheet = workbook.CreateSheet(collectionName);
            worksheet.DefaultColumnWidth = 5 * 4;
            worksheet.DefaultRowHeight = 19 * 20;

            var row = worksheet.CreateRow(0);
            NPOI.SS.UserModel.ICell cell = null;
            FieldNames.ForEach(x =>
            {
                cell = row.CreateCell(FieldNames.IndexOf(x));
                cell.SetCellValue(x);
            });

            data.ForEach(x =>
            {
                var user = userModelDic.Count > 0 ? userModelDic[x.UID.ToString()] : null;
                row = worksheet.CreateRow(data.IndexOf(x) + 1);
                var column = 0;
                cell = row.CreateCell(column++);
                cell.SetCellValue(x.UID);
                cell = row.CreateCell(column++);
                cell.SetCellValue(user != null ? user.CardNo : "");
                cell = row.CreateCell(column++);
                cell.SetCellValue(user != null ? user.NickName : "");
                cell = row.CreateCell(column++);
                cell.SetCellValue(user != null ? user.Mobile : "");

                foreach (var item in DiscountDic)
                {
                    if (x.AllowOrderRecord != null && x.AllowOrderRecord.Contains(item.Key))
                    {
                        cell = row.CreateCell(column++);
                        cell.SetCellValue("已授权");
                    }
                    else
                    {
                        cell = row.CreateCell(column++);
                        cell.SetCellValue("-");
                    }
                }

                cell = row.CreateCell(column++);
                cell.SetCellValue(x.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss"));

            });

            return workbook;
        }

        #endregion

        #endregion

        #region 退款单重试

        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> RefundOrderEdit(string test = "")
        {
            if (string.IsNullOrWhiteSpace(test))
            {
                Response.Redirect("/Park/List?mallID=" + Identity.MallID + "&groupID=6");
            }
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        [CheckPermission(ParkPermission.MallParkEdit)]
        [HttpPost]
        public async Task<JsonResult> DoRefundOrder(string formData, bool isFresh = false)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<Entity.ParkFeeRefundOrder>(formData, settings);
                    #region
                    if (model.ID > 0)//编辑
                    {
                        if (isFresh)
                        {
                            await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, x => x.Set(m => m.Executed, true).Set(m => m.RefundStatus, RefundStatus.RefundFail).Set(m => m.UpdateTime, DateTime.Now)
                        , writeConcern: WriteConcern.Acknowledged);
                        }
                        else
                        {
                            await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, x => x.Set(m => m.ReTryTime, DateTime.Now)
                        .Set(m => m.Executed, false)
                        .Set(m => m.RefundTryTimes, 0).Set(m => m.RefundStatus, RefundStatus.NeedRefundRetry).Set(m => m.UpdateTime, DateTime.Now)
                        , writeConcern: WriteConcern.Acknowledged);
                        }
                    }
                    #endregion
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }

        #endregion

        #region 历史订单查询

        /// <summary>
        /// 历史订单查询
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [MallPermission]
        public async Task<ActionResult> HistoryList()
        {
            ViewBag.dic = await GetDiscountSetting();

            ViewBag.Message = (HttpContext.Request.Cookies[ExportFail] == null ? "" : HttpContext.Request.Cookies[ExportFail]);
            HttpContext.Response.Cookies.Delete(ExportFail, new CookieOptions { Expires = DateTime.Now.AddYears(-30) });

            return View();
        }

        /// <summary>
        /// 历史订单查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="phoneNo"></param>
        /// <param name="OrderTradeNo"></param>
        /// <param name="PaymentPlatformTradeNo"></param>
        /// <param name="FeeID"></param>
        /// <param name="PayChannel"></param>
        /// <param name="PayType"></param>
        /// <param name="OrderStatus"></param>
        /// <param name="ParkDiscountStatus"></param>
        /// <param name="ParkRefundStatus"></param>
        /// <param name="ParkOrderStatus"></param>
        /// <param name="rights"></param>
        /// <param name="orderRecords"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        public async Task<ActionResult> HistoryListView(long? mallID, DateTime? startTime, DateTime? endTime, string plateNo = "", string barcode = "", string phoneNo = "", string OrderTradeNo = ""
           , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
           , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            
            if (mallID.HasValue && !CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID.Value, Identity.CMSUser))
            {
                ViewBag.dic = await GetDiscountSetting();
                return View();
            }
            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            if (!(startTime.HasValue && endTime.HasValue))
            {
                //两个时间必须都得有值
                ViewBag.ParkFeeOrderList = null;
                ViewBag.pager = "";
                ViewBag.pageSize = 0;

                ViewBag.dic = await GetDiscountSetting();
                return View();
            }
            // 只支持单年
            if (startTime.Value.Year != endTime.Value.Year)
            {
                //两个时间必须同一年
                ViewBag.ParkFeeOrderList = null;
                ViewBag.pager = "";
                ViewBag.pageSize = 0;

                ViewBag.dic = await GetDiscountSetting();
                return View();
            }

            List<string> yearList = new List<string>();
            bool isOneCollection = false;
            GetCollectionName(startTime.Value, endTime.Value, out yearList, out isOneCollection);
            string tablePre = "ParkFeeOrder";
            string year = startTime.Value.Year.ToString();
            string tabldeCollectionName = tablePre + year;
            if (yearList == null || yearList.Count == 0)
            {
                //两个时间必须都得有值
                ViewBag.ParkFeeOrderList = null;
                ViewBag.pager = "";
                ViewBag.pageSize = 0;

                ViewBag.dic = await GetDiscountSetting();
                return View();
            }
            List<ParkFeeOrder> parkFeeOrderListHandle = new List<ParkFeeOrder>();

            //如果只有一张表的话,和原先的逻辑相同，其实大部分的查询都是一张表
            ParkFeeOrderHistoryRepo newParkFeeOrderRepo = new ParkFeeOrderHistoryRepo(tablePre + year);
            var parkFeeOrderList = await newParkFeeOrderRepo.GetList_Extend(mallIds: mallIds, startTime: startTime, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId, pageIndex: pageIndex, pageSize: pageSize);
            var count = await newParkFeeOrderRepo.GetCount_Extend(mallIds: mallIds, startTime: startTime, endTime: endTime, plateNo: plateNo, barcode: barcode, OrderTradeNo: OrderTradeNo
                , PaymentPlatformTradeNo: PaymentPlatformTradeNo, FeeID: FeeID, PayChannel: PayChannel, PayType: PayType, OrderStatus: OrderStatus, ParkDiscountStatus: ParkDiscountStatus
                , ParkRefundStatus: ParkRefundStatus, ParkOrderStatus: ParkOrderStatus, rights: rights, orderRecords: orderRecords, phoneNo: phoneNo, userId: userId);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            
            ViewBag.ParkFeeOrderList = parkFeeOrderList;
            ViewBag.pager = pager;
            ViewBag.pageSize = pageSize;

            
            ViewBag.dic = await GetDiscountSetting();
            return View();
        }

        [CheckPermission(ParkPermission.ParkFeeOrderManagerList)]
        [MallPermission]
        public async Task ParkFeeOrderHistoryExport(long mallID, DateTime? startTime, DateTime? endTime, string plateNo = "", string barcode = "", string phoneNo = "", string OrderTradeNo = ""
           , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
           , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "")
        {
            long userId = -1;
            var mallIds = new List<long> { Identity.MallID };
            if (!string.IsNullOrEmpty(phoneNo))
            {
                var userList = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallIds[0], Mobile = phoneNo });
                if (userList.Code == 1 && userList.Data != null)
                {
                    userId = userList.Data.ID;
                }
            }
            bool hasPermission = CheckLoginUtil.IsHasPermission(string.Join(",", ParkPermission.SensitiveDataExport), 2);//siteid=2时MP标准版

            var listExporting = await orderExportTaskRepo.GetExportList(Identity.MallID, ExportStatus.Exporting, DateTime.Now.AddMinutes(-30));
            if (listExporting != null && listExporting.Count > 0)
            {
                //存在正在导出列表
                HttpContext.Response.Cookies.Append(ExportFail, HttpUtility.UrlEncode("正在导出，请等待"), new CookieOptions { Expires = DateTime.Now.AddYears(30) });
                Response.Redirect("/OrderExport/ExportTaskList?mallID=" + Identity.MallID + "&GroupID=6");
            }
            else
            {
                if (!(startTime.HasValue && endTime.HasValue))
                {
                    HttpContext.Response.Cookies.Append(ExportFail, HttpUtility.UrlEncode("导出失败，必须要选择时间范围"), new CookieOptions { Expires = DateTime.Now.AddYears(30) });
                    Response.Redirect("/ParkFeeExtend/HistoryList?mallID=" + Identity.MallID + "&GroupID=6");
                }
                // 只支持单年
                if (startTime.Value.Year != endTime.Value.Year)
                {
                    HttpContext.Response.Cookies.Append(ExportFail, HttpUtility.UrlEncode("导出失败，时间范围必须要在同一年"), new CookieOptions { Expires = DateTime.Now.AddYears(30) });
                    Response.Redirect("/ParkFeeExtend/HistoryList?mallID=" + Identity.MallID + "&GroupID=6");
                }

                //因为一年一个表，所以最多只需要查两张表，需要确定查哪两张表。
                //如果只要查一张，则用原来的接口即可支持
                List<string> yearList = new List<string>();
                bool isOneCollection = false;
                GetCollectionName(startTime.Value, endTime.Value, out yearList, out isOneCollection);
                string tablePre = "ParkFeeOrder";
                string year = startTime.Value.Year.ToString();
                string tabldeCollectionName = tablePre + year;
                if (yearList == null || yearList.Count == 0)
                {
                    HttpContext.Response.Cookies.Append(ExportFail, HttpUtility.UrlEncode("导出失败，必须要选择时间范围"), new CookieOptions { Expires = DateTime.Now.AddYears(30) });
                    Response.Redirect("/ParkFeeExtend/HistoryList?mallID=" + Identity.MallID + "&GroupID=6");
                }
                string taskId = "";
                var dic = await GetDiscountSetting();
                ParkFeeOrderHistoryRepo newParkFeeOrderRepo = new ParkFeeOrderHistoryRepo(tabldeCollectionName);
                taskId = await newParkFeeOrderRepo.Export_Extend(mallIds, startTime, endTime, plateNo, barcode, OrderTradeNo, PaymentPlatformTradeNo, FeeID, PayChannel, PayType, OrderStatus, ParkDiscountStatus, ParkRefundStatus, ParkOrderStatus, rights, orderRecords, userId, Identity.CMSUser.Name, true, phoneNo, connStringHistory, hasPermission, dic);
                try
                {
                    Response.Redirect("/OrderExport/ExportTaskList?mallID=" + Identity.MallID + "&id=" + taskId + "&GroupID=6");
                }
                catch (Exception ex)
                {

                }
            }

        }

        #endregion
    }
}