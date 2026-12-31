using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using YiJia.Tenant.ContractModel.Analysis;
using YiJia.Tenant.ContractModel.Analysis.BI;
using YiJia.Tenant.Service;

namespace YiJia.Tenant.API.Controllers
{
    [RoutePrefix("analysis")]
    public class AnalysisController : BaseAPIController
    {
        /// <summary>
        /// PD租户业绩分析
        /// </summary>
        /// <returns></returns>
        [Route("pdanalysis")]
        [HttpPost]
        public async Task<PDAnalysisResponse> PDAnalysis(PDAnalysisRequest request)
        {
            var result = new PDAnalysisResponse();
            string startDate = request.StartDateTime.AddMonths(-12).ToString("yyyy-MM-dd");
            string endDate = request.StartDateTime.AddDays(-1).ToString("yyyy-MM-dd");
            var conditions = new List<Mc.Custom.BIAPIClient.ContractModel.BIConditionModel>()
            {
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel{
                    Code = "shopname",
                    Operator = "contains",
                    Type = "string",
                    Values = new List<string> { request.ShopName },
                },
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel()
                {
                    Code = "_status",
                    Operator = "equals",
                    Type = "string",
                    Values = new List<string> { "正常" },
                }
            };


            var tasks = new List<Task>();

            //店铺及营业信息

            var biRequest = await BaseServive.GetBIRequest("PDAnalysis_ShopInfo");
            biRequest.StartDate = startDate;
            biRequest.EndDate = endDate;
            biRequest.SetCondition(conditions);
            var biResponse = BaseServive.BIInvoke<BIShopInfoListItemModel>(biRequest);
            tasks.Add(biResponse);

            var biRequest3 = await BaseServive.GetBIRequest("PDAnalysis_ConsumeAmount");
            biRequest3.StartDate = startDate;
            biRequest3.EndDate = endDate;
            biRequest3.SetCondition(conditions);
            var biResponse3 = BaseServive.BIInvoke<BIConsumeAmountItemModel>(biRequest3);
            tasks.Add(biResponse3);

            await Task.WhenAll(tasks);
            tasks.Clear();

            //三级业态坪效

            var conditions2 = new List<Mc.Custom.BIAPIClient.ContractModel.BIConditionModel>()
            {
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel{
                    Code = "_commercial_type_to_b",
                    Operator = "in",
                    Type = "string",
                    Values = biResponse.Result.Select(o=>o._commercial_type_to_b_dim).Distinct().ToList(),
                },
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel()
                {
                    Code = "_sub_commercial_type_to_b",
                    Operator = "in",
                    Type = "string",
                    Values = biResponse.Result.Select(o=>o._sub_commercial_type_to_b_dim).Distinct().ToList(),
                },
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel()
                {
                    Code = "_third_commercial_type_to_b",
                    Operator = "in",
                    Type = "string",
                    Values = biResponse.Result.Select(o=>o._third_commercial_type_to_b_dim).Distinct().ToList(),
                }
            };

            var biRequest2 = await BaseServive.GetBIRequest("PDAnalysis_ShopInfo_Custommeasure");
            biRequest2.StartDate = startDate;
            biRequest2.EndDate = endDate;
            biRequest2.SetCondition(conditions2);
            var biResponse2 = BaseServive.BIInvoke<BIShopInfoCustommeasureListItemModel>(biRequest2);
            tasks.Add(biResponse2);

            var biRequest4 = await BaseServive.GetBIRequest("PDAnalysis_Commercial_3_Custommeasure");
            biRequest4.StartDate = startDate;
            biRequest4.EndDate = endDate;
            biRequest4.SetCondition(conditions2);
            var biResponse4 = BaseServive.BIInvoke<BICommercial_3_CustommeasureItemModel>(biRequest4);
            tasks.Add(biResponse4);

            await Task.WhenAll(tasks);

            if (biResponse.Result == null)
            {
                result.Code = 0;
                result.Message = "无商户信息";
            }

            #region TableA
            PDAnalysisShopInfoResponse pdAnalysisShopInfoResponse = new PDAnalysisShopInfoResponse();
            result.Data[0] = pdAnalysisShopInfoResponse;
            pdAnalysisShopInfoResponse.Data = biResponse.Result.Select(o => new ShopInfoListItemModel()
            {
                ShopID = o._shop_id_dim,
                ShopName = o._shop_name_dim,
                MallName = o.mallname_dim,
                OpenDate = o._open_time_dim,
                AtructureArea = o._shop_structure_area_dim,
                Commercial_1 = o._commercial_type_to_b_dim,
                Commercial_2 = o._sub_commercial_type_to_b_dim,
                Commercial_3 = o._third_commercial_type_to_b_dim,
                AvgAmount = Math.Round(o.total_amount_sum_1001 / 12, 2),
                Custommeasure = o.custommeasure209_1001,
                Commercial_3_Custommeasure = biResponse2.Result.Where(p => p.mallname_dim.Equals(o.mallname_dim) && p._commercial_type_to_b_dim.Equals(o._commercial_type_to_b_dim) && p._sub_commercial_type_to_b_dim.Equals(o._sub_commercial_type_to_b_dim) && p._third_commercial_type_to_b_dim.Equals(o._third_commercial_type_to_b_dim)).Select(p => p.custommeasure209_1001).FirstOrDefault(),
            }).OrderBy(o => o.ShopID).ThenBy(o => o.ShopName);
            #endregion

            #region TableB
            PDAnalysisDetailResponse2 pdAnalysisDetailResponse = new PDAnalysisDetailResponse2();
            var pdAnalysisDetailDatas = new List<PDAnalysisDetailListItemModel2>();
            pdAnalysisDetailResponse.Data = pdAnalysisDetailDatas;
            result.Data[1] = pdAnalysisDetailResponse;
            foreach (var item in biResponse.Result)
            {
                var consumeAmount = biResponse3.Result.Where(o => o._shop_id_dim == item._shop_id_dim && o._shop_name_dim == item._shop_name_dim);
                var custommeasure = biResponse4.Result.Where(o => o.mallname_dim.Equals(item.mallname_dim) && o._commercial_type_to_b_dim.Equals(item._commercial_type_to_b_dim) && o._sub_commercial_type_to_b_dim.Equals(item._sub_commercial_type_to_b_dim) && o._third_commercial_type_to_b_dim.Equals(item._third_commercial_type_to_b_dim)).Select(o => o.custommeasure209_1001).FirstOrDefault();
                pdAnalysisDetailDatas.Add(new PDAnalysisDetailListItemModel2()
                {
                    ShopID = item._shop_id_dim,
                    MallName = item.mallname_dim,
                    ShopName = item._shop_name_dim,
                    //MonthData = new List<KeyValuePair<string, double>>(),
                    MonthData = consumeAmount.Select(o => new PDAnalysisDetailListItemModelMonthDataModel { Month = o.day_dim, Amount = o.total_amount_sum_1001, Custommeasure = o.custommeasure232_1001, Commercial_3_Custommeasure = custommeasure }).ToList(),
                });
            }
            pdAnalysisDetailDatas = pdAnalysisDetailDatas.OrderBy(o => o.ShopID).ThenBy(o => o.ShopName).ToList();
            #endregion

            return result;
        }

        /// <summary>
        /// 单租户业绩分析
        /// </summary>
        /// <returns></returns>
        [Route("singelshopanalysis")]
        [HttpPost]
        public async Task<PDAnalysisResponse> SingelShopAnalysis(SingelShopAnalysisRequest request)
        {
            var result = new PDAnalysisResponse();
            string startDate12 = request.StartDateTime.AddMonths(-12).ToString("yyyy-MM-dd");
            string startDate24 = request.StartDateTime.AddMonths(-24).ToString("yyyy-MM-dd");
            string endDate = request.StartDateTime.AddDays(-1).ToString("yyyy-MM-dd");
            var conditions = new List<Mc.Custom.BIAPIClient.ContractModel.BIConditionModel>()
            {
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel()
                {
                    Code = "_status",
                    Operator = "equals",
                    Type = "string",
                    Values = new List<string> { "正常" },
                }
            };

            if (!string.IsNullOrEmpty(request.ShopName))
            {
                conditions.Add(new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel
                {
                    Code = "shopname",
                    Operator = "equals",
                    Type = "string",
                    Values = new List<string> { request.ShopName },
                });
            }
            if (!string.IsNullOrEmpty(request.ShopCode))
            {
                conditions.Add(new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel
                {
                    Code = "_shop_code",
                    Operator = "equals",
                    Type = "string",
                    Values = new List<string> { request.ShopCode },
                });
            }

            var tasks = new List<Task>();

            //店铺信息
            var biRequest = await BaseServive.GetBIRequest("PDAnalysis_ShopInfo");
            biRequest.StartDate = startDate12;
            biRequest.EndDate = endDate;
            biRequest.SetCondition(conditions);
            var biResponseShopInfo = BaseServive.BIInvoke<BIShopInfoListItemModel>(biRequest);
            await Task.WhenAll(new[] { biResponseShopInfo });
            if (biResponseShopInfo.Result.Count > 0)
            {
                conditions.Add(new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel()
                {
                    Code = "mallid",
                    Operator = "equals",
                    Type = "string",
                    Values = new List<string> { biResponseShopInfo.Result[0].mallid_dim + "" },
                });
            }
            //tasks.Add(biResponseShopInfo);

            //三级业态销售坪效-总计
            //var biRequest2 = await BaseServive.GetBIRequest("PDAnalysis_ShopInfo_Custommeasure");
            //biRequest2.StartDate = startDate12;
            //biRequest2.EndDate = endDate;
            //biRequest2.SetCondition(conditions);
            //var biResponse2 = BaseServive.BIInvoke<BIShopInfoCustommeasureListItemModel>(biRequest2);
            //tasks.Add(biResponse2);

            //店铺销售额及坪效信息-各月份
            var biRequest3 = await BaseServive.GetBIRequest("PDAnalysis_ConsumeAmount");
            biRequest3.StartDate = startDate12;
            biRequest3.EndDate = endDate;
            biRequest3.SetCondition(conditions);
            var biResponse3 = BaseServive.BIInvoke<BIConsumeAmountItemModel>(biRequest3);
            tasks.Add(biResponse3);

            //24个月数据
            var biRequest3_24 = await BaseServive.GetBIRequest("PDAnalysis_ConsumeAmount");
            biRequest3_24.StartDate = startDate24;
            biRequest3_24.EndDate = startDate12;
            biRequest3_24.SetCondition(conditions);
            var biResponse3_24 = BaseServive.BIInvoke<BIConsumeAmountItemModel>(biRequest3_24);
            tasks.Add(biResponse3_24);

            await Task.WhenAll(tasks);
            tasks.Clear();

            if (biResponseShopInfo.Result.Count == 0)
            {
                return new PDAnalysisResponse() { };
            }

            //三级业态坪效

            var conditions2 = new List<Mc.Custom.BIAPIClient.ContractModel.BIConditionModel>()
            {
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel()
                {
                    Code = "mallid",
                    Operator = "equals",
                    Type = "string",
                    Values = new List<string> { biResponseShopInfo.Result[0].mallid_dim + "" },
                },
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel()
                {
                    Code = "_status",
                    Operator = "equals",
                    Type = "string",
                    Values = new List<string> { "正常" },
                },
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel{
                    Code = "_commercial_type_to_b",
                    Operator = "in",
                    Type = "string",
                    Values = biResponseShopInfo.Result.Select(o=>o._commercial_type_to_b_dim).Distinct().ToList(),
                },
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel()
                {
                    Code = "_sub_commercial_type_to_b",
                    Operator = "in",
                    Type = "string",
                    Values = biResponseShopInfo.Result.Select(o=>o._sub_commercial_type_to_b_dim).Distinct().ToList(),
                },
                new Mc.Custom.BIAPIClient.ContractModel.BIConditionModel()
                {
                    Code = "_third_commercial_type_to_b",
                    Operator = "in",
                    Type = "string",
                    Values = biResponseShopInfo.Result.Select(o=>o._third_commercial_type_to_b_dim).Distinct().ToList(),
                }
            };
            //三级业态平均销售坪效-总计
            var biRequest2 = await BaseServive.GetBIRequest("PDAnalysis_ShopInfo_Custommeasure");
            biRequest2.StartDate = startDate12;
            biRequest2.EndDate = endDate;
            biRequest2.SetCondition(conditions2);
            var biResponse2 = BaseServive.BIInvoke<BIShopInfoCustommeasureListItemModel>(biRequest2);
            tasks.Add(biResponse2);
            var biRequest2_24 = await BaseServive.GetBIRequest("PDAnalysis_ShopInfo_Custommeasure");
            biRequest2_24.StartDate = startDate24;
            biRequest2_24.EndDate = startDate12;
            biRequest2_24.SetCondition(conditions2);
            var biResponse2_24 = BaseServive.BIInvoke<BIShopInfoCustommeasureListItemModel>(biRequest2_24);
            tasks.Add(biResponse2_24);
            //三级业态平均销售坪效-各月份
            var biRequest4 = await BaseServive.GetBIRequest("PDAnalysis_Commercial_3_Custommeasure");
            biRequest4.StartDate = startDate12;
            biRequest4.EndDate = endDate;
            biRequest4.SetCondition(conditions2);
            var biResponse4 = BaseServive.BIInvoke<BICommercial_3_CustommeasureItemModel>(biRequest4);
            tasks.Add(biResponse4);

            //24个月数据
            var biRequest4_24 = await BaseServive.GetBIRequest("PDAnalysis_Commercial_3_Custommeasure");
            biRequest4_24.StartDate = startDate24;
            biRequest4_24.EndDate = startDate12;
            biRequest4_24.SetCondition(conditions2);
            var biResponse4_24 = BaseServive.BIInvoke<BICommercial_3_CustommeasureItemModel>(biRequest4_24);
            tasks.Add(biResponse4_24);

            //三级业态商户的销售坪效-总计 12月
            var biRequest5 = await BaseServive.GetBIRequest("PDAnalysis_Commercial_3_ShopInfo_Custommeasure");
            biRequest5.StartDate = startDate12;
            biRequest5.EndDate = endDate;
            biRequest5.SetCondition(conditions2);
            var biResponse5 = BaseServive.BIInvoke<BICommercial_3_ShopInfoCustommeasureListItemModel>(biRequest5);
            tasks.Add(biResponse5);

            //三级业态商户的销售坪效-总计 13-24月
            var biRequest5_24 = await BaseServive.GetBIRequest("PDAnalysis_Commercial_3_ShopInfo_Custommeasure");
            biRequest5_24.StartDate = startDate24;
            biRequest5_24.EndDate = startDate12;
            biRequest5_24.SetCondition(conditions2);
            var biResponse5_24 = BaseServive.BIInvoke<BICommercial_3_ShopInfoCustommeasureListItemModel>(biRequest5_24);
            tasks.Add(biResponse5_24);


            await Task.WhenAll(tasks);

            if (biResponseShopInfo.Result == null)
            {
                result.Code = 0;
                result.Message = "无商户信息";
            }

            double Commercial_3_Custommeasure = 0;
            double Commercial_3_Custommeasure_24 = 0;
            if (biResponse5_24.Result.Count > 0)
            {
                Commercial_3_Custommeasure_24 = biResponse5_24.Result.FirstOrDefault().custommeasure209_1001 ?? 0;
            }

            #region TableA
            PDAnalysisShopInfoResponse pdAnalysisShopInfoResponse = new PDAnalysisShopInfoResponse();
            result.Data[0] = pdAnalysisShopInfoResponse;
            pdAnalysisShopInfoResponse.Data = biResponseShopInfo.Result.Select(o => new ShopInfoListItemModel()
            {
                ShopID = o._shop_id_dim,
                ShopName = o._shop_name_dim,
                MallName = o.mallname_dim,
                OpenDate = o._open_time_dim,
                AtructureArea = o._shop_structure_area_dim,
                Commercial_1 = o._commercial_type_to_b_dim,
                Commercial_2 = o._sub_commercial_type_to_b_dim,
                Commercial_3 = o._third_commercial_type_to_b_dim,
                AvgAmount = Math.Round(o.total_amount_sum_1001 / 12, 2),
                Custommeasure = o.custommeasure209_1001,
                Commercial_3_Custommeasure = biResponse2.Result.Where(p => p.mallname_dim.Equals(o.mallname_dim) && p._commercial_type_to_b_dim.Equals(o._commercial_type_to_b_dim) && p._sub_commercial_type_to_b_dim.Equals(o._sub_commercial_type_to_b_dim) && p._third_commercial_type_to_b_dim.Equals(o._third_commercial_type_to_b_dim)).Select(p => p.custommeasure209_1001).FirstOrDefault(),
            }).OrderBy(o => o.ShopID).ThenBy(o => o.ShopName);

            Commercial_3_Custommeasure = pdAnalysisShopInfoResponse.Data.Count() > 0 ? pdAnalysisShopInfoResponse.Data.First().Commercial_3_Custommeasure : 0;
            #endregion

            #region TableB
            PDAnalysisDetailResponse2 pdAnalysisDetailResponse = new PDAnalysisDetailResponse2();
            var pdAnalysisDetailDatas = new List<PDAnalysisDetailListItemModel2>();
            pdAnalysisDetailResponse.Data = pdAnalysisDetailDatas;
            result.Data[1] = pdAnalysisDetailResponse;
            var custommeasure12 = biResponse4.Result.ToDictionary(o => o.day_dim, o => o);
            foreach (var item in biResponseShopInfo.Result)
            {
                var consumeAmount = biResponse3.Result.Where(o => o._shop_id_dim == item._shop_id_dim && o._shop_name_dim == item._shop_name_dim);

                pdAnalysisDetailDatas.Add(new PDAnalysisDetailListItemModel2()
                {
                    ShopID = item._shop_id_dim,
                    MallName = item.mallname_dim,
                    ShopName = item._shop_name_dim,
                    //MonthData = new List<KeyValuePair<string, double>>(),
                    MonthData = consumeAmount.Select(o => new PDAnalysisDetailListItemModelMonthDataModel { Month = o.day_dim, Amount = o.total_amount_sum_1001, Custommeasure = o.custommeasure232_1001, Commercial_3_Custommeasure = custommeasure12.ContainsKey(o.day_dim) ? custommeasure12[o.day_dim].custommeasure209_1001 : 0 }).ToList(),
                });
            }
            pdAnalysisDetailDatas = pdAnalysisDetailDatas.OrderBy(o => o.ShopID).ThenBy(o => o.ShopName).ToList();
            #endregion

            #region TableB2
            PDAnalysisDetailResponse2 pdAnalysisDetailResponse2 = new PDAnalysisDetailResponse2();
            var pdAnalysisDetailDatas2 = new List<PDAnalysisDetailListItemModel2>();
            pdAnalysisDetailResponse2.Data = pdAnalysisDetailDatas2;
            result.Data[2] = pdAnalysisDetailResponse2;
            var custommeasure24 = biResponse4_24.Result.ToDictionary(o => o.day_dim, o => o);
            foreach (var item in biResponseShopInfo.Result)
            {
                var consumeAmount = biResponse3_24.Result.Where(o => o._shop_id_dim == item._shop_id_dim && o._shop_name_dim == item._shop_name_dim);

                pdAnalysisDetailDatas2.Add(new PDAnalysisDetailListItemModel2()
                {
                    ShopID = item._shop_id_dim,
                    MallName = item.mallname_dim,
                    ShopName = item._shop_name_dim,
                    //MonthData = new List<KeyValuePair<string, double>>(),
                    MonthData = consumeAmount.Select(o => new PDAnalysisDetailListItemModelMonthDataModel { Month = o.day_dim, Amount = o.total_amount_sum_1001, Custommeasure = o.custommeasure232_1001, Commercial_3_Custommeasure = custommeasure24.ContainsKey(o.day_dim) ? custommeasure24[o.day_dim].custommeasure209_1001 : 0 }).ToList(),
                });
            }
            pdAnalysisDetailDatas = pdAnalysisDetailDatas.OrderBy(o => o.ShopID).ThenBy(o => o.ShopName).ToList();
            #endregion

            #region TableC
            PDAnalysisDetailResponse3 pdAnalysisDetailResponse3 = new PDAnalysisDetailResponse3();
            var pdAnalysisDetailDatas3 = new List<PDAnalysisDetailListItemModel3>();
            result.Data[3] = pdAnalysisDetailResponse3;
            var pdAnalysisDetailDatas3Dic = new Dictionary<long, PDAnalysisDetailListItemModel3>();
            foreach (var item in biResponse5.Result)
            {
                var _item = new PDAnalysisDetailListItemModel3()
                {
                    MallName = item.mallname_dim,
                    ShopID = item._shop_id_dim,
                    ShopName = item._shop_name_dim,
                    StructureArea = item._shop_structure_area_dim,
                    OpenTime = item._open_time_dim,
                    EndTime = item._end_time_dim,
                    AmountAvg12 = (item.payment_amount_sum_1001 ?? 0) / 12,
                    Custommeasure12 = item.custommeasure209_1001 ?? 0,
                    Commercial_3_Custommeasure24 = Commercial_3_Custommeasure_24,
                };
                if (Commercial_3_Custommeasure != 0)
                {
                    _item.Commercial_3_Custommeasure12_Rait = _item.Custommeasure12 / Commercial_3_Custommeasure;
                }
                pdAnalysisDetailDatas3Dic.Add(item._shop_id_dim, _item);
            }

            foreach (var item in biResponse5_24.Result)
            {
                if (pdAnalysisDetailDatas3Dic.ContainsKey(item._shop_id_dim))
                {
                    var _item = pdAnalysisDetailDatas3Dic[item._shop_id_dim];
                    _item.AmountAvg24 = item.payment_amount_sum_1001 ?? 0 / 12;
                }
            }

            pdAnalysisDetailDatas3 = pdAnalysisDetailDatas3Dic.Values.ToList();
            pdAnalysisDetailResponse3.Data = pdAnalysisDetailDatas3;

            #endregion

            return result;
        }

    }
}
