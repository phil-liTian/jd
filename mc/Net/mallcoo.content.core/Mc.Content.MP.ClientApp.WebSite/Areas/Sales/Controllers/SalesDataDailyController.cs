using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.Enum;
using Mc.Content.MP.Business.Sales;
using Mc.Content.MP.Repository;
using Mc.Content.MP.Repository.Sales;
using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.MP.WebSite.Areas.Sales.Controllers
{
    [Area("Sales")]
    public class SalesDataDailyController : BaseController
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


        #region for test


        public async Task<ActionResult> Add()
        {
            var flag = await SalesDataDailyBusiness.InsertAsync();

            return Content(flag ? "success" : "failure");
        }

      

        #endregion


        #region 日销售数

        /// <summary>
        /// 日销售数据列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="articleId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SalesDataDailyList)]
        public ActionResult List(long mallID)
        {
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
        [CheckPermission(PermissionList.SalesDataDailyList)]
        public async Task<PartialViewResult> ListView(long mallID,bool? isFinished, DateTime? startTime, DateTime? endTime, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = SalesDataDailyBusiness.GetListAsync(mallID, isFinished, startTime, endTime, pageIndex, pageSize);
            var count = SalesDataDailyBusiness.GetCountAsync(mallID, isFinished, startTime, endTime);
			
            await Task.WhenAll(list, count);

            foreach (var item in list.Result)
            {
                var result = await SalesDataRepository.GetListAsync(mallID: mallID,status:ApproveStatus.Approved, startTime: item.IncomeDate, endTime: item.IncomeDate, pageSize:999999);
                if (result!=null && result.Count() > 0 ) {
                    item.ApproveAmount = result.Sum(t => t.IncomeAmount);
                    item.ApproveCount = result.Sum(t=>t.IncomeCount);
                }

            }
           
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");

            return PartialView(list.Result);
        }


        /// <summary>
        /// 获取未上报的商户
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyEdit)]
        public JsonResult GetUnFinishedShopList(long mallID, DateTime incomeDate)
        {
            try
            {
                var unFinishedShopList = SalesDataBusiness.GetUnFinishedShopList(mallID, incomeDate);

                return Json(new { success = true,list= unFinishedShopList});
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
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
        [CheckPermission(PermissionList.SalesDataDailyList)]
        public async Task<ActionResult> DataList(long mallID,DateTime incomeDate)
        {
            var mallConfig = await mallConfigRepo.GetAsync(mallID);
            
            var shopGroupList = await SalesShopGroupBusiness.GetListAsync(mallID, 1, 99999);
            var unFinishedShopGroupList = new List<SalesShopGroup>();//商户组别未上报
            var unFinishedShopList = SalesDataBusiness.GetUnFinishedShopList(mallID, incomeDate);//获取所有未上报的商户
            if (mallConfig != null && mallConfig.IsSalesShopGroup)
            {
                foreach (var item in shopGroupList)
                {
                    var salesShopGroup = new SalesShopGroup();
                    var res = SalesDataBusiness.GetUnFinishedShopList(mallID, incomeDate, item.ShopNameLists);
                    salesShopGroup.Name = item.Name;
                    salesShopGroup.ShopNameLists = res.ToList();
                    if (salesShopGroup.ShopNameLists.Count>0) {//组别内有数据才添加
                        unFinishedShopGroupList.Add(salesShopGroup);
                    }
                    
                    unFinishedShopList = unFinishedShopList.Where(s => !res.Contains(s));//每次去除组别的商户 剩余未其他分组
                }
                if (unFinishedShopList.ToList().Count>0) {
                    unFinishedShopGroupList.Add(new SalesShopGroup()
                    {
                        Name = "其他",
                        ShopNameLists = unFinishedShopList.ToList(),
                    });
                }
                
            }
            else {
                ViewBag.unFinishedShopList = unFinishedShopList.ToList();//未开启 应用商户组别配置  则展示全部未上报商户
            }

            ViewBag.ShopGroupList = shopGroupList;
            ViewBag.unFinishedShopGroupList = unFinishedShopGroupList;
            ViewBag.IsSalesShopGroup = mallConfig != null ? mallConfig.IsSalesShopGroup : false;
            ViewBag.IncomeDate = incomeDate;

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
        [CheckPermission(PermissionList.SalesDataDailyList)]
        public async Task<PartialViewResult> DataListView(long mallID, long? shopID, ApproveStatus? status, DateTime incomeDate, long? shopGroupID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {

            var list = SalesDataBusiness.GetListAsync(mallID, shopID, incomeDate, incomeDate, status, shopGroupID, pageIndex: pageIndex, pageSize: pageSize);
            var count = SalesDataBusiness.GetCountAsync(mallID, shopID, incomeDate, incomeDate, status, shopGroupID);

            await Task.WhenAll(list, count);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");

            return PartialView(list.Result);
        }

        /// <summary>
        /// 删除商户数据
        /// </summary>
        /// <param name="sdid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyEdit)]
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


    }
}