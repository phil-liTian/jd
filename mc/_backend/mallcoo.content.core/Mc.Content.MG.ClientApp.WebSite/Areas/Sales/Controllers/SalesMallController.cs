using Mc.Content.ClientApp.Service.ContractModel;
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
    [UserType(MPUserIdentity.Enum.CMSUserType.MallUser)]

    public class SalesMallController :BaseController
    {
        // GET: Sales/SalesMarket
        [CheckPermission(PermissionList.SalesDataMonthlyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public ActionResult Index()
        {
            //APICheckServiceMarket("SM_Sales");
            DateTime thisTime = DateTime.Now;
            List<string> list = new List<string>();
            list.Add(thisTime.ToString("yyyy年MM月"));
            int t=0;

            for (int i = 1; i <= 11; i++)
            {
                t++;
                list.Add(thisTime.AddMonths(t*-1).ToString("yyyy年MM月"));
            }

            return View(list);
        }
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> GetDayStatistic(string t)
        {
            //APICheckServiceMarket("SM_Sales");
            DateTime thisTime = DateTime.Now;
            DateTime n;
            if (DateTime.TryParse(t, out n))
            {
                thisTime = Convert.ToDateTime(t);
            }

            try
            {
                var d = await Mc.Content.Client.APIClient.GetInstance.GetDaySales(new GetDaySalesData()
                {
                    MallId = Identity.MallID,
                    Time = thisTime
                });
                if (d.Code != 1)
                {
                    return Json(new ResponseModel() { Code = -1 });
                }
                return Json(d);
            }
            catch (Exception ex)
            {
                return Content("访问出错"+ex);
                throw;
            }

        }
        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> SalesSearch(string t)
        {
            //APICheckServiceMarket("SM_Sales");
            DateTime thisTime = DateTime.Now;
            DateTime n;
            if (DateTime.TryParse(t, out n))
            {
                thisTime = Convert.ToDateTime(t);
            }
            ViewBag.time = thisTime.ToString("yyyy-MM-dd");
            var result = await Mc.Content.Client.APIClient.GetInstance.GetShopGroupList(new MallIDReq()
            {
                MallID = Identity.MallID,
            });
            List<SalesShopGroupResponse> ShopGrouplist = new List<SalesShopGroupResponse>();
            if (result.Code==1) {
                ShopGrouplist = result.Data;
            }

            ViewBag.ShopGrouplist = ShopGrouplist;
            return View();
        }

        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> GetUnFinishedShop(string t, long shopGroupID,string shopName)
        {
            try
            {
                //APICheckServiceMarket("SM_Sales");
                DateTime thisTime = DateTime.Now;
                DateTime n;
                if (DateTime.TryParse(t, out n))
                {
                    thisTime = Convert.ToDateTime(t);
                }

                var result = await Mc.Content.Client.APIClient.GetInstance.GetUnFinishedShopListByShopGroupID(new UnFinishedShopByShopGroup()
                {
                    MallID = Identity.MallID,
                    Time = thisTime,
                    ShopGroupID = shopGroupID,
                    ShopName = shopName
                });
                List<string> list = new List<string>();
                if (result.Code == 1)
                {
                    list = result.Data;
                }
                else
                {
                    return Json(new { Code = 1, Message = "内部出错", Count = -99 });
                }

                var result2 = await Mc.Content.Client.APIClient.GetInstance.GetShopListByMallId(new MallIDReq()
                {
                    MallID = Identity.MallID,
                });

                int count = 0;
                if (result2.Code == 1)
                {
                    count = result2.Data.Count - list.Count;
                }
                else
                {
                    return Json(new { Code = 1, Message = "内部出错", Count = -99 });
                }
                int yesCount = count <= 0 ? 0 : count;
              
                int noCount = list.Count;
                return Json(new { Code = 1, List = list.Take(10), Count = noCount, YesCount=yesCount });
            }
            catch (Exception ex)
            {
                return Json(new { Code = 1, Message = "内部出错", Count = -99 });
                throw;
            }
          
        }

        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> SalesSearchDetails(string t)
        {
            //APICheckServiceMarket("SM_Sales");
            DateTime thisTime = DateTime.Now;
            DateTime n;
            if (DateTime.TryParse(t, out n))
            {
                thisTime = Convert.ToDateTime(t);
            }

            var result = await Mc.Content.Client.APIClient.GetInstance.GetUnFinishedShopGroupList(new GetDaySalesData()
            {
                MallId = Identity.MallID,
                Time = thisTime
            });
            List<UnFinishedShopGroup> list = new List<UnFinishedShopGroup>();
            if (result.Code == 1)
            {
                list = result.Data;
            }
            return View(list);
        }
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> SearchData(int State, string Time, string ShopName="", int  pageIndex=1,int pageSize=10, long shopGroupID = 0)
        {
           //APICheckServiceMarket("SM_Sales");
            DateTime t = DateTime.Now;
            if (!string.IsNullOrEmpty(Time))
            {
                t = Convert.ToDateTime(Time);
            }

            int? st = null;
            if (State != -9999)
            {
                st = State;
            }
            var d = await Mc.Content.Client.APIClient.GetInstance.SearchData(new GetSearchData()
            {
                MallId = Identity.MallID,
                ShopName = ShopName,//  long.Parse(ShopId),
                Status = st,
                ThisTime = t,
                ShopGroupID = shopGroupID,
                PageIndex =pageIndex,
                PageSize=pageSize
            });

            //var d = new ResponseModel<List<SearchDataRes>> ();
            //d.Code = 1;
            //d.Message = "100";

            //var ds = new List<SearchDataRes>();

            //for (int i = 0; i < 100; i++)
            //{
            //    ds.Add( new SearchDataRes() { IncomeDate=DateTime.Now, ShopId=10, ShopName=""+i, Status=1, StatusStr="pppp" });
            //}


            //d.Data = ds.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return Json(d);
        }

        [CheckPermission(PermissionList.SalesDataDailyList)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> SalesDetails(long sId,string Time)
        {
            
           //APICheckServiceMarket("SM_Sales");
            DateTime t = DateTime.Now;
            if (!string.IsNullOrEmpty(Time))
            {
                t = Convert.ToDateTime(Time);
            }
            var d = await Mc.Content.Client.APIClient.GetInstance.GetSalesDataDetails(new GetSalesDetails()
            {
                IncomeDate = t,
                 MallId=Identity.MallID, //  Identity.MallID,
                  ShopId= sId
            });
            if (d.Code != 1 || d.Data == null)
            {
                return Content("未查到上报数据！");
            }

            return View(d.Data);
        }
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataDel)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> Del(long sId, string Time)
        {
           //APICheckServiceMarket("SM_Sales");
            DateTime s;
            if (!DateTime.TryParse(Time, out s) || sId <= 0)
            {
                return Json(new ResponseModel() { Code=-1, Message="参数错误" });
            }
            try
            {
                var d = await Mc.Content.Client.APIClient.GetInstance.DeleteByDayAsync(new GetSalesDataWhere()
                {
                    IncomeDate = Convert.ToDateTime(Time),
                    MallId =  Identity.MallID, //  Identity.MallID,
                    ShopId = sId
                });

                return Json(d);
            }
            catch (Exception ex)
            {
                throw;
            }
           
        }
        [HttpPost]
        [CheckPermission(PermissionList.SalesDataApprove)]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCsalesdatadaily")]
        public async Task<ActionResult> Reviewed(int State,long sId,string Time,string Reason="")
        {
           //APICheckServiceMarket("SM_Sales");
            DateTime s;
            if (!DateTime.TryParse(Time, out s) || sId <= 0)
            {
                return Json(new ResponseModel() { Code = -1, Message = "参数错误" });
            }
            if (State == 0 && string.IsNullOrEmpty(Reason))
            {
                return Json(new ResponseModel() { Code = -1, Message = "驳回理由不能为空！" });
            }
            var d = await Mc.Content.Client.APIClient.GetInstance.SalesReviewed(new SalesReviewedReq()
            {
                Time = Convert.ToDateTime(Time),
                ShopId = sId,
                Approver = Identity.CMSUser.Name,
                ApproverID = Identity.CMSUser.ID,
                MallId = Identity.MallID,
                Reason = Reason,
                State=State
            });
            return Json(d);
        }


    }




}