using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Enum;
using Mc.Content.MG.ClientApp.WebSite.Controllers;
using Mc.Content.MG.ClientApp.WebSite.Filters;
using Mc.Content.MG.ClientApp.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;


namespace Mc.Content.MG.ClientApp.WebSite.Areas.Sales.Controllers
{
    [Area("Sales")]
    [UserType(MPUserIdentity.Enum.CMSUserType.ShopUser)]
    public class SalesShopController : BaseController
    {

        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> Index(string t="")
        {
            DateTime thisTime = DateTime.Now;
            DateTime n;
            if (DateTime.TryParse(t, out n))
            {
                thisTime = Convert.ToDateTime(t);
            }

            //APICheckServiceMarket("SM_Sales");
            ViewBag.mallId = Identity.MallID;
            ViewBag.ShopId = Identity.ShopID;
            ViewBag.ShopName = Identity.ShopName;
            ViewBag.ThisTime = thisTime;


            var config = await Mc.Content.Client.APIClient.GetInstance.GetMallConfig(new MallIDReq() { MallID = Identity.MallID });
            if (config.Code != 1 || config.Data == null)
            {
                return Content("获取配置信息出错");
            }
            ViewBag.config = config.Data;
            return View();
        }
        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> CashConfig()
        {
            //APICheckServiceMarket("SM_Sales");
            var config = await Mc.Content.Client.APIClient.GetInstance.GetMallConfig(new MallIDReq() { MallID = Identity.MallID });
            return Json(config);
        }


        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> TimeTmp(string t)
        {
           //APICheckServiceMarket("SM_Sales");
            DateTime thisTime = DateTime.Now;
            DateTime n;
            if (DateTime.TryParse(t, out n))
            {
                thisTime = Convert.ToDateTime(t);
            }
            var d = await GetReportedStatus(thisTime);

            ViewBag.thisTime = thisTime;
            if ( d.Code== 1)
            {
                return PartialView(d.Data);
            }
            return Content("加载状态失败");
        }
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> GetStatus(string t)
        {
            DateTime s;
            if (DateTime.TryParse(t, out s))
            {
               //APICheckServiceMarket("SM_Sales");
                var d = await GetReportedStatus(Convert.ToDateTime(t));
                return Json(d);
            }
            return Json(new {Code=-1,Data="时间格式错误" });
          
        }
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        private async Task<ResponseModel<Dictionary<string, List<int>>>> GetReportedStatus(DateTime thisTime)
        {
           //APICheckServiceMarket("SM_Sales");

            DateTime startTime  = thisTime.AddMonths(-1);
            DateTime endTime = thisTime.AddMonths(1);
            
            var req = new GetReportedStatusRequest();
            req.StartDate = startTime.ToString("yyyy-MM");
            req.EndDate = endTime.ToString("yyyy-MM");
            req.MallID = Identity.MallID;
            req.ShopID = Identity.ShopID;

            try
            {
                var d= await Mc.Content.Client.APIClient.GetInstance.GetReportedStatusV2(req);  // GetReportedStatus(req);
                return d;
            }
            catch (Exception ex)
            {

                throw;
            }

          
        }

        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task< ActionResult> UploadListTmpl(string selectDay) 
        {
           //APICheckServiceMarket("SM_Sales");
            List<GetSalesDataModel> list = null;
            List<SalesCashTypeModel> cashTypeList = null;

            DateTime thisTime = DateTime.Now;
            DateTime n;

            if ( DateTime.TryParse(selectDay,out n))
            {
                thisTime = Convert.ToDateTime(selectDay);
            }

            thisTime = Convert.ToDateTime(thisTime.ToString("yyyy-MM-dd"));

            var req = new GetSalesDataRequest() { MallID = Identity.MallID, ShopID = Identity.ShopID, IncomeDate = thisTime };
            var result = await Mc.Content.Client.APIClient.GetInstance.GetSalesDataV2(req);
            if (result.Code == 1)
            {
                list = result.Data;
            }
            if (list != null && list.Count() > 0 && list[0].ApproveStatus == (int)ApproveStatus.Approved)
            {
                cashTypeList = new List<SalesCashTypeModel>();
                foreach (var item in list)
                {
                    cashTypeList.Add(new SalesCashTypeModel() { ID=item.CashTypeID, Name=item.CashType, IsRequire=false });
                }
            }
            else
            {
                var d = await Mc.Content.Client.APIClient.GetInstance.GetSalesCashTypeV2(new GetSalesCashTypeRequest { MallID = Identity.MallID });
                if (d.Code == 1)
                {
                    cashTypeList = d.Data;
                }
                else
                {
                    return Content("类别加载失败！");
                }
            }
            var config = await Mc.Content.Client.APIClient.GetInstance.GetMallConfig(new MallIDReq() { MallID = Identity.MallID });
            if (config.Code != 1 || config.Data == null)
            {
                return Json(new ResponseModel() { Code = -1, Message = "获取配置信息出错！" });
            }

            ViewBag.IsBusinessHours = config.Data.IsBusinessHours;
            ViewBag.SalesCashType = cashTypeList;
            return PartialView(list);
        }

        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyEdit)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> AddSalesData(List<SalesDataModel> list,string remark)
        {
            try
            {
                AddSalesDataRequest request = new AddSalesDataRequest();
                request.List = list;
                //APICheckServiceMarket("SM_Sales");
                if (list[0].BusinessStartTime >= list[0].BusinessEndTime)
                {
                    return Json(new ResponseModel() { Code = -1, Message = "营业时间-开始时间 不能大于 营业时间-结束时间" });
                }

                var CashTypeList = await Mc.Content.Client.APIClient.GetInstance.GetSalesCashTypeV2(new GetSalesCashTypeRequest { MallID = Identity.MallID });
                if (CashTypeList.Code != 1 || CashTypeList.Data==null || CashTypeList.Data.Count<=0)
                {
                    return Json(new ResponseModel() { Code = -1, Message = "获取收银方式出错！" });
                }
                var config = await Mc.Content.Client.APIClient.GetInstance.GetMallConfig(new MallIDReq() { MallID= Identity.MallID } );
                if (config.Code != 1 || config.Data == null)
                {
                    return Json(new ResponseModel() { Code = -1, Message = "获取配置信息出错！" });
                }
                if (config.Data.IsSaleDataNeedPhoto && (list[0].Photos == null || list[0].Photos.Count <= 0))
                {
                    return Json(new ResponseModel() { Code = -1, Message = "请上传单据图！" });
                }
                foreach (var item in request.List)
                {
                    if (
                        (item.IncomeAmount < 0 && item.IncomeCount < 0) 
                        || item.IncomeAmount == 0 && item.IncomeCount !=0
                        || item.IncomeAmount != 0 && item.IncomeCount == 0
                        )
                    {
                        return Json(new ResponseModel() { Code = -1, Message = "上传数据错误" });
                    }
                }

                foreach (var item in CashTypeList.Data.Where(x=>x.IsRequire))
                {
                    var rt = request.List.Where(x => x.CashTypeID == item.ID);
                    if (rt == null || rt.Count() <= 0)
                    {
                        return Json(new ResponseModel() { Code = -1, Message = item.Name+"为必填项" });
                    }
                }

                request.List.ForEach(m => {
                    m.Creator = Identity.CMSUser.Name;
                    m.CreatorID = Identity.CMSUser.ID;
                    m.MallID = Identity.MallID;
                    m.ShopID = Identity.ShopID;
                    m.ShopName = Identity.ShopName;
                });

                var result = await Mc.Content.Client.APIClient.GetInstance.AddSalesDataV2(request);


                return Json(result);
            }
            catch (Exception ex)
            {

                throw;
            }

          
        }


        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyEdit)]
        public async Task<ActionResult> AddSalesDataConfig()
        {
            var config = await Mc.Content.Client.APIClient.GetInstance.GetMallConfig(new MallIDReq() { MallID = Identity.MallID });
            if (config.Code != 1 || config.Data == null)
            {
                return Json(new ResponseModel() { Code = -1, Message = "获取配置信息出错！" });
            }
            return Json(config.Data);
        }



        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async  Task<ActionResult> GetDataStatistics(string time)
        {

          //APICheckServiceMarket("SM_Sales");
            DateTime t = DateTime.Now;
            if (!string.IsNullOrEmpty(time))
            {
                t = Convert.ToDateTime(time);
            }
            var d = await Mc.Content.Client.APIClient.GetInstance.GetSalesDataMonth(new GetSalesDataWhere()
            {
                IncomeDate=t,
                MallId=Identity.MallID,
                ShopId=Identity.ShopID
            });
            if (d.Code == 1)
            {
                return View(d.Data);
            }
            return View();
        }

        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> ShopStatistics(string time="")
        {
            //APICheckServiceMarket("SM_Sales");
            DateTime t = DateTime.Now;
            if (!string.IsNullOrEmpty(time))
            {
                t = Convert.ToDateTime(time);
            }
            var d = await Mc.Content.Client.APIClient.GetInstance.GetSalesDataMonth(new GetSalesDataWhere()
            {
                IncomeDate = t,
                MallId = Identity.MallID,
                ShopId = Identity.ShopID
            });
            if (d.Code == 1)
            {
                return View(d.Data);
            }
            return View();
        }



        //[HttpPost]
        //[CheckPermission(PermissionList.sd_SalesData)]
        //public async Task<ActionResult> GetSalesData(GetSalesDataRequest request)
        //{
        //    APICheckServiceMarket("SM_Sales");
        //    return Json(await Mc.Content.Client.APIClient.GetInstance.GetSalesData(request));
        //}
        //[HttpPost]
        //[CheckPermission(PermissionList.sd_SalesData)]
        //public async Task<ActionResult> GetReportedStatus(GetReportedStatusRequest request)
        //{
        //    APICheckServiceMarket("SM_Sales");
        //    return Json(await Mc.Content.Client.APIClient.GetInstance.GetReportedStatus(request));
        //}
        //[HttpPost]
        //[CheckPermission(PermissionList.sd_SalesData)]
        //public async Task<ActionResult> AddSalesData(AddSalesDataRequest request)
        //{
        //    APICheckServiceMarket("SM_Sales");
        //    var name = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetNameByID(Identity.MallID, Identity.ShopID);
        //    request.List.ForEach(m => {
        //        m.Creator = Identity.CMSUser.Name;
        //        m.CreatorID = Identity.CMSUser.ID;
        //    });
        //    return Json(await Mc.Content.Client.APIClient.GetInstance.AddSalesData(request));
        //}
        //[HttpPost]
        //[CheckPermission(PermissionList.sd_SalesData)]
        //public async Task<ActionResult> GetSalesCashType(long mallId)
        //{
        //    APICheckServiceMarket("SM_Sales");
        //    var d = await Mc.Content.Client.APIClient.GetInstance.GetSalesCashType(new GetSalesCashTypeRequest { MallID = mallId });
        //    return Json(d);
        //}

    }
}