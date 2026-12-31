using System.Text.RegularExpressions;
using System.Web;
using Mallcoo.AspNetCore.Mobile.Hybrid;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Mall;
using Mc.CardVoucher.ClientApp.Service.Lapp;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.Mobile.WebSite.Util;
using Mc.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.CardVoucher.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 模板
    /// </summary>
    public class TemplateController : Controller
    {
        private static MyCouponService myCouponService = new MyCouponService();

        // GET: Template/Coupon
        [HttpPost]
        public ActionResult Details([FromBody]GetDetailByIDModel cim, bool isShowVeri = true)
        {
            List<DailyPartTime> dptlist = new List<DailyPartTime>();
            if (cim.Week != null)
            {
                for (int i = 0; i < cim.Week.Length; i++)
                {
                    if (cim.TimeBegin != null && cim.TimeBegin.Length > 0)
                    {
                        dptlist.Add(new DailyPartTime() { Week = cim.Week[i], TimeBegin = cim.TimeBegin[i], TimeEnd = cim.TimeEnd[i] });
                    }
                    else
                    {
                        dptlist.Add(new DailyPartTime() { Week = cim.Week[i] });
                    }
                }
            }

            cim.DPTList = dptlist;
            ViewBag.JsonData = JsonConvert.SerializeObject(cim);
            //Dictionary<string, string> shoplistdic = new Dictionary<string, string>();
            //if (cim.ShopListDic != null && cim.ShopListDic.Length > 0)
            //{
            //    for (int i = 0; i < cim.ShopListDic.Length; i++)
            //    {
            //        try
            //        {
            //            shoplistdic.Add(cim.ShopListDic[i].Split(':')[0], cim.ShopListDic[i].Split(':')[1]);
            //        }
            //        catch (Exception)
            //        {
            //            shoplistdic[cim.ShopListDic[i].Split(':')[0]] = shoplistdic[cim.ShopListDic[i].Split(':')[0]] + "、" + cim.ShopListDic[i].Split(':')[1];
            //        }
            //    }
            //}
            List<DailyPartTime> dptList = new List<DailyPartTime>();
            DailyPartTime dpt;
            foreach (var item in cim.DPTList)
            {
                dpt = new DailyPartTime();
                dpt.Week = item.Week;
                dpt.TimeBegin = new TimeSpan(item.TimeBegin.Hours, item.TimeBegin.Minutes, 0);
                dpt.TimeEnd = new TimeSpan(item.TimeEnd.Hours, item.TimeEnd.Minutes, 59);
                dptList.Add(dpt);
            }
            cim.DPTList = dptList;
            cim.PartTime = CouponBusiness.GetPartTime(cim.PartTimeList, ModelConverter.ConvertObject<List<DailyPartTime>,List<Entity.DailyPartTime>>(cim.DPTList));
            ViewBag.Data = cim;
            //ViewBag.ShopListDic = shoplistdic;
            ViewBag.isShowVeri = isShowVeri;

            ViewBag.SiteDomain_Res = BasicWebConfig.SiteDomain_Res;
            ViewBag.SiteDomain_Current = string.Format("{0}://{1}", Request.Scheme, Request.Host.Host);

            //HttpContext.Response.Headers.Append("Access-Control-Allow-Origin", "*");

            return View("Details");
        }

        /// <summary>
        /// 卡券预览
        /// </summary>
        /// <param name="cvrID">券规则ID</param>
        /// <returns></returns>
        public async Task<ActionResult> Detail_Lapp(long cvrID)
        {
            string _type = Request.TryGetValue("_type");
            long mallID = Convert.ToInt64(Regex.Replace(Request.Path, @"[^\d.\d]", ""));
            Mall.Enum.DataSource dataSource = Mc.Mall.Enum.DataSource.Web;
            if (!System.Enum.TryParse(_type, out dataSource))
            {
                dataSource = Mc.Mall.Enum.DataSource.Web;
            }
            HttpContextData.DataSource = dataSource;
            var cvrInfo = await CouponRuleService.GetInstance.GetCVRInfo(cvrID);
            GetDetailByIDModel cim = null;
            if (cvrInfo == null)
            {
                return RedirectToAction("index", "Error", new { msg = "获取券信息失败" });
            }
            #region 时段和星期处理
            int[] week = null;
            if (cvrInfo.PartTimeList != null && cvrInfo.PartTimeList.Any())
            {
                week = cvrInfo.PartTimeList.ToArray();
            }
            TimeSpan[] timeBegin = null;
            TimeSpan[] timeEnd = null;
            if (cvrInfo.DPTList != null && cvrInfo.DPTList.Any())
            {
                timeBegin = cvrInfo.DPTList.Select(x => x.TimeBegin).ToArray();
                timeEnd = cvrInfo.DPTList.Select(x => x.TimeEnd).ToArray();
            }
            #endregion
            var typeName = cvrInfo.Type.Description().Substring(0, 1);
            typeName = typeName == "优" ? "惠" : typeName;

            #region 获取业态与商户信息
            List<GetShopByCVRIDModel> mallShopList = null; //ModelConverter.ConvertObject< List < GetShopByCVRIDModel >, List<GetShopByCVRIDModel>>()
            var getShopByCVRIDResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetShopByCVRIDAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetShopByCVRIDParam() { CVRID = cvrID, MallID = mallID });
            if (getShopByCVRIDResponse.Code == Coupon.API.ClientCode.APIClientCode.Success && getShopByCVRIDResponse.Data != null)
            {
                mallShopList = ModelConverter.ConvertObject<List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetShopByCVRIDModel>, List<GetShopByCVRIDModel>>(getShopByCVRIDResponse.Data);
            }
            #endregion

            //券简介拼接
            string desc = CouponBusiness.GenerateCouponDesc((Mc.CardVoucher.Enum.CardVoucherType)cvrInfo.Type, cvrInfo.DiscountAmount, cvrInfo.InsteadMoney
                , cvrInfo.InsteadTime, cvrInfo.Deductible, cvrInfo.ReduceMoney, cvrInfo.ExchangeInfo, cvrInfo.YouHuiInfo, cvrInfo.Desc);

            #region 结果拼接
            cim = new GetDetailByIDModel()
            {
                ConsumerHotline = cvrInfo.ConsumerHotline,
                cvrID = cvrID,
                Desc = desc,
                DPTList = null,
                IsPwdForVerify = cvrInfo.IsPwdForVerify,
                Name = cvrInfo.Name,
                ShowType = (int)cvrInfo.ShowType,
                Subtitle = cvrInfo.Subtitle,
                TimeBegin = timeBegin,
                TimeEnd = timeEnd,
                expDate = cvrInfo.ValidityDateDesc,
                TypeID = (int)cvrInfo.Type,
                TypeName = typeName,
                UseDesc = cvrInfo.UseDesc,
                Verification = (int)cvrInfo.Verification,
                PartTimeList = cvrInfo.PartTimeList,
                MallShopList = mallShopList
            };
            #endregion
            return Details(cim, false);
        }

    }
}