using Mc.Custom.ClientApp.Service.ContractModel.Report;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Report
{
    /// <summary>
    /// 合景报表
    /// </summary>
    public class KWGReportService
    {
        /// <summary>
        /// 合景报表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mallIds"></param>
        /// <param name="cvrNos"></param>
        /// <returns></returns>
        public async Task<List<KWGShopAndCouponResponseItem>> KWGShopAndCoupon(long mallId, List<long> mallIds, List<string> cvrNos)
        {
            bool isFilterMall = true;
            if (mallIds is null || mallIds.Count == 0)
            {
                isFilterMall = false;
            }

            var res = new List<KWGShopAndCouponResponseItem>();
            var tuanPageDic = new Dictionary<string, List<KWGShopAndCouponResponseItem>>();
            var reportDic = new Dictionary<string, List<KWGShopAndCouponResponseItem>>();
            var voucherDic = new Dictionary<long, double>();

            var tasks = new List<Task>();
            var biRequestA = await BIService.GetBIRequest(mallId, "CouponSendDetail");
            biRequestA.StartDate = "2020-01-01";
            biRequestA.EndDate = DateTime.Now.Date.ToString("yyyy-MM-dd");
            if (cvrNos.Count > 0)
            {
                biRequestA.AddCondition(new BIAPIClient.ContractModel.BIConditionModel()
                {
                    Code = "coupon_rule_no",
                    Operator = "in",
                    Type = "string",
                    Values = cvrNos,
                });
            }
            var couponSendDetailRes = BIService.BIAPI_New<JToken>(biRequestA);
            tasks.Add(couponSendDetailRes);
            var biRequestB = await BIService.GetBIRequest(mallId, "CouponUsed");
            biRequestB.StartDate = "2020-01-01";
            biRequestB.EndDate = DateTime.Now.Date.ToString("yyyy-MM-dd");
            if (cvrNos.Count > 0)
            {
                biRequestB.AddCondition(new BIAPIClient.ContractModel.BIConditionModel()
                {
                    Code = "coupon_rule_no",
                    Operator = "in",
                    Type = "string",
                    Values = cvrNos,
                });
            }
            var couponUsedRes = BIService.BIAPI_New<JToken>(biRequestB);
            tasks.Add(couponUsedRes);
            await Task.WhenAll(tasks);




            //以发券信息为基准
            foreach (var item in couponSendDetailRes.Result)
            {
                var entity = new KWGShopAndCouponResponseItem()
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
                        tuanPageDic.Add(entity.PageId, new List<KWGShopAndCouponResponseItem> { entity });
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
                    reportDic.Add(reportId, new List<KWGShopAndCouponResponseItem>() { entity });
                }
                res.Add(entity);
            }

            //处理核销记录
            foreach (var item in couponUsedRes.Result)
            {
                var entity = new KWGShopAndCouponResponseItem()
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
                        tuanPageDic.Add(entity.PageId, new List<KWGShopAndCouponResponseItem> { new KWGShopAndCouponResponseItem() {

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
                        reportDic.Add(reportId, new List<KWGShopAndCouponResponseItem> { entity });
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


            var biRequestC = await BIService.GetBIRequest(mallId, "TuanSale");
            biRequestC.StartDate = "2020-01-01";
            biRequestC.EndDate = DateTime.Now.Date.ToString("yyyy-MM-dd");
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
            var tuanSaleRes = await BIService.BIAPI_New<JToken>(biRequestC);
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

            return res;
        }
    }
}
