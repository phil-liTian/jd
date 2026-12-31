using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    //合景报表
    public partial class ReportController : BaseController
    {
        [CheckPermission(PermissionList.KWGReport_ShopAndCoupon)]
        [HttpGet]
        public async Task<ActionResult> KWGSShopAndCoupon(string malls, string cvrs, DateTime? startDate, DateTime? endDate, long mallGroupId = 1770L)
        {
            var mallListRes = await Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(new Mall.Service.ContractModel.GetGroupMallRequest()
            {
                GroupID = mallGroupId,
            });
            if (mallListRes.Code == 1 && mallListRes.Data.List != null)
            {
                ViewBag.Malls = mallListRes.Data.List;
            }
            if (!string.IsNullOrWhiteSpace(cvrs) || (startDate.HasValue && endDate.HasValue && startDate.Value.Date <= endDate.Value.Date))
            {
                bool isFilterMall = true;
                List<long> mallIds = new List<long>();
                string[] cvrNos;
                if (string.IsNullOrEmpty(malls))
                {
                    isFilterMall = false;
                }
                else
                {
                    foreach (var item in malls.Split(','))
                    {
                        long mid;
                        if (long.TryParse(item, out mid))
                        {
                            mallIds.Add(mid);
                        }
                    }
                }
                if (mallIds.Count == 0)
                {
                    isFilterMall = false;
                }
                else
                {
                    ViewBag.SelectMallIds = mallIds;
                }

                if (string.IsNullOrWhiteSpace(cvrs))
                {
                    cvrNos = new string[] { };
                }
                else
                {
                    startDate = new DateTime(2001, 1, 1);
                    endDate = DateTime.Now.Date;
                    cvrNos = cvrs.Split(',');
                }

                long exMallId = 11921L;
                if (Util.CommonBLL.IsPublished == "false")
                {
                    exMallId = 11597L;
                }
                var res = new List<Models.Report.KWG.ShopAndCoupon>();
                var tuanPageDic = new Dictionary<string, List<Models.Report.KWG.ShopAndCoupon>>();
                var reportDic = new Dictionary<string, List<Models.Report.KWG.ShopAndCoupon>>();
                var voucherDic = new Dictionary<long, double>();

                var tasks = new List<Task>();
                var biRequestA = await BIBusiness.GetBIRequest(exMallId, "CouponSendDetail");
                biRequestA.StartDate = startDate.Value.ToString("yyyy-MM-dd");
                biRequestA.EndDate = endDate.Value.ToString("yyyy-MM-dd");
                if (cvrNos.Length > 0)
                {
                    biRequestA.AddCondition(new BIAPIClient.ContractModel.BIConditionModel()
                    {
                        Code = "coupon_rule_no",
                        Operator = "in",
                        Type = "string",
                        Values = cvrNos,
                    });
                }
                var couponSendDetailRes = BIBusiness.BIAPI_New<JToken>(biRequestA);
                tasks.Add(couponSendDetailRes);
                var biRequestB = await BIBusiness.GetBIRequest(exMallId, "CouponUsed");
                biRequestB.StartDate = startDate.Value.ToString("yyyy-MM-dd");
                biRequestB.EndDate = endDate.Value.ToString("yyyy-MM-dd");
                if (cvrNos.Length > 0)
                {
                    biRequestB.AddCondition(new BIAPIClient.ContractModel.BIConditionModel()
                    {
                        Code = "coupon_rule_no",
                        Operator = "in",
                        Type = "string",
                        Values = cvrNos,
                    });
                }
                var couponUsedRes = BIBusiness.BIAPI_New<JToken>(biRequestB);
                tasks.Add(couponUsedRes);
                await Task.WhenAll(tasks);




                //以发券信息为基准
                foreach (var item in couponSendDetailRes.Result)
                {
                    var entity = new Models.Report.KWG.ShopAndCoupon()
                    {
                        MallID = item.Value<long>("mallid_dim"),
                        MallName = item.Value<string>("mallname_dim"),
                        CouponName = item.Value<string>("coupon_name_dim"),
                        PageId = item.Value<string>("page_refid_dim"),
                        CouponId = item.Value<long>("coupon_mid_dim"),
                        CVRNo = item.Value<string>("coupon_rule_no_dim"),
                        //CouponAmount = item.Value<double>("coupon_subsidy_average_21001"),
                        CouponCost = item.Value<double>("coupon_single_costs_average_21001"),
                        ShopCode = item.Value<string>("_shop_code_dim"),
                        ShopName = item.Value<string>("_shop_name_dim"),
                        Send = item.Value<int>("totalcount_21001"),
                        ActivityName = item.Value<string>("page_refname_dim"),
                        ActivityType = item.Value<string>("coupon_put_channel_dim"),
                    };
                    if (isFilterMall && !mallIds.Contains(entity.MallID))
                    {
                        continue;
                    }
                    if (entity.ActivityType == "团购")
                    {
                        if (tuanPageDic.ContainsKey(entity.PageId))
                        {
                            tuanPageDic[entity.PageId].Add(entity);
                        }
                        else
                        {
                            tuanPageDic.Add(entity.PageId, new List<Models.Report.KWG.ShopAndCoupon> { entity });
                        }
                    }
                    if (item.Value<string>("coupon_type_dim") == "代金券")
                    {
                        if (!voucherDic.ContainsKey(entity.CouponId))
                        {
                            voucherDic.Add(entity.CouponId, 0);
                        }
                    }
                    //Id结构：CVRID_发券渠道_页面ID
                    string reportId = $"{entity.CouponId}_{entity.ActivityType}_{entity.PageId}";
                    if (reportDic.ContainsKey(reportId))
                    {
                        reportDic[reportId].Add(entity);
                    }
                    else
                    {
                        reportDic.Add(reportId, new List<Models.Report.KWG.ShopAndCoupon>() { entity });
                    }
                    res.Add(entity);
                }

                //处理核销记录
                foreach (var item in couponUsedRes.Result)
                {
                    var entity = new Models.Report.KWG.ShopAndCoupon()
                    {
                        MallID = item.Value<long>("mallid_dim"),
                        MallName = item.Value<string>("mallname_dim"),
                        ShopCode = item.Value<string>("_shop_code_dim"),
                        ShopName = item.Value<string>("_shop_name_dim"),
                        CouponName = item.Value<string>("coupon_name_dim"),
                        CouponId = item.Value<long>("coupon_mid_dim"),
                        CVRNo = item.Value<string>("coupon_rule_no_dim"),
                        Used = item.Value<int>("totalcount_21002"),
                        PageId = item.Value<string>("page_refid_dim"),
                        ActivityType = item.Value<string>("coupon_put_channel_dim"),
                        ActivityName = item.Value<string>("page_refname_dim"),
                    };
                    if (isFilterMall && !mallIds.Contains(entity.MallID))
                    {
                        continue;
                    }
                    if (entity.ActivityType == "团购")
                    {
                        if (tuanPageDic.ContainsKey(entity.PageId))
                        {
                            tuanPageDic[entity.PageId].Add(entity);
                        }
                        else
                        {
                            tuanPageDic.Add(entity.PageId, new List<Models.Report.KWG.ShopAndCoupon> { new Models.Report.KWG.ShopAndCoupon() {

                            }, entity });
                        }
                    }
                    string reportId = $"{entity.CouponId}_{entity.ActivityType}_{entity.PageId}";
                    if (reportDic.ContainsKey(reportId) && reportDic[reportId][0].Used == 0)
                    {
                        reportDic[reportId][0].Used = entity.Used;
                        reportDic[reportId][0].ShopCode = entity.ShopCode;
                        reportDic[reportId][0].ShopName = entity.ShopName;
                    }
                    else
                    {
                        if (!reportDic.ContainsKey(reportId))
                        {
                            reportDic.Add(reportId, new List<Models.Report.KWG.ShopAndCoupon> { entity });
                        }
                        if (item.Value<string>("coupon_type_dim") == "代金券")
                        {
                            if (!voucherDic.ContainsKey(entity.CouponId))
                            {
                                voucherDic.Add(entity.CouponId, 0);
                            }
                        }
                        res.Add(entity);
                    }
                }

                var cvrListRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleListByIDsAsync(new Coupon.API.ContractModel.DTO.V1.Rule.GetRuleListByIDsParam()
                {
                    RuleIDs = voucherDic.Keys.ToList()
                });
                if (cvrListRes.Code == Coupon.API.ClientCode.APIClientCode.Success && cvrListRes.Data != null)
                {
                    foreach (var item in cvrListRes.Data)
                    {
                        if (item.ReduceMoney.HasValue)
                        {
                            voucherDic[item.RuleID] = item.ReduceMoney.Value;
                        }
                    }
                }


                var biRequestC = await BIBusiness.GetBIRequest(exMallId, "TuanSale");
                biRequestC.StartDate = startDate.Value.ToString("yyyy-MM-dd");
                biRequestC.EndDate = endDate.Value.ToString("yyyy-MM-dd");
                if (tuanPageDic.Count > 0)
                {
                    biRequestC.AddCondition(new BIAPIClient.ContractModel.BIConditionModel()
                    {
                        Code = "page_refid",
                        Operator = "in",
                        Type = "string",
                        Values = tuanPageDic.Keys,
                    });
                }
                var tuanSaleRes = await BIBusiness.BIAPI_New<JToken>(biRequestC);
                foreach (var item in tuanSaleRes)
                {
                    var pageId = item.Value<string>("page_refid_dim");
                    if (tuanPageDic.ContainsKey(pageId))
                    {
                        //团购发券购买金额计算
                        foreach (var item2 in tuanPageDic[pageId])
                        {
                            if (tuanPageDic[pageId][0].Send == 0)
                            {
                                item2.CouponPrice = 0;
                            }
                            else
                            {
                                item2.CouponPrice = item.Value<double>("payment_amount_sum_20001") / tuanPageDic[pageId][0].Send;
                            }
                        }
                    }
                }

                foreach (var item in res)
                {
                    if (voucherDic.ContainsKey(item.CouponId))
                    {
                        item.CouponAmount = voucherDic[item.CouponId];
                    }
                }
                res = res.OrderBy(o => o.CouponId).ToList();

                return View(res);
            }
            return View();
        }
    }
}