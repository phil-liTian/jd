using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using WuYue.BI.ContractModel.BI;
using WuYue.BI.ContractModel.MP;
using WuYue.BI.Enum;

namespace WuYue.BI.Service.MP
{
    public static class BIMPService
    {
        #region 营收统计

        /// <summary>
        /// 营收统计-合计
        /// </summary>
        public async static Task<RevenueStatisticsResponse> RevenueStatistics(RevenueStatisticsRequest request)
        {
            var biRequest = new BIRevenueStatisticsRequest();

            biRequest.loadForBIAPIRequest(request);

            var biResponse = await BIAPI<BIRevenueStatisticsResponse, BIRevenueStatisticsRequest>(biRequest);

            var biRequest2 = new BIRevenueStatisticsStableRequest();

            biRequest2.loadForBIAPIRequest(request);

            var biResponse2 = await BIAPI<BIRevenueStatisticsStableResponse, BIRevenueStatisticsStableRequest>(biRequest2);

            ////全部商场
            //if (request.MallIDs == null || request.MallIDs.Count == 0)
            //{
            var dic = biResponse.table.ToDictionary(o => $"{o.day_dim}_{o.mallname_dim}", o => new RevenueStatisticsModel()
            {
                Date = o.day_dim,
                MallName = o.mallname_dim,
                TemporaryParkingAmount = o.payment_amount_sum_18001.ToDouble()
            });
            foreach (var item in biResponse2.table)
            {
                string key = $"{item.day_dim}_{item.mallname_dim}";
                if (dic.ContainsKey(key))
                {
                    dic[key].StableAmount = item.payment_amount_sum_18001.ToDouble();
                }
                else
                {
                    dic.Add(item.day_dim, new RevenueStatisticsModel()
                    {
                        Date = item.day_dim,
                        MallName = item.mallname_dim,
                        StableAmount = item.payment_amount_sum_18001.ToDouble()
                    });
                }
            }
            return new RevenueStatisticsResponse()
            {
                Data = dic.Values.OrderBy(o => o.MallName).ThenBy(o => o.Date).ToList()
            };
            //return new RevenueStatisticsResponse()
            //{
            //    Data = biResponse.table.Select(o => new RevenueStatisticsModel()
            //    {
            //        Date = o.day_dim,
            //        TemporaryParkingAmount = o.payment_amount_sum_18001
            //    }).OrderBy(o => o.Date)
            //};
        }

        /// <summary>
        /// 营收统计-分商场
        /// </summary>
        public async static Task<RevenueStatisticsResponse> RevenueStatisticsByMall(RevenueStatisticsRequest request)
        {
            request.IsGroupByMall = true;
            var biRequest = new BIRevenueStatisticsRequest();

            biRequest.loadForBIAPIRequest(request);

            var biResponse = await BIAPI<BIRevenueStatisticsResponse, BIRevenueStatisticsRequest>(biRequest);

            var biRequest2 = new BIRevenueStatisticsStableRequest();

            biRequest2.loadForBIAPIRequest(request);

            var biResponse2 = await BIAPI<BIRevenueStatisticsStableResponse, BIRevenueStatisticsStableRequest>(biRequest2);

            ////全部商场
            //if (request.MallIDs == null || request.MallIDs.Count == 0)
            //{
            var dic = biResponse.table.ToDictionary(o => $"{o.day_dim}_{o.mallname_dim}", o => new RevenueStatisticsModel()
            {
                Date = o.day_dim,
                MallName = o.mallname_dim,
                TemporaryParkingAmount = o.payment_amount_sum_18001.ToDouble()
            });
            foreach (var item in biResponse2.table)
            {
                string key = $"{item.day_dim}_{item.mallname_dim}";
                if (dic.ContainsKey(key))
                {
                    dic[key].StableAmount = item.payment_amount_sum_18001.ToDouble();
                }
                else
                {
                    dic.Add(item.day_dim, new RevenueStatisticsModel()
                    {
                        Date = item.day_dim,
                        MallName = item.mallname_dim,
                        StableAmount = item.payment_amount_sum_18001.ToDouble()
                    });
                }
            }
            return new RevenueStatisticsResponse()
            {
                Data = dic.Values.OrderBy(o => o.MallName).ThenBy(o => o.Date).ToList()
            };
            //return new RevenueStatisticsResponse()
            //{
            //    Data = biResponse.table.Select(o => new RevenueStatisticsModel()
            //    {
            //        Date = o.day_dim,
            //        TemporaryParkingAmount = o.payment_amount_sum_18001
            //    }).OrderBy(o => o.Date)
            //};
        }

        /// <summary>
        /// 营收统计-结构占比
        /// </summary>
        public async static Task<RevenueStructureResponse> RevenueStructure(RevenueStructureRequest request)
        {
            var biRequest = new BIRevenueStructureRequest();

            biRequest.loadForBIAPIRequest(request);

            var biResponse = await BIAPI<BIRevenueStructureResponse, BIRevenueStructureRequest>(biRequest);

            ////全部商场
            //if (request.MallIDs == null || request.MallIDs.Count == 0)
            //{
            return new RevenueStructureResponse()
            {
                Data = biResponse.table.Select(o => new RevenueStructureModel()
                {
                    Date = o.day_dim,
                    PaymentAmount = o.payment_amount_sum_18001.ToDouble(),
                    TotalFreeAmount = o.total_free_amount_sum_18001.ToDouble(),
                    MallName = o.mallname_dim,
                }).OrderBy(o => o.MallName).ThenBy(o => o.Date).ToList()
            };
            //}
            //else
            //{
            //    //合并数据
            //    var resultDic = new Dictionary<string, RevenueStructureModel>();
            //    foreach (var item in biResponse.table)
            //    {
            //        if (resultDic.ContainsKey(item.day_dim))
            //        {
            //            resultDic[item.day_dim].PaymentAmount += item.payment_amount_sum_18001;
            //            resultDic[item.day_dim].TotalFreeAmount += item.total_free_amount_sum_18001;
            //        }
            //        else
            //        {
            //            resultDic[item.day_dim] = new RevenueStructureModel()
            //            {
            //                Date = item.day_dim,
            //                PaymentAmount = item.payment_amount_sum_18001,
            //                TotalFreeAmount = item.total_free_amount_sum_18001,
            //            };
            //        }
            //    }
            //    return new RevenueStructureResponse()
            //    {
            //        Data = resultDic.Values.ToList()
            //    };
            //}
        }

        /// <summary>
        /// 营收统计 -- 线上线下收入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<RevenueOnlineAndOfflineResponse> RevenueOnlineAndOffline(RevenueOnlineAndOfflineRequest request)
        {
            var biOnlineRequest = new BIRevenueOnlineRequest();
            biOnlineRequest.loadForBIAPIRequest(request);

            var biOfflineRequest = new BIRevenueOfflineRequest();
            biOfflineRequest.loadForBIAPIRequest(request);
            //时间分组类型
            biOfflineRequest.SelectedGroups[0].Value = request.DateType;
            var biOnlineResponse = await BIAPI<BIRevenueOnlineResponse, BIRevenueOnlineRequest>(biOnlineRequest);
            var biOfflineResponse = await BIAPI<BIRevenueOfflineResponse, BIRevenueOfflineRequest>(biOfflineRequest);
            var dic = new Dictionary<string, RevenueOnlineAndOfflineModel>();
            dic = biOnlineResponse.table.Select(o => new RevenueOnlineAndOfflineModel()
            {
                Date = o.day_dim,
                MallName = o.mallname_dim,
                OnlinePaymentAmount = o.payment_amount_sum_18001.ToDouble(),
            }).ToDictionary(o => $"{o.Date}_{o.MallName}");

            //foreach (var item in biOnlineResponse.table)
            //{
            //    if (dic.ContainsKey(item.day_dim))
            //    {
            //        dic[item.day_dim].OnlinePaymentAmount += item.payment_amount_sum_18001;
            //    }
            //    else
            //    {
            //        dic[item.day_dim] = new RevenueOnlineAndOfflineModel()
            //        {
            //            Date = item.day_dim,
            //            //MallName = item.mallname_dim,
            //            //ParkName = item.park_name_dim,
            //            OnlinePaymentAmount = item.payment_amount_sum_18001
            //        };
            //    }
            //}

            foreach (var item in biOfflineResponse.table)
            {
                var key = $"{item.day_dim}_{item.mallname_dim}";
                if (dic.ContainsKey(key))
                {
                    dic[key].OfflinePaymentAmount += item.payment_amount_sum_18001.ToDouble();
                }
                else
                {
                    dic[key] = new RevenueOnlineAndOfflineModel()
                    {
                        Date = item.day_dim,
                        MallName = item.mallname_dim,
                        OfflinePaymentAmount = item.payment_amount_sum_18001.ToDouble(),
                    };
                }
                var _item = dic[key];
                //计算占比
                _item.OnlineRate = Math.Round((_item.OnlinePaymentAmount / (_item.OnlinePaymentAmount + _item.OfflinePaymentAmount)) * 100, 2);
                _item.OfflineRate = Math.Round((100 - _item.OnlineRate), 2);
            }

            return new RevenueOnlineAndOfflineResponse()
            {
                Data = dic.Values.OrderBy(o => o.MallName).ThenBy(o => o.Date).ToList()
            };
        }

        /// <summary>
        /// 营收统计 -- 指标统计
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<IndicatorStatisticsResponse> IndicatorStatistics(IndicatorStatisticsRequest request)
        {
            var biRequest = new BIIndicatorStatisticsRequest();

            biRequest.loadForBIAPIRequest(request);

            var biResponse = await BIAPI<BIIndicatorStatisticsResponse, BIIndicatorStatisticsRequest>(biRequest);

            var biRequest2 = new BIIndicatorStatisticsStableRequest();

            biRequest2.loadForBIAPIRequest(request);

            var biResponse2 = await BIAPI<BIIndicatorStatisticsStableResponse, BIIndicatorStatisticsStableRequest>(biRequest2);

            var resultDic = new Dictionary<string, IndicatorStatisticsModel>();

            foreach (var item in biResponse.table)
            {
                var _key = $"{item.day_dim.Substring(0, 7)},{item.mallname_dim}";
                if (resultDic.ContainsKey(_key))
                {
                    resultDic[_key].TemporaryParkingAmount += item.payment_amount_sum_18001.ToDouble();
                }
                else
                {
                    resultDic.Add(_key, new IndicatorStatisticsModel()
                    {
                        Date = item.day_dim.Substring(0, 7),
                        MallName = item.mallname_dim,
                        //ParkName = item.park_name_dim,
                        TemporaryParkingAmount = item.payment_amount_sum_18001.ToDouble(),
                    });
                }
            }

            foreach (var item in biResponse2.table)
            {
                var _key = $"{item.day_dim.Substring(0, 7)},{item.mallname_dim}";
                if (resultDic.ContainsKey(_key))
                {
                    resultDic[_key].StableAmount += item.payment_amount_sum_18001.ToDouble();
                }
                else
                {
                    resultDic[_key] = new IndicatorStatisticsModel()
                    {
                        Date = item.day_dim.Substring(0, 7),
                        MallName = item.mallname_dim,
                        //ParkName = item.park_name_dim,
                        TemporaryParkingAmount = item.payment_amount_sum_18001.ToDouble(),
                    };
                }
            }

            //获取指标
            var target = await ParkingMPService.GetAllParkTargetList(request.MallIDs, DateTime.Parse(request.StartDate), DateTime.Parse(request.EndDate));
            foreach (var item in target)
            {
                if (resultDic.ContainsKey(item.Key))
                {
                    resultDic[item.Key].TargetAmount += item.Value.Target;
                }
                else
                {
                    resultDic[item.Key] = new IndicatorStatisticsModel()
                    {
                        Date = item.Value.Date,
                        MallName = item.Value.MallName,
                        //ParkName = item.Value.ParkName,
                        TargetAmount = item.Value.Target
                    };
                }
                //计算指标完成率
                resultDic[item.Key].Rate = Math.Round(((resultDic[item.Key].TemporaryParkingAmount + resultDic[item.Key].StableAmount) / resultDic[item.Key].TargetAmount) * 100, 2);
            }
            return new IndicatorStatisticsResponse()
            {
                Data = resultDic.Values.OrderBy(o => o.Date).ToList()
            };
        }


        /// <summary>
        /// 营收统计 -- 临停收入明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<RevenueTemporaryParkingDetailResponse> RevenueTemporaryParking(RevenueTemporaryParkingDetailRequest request, bool isExport = false)
        {
            ////只显示配置的商场
            //if ((!request.MallID.HasValue) || (request.MallIDs == null || request.MallIDs.Count == 0 || request.MallIDs[0] == 0))
            //{
            //    request.MallIDs = await ParkingMPService.GetWYMallIds();
            //}
            bool isUseRequest3Count = true;
            var biRequest = new BIRevenueTemporaryParkingDetailRequest();
            biRequest.loadForBIAPIRequest(request);
            biRequest.StartDate = request.PayTimeStart;
            biRequest.EndDate = request.PayTimeEnd;
            biRequest.PageNum = request.PageIndex;
            biRequest.PageSize = request.PageSize;
            /////商场
            //if (request.MallIDs != null && request.MallIDs.Count > 0)
            //{
            //    biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
            //    {
            //        Code = "mallid",
            //        Operator = "in",
            //        Values = request.MallIDs.Select(o => o + "")
            //    });
            //}
            ///订单号
            if (!string.IsNullOrWhiteSpace(request.OrderID))
            {
                biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
                {
                    Code = "order_id",
                    Operator = "in",
                    Values = new List<string> { request.OrderID }
                });
            }
            ///车牌号
            if (!string.IsNullOrWhiteSpace(request.PlateNo))
            {
                isUseRequest3Count = false;
                biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
                {
                    Code = "park_plate_no",
                    Operator = "in",
                    Values = new List<string> { request.PlateNo }
                });
            }
            ///支付大类
            if (!string.IsNullOrWhiteSpace(request.PayType))
            {
                biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
                {
                    Code = "payment_type",
                    Operator = "in",
                    Values = new List<string> { request.PayType }
                });
            }
            ///支付方式
            if (!string.IsNullOrWhiteSpace(request.PayMethod))
            {
                biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
                {
                    Code = "payment_method",
                    Operator = "in",
                    Values = new List<string> { request.PayMethod }
                });
            }
            ///进场时间
            if (!string.IsNullOrWhiteSpace(request.InTimeStart))
            {
                biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
                {
                    Code = "park_entry_time",
                    Operator = "day_between",
                    Values = new List<string> { request.InTimeStart, request.InTimeEnd }
                });
            }
            ///出场时间
            if (!string.IsNullOrWhiteSpace(request.OutTimeStart))
            {
                biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
                {
                    Code = "park_leave_time",
                    Operator = "day_between",
                    Values = new List<string> { request.OutTimeStart, request.OutTimeEnd }
                });
            }

            #region 获取总条数
            long count = 0;
            if (isUseRequest3Count == true)
            {
                var biRequest3 = new BIYesterdayOrderTotalRequest();
                biRequest3.loadForBIAPIRequest(request);
                biRequest3.StartDate = request.PayTimeStart;
                biRequest3.EndDate = request.PayTimeEnd;
                biRequest3.SelectedGroups = new List<BISelectedGroupsModel>()
                {
                    new BISelectedGroupsModel(){
                        Code = "projectID",
                        Type = "string"
                    }
                };
                biRequest3.ConditionGroup = null;
                biRequest3.FilterConditions = biRequest.FilterConditions;
                var biResponse3 = await BIAPI<BIYesterdayOrderResponse, BIYesterdayOrderTotalRequest>(biRequest3);
                if (biResponse3.table.Count > 0)
                {
                    count = biResponse3.table[0].totalcount;
                }
                else
                {
                    count = 0;
                }
            }
            else
            {
                var _biRequest = biRequest.Clone(biRequest);
                _biRequest.PageSize = 1000;
                var _biResponse3 = await BIAPI<BIRevenueTemporaryParkingDetailResponse, BIRevenueTemporaryParkingDetailRequest>(_biRequest);
                count = _biResponse3.table.Count;
            }
            #endregion

            var biResponseDic = new Dictionary<string, RevenueTemporaryParkingDetialModel>();
            long pageTotal = ((count - 1) / request.PageSize) + 1;
            int noOrderIdIndex = 1;
            do
            {
                var biResponse = await BIAPI<BIRevenueTemporaryParkingDetailResponse, BIRevenueTemporaryParkingDetailRequest>(biRequest);
                foreach (var o in biResponse.table)
                {
                    string key = string.IsNullOrEmpty(o.order_id_dim) ? (noOrderIdIndex++).ToString() : o.order_id_dim;
                    if (biResponseDic.ContainsKey(key))
                    {
                        continue;
                        //throw new Exception(key);
                    }
                    biResponseDic.Add(key, new RevenueTemporaryParkingDetialModel()
                    {
                        Date = o.day_dim,
                        MallName = o.mallname_dim,
                        ParkName = o.park_name_dim,
                        OrderID = o.order_id_dim,
                        PlateNo = o.park_plate_no_dim,
                        PaymentTime = o.time,
                        EntryTime = o.park_entry_time_dim,
                        LeaveTime = o.park_leave_time_dim,
                        PaymentType = o.payment_type_dim,
                        PaymentMethod = o.payment_method_dim,
                        Duration = o.duration_dim.ToDouble(),
                        BonusAmount = o.bonus_amount_dim.ToDouble(),
                        CouponAmount = o.coupon_amount_dim.ToDouble(),
                        PaymentAmount = o.payment_amount_dim.ToDouble(),
                        OrderTotalPrice = o.order_total_price_dim.ToDouble(),
                        OrderDurationPrice = o.order_total_price_dim.ToDouble() - o.exception_amount_dim.ToDouble() - o.payment_amount_dim.ToDouble(),
                        ExceptionAmount = o.exception_amount_dim.ToDouble(),
                    });
                }
                biRequest.PageNum++;
            }
            while (isExport == true && biRequest.PageNum <= pageTotal);

            if (biResponseDic.Count > 0)
            {
                //获取优惠信息
                var biRequest2 = new BIRevenueTemporaryParkingDiscountDetailRequest();
                biRequest2.loadForBIAPIRequest(request);
                biRequest2.StartDate = request.PayTimeStart;
                biRequest2.EndDate = request.PayTimeEnd;
                biRequest2.PageNum = 1;
                if (isExport == false)
                {
                    biRequest2.PageSize = 0;
                    //增加过滤条件
                    biRequest2.AddFilterCondition(new BIConditionModel()
                    {
                        Code = "order_id",
                        Type = "string",
                        Operator = "in",
                        Values = biResponseDic.Values.Select(o => o.OrderID).ToList(),
                    });
                }
                int biResponse2Count = 0;
                do
                {
                    var biResponse2 = await BIAPI<BIRevenueTemporaryParkingDiscountDetailResponse, BIRevenueTemporaryParkingDiscountDetailRequest>(biRequest2);
                    if (biResponse2 != null && biResponse2.table != null)
                    {
                        biResponse2Count = biResponse2.table.Count;
                        foreach (var item in biResponse2.table)
                        {
                            if (biResponseDic.ContainsKey(item.order_id))
                            {
                                switch (item.discount_name_dim)
                                {
                                    case "商场补贴":
                                        biResponseDic[item.order_id].MallAmount += item.total_free_amount_dim.HasValue ? item.total_free_amount_dim.Value : 0;
                                        biResponseDic[item.order_id].MallDuration += item.duration_dim.HasValue ? item.duration_dim.Value : 0;
                                        break;
                                    case "商场补贴(新城)":
                                        biResponseDic[item.order_id].MallXCAmount += item.total_free_amount_dim.HasValue ? item.total_free_amount_dim.Value : 0;
                                        biResponseDic[item.order_id].MallXCDuration += item.duration_dim.HasValue ? item.duration_dim.Value : 0;
                                        break;
                                    case "会员权益":
                                        biResponseDic[item.order_id].MallCardAmount += item.total_free_amount_dim.HasValue ? item.total_free_amount_dim.Value : 0;
                                        biResponseDic[item.order_id].MallCardDuration += item.duration_dim.HasValue ? item.duration_dim.Value : 0;
                                        break;
                                    case "会员权益(新城)":
                                        biResponseDic[item.order_id].MallCardXCAmount += item.total_free_amount_dim.HasValue ? item.total_free_amount_dim.Value : 0;
                                        biResponseDic[item.order_id].MallCardXCDuration += item.duration_dim.HasValue ? item.duration_dim.Value : 0;
                                        break;
                                    case "商场积分":
                                        biResponseDic[item.order_id].BonusDuration += item.duration_dim.HasValue ? item.duration_dim.Value : 0;
                                        break;
                                    case "商场积分(新城)":
                                        biResponseDic[item.order_id].BonusXCAmount += item.total_free_amount_dim.HasValue ? item.total_free_amount_dim.Value : 0;
                                        biResponseDic[item.order_id].BonusXCDuration += item.duration_dim.HasValue ? item.duration_dim.Value : 0;
                                        break;
                                    case "可叠加券":
                                        biResponseDic[item.order_id].SuperimposedCouponAmount += item.total_free_amount_dim.HasValue ? item.total_free_amount_dim.Value : 0;
                                        biResponseDic[item.order_id].TotalCouponAmount += item.total_free_amount_dim.HasValue ? item.total_free_amount_dim.Value : 0;
                                        biResponseDic[item.order_id].SuperimposedCouponDuration += item.duration_dim.HasValue ? item.duration_dim.Value : 0;
                                        biResponseDic[item.order_id].TotalCouponDuration += item.total_free_amount_dim.HasValue ? item.total_free_amount_dim.Value : 0;
                                        break;
                                    case "不可叠加券":
                                        biResponseDic[item.order_id].NotSuperimposedCouponAmount += item.total_free_amount_dim.HasValue ? item.total_free_amount_dim.Value : 0;
                                        biResponseDic[item.order_id].TotalCouponAmount += item.total_free_amount_dim.HasValue ? item.total_free_amount_dim.Value : 0;
                                        biResponseDic[item.order_id].NotSuperimposedCouponDuration += item.duration_dim.HasValue ? item.duration_dim.Value : 0;
                                        biResponseDic[item.order_id].TotalCouponDuration += item.total_free_amount_dim.HasValue ? item.total_free_amount_dim.Value : 0;
                                        break;
                                }
                            }
                        }
                    }
                    else
                    {
                        biResponse2Count = 0;
                    }
                }
                while (isExport == true && biResponse2Count == biRequest2.PageSize);
            }
            //return new RevenueTemporaryParkingDetailResponse()
            //{
            //    Data = biResponse.table.Select(o => new RevenueTemporaryParkingDetialModel()
            //    {
            //        Date = o.day_dim,
            //        MallName = o.mallname_dim,
            //        ParkName = o.park_name_dim,
            //        OrderID = o.order_id_dim,
            //        PlateNo = o.park_plate_no_dim,
            //        PaymentTime = o.time,
            //        EntryTime = o.park_entry_time_dim,
            //        LeaveTime = o.park_leave_time_dim,
            //        PaymentType = o.payment_type_dim,
            //        PaymentMethod = o.payment_method_dim,
            //        Duration = o.duration_dim.ToDouble(),
            //        BonusAmount = o.bonus_amount_dim.ToDouble(),
            //        CouponAmount = o.coupon_amount_dim.ToDouble()

            //    }).OrderBy(o => o.MallName)
            //};


            return new RevenueTemporaryParkingDetailResponse()
            {
                Count = count,
                Data = biResponseDic.Values.OrderBy(o => o.MallName).ThenBy(o => o.Date).ToList()
            };
        }

        /// <summary>
        /// 营收统计 -- 固定收入明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<RevenueStableParkingDetailResponse> RevenueStableParking(RevenueStableParkingDetailRequest request, bool isExport = false)
        {
            var biRequest = new BIRevenueStableParkingDetailRequest();
            biRequest.loadForBIAPIRequest(request);
            biRequest.StartDate = request.PayTimeStart;
            biRequest.EndDate = request.PayTimeEnd;
            /////商场
            //if (request.MallIDs != null && request.MallIDs.Count > 0)
            //{
            //    biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
            //    {
            //        Code = "mallid",
            //        Operator = "in",
            //        Values = request.MallIDs.Select(o => o + "")
            //    });
            //}
            ///订单号
            if (!string.IsNullOrWhiteSpace(request.OrderID))
            {
                biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
                {
                    Code = "order_id",
                    Operator = "in",
                    Values = new List<string> { request.OrderID }
                });
            }
            ///车牌号
            if (!string.IsNullOrWhiteSpace(request.PlateNo))
            {
                biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
                {
                    Code = "park_plate_no",
                    Operator = "in",
                    Values = new List<string> { request.PlateNo }
                });
            }
            ///订单类型
            if (!string.IsNullOrWhiteSpace(request.OrderType))
            {
                biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
                {
                    Code = "order_type",
                    Operator = "in",
                    Values = new List<string> { request.OrderType }
                });
            }
            ///支付方式
            if (!string.IsNullOrWhiteSpace(request.PayMethod))
            {
                biRequest.FilterConditions[0].Conditions.Add(new BIConditionModel()
                {
                    Code = "payment_method",
                    Operator = "in",
                    Values = new List<string> { request.PayMethod }
                });
            }

            var biRequest2 = new BIRevenueStableParkingDetailCountRequest();
            biRequest2.loadForBIAPIRequest(request);
            biRequest2.StartDate = request.PayTimeStart;
            biRequest2.EndDate = request.PayTimeEnd;
            biRequest2.FilterConditions = biRequest.FilterConditions;

            var tasks = new List<Task>();
            var biResponse = BIAPI<BIRevenueStableParkingDetailResponse, BIRevenueStableParkingDetailRequest>(biRequest);
            tasks.Add(biResponse);
            var biResponse2 = BIAPI<BIRevenueStableParkingDetailCountResponse, BIRevenueStableParkingDetailCountRequest>(biRequest2);
            tasks.Add(biResponse2);
            await Task.WhenAll(tasks);

            List<RevenueStableParkingDetialModel> result = new List<RevenueStableParkingDetialModel>();

            result = biResponse.Result.table?.Select(o => new RevenueStableParkingDetialModel()
            {
                Date = o.day_dim,
                MallName = o.mallname_dim,
                ParkName = o.park_name_dim,
                OrderID = o.order_id_dim,
                PlateNo = o.park_plate_no_dim,
                PaymentTime = o.time,
                EntryTime = o.park_entry_time_dim,
                LeaveTime = o.park_leave_time_dim,
                PaymentType = o.payment_type_dim,
                PaymentMethod = o.payment_method_dim,
                Duration = o.duration_dim.ToDouble(),
                OrderType = o.order_type_dim,
                ApplyTime = o.apply_time_dim,
                ExpireTime = o.expire_time_dim,
                OrderAmount = o.order_total_price_dim.ToDouble(),
                PaymentAmount = o.payment_amount_dim.ToDouble(),

            }).ToList();
            int _thisTimeGetCount = result.Count;
            while (true == isExport && _thisTimeGetCount == biRequest.PageSize)
            {
                biRequest.PageNum++;
                var _biResponse = await BIAPI<BIRevenueStableParkingDetailResponse, BIRevenueStableParkingDetailRequest>(biRequest);
                if (_biResponse != null && _biResponse.table.Count > 0)
                {
                    result = result.Concat(_biResponse.table.Select(o => new RevenueStableParkingDetialModel()
                    {
                        Date = o.day_dim,
                        MallName = o.mallname_dim,
                        ParkName = o.park_name_dim,
                        OrderID = o.order_id_dim,
                        PlateNo = o.park_plate_no_dim,
                        PaymentTime = o.time,
                        EntryTime = o.park_entry_time_dim,
                        LeaveTime = o.park_leave_time_dim,
                        PaymentType = o.payment_type_dim,
                        PaymentMethod = o.payment_method_dim,
                        Duration = o.duration_dim.ToDouble(),
                        OrderType = o.order_type_dim,
                        ApplyTime = o.apply_time_dim,
                        ExpireTime = o.expire_time_dim,
                        OrderAmount = o.order_total_price_dim.ToDouble(),
                        PaymentAmount = o.payment_amount_dim.ToDouble(),

                    })).ToList();
                    _thisTimeGetCount = _biResponse.table.Count;
                }
                else
                {
                    break;
                }
            }

            return new RevenueStableParkingDetailResponse()
            {
                Count = biResponse2.Result.table[0].totalcount,
                Data = result
            };
            //return new RevenueStableParkingDetailResponse()
            //{
            //    Count = biResponse2.Result.table[0].totalcount,
            //    Data = biResponse.Result.table.Select(o => new RevenueStableParkingDetialModel()
            //    {
            //        Date = o.day_dim,
            //        MallName = o.mallname_dim,
            //        ParkName = o.park_name_dim,
            //        OrderID = o.order_id_dim,
            //        PlateNo = o.park_plate_no_dim,
            //        PaymentTime = o.time,
            //        EntryTime = o.park_entry_time_dim,
            //        LeaveTime = o.park_leave_time_dim,
            //        PaymentType = o.payment_type_dim,
            //        PaymentMethod = o.payment_method_dim,
            //        Duration = o.duration_dim.ToDouble(),
            //        OrderType = o.order_type_dim,
            //        ApplyTime = o.apply_time_dim,
            //        ExpireTime = o.expire_time_dim,
            //        OrderAmount = o.order_total_price_dim.ToDouble(),
            //        PaymentAmount = o.payment_amount_dim.ToDouble(),

            //    }).OrderBy(o => o.MallName).ThenBy(o => o.Date).ToList()
            //};
        }

        #endregion

        #region 临停报表
        /// <summary>
        /// 报表 -- 临停报表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<ReportTemporaryResponse> BIReportTemporary(ReportDayTemporaryRerequet request)
        {
            var tasks = new List<Task>();
            var biRequest = new BIReportTemporaryRequest();
            biRequest.loadForBIAPIRequest(request);
            var biResponse = BIAPI<BIReportTemporaryResponse, BIReportTemporaryRequest>(biRequest);
            tasks.Add(biResponse);

            var biRequest2 = new BIReportTemporary2Request();
            biRequest2.loadForBIAPIRequest(request);
            var biResponse2 = BIAPI<BIReportTemporary2Response, BIReportTemporary2Request>(biRequest2);
            tasks.Add(biResponse2);

            var biRequest3 = new BIReportTemporary3Request();
            biRequest3.loadForBIAPIRequest(request);
            var biResponse3 = BIAPI<BIReportTemporary3Response, BIReportTemporary3Request>(biRequest3);
            tasks.Add(biResponse3);

            //获取优惠信息
            var biRequest4 = new BIReportTemporaryDiscountRequest();
            biRequest4.loadForBIAPIRequest(request);
            var biResponse4 = BIAPI<BIReportTemporaryDiscountResponse, BIReportTemporaryDiscountRequest>(biRequest4);
            tasks.Add(biResponse4);

            //获取使用积分信息
            var biRequest5 = new BIReportTemporary4Request();
            biRequest5.loadForBIAPIRequest(request);
            //biRequest5.SelectedGroups = null;
            biRequest5.FilterConditions[0].Conditions = new List<BIConditionModel>();
            biRequest5.ConditionGroup = null;
            var biResponse5 = BIAPI<BIReportTemporary4Response, BIReportTemporary4Request>(biRequest5);
            tasks.Add(biResponse5);

            await Task.WhenAll(tasks);

            var resultDic = new Dictionary<string, ReportTemporaryModel>();

            foreach (var item in biResponse.Result.table)
            {
                //实现按月/年合并，不显示Day
                var _daydim = GetShowDate(item.day_dim, request.DateType);
                var key = $"{_daydim}_{item.mallid_dim}";
                if (resultDic.ContainsKey(key))
                {
                    resultDic[key].OrderTotalAmount += item.order_total_price_sum_18001.ToDouble();
                    resultDic[key].PaymentAmount += item.payment_amount_sum_18001.ToDouble();
                    resultDic[key].CouponAmountTotal += item.coupon_amount_sum_18001.ToDouble();
                    resultDic[key].BonusAmountTotal += item.bonus_amount_sum_18001.ToDouble();
                    resultDic[key].MemberAmountTotal += item.member_amount_sum_18001.ToDouble();
                    resultDic[key].MallAmountTotal += item.mall_amount_sum_18001.ToDouble();
                    resultDic[key].TotalFreeAmount += item.total_free_amount_sum_18001.ToDouble();
                }
                else
                {
                    resultDic.Add(key, new ReportTemporaryModel()
                    {
                        Date = item.day_dim,
                        ShowDate = _daydim,
                        MallName = item.mallname_dim,
                        MallID = item.mallid_dim,
                        OrderTotalAmount = item.order_total_price_sum_18001.ToDouble(),
                        PaymentAmount = item.payment_amount_sum_18001.ToDouble(),
                        CouponAmountTotal = item.coupon_amount_sum_18001.ToDouble(),
                        BonusAmountTotal = item.bonus_amount_sum_18001.ToDouble(),
                        MemberAmountTotal = item.member_amount_sum_18001.ToDouble(),
                        MallAmountTotal = item.mall_amount_sum_18001.ToDouble(),
                        TotalFreeAmount = item.total_free_amount_sum_18001.ToDouble(),
                    });
                }
            }

            foreach (var item in biResponse3.Result.table)
            {
                //实现按月/年合并，不显示Day
                var _daydim = GetShowDate(item.day_dim, request.DateType);
                var key = $"{_daydim}_{item.mallid_dim}";
                if (resultDic.ContainsKey(key))
                {
                    resultDic[key].Total += item.order_id_distinct_18001;
                    //异常金额
                    resultDic[key].ExceptionAmount += item.exception_amount_sum_18001;
                    ////导入来源为【API】 ，分到其他订单
                    //if ("API".Equals(item.import_source_dim))
                    //{
                    //    resultDic[key].OtherTotal += item.order_id_distinct_18001;
                    //    resultDic[key].OtherAmount += item.payment_amount_sum_18001;
                    //    //防止重复计算
                    //    item.order_id_distinct_18001 = 0;
                    //    item.payment_amount_sum_18001 = 0;
                    //}
                    switch (item.payment_method_dim)
                    {
                        case "微信":
                        case "微信公众平台支付":
                        case "微信开放平台支付":
                        case "微信免密支付":
                        case "微信小程序支付":
                            resultDic[key].WeChatAmount += item.payment_amount_sum_18001;
                            resultDic[key].WeChatTotal += item.order_id_distinct_18001;
                            break;
                        case "现金":
                            resultDic[key].CashAmount += item.payment_amount_sum_18001;
                            resultDic[key].OtherTotal += item.order_id_distinct_18001;
                            break;
                        case "异常":
                            //导入来源为API则归类为现金
                            if ("API".Equals(item.import_source_dim.ToUpper()))
                            {
                                resultDic[key].CashAmount += item.payment_amount_sum_18001;
                                resultDic[key].OtherTotal += item.order_id_distinct_18001;
                            }
                            else
                            {
                                resultDic[key].OtherAmount += item.payment_amount_sum_18001;
                                resultDic[key].OtherTotal += item.order_id_distinct_18001;
                            }
                            break;
                        case "支付宝":
                        case "支付宝收银台支付":
                            resultDic[key].AlipayAmount += item.payment_amount_sum_18001;
                            resultDic[key].AlipayTotal += item.order_id_distinct_18001;
                            break;
                        case "-":
                        case "非现金支付":
                            resultDic[key].PrivilegeTotal += item.order_id_distinct_18001;
                            resultDic[key].OtherAmount += item.payment_amount_sum_18001;
                            break;
                        case "其他":
                        default:
                            resultDic[key].OtherAmount += item.payment_amount_sum_18001;
                            resultDic[key].OtherTotal += item.order_id_distinct_18001;
                            break;
                    }
                }
            }

            foreach (var item in biResponse2.Result.table)
            {
                //实现按月/年合并，不显示Day
                var _daydim = GetShowDate(item.day_dim, request.DateType);
                var key = $"{_daydim}_{item.mallid_dim}";
                if (resultDic.ContainsKey(key))
                {
                    switch (item.payment_type_dim)
                    {
                        case "无感停车":
                            resultDic[key].OnlineAmount += item.payment_amount_sum_18001;
                            break;
                        case "线上":
                            resultDic[key].OnlineAmount += item.payment_amount_sum_18001;
                            break;
                        case "线下":
                            resultDic[key].OfflineAmount += item.payment_amount_sum_18001;
                            break;
                    }
                }
            }

            foreach (var item in biResponse5.Result.table)
            {
                //实现按月/年合并，不显示Day
                var _daydim = GetShowDate(item.day_dim, request.DateType);
                var key = $"{_daydim}_{item.mallid_dim}";
                if (resultDic.ContainsKey(key))
                {
                    resultDic[key].BonusOrderTotal += item.totalcount;
                    resultDic[key].BonusTotal += (item.totalcount * item.Bonus);
                }
            }


            foreach (var item in biResponse4.Result.table)
            {
                //实现按月/年合并，不显示Day
                var _daydim = GetShowDate(item.day_dim, request.DateType);
                var key = $"{_daydim}_{item.mallid_dim}";
                if (resultDic.ContainsKey(key))
                {
                    var tagResuleItem = resultDic[key];
                    switch (item.discount_name_dim)
                    {
                        case "商场补贴":
                            tagResuleItem.MallAmount += item.total_free_amount_sum_18009.HasValue ? item.total_free_amount_sum_18009.Value : 0;
                            tagResuleItem.MallDuration += item.duration_sum_18009.HasValue ? item.duration_sum_18009.Value : 0;
                            break;
                        case "商场补贴(新城)":
                            tagResuleItem.MallXCAmount += item.total_free_amount_sum_18009.HasValue ? item.total_free_amount_sum_18009.Value : 0;
                            tagResuleItem.MallXCDuration += item.duration_sum_18009.HasValue ? item.duration_sum_18009.Value : 0;
                            break;
                        case "会员权益":
                            tagResuleItem.MallCardAmount += item.total_free_amount_sum_18009.HasValue ? item.total_free_amount_sum_18009.Value : 0;
                            tagResuleItem.MallCardDuration += item.duration_sum_18009.HasValue ? item.duration_sum_18009.Value : 0;
                            break;
                        case "会员权益(新城)":
                            tagResuleItem.MallCardXCAmount += item.total_free_amount_sum_18009.HasValue ? item.total_free_amount_sum_18009.Value : 0;
                            tagResuleItem.MallCardXCDuration += item.duration_sum_18009.HasValue ? item.duration_sum_18009.Value : 0;
                            break;
                        case "商场积分(新城)":
                            tagResuleItem.BonusXCAmount += item.total_free_amount_sum_18009.HasValue ? item.total_free_amount_sum_18009.Value : 0;
                            tagResuleItem.BonusXCDuration += item.duration_sum_18009.HasValue ? item.duration_sum_18009.Value : 0;
                            break;
                        case "可叠加券":
                            tagResuleItem.SuperimposedCouponAmount += item.total_free_amount_sum_18009.HasValue ? item.total_free_amount_sum_18009.Value : 0;
                            tagResuleItem.TotalCouponAmount += item.total_free_amount_sum_18009.HasValue ? item.total_free_amount_sum_18009.Value : 0;
                            tagResuleItem.SuperimposedCouponDuration += item.duration_sum_18009.HasValue ? item.duration_sum_18009.Value : 0;
                            tagResuleItem.TotalCouponDuration += item.duration_sum_18009.HasValue ? item.duration_sum_18009.Value : 0;
                            break;
                        case "不可叠加券":
                            tagResuleItem.NotSuperimposedCouponAmount += item.total_free_amount_sum_18009.HasValue ? item.total_free_amount_sum_18009.Value : 0;
                            tagResuleItem.TotalCouponAmount += item.total_free_amount_sum_18009.HasValue ? item.total_free_amount_sum_18009.Value : 0;
                            tagResuleItem.NotSuperimposedCouponDuration += item.duration_sum_18009.HasValue ? item.duration_sum_18009.Value : 0;
                            tagResuleItem.TotalCouponDuration += item.duration_sum_18009.HasValue ? item.duration_sum_18009.Value : 0;
                            break;
                    }
                }
            }

            return new ReportTemporaryResponse()
            {
                Data = resultDic.Values.OrderBy(o => o.MallName).ThenBy(o => o.Date).ToList()
            };
        }
        #endregion

        #region 固定报表
        /// <summary>
        /// 报表 -- 固定收入报表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<ReportStableResponse> BIReportStable(ReportStableRerequet request)
        {
            var biRequest = new BIReportStableRequest();
            biRequest.loadForBIAPIRequest(request);
            var biResponse = await BIAPI<BIReportStableResponse, BIReportStableRequest>(biRequest);
            var list = new List<ReportStableModel>();
            var dic = new Dictionary<string, ReportStableModel>();
            foreach (var item in biResponse.table)
            {
                //实现按月/年合并，不显示Day
                var _daydim = GetShowDate(item.day_dim, request.DateType);
                var key = $"{_daydim}_{item.mallid_dim}";
                ReportStableModel _item;
                if (dic.ContainsKey(key))
                {
                    _item = dic[key];
                }
                else
                {
                    _item = new ReportStableModel()
                    {
                        Date = item.day_dim,
                        ShowDate = _daydim,
                        MallName = item.mallname_dim,
                        ParkName = item.park_name_dim,
                    };
                    dic.Add(key, _item);
                }
                _item.OrderTotalAmount += item.order_total_price_sum_18006.ToDouble();
                _item.PaymentAmount += item.payment_amount_sum_18006.ToDouble();
                switch (item.payment_method_dim)
                {
                    case "微信":
                    case "微信公众平台支付":
                    case "微信开放平台支付":
                    case "微信免密支付":
                    case "微信小程序支付":
                        _item.WeChatAmount += item.payment_amount_sum_18006.ToDouble();
                        break;
                    case "现金":
                        _item.CashAmount += item.payment_amount_sum_18006.ToDouble();
                        break;
                    case "支付宝":
                    case "支付宝收银台支付":
                        _item.AlipayAmount += item.payment_amount_sum_18006.ToDouble();
                        break;
                    case "刷卡":
                    case "转账":
                        _item.UnionPayAmount += item.payment_amount_sum_18006.ToDouble();
                        break;
                    default:
                        //未归类的
                        _item.OtherPayAmount += item.payment_amount_sum_18006.ToDouble();
                        break;
                }
                //list.Add(_item);
            }


            return new ReportStableResponse()
            {
                Data = dic.Values.OrderBy(o => o.MallName).ThenBy(o => o.Date).ToList()
            };
        }
        #endregion

        #region 停车时长
        /// <summary>
        /// 停车时长
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<ParkingTimeResponse> ParkingTime(ParkingTimeRequest request)
        {
            var biRequest = new BIParkingTimeRequest();
            biRequest.loadForBIAPIRequest(request);
            //var biResponse = await BIAPI<BIParkingTimeResponse, BIParkingTimeRequest>(biRequest);
            var resultDic = new Dictionary<string, ParkingTimeModel>();
            var biRequests = ConvertBIRequestByDateType(biRequest, request.GetBIDateType());
            var biResponses = await GetBIResponses<BIParkingTimeResponse, BIParkingTimeRequest>(biRequests);
            foreach (var biResponse in biResponses)
            {
                foreach (var item in biResponse.table)
                {
                    string key;
                    switch (request.GetBIDateType())
                    {
                        case BIRequestDateType.Week:
                            //直接使用周一的时间
                            key = item.day_dim.ToDateTime().GetMonDay().ToDateString();
                            break;
                        case BIRequestDateType.Month:
                            key = DateTime.Parse(item.day_dim).ToString("yyyy-MM");
                            break;
                        default:
                            key = item.day_dim;
                            break;
                    }
                    if (!resultDic.ContainsKey(key))
                    {
                        resultDic[key] = new ParkingTimeModel()
                        {
                            Date = key
                        };
                    }

                    ConvertParkingTime(item, resultDic[key]);

                }
            }
            var result = new ParkingTimeResponse()
            {
                Data = resultDic.Values.OrderBy(o => o.Date).ToList()
            };
            foreach (var item in result.Data)
            {
                item.LessFifteen = item.LessFifteen / item.Total;
                item.FifteenToThirty = item.FifteenToThirty / item.Total;
                item.ThirtyToOneHour = item.ThirtyToOneHour / item.Total;
                item.TwoHours = item.TwoHours / item.Total;
                item.ThreeHours = item.ThreeHours / item.Total;
                item.FourHours = item.FourHours / item.Total;
                item.FiveHours = item.FiveHours / item.Total;
                item.SixHours = item.SixHours / item.Total;
                item.SevenHours = item.SevenHours / item.Total;
                item.EightHours = item.EightHours / item.Total;
                item.MoreThan = item.MoreThan / item.Total;
            }
            return result;
        }

        /// <summary>
        /// 停车时长 - 分商场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<ParkingTimeResponse> ParkingTimeByMall(ParkingTimeRequest request)
        {
            var biRequest = new BIParkingTimeByMallRequest();
            biRequest.loadForBIAPIRequest(request);
            //分割请求时间
            //var biResponse = await BIAPI<BIParkingTimeByMallResponse, BIParkingTimeByMallRequest>(biRequest);
            var resultDic = new Dictionary<string, ParkingTimeModel>();
            var biRequests = ConvertBIRequestByDateType(biRequest, request.GetBIDateType());
            var biResponses = await GetBIResponses<BIParkingTimeByMallResponse, BIParkingTimeByMallRequest>(biRequests);
            foreach (var biResponse in biResponses)
            {
                foreach (var item in biResponse.table)
                {
                    string day_dim;
                    switch (request.GetBIDateType())
                    {
                        case BIRequestDateType.Week:
                            //直接使用周一的时间
                            day_dim = item.day_dim.ToDateTime().GetMonDay().ToDateString();
                            break;
                        case BIRequestDateType.Month:
                            day_dim = DateTime.Parse(item.day_dim).ToString("yyyy-MM");
                            break;
                        default:
                            day_dim = item.day_dim;
                            break;
                    }
                    var key = $"{item.mallid_dim}_{day_dim}";
                    if (!resultDic.ContainsKey(key))
                    {
                        resultDic[key] = new ParkingTimeModel()
                        {
                            Date = day_dim,
                            MallID = item.mallid_dim,
                            MallName = item.mallname_dim,
                        };
                    }
                    ConvertParkingTime(item, resultDic[key]);
                }
            }

            var result = new ParkingTimeResponse()
            {
                Data = resultDic.Values.OrderBy(o => o.Date).ThenBy(o => o.MallID).ToList()
            };
            foreach (var item in result.Data)
            {
                item.LessFifteen = item.LessFifteen / item.Total;
                item.FifteenToThirty = item.FifteenToThirty / item.Total;
                item.ThirtyToOneHour = item.ThirtyToOneHour / item.Total;
                item.TwoHours = item.TwoHours / item.Total;
                item.ThreeHours = item.ThreeHours / item.Total;
                item.FourHours = item.FourHours / item.Total;
                item.FiveHours = item.FiveHours / item.Total;
                item.SixHours = item.SixHours / item.Total;
                item.SevenHours = item.SevenHours / item.Total;
                item.EightHours = item.EightHours / item.Total;
                item.MoreThan = item.MoreThan / item.Total;
            }
            return result;
        }
        /// <summary>
        /// 转换停车时长分组
        /// </summary>
        /// <param name="item"></param>
        /// <param name="result"></param>
        private static void ConvertParkingTime(BIParkingTimeModel item, ParkingTimeModel result)
        {
            result.Total += item.cnt;
            switch (item.duration_dim)
            {
                //case "0~15分钟":
                //    resultDic[key].LessFifteen = item.rate.ToDouble();
                //    break;
                //case "15~30分钟":
                //    resultDic[key].FifteenToThirty = item.rate.ToDouble();
                //    break;
                //case "30~60分钟":
                //    resultDic[key].ThirtyToOneHour = item.rate.ToDouble();
                //    break;
                //case "60~120分钟":
                //    resultDic[key].TwoHours = item.rate.ToDouble();
                //    break;
                //case "120~180分钟":
                //    resultDic[key].ThreeHours = item.rate.ToDouble();
                //    break;
                //case "180~240分钟":
                //    resultDic[key].FourHours = item.rate.ToDouble();
                //    break;
                //case "240~300分钟":
                //    resultDic[key].FiveHours = item.rate.ToDouble();
                //    break;
                //case "300~360分钟":
                //    resultDic[key].SixHours = item.rate.ToDouble();
                //    break;
                //case "360~420分钟":
                //    resultDic[key].SevenHours = item.rate.ToDouble();
                //    break;
                //case "420~480分钟":
                //    resultDic[key].EightHours = item.rate.ToDouble();
                //    break;
                //case "480分钟以上":
                //    resultDic[key].MoreThan = item.rate.ToDouble();
                //    break;
                case "0~15分钟":
                    result.LessFifteen += item.cnt;
                    break;
                case "15~30分钟":
                    result.FifteenToThirty += item.cnt;
                    break;
                case "30~60分钟":
                    result.ThirtyToOneHour += item.cnt;
                    break;
                case "60~120分钟":
                    result.TwoHours += item.cnt;
                    break;
                case "120~180分钟":
                    result.ThreeHours += item.cnt;
                    break;
                case "180~240分钟":
                    result.FourHours += item.cnt;
                    break;
                case "240~300分钟":
                    result.FiveHours += item.cnt;
                    break;
                case "300~360分钟":
                    result.SixHours += item.cnt;
                    break;
                case "360~420分钟":
                    result.SevenHours += item.cnt;
                    break;
                case "420~480分钟":
                    result.EightHours += item.cnt;
                    break;
                case "480分钟以上":
                    result.MoreThan += item.cnt;
                    break;
            }
        }

        #endregion

        #region 车流统计
        /// <summary>
        /// 车流统计
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<EntryLeaveResponse> EntryLeave(EntryLeaveRequest request)
        {
            ////获取时间
            //var startDate = DateTime.Parse(request.StartDate);
            //var endDate = DateTime.Parse(request.EndDate);

            var biRequest = new BIEntryLeaveRequest();
            biRequest.loadForBIAPIRequest(request);
            ////多查询前一天的数据
            //biRequest.StartDate = startDate.AddDays(-1).ToString("yyyy-MM-dd");

            var biResponse = await BIAPI<BIEntryLeaveResponse, BIEntryLeaveRequest>(biRequest);
            var resultDic = new Dictionary<string, EntryLeaveModel>();

            //计算总车位
            var totalParkingSpace = (await ParkingMPService.GetParkListByMallIDs(request.MallIDs)).Sum(o => o.TotalCount);

            foreach (var item in biResponse.table)
            {
                var key = item.day_dim;
                if (!resultDic.ContainsKey(key))
                {
                    resultDic[key] = new EntryLeaveModel()
                    {
                        Date = item.day_dim,
                        TotalCount = totalParkingSpace
                    };
                }

                switch (item.access_direction_dim)
                {
                    case "进场":
                        resultDic[key].Entry = item.totalcount;

                        //计算周转率
                        if (totalParkingSpace > 0)
                        {
                            resultDic[key].Rate = Math.Round(((decimal)item.totalcount * 100 / GetDays(item.day_dim, request.DateType, request.StartDateTime.Value, request.EndDateTime.Value) / totalParkingSpace), 2);
                        }

                        break;
                    case "出场":
                        resultDic[key].Leave = item.totalcount;
                        break;
                }

            }

            #region 废弃内容
            //var biRequest2 = new BIYesterdayOrderRequest();
            //biRequest2.loadForBIAPIRequest(request);

            //后退一个时间粒度
            //switch (request.DateType)
            //{
            //    case "hour":
            //        startDate = startDate.AddDays(-1);
            //        endDate = endDate.AddDays(-1);
            //        break;
            //    case "day":
            //        startDate = startDate.AddDays(-1);
            //        endDate = endDate.AddDays(-1);
            //        break;
            //    case "week":
            //        startDate = startDate.AddDays(-7);
            //        endDate = endDate.AddDays(-7);
            //        break;
            //    case "month":
            //        startDate = startDate.AddMonths(-1);
            //        endDate = endDate.AddMonths(-1);
            //        break;
            //}
            ////后退一天
            //startDate = startDate.AddDays(-1);
            //endDate = endDate.AddDays(-1);
            //biRequest2.StartDate = startDate.ToString("yyyy-MM-dd");
            //biRequest2.EndDate = endDate.ToString("yyyy-MM-dd");
            //var biResponse2 = await BIAPI<BIYesterdayOrderResponse, BIYesterdayOrderRequest>(biRequest2);
            //foreach (var item in biResponse2.table)
            //{
            //    var _date = DateTime.Parse(item.day_dim);
            //    bool _ishour = false;
            //    //前进一个时间粒度
            //    //switch (request.DateType)
            //    //{
            //    //    case "hour":
            //    //        _date = _date.AddDays(1);
            //    //        _ishour = true;
            //    //        break;
            //    //    case "day":
            //    //        _date = _date.AddDays(1);
            //    //        break;
            //    //    case "week":
            //    //        _date = _date.AddDays(7);
            //    //        break;
            //    //    case "month":
            //    //        _date = _date.AddMonths(1);
            //    //        break;
            //    //}
            //    //前进一天
            //    _date = _date.AddDays(1);
            //    string key;
            //    if (_ishour == true)
            //    {
            //        key = _date.ToString("yyyy-MM-dd HH:mm:ss");
            //    }
            //    else
            //    {
            //        key = _date.ToString("yyyy-MM-dd");
            //    }
            //    if (resultDic.ContainsKey(key))
            //    {
            //        resultDic[key].Rate = Math.Round(((double)item.totalcount * 100 / totalParkingSpace), 2);
            //        resultDic[key].OrderCount = item.totalcount;
            //        resultDic[key].OrderDate = item.day_dim;
            //    }
            //}

            #endregion

            //var resultDicValus = resultDic.Values;
            //foreach (var item in resultDicValus)
            //{
            //    var key = DateTime.Parse(item.Date).AddDays(-1).ToString("yyyy-MM-dd");
            //    if (resultDic.ContainsKey(key))
            //    {
            //        item.EntryYesterDay = resultDic[key].Entry;
            //        item.Rate = Math.Round(((double)item.EntryYesterDay * 100 / totalParkingSpace), 2);
            //    }
            //}
            //var resList = resultDic.Values.OrderBy(o => o.Date).ToList();
            //if (resList != null && resList.Count > 0)
            //{
            //    resList.RemoveAt(0);
            //}
            return new EntryLeaveResponse()
            {
                //Data = resList
                Data = resultDic.Values.OrderBy(o => o.Date).ToList()
            };
        }


        /// <summary>
        /// 车流统计-分商场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<EntryLeaveResponse> EntryLeaveByMall(EntryLeaveRequest request)
        {
            ////获取时间
            //var startDate = DateTime.Parse(request.StartDate);
            //var endDate = DateTime.Parse(request.EndDate);
            var biRequest = new BIEntryLeaveByMallRequest();
            biRequest.loadForBIAPIRequest(request);
            ////多查询前一天的数据
            //biRequest.StartDate = startDate.AddDays(-1).ToString("yyyy-MM-dd");
            var biResponse = await BIAPI<BIEntryLeaveByMallResponse, BIEntryLeaveByMallRequest>(biRequest);
            var resultDic = new Dictionary<string, EntryLeaveModel>();

            //获取车位
            var totalParkingSpaces = (await ParkingMPService.GetParkListByMallIDs(request.MallIDs));
            var totalParkingSpaceDic = new Dictionary<long, Entity.ParkInfo>();
            foreach (var item in totalParkingSpaces)
            {
                if (totalParkingSpaceDic.ContainsKey(item.MallID))
                {
                    totalParkingSpaceDic[item.MallID].TotalCount += item.TotalCount;
                }
                else
                {
                    totalParkingSpaceDic[item.MallID] = item;
                }
            }
            foreach (var item in biResponse.table)
            {
                var key = $"{item.mallid_dim}_{item.day_dim}";
                if (!resultDic.ContainsKey(key))
                {
                    if (totalParkingSpaceDic.ContainsKey(item.mallid_dim))
                    {
                        resultDic[key] = new EntryLeaveModel()
                        {
                            MallID = item.mallid_dim,
                            MallName = item.mallname_dim,
                            Date = item.day_dim,
                            TotalCount = totalParkingSpaceDic[item.mallid_dim].TotalCount,
                        };
                    }
                    else
                    {
                        resultDic[key] = new EntryLeaveModel()
                        {
                            MallID = item.mallid_dim,
                            MallName = item.mallname_dim,
                            Date = item.day_dim,
                            TotalCount = 0,
                        };
                    }
                }

                switch (item.access_direction_dim)
                {
                    case "进场":
                        resultDic[key].Entry = item.totalcount;
                        //计算当日周转率
                        if (resultDic[key].TotalCount > 0)
                        {
                            resultDic[key].Rate = Math.Round(((decimal)item.totalcount * 100 / GetDays(item.day_dim, request.DateType, request.StartDateTime.Value, request.EndDateTime.Value) / resultDic[key].TotalCount), 2);
                        }
                        break;
                    case "出场":
                        resultDic[key].Leave = item.totalcount;
                        break;
                }

            }

            #region 废弃
            //var biRequest2 = new BIYesterdayOrderByMallRequest();
            //biRequest2.loadForBIAPIRequest(request);
            ////获取时间
            //var startDate = DateTime.Parse(request.StartDate);
            //var endDate = DateTime.Parse(request.EndDate);
            ////后退一个时间粒度
            //switch (request.DateType)
            //{
            //    case "hour":
            //        startDate = startDate.AddDays(-1);
            //        endDate = endDate.AddDays(-1);
            //        break;
            //    case "day":
            //        startDate = startDate.AddDays(-1);
            //        endDate = endDate.AddDays(-1);
            //        break;
            //    case "week":
            //        startDate = startDate.AddDays(-7);
            //        endDate = endDate.AddDays(-7);
            //        break;
            //    case "month":
            //        startDate = startDate.AddMonths(-1);
            //        endDate = endDate.AddMonths(-1);
            //        break;
            //}
            //biRequest2.StartDate = startDate.ToString("yyyy-MM-dd");
            //biRequest2.EndDate = endDate.ToString("yyyy-MM-dd");
            //var biResponse2 = await BIAPI<BIYesterdayOrderByMallResponse, BIYesterdayOrderByMallRequest>(biRequest2);
            //foreach (var item in biResponse2.table)
            //{
            //    var _date = DateTime.Parse(item.day_dim);
            //    bool _ishour = false;
            //    //前进一个时间粒度
            //    switch (request.DateType)
            //    {
            //        case "hour":
            //            _date = _date.AddDays(1);
            //            _ishour = true;
            //            break;
            //        case "day":
            //            _date = _date.AddDays(1);
            //            break;
            //        case "week":
            //            _date = _date.AddDays(7);
            //            break;
            //        case "month":
            //            _date = _date.AddMonths(1);
            //            break;
            //    }
            //    string key;
            //    if (_ishour == true)
            //    {
            //        key = _date.ToString("yyyy-MM-dd HH:mm:ss");
            //    }
            //    else
            //    {
            //        key = _date.ToString("yyyy-MM-dd");
            //    }
            //    key = $"{item.mallid_dim}_{key}";
            //    if (resultDic.ContainsKey(key))
            //    {
            //        if (resultDic[key].TotalCount != 0)
            //        {
            //            resultDic[key].Rate = Math.Round(((double)item.totalcount * 100 / resultDic[key].TotalCount), 2);
            //        }
            //        else
            //        {
            //            resultDic[key].Rate = 0;
            //        }
            //        resultDic[key].OrderCount = item.totalcount;
            //        resultDic[key].OrderDate = item.day_dim;
            //    }
            //}
            #endregion

            //var resultDicValus = resultDic.Values;
            //foreach (var item in resultDicValus)
            //{
            //    var key = $"{item.MallID}_{DateTime.Parse(item.Date).AddDays(-1).ToString("yyyy-MM-dd")}";
            //    if (resultDic.ContainsKey(key))
            //    {
            //        item.EntryYesterDay = resultDic[key].Entry;
            //        item.Rate = Math.Round(((double)item.EntryYesterDay * 100 / item.TotalCount), 2);
            //    }
            //}
            //var resList = resultDic.Values.OrderBy(o => o.Date).ToList();
            //if (resList != null && resList.Count > 0)
            //{
            //    resList.RemoveAll(o => o.Date == biRequest.StartDate);
            //}

            return new EntryLeaveResponse()
            {
                //Data = resList
                Data = resultDic.Values.OrderBy(o => o.Date).ToList()
            };
        }
        #endregion

        /// <summary>
        /// 批量获取BI数据
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="requests"></param>
        /// <param name="threads">并发数 默认4</param>
        /// <returns></returns>
        private async static Task<List<TResponse>> GetBIResponses<TResponse, TRequest>(List<TRequest> requests, int threads = 4) where TRequest : BIRequest
            where TResponse : BIResponse
        {
            IEnumerable<TResponse> result = new List<TResponse>();
            for (int i = 0; i < requests.Count; i += threads)
            {
                var tasks = new List<Task<TResponse>>();
                for (int j = 0; j < threads && j < requests.Count; j++)
                {
                    var response = BIAPI<TResponse, TRequest>(requests[i + j]);
                    tasks.Add(response);
                }
                await Task.WhenAll(tasks);
                result = result.Union(tasks.Select(o => o.Result));
            }
            return result.ToList();
        }
        /// <summary>
        /// 切分时间段 - 暂不支持年
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="biRequest"></param>
        /// <param name="dateType"></param>
        /// <returns></returns>
        private static List<T> ConvertBIRequestByDateType<T>(T biRequest, BIRequestDateType dateType) where T : BIRequest
        {
            var result = new List<T>();
            var startDate = biRequest.StartDate.ToDateTime();
            var endDate = biRequest.EndDate.ToDateTime();
            switch (dateType)
            {
                case BIRequestDateType.Day:
                    result.Add(biRequest);
                    break;
                case BIRequestDateType.Week:
                    if (startDate.DayOfWeek == DayOfWeek.Monday)
                    {
                        //开头是周一
                        result.Add(biRequest);
                        //整周
                        if (endDate.DayOfWeek == DayOfWeek.Sunday)
                        {
                            return result;
                        }
                    }
                    else
                    {
                        //开头不是周一
                        var sunDay = startDate.GetSunDay();


                        if (endDate > sunDay)
                        {
                            //超过当前周
                            //切头
                            var request1 = biRequest.CloneBIRequest();
                            request1.ChangeDateType("day");
                            request1.EndDate = sunDay.ToDateString();
                            result.Add(request1);

                            //biRequest为下个周一
                            biRequest.StartDate = sunDay.AddDays(1).ToDateString();
                            result.Add(biRequest);
                        }
                        else
                        {
                            //仅当前周
                            result.Add(biRequest);
                            biRequest.ChangeDateType("day");
                            return result;
                        }
                    }
                    //如果切头后为整周
                    if (endDate.DayOfWeek == DayOfWeek.Sunday)
                    {
                        return result;
                    }
                    else
                    {
                        var monDay = endDate.GetMonDay();
                        if (startDate == monDay)
                        {
                            //不足一周
                            biRequest.ChangeDateType("day");
                            return result;
                        }

                        //跨周切尾
                        var request2 = biRequest.CloneBIRequest();
                        request2.ChangeDateType("day");
                        request2.StartDate = monDay.ToDateString();
                        if (request2.StartDate == biRequest.StartDate)
                        {
                            biRequest.ChangeDateType("day");
                        }
                        else
                        {
                            biRequest.EndDate = monDay.AddDays(-1).ToDateString();
                            result.Add(request2);
                        }
                    }
                    break;
                case BIRequestDateType.Month:
                    if (startDate.Day == 1)
                    {
                        //开头是一号
                        result.Add(biRequest);
                        //整月
                        if (endDate == endDate.GetMonthLastDay())
                        {
                            return result;
                        }
                    }
                    else
                    {
                        //开头不是一号
                        var monthLastDay = startDate.GetMonthLastDay();


                        if (endDate > monthLastDay)
                        {
                            //超过当前月
                            //切头
                            var request1 = biRequest.CloneBIRequest();
                            request1.ChangeDateType("day");
                            request1.EndDate = monthLastDay.ToDateString();
                            result.Add(request1);

                            //biRequest更改为下个月一号
                            biRequest.StartDate = monthLastDay.AddDays(1).ToDateString();
                            result.Add(biRequest);
                        }
                        else
                        {
                            //仅当前月
                            result.Add(biRequest);
                            biRequest.ChangeDateType("day");
                            return result;
                        }
                    }
                    //如果切头后为整月
                    if (endDate == endDate.GetMonthLastDay())
                    {
                        return result;
                    }
                    else
                    {
                        var monthFirstDay = endDate.GetMonthFirstDay();
                        if (startDate == monthFirstDay)
                        {
                            //不足一月
                            biRequest.ChangeDateType("day");
                            return result;
                        }

                        //跨月切尾
                        var request2 = biRequest.CloneBIRequest();
                        request2.ChangeDateType("day");
                        request2.StartDate = monthFirstDay.ToDateString();
                        if (request2.StartDate == biRequest.StartDate)
                        {
                            biRequest.ChangeDateType("day");
                        }
                        else
                        {
                            biRequest.EndDate = monthFirstDay.AddDays(-1).ToDateString();
                            result.Add(request2);
                        }
                    }
                    break;
                case BIRequestDateType.Year:
                    //暂不支持

                    //if (startDate.Year != startDate.AddDays(-1).Year)
                    //{
                    //    //切头
                    //    var request1 = biRequest.CloneBIRequest();
                    //    request1.ChangeDateType("month");
                    //    var nextFirstDay = startDate.ToString("yyyy-01-01").ToDateTime().AddYears(1);
                    //    request1.EndDate = nextFirstDay.AddDays(-1).ToDateString();

                    //    //递归切分
                    //    var list = ConvertBIRequestByDateType(request1, BIRequestDateType.Month);
                    //    result = result.Union(list).ToList();

                    //    biRequest.StartDate = nextFirstDay.ToDateString();
                    //}
                    //result.Add(biRequest);
                    //if (endDate.Year != endDate.AddDays(1).Year)
                    //{
                    //    //切尾
                    //    var request2 = biRequest.CloneBIRequest();
                    //    request2.ChangeDateType("month");
                    //    var firstDay = endDate.ToString("yyyy-01-01").ToDateTime();
                    //    request2.StartDate = firstDay.ToDateString();

                    //    //递归切分
                    //    var list = ConvertBIRequestByDateType(request2, BIRequestDateType.Month);
                    //    result = result.Union(list).ToList();

                    //    biRequest.EndDate = firstDay.AddDays(-1).ToDateString();
                    //}
                    break;
            }
            return result;
        }

        private static int GetDays(string day_dim, string dateType, DateTime startDate, DateTime endDate)
        {
            DateTime now = DateTime.Parse(day_dim);
            if (now < startDate)
            {
                now = startDate;
            }
            switch (dateType)
            {
                case "week":
                    var weekEnd = DateTime.Parse(day_dim).GetSunDay();
                    if (weekEnd < endDate)
                    {
                        return (weekEnd - now).Days + 1;
                    }
                    else
                    {
                        return (endDate - now).Days + 1;
                    }
                case "month":
                    var monthEnd = DateTime.Parse(day_dim).AddMonths(1);
                    if (monthEnd < endDate)
                    {
                        return (monthEnd - now).Days;
                    }
                    else
                    {
                        return (endDate - now).Days + 1;
                    }
                case "year":
                    var yearEnd = DateTime.Parse(day_dim).AddYears(1);
                    if (yearEnd < endDate)
                    {
                        return (yearEnd - now).Days;
                    }
                    else
                    {
                        return (endDate - now).Days + 1;
                    }
                default:
                    return 1;
            }
        }

        private static string GetShowDate(string day_dim, string dateType)
        {
            //实现按月/年合并，不显示Day
            var _date = DateTime.Parse(day_dim);
            switch (dateType)
            {
                case "month":
                    return _date.ToString("yyyy-MM");
                case "year":
                    return _date.ToString("yyyy");
            }
            return day_dim;
        }

        public async static Task<TResponse> BIAPI<TResponse, TRequest>(TRequest request)
            where TRequest : BIRequest
            where TResponse : BIResponse
        {
            if (request.FilterConditions[0].Conditions.Count == 0)
            {
                request.FilterConditions = null;
            }

            //#if DEBUG

            //            //测试
            //            request.APIId = BIAPIClient.APIUrl.BIUrl[request.APIKey];
            //            request.ProjectId = 401;
            //            string url = "https://customapi.mallcoo.cn/wuyuepark/api/bi/developbi";
            //            var request2 = new BaseBIAPIRequest();
            //            request2.StartDate = request.Action;
            //            request2.DateType = JsonConvert.SerializeObject(request);
            //            var responseStr = await PostAsync(url, JsonConvert.SerializeObject(request2));
            //            //m,d,e
            //            var mde = new { m = 0, d = "", e = "" };
            //            var resMde = JsonConvert.DeserializeAnonymousType(responseStr, mde);
            //            //var res = JsonConvert.DeserializeObject<Raven.Rpc.IContractModel.ResponseModel<string>>(responseStr);
            //            if (resMde.m == 1)
            //            {
            //                return JsonConvert.DeserializeObject<TResponse>(resMde.d);
            //            }
            //            var r = System.Activator.CreateInstance<TResponse>();
            //            r.msg = resMde.e;
            //            return r;
            //#endif
            //#if DEBUG
            //            //本地环境增加一个缓存，解决BI接口返回过慢的问题
            //            TResponse result;
            //            var cacheKey = request.APIKey + JsonConvert.SerializeObject(request);
            //            var obj = HttpRuntime.Cache.Get(cacheKey);
            //            if (obj == null)
            //            {
            //                result = await WuYue.BI.BIAPIClient.APIClient.GetInstance.BIAPI<TResponse, TRequest>(request);
            //                HttpRuntime.Cache.Insert(cacheKey, result, null, System.Web.Caching.Cache.NoAbsoluteExpiration, new TimeSpan(2, 0, 0));
            //            }
            //            else
            //            {
            //                result = (TResponse)obj;
            //            }
            //            return result;
            //#else
            return await WuYue.BI.BIAPIClient.APIClient.GetInstance.BIAPI<TResponse, TRequest>(request);
            //#endif
        }

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        public async static Task<string> PostAsync(string url, string JsonData)
        {
            ////设置HttpClientHandler的AutomaticDecompression
            ////var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            var handler = new HttpClientHandler();
            using (var http = new HttpClient(handler))
            {
#if DEBUG
                http.DefaultRequestHeaders.Add("mp-session", "871E95B56C625D5CFAFCD9E06A253BF25ABABA9B1ABA6DC45868D77955F4F1F114B587A6C94C918A334370810DC4A48E8B637CBB285B6D8B");
#endif
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }
    }
}
