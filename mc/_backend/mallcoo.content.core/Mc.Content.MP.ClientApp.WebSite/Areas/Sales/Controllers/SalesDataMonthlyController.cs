using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.Enum;
using Mc.Content.MP.Business.Sales;
using Mc.Content.MP.Repository;
using Mc.Content.MP.Repository.Base;
using Mc.Content.MP.Repository.Sales;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Mc.Content.ViewModel.Sales;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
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
    [Area("Sales")]
    public class SalesDataMonthlyController : BaseController
    {
        #region 实例化
        private ExportExcelRepo exportExcelRepo = RepositoryContainer.Resolve<ExportExcelRepo>();

        private static Mc.Mall.SharedRepository.ShopRepo shopRepo =>RepositoryContainer.Resolve<Mc.Mall.SharedRepository.ShopRepo>();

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

        /// <summary>
        /// 销售数据
        /// </summary>
        private static SalesDataRepo salesDataRepository
        {
            get
            {
                return RepositoryContainer.Resolve<SalesDataRepo>();
            }
        }
        #endregion
        #region 月销售数

        /// <summary>
        /// 日销售数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="articleId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SalesDataMonthlyList)]
        public ActionResult List(long mallID)
        {
            //var s = 1;
            //var d = DateTime.Parse(s.ToString());
            return View();
        }


        /// <summary>
        /// 月度销售数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SalesDataMonthlyList)]
        public async Task<PartialViewResult> ListView(long mallID, bool? isFinished, DateTime? startTime, DateTime? endTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = SalesDataDailyBusiness.GetMonthlyListAsync(mallID, isFinished, startTime, endTime, pageIndex, pageSize);
            var count = SalesDataDailyBusiness.GetCountAsync(mallID, isFinished, startTime, endTime);

            await Task.WhenAll(list, count);

            foreach (var item in list.Result)
            {
                DateTime startDate = item.IncomeDate.AddDays(1 - item.IncomeDate.Day);
                DateTime lastDate = item.IncomeDate.AddDays(1 - item.IncomeDate.Day).AddMonths(1).AddDays(-1);
                var result = await salesDataRepository.GetListAsync(mallID: mallID, status: ApproveStatus.Approved, startTime: startDate, endTime: lastDate, pageSize: 999999);
                if (result != null && result.Count() > 0)
                {
                    item.ApproveAmount = result.Sum(t => t.IncomeAmount);
                    item.ApproveCount = result.Sum(t => t.IncomeCount);
                }

            }

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");
            ViewBag.mallID = mallID;

            return PartialView(list.Result);
        }

        #endregion 

        #region 商户数据明细

        /// <summary>
        /// 商户数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="incomeDate"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SalesDataMonthlyList)]
        public async Task<ActionResult> DataList(long mallID, DateTime incomeDate)
        {
            var shopGroupList = await SalesShopGroupBusiness.GetListAsync(mallID, 1, 99999);
            var mallConfig = await mallConfigRepo.GetAsync(mallID);

            ViewBag.ShopGroupList = shopGroupList;
            ViewBag.IsSalesShopGroup = mallConfig != null ? mallConfig.IsSalesShopGroup : false;
            ViewBag.incomeDate = incomeDate;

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
        [CheckPermission(PermissionList.SalesDataMonthlyList)]
        public async Task<PartialViewResult> DataListView(long mallID, DateTime incomeDate,  string name,long? ShopGroupID, string jsFunc = "", int pageIndex = 1, int pageSize = 10)
        {
            List<Mall.GeneralEntity.Shop> list = new List<Mall.GeneralEntity.Shop>();
            long count = 0;

            DateTime lastDate = incomeDate.AddDays(1 - incomeDate.Day).AddMonths(1).AddDays(-1);
            var shopIds = SalesDataBusiness.GetFinishedShops(mallID, incomeDate, lastDate);
            //List<long> shopIds = new List<long>();
            List<long> shopIDList = null;
            if (ShopGroupID.HasValue)
            {
                shopIDList = await SalesShopGroupBusiness.GetShopIDList(ShopGroupID.Value);
            }
            list = shopRepo.GetSuggestList(mallId: mallID, name: name, exIds: shopIds, shopIDList: shopIDList, pageIndex: pageIndex, pageSize: pageSize);
            if (list != null && list.Count() > 0)
            {
                count = shopRepo.GetCount(mallID, name, shopIds, shopIDList);
                List<long> shopIDs = list.Select(x => x.ID).ToList();
                List<SalesData> listByShop = SalesDataBusiness.GetListByShops(ViewBag.MallID, shopIDs, incomeDate, lastDate);
                ViewBag.listByShop = listByShop;
            }
            
            ViewBag.incomeDate = incomeDate;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return PartialView(list);
        }

        #endregion

        /// <summary>
        /// 重新计算
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyReCount)]
        public async Task<JsonResult> ReCountMonth(long mallId, string mallName, DateTime incomeDate)
        {
            try
            {
                var msg = "";
                DateTime lastDate = incomeDate.AddDays(1 - incomeDate.Day).AddMonths(1).AddDays(-1);
                var list = await SalesDataDailyBusiness.GetListAsync(mallId, null, incomeDate, lastDate, 1, 999999);
                if (list!=null && list.Count()>0) {
					foreach (var item in list)
					{
                        var res = await SalesDataBusiness.ReCountByDayAsync(mallId, mallName, item.IncomeDate);
                        if (!res.Equals("SUCCESS")) {
                            msg += item.IncomeDate+"重算失败:"+res+";"; 
                        }
                    }
                }
               
                if (msg=="")
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, err = msg });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

    }
}