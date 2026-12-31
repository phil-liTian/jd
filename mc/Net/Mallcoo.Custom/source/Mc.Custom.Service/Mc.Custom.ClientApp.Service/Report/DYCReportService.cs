using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Report
{
    public class DYCReportService
    {
        Lazy<BIHelperService> BIHelperService = new Lazy<BIHelperService>();
        Lazy<TrdData.DYCBigScreenService> DYCBigScreenService = new Lazy<TrdData.DYCBigScreenService>();

        #region 实体相关
        public class DYCHistoryConsumeRequest : BIHelperService.BaseBIVSRequest
        {
            /// <summary>
            /// 业态
            /// </summary>
            public List<string> ComTypes { get; set; }
            /// <summary>
            /// 楼层
            /// </summary>
            public List<string> Floors { get; set; }
            /// <summary>
            /// 商户
            /// </summary>
            public List<string> Tenants { get; set; }
        }
        public class SalesByTenant
        {
            /// <summary>
            /// 所属楼栋(toB)
            /// </summary>
            public string _building_number_to_b_dim { get; set; }
            /// <summary>
            /// 一级业态
            /// </summary>
            public string _commercial_type_dim { get; set; }
            /// <summary>
            /// 楼层名称
            /// </summary>
            public string _floor_name_dim { get; set; }
            /// <summary>
            /// 品牌编号(toB)
            /// </summary>
            public string _brand_number_to_b_dim { get; set; }
            /// <summary>
            /// 店铺自定义编号
            /// </summary>
            public string _shop_code_dim { get; set; }
            /// <summary>
            /// 店铺ID
            /// </summary>
            public string _shop_id_dim { get; set; }
            /// <summary>
            /// 店铺面积
            /// </summary>
            public decimal _shop_area_dim { get; set; }
            /// <summary>
            /// 销售额
            /// </summary>
            public decimal payment_amount_sum_1001 { get; set; }
            /// <summary>
            /// 销售额-对比
            /// </summary>
            public decimal payment_amount_sum_1001_VS { get; set; }
            /// <summary>
            /// 销售额增长率
            /// </summary>
            public decimal? payment_amount_sum_1001_diffP { get; set; }
            /// <summary>
            /// 笔数
            /// </summary>
            public decimal sales_number_sum_1001 { get; set; }
            /// <summary>
            /// 坪效 = 销售/店铺面积/天数
            /// </summary>
            public decimal aar_1001 { get; set; }
            /// <summary>
            /// 客流
            /// </summary>
            public decimal vistor_num_sum_103003 { get; set; }
            /// <summary>
            /// 合同状态
            /// </summary>
            public string _contract_status_dim { get; set; }
        }
        /// <summary>
        /// 店铺销售
        /// </summary>
        public class SalesByShop
        {
            /// <summary>
            /// 排序
            /// </summary>
            public int Rank { get; set; }
            /// <summary>
            /// 店铺编号
            /// </summary>
            public string ShopCode { get; set; }
            /// <summary>
            /// 区域
            /// </summary>
            public string Area { get; set; }
            /// <summary>
            /// 品牌
            /// </summary>
            public string Brand { get; set; }
            /// <summary>
            /// 业态
            /// </summary>
            public string ComType { get; set; }
            /// <summary>
            /// 销售额
            /// </summary>
            public decimal Amount { get; set; }
            /// <summary>
            /// 销售笔数
            /// </summary>
            public decimal Count { get; set; }
        }
        /// <summary>
        /// 销售额逐行率
        /// </summary>
        public class SalesRatio
        {
            /// <summary>
            /// 店铺销售的实收金额的总和
            /// </summary>
            public decimal payment_amount_sum_1001 { get; set; }
            /// <summary>
            /// 销售月度目标值-蒋的总和
            /// </summary>
            public decimal targetmeasure_1051_sum_1001 { get; set; }
        }
        /// <summary>
        /// 客流逐行率
        /// </summary>
        public class TripRatio
        {
            /// <summary>
            /// 视频客流的访客人数的总和
            /// </summary>
            public long vistor_num_sum_1006 { get; set; }
            /// <summary>
            /// 客流月度目标值-蒋的总和
            /// </summary>
            public long targetmeasure_1052_sum_1006 { get; set; }
        }
        /// <summary>
        /// ARPU
        /// </summary>
        public class ARPU
        {
            /// <summary>
            /// 店铺销售的实收金额的总和
            /// </summary>
            public decimal payment_amount_sum_1001 { get; set; }
            /// <summary>
            /// 视频客流的访客人数的总和
            /// </summary>
            public long vistor_num_sum_1006 { get; set; }
        }

        /// <summary>
        /// 客流
        /// </summary>
        public class TripByTime : BIHelperService.BaseBITableItemV2
        {
            /// <summary>
            /// 视频客流的访客人数的总和
            /// </summary>
            public long vistor_num_sum_1006 { get; set; }
        }
        /// <summary>
        /// 客流
        /// </summary>
        public class TripByFloor
        {
            /// <summary>
            /// 楼层名称
            /// </summary>
            public string floor_name_dim { get; set; }
            /// <summary>
            /// 视频客流的访客人数的总和
            /// </summary>
            public long vistor_num_sum_1006 { get; set; }
        }
        /// <summary>
        /// 客流
        /// </summary>
        public class TripByDoor
        {
            /// <summary>
            /// 点位名称
            /// </summary>
            public string position_point_dim { get; set; }
            /// <summary>
            /// 视频客流的访客人数的总和
            /// </summary>
            public long vistor_num_sum_1006 { get; set; }
        }
        /// <summary>
        /// 客流
        /// </summary>
        public class TripByMall
        {
            /// <summary>
            /// 点位名称
            /// </summary>
            public string position_point_dim { get; set; }
            /// <summary>
            /// 客流
            /// </summary>
            public long vistor_num_sum_1006 { get; set; }
            /// <summary>
            /// 对比客流
            /// </summary>
            public long vistor_num_sum_1006_value { get; set; }
        }
        /// <summary>
        /// 区域客流
        /// </summary>
        public class TripByArea
        {
            /// <summary>
            /// 点位名称
            /// </summary>
            public string position_point_dim { get; set; }
            /// <summary>
            /// 视频客流的访客人数的总和
            /// </summary>
            public long vistor_num_sum_1006 { get; set; }
        }
        /// <summary>
        /// 客流滞留量
        /// </summary>
        public class TripStay
        {
            /// <summary>
            /// 视频客流的客流量的最大值
            /// </summary>
            public long traffic_flow_max_1006 { get; set; }
        }
        public class CarStream
        {
            /// <summary>
            /// 车辆进出场的总次数
            /// </summary>
            public long totalcount_18003 { get; set; }
            /// <summary>
            /// 去年同期车辆进出场的总次数
            /// </summary>
            public long totalcount_18003_value { get; set; }
        }
        /// <summary>
        /// 滞留时长
        /// </summary>
        public class StayTime
        {
            /// <summary>
            /// 视频客流的停留时长的总和
            /// </summary>
            public long duration_sum_1006 { get; set; }
        }
        /// <summary>
        /// 游逛店铺
        /// </summary>
        public class ArriveShop
        {
            /// <summary>
            /// 视频客流的日均游逛店铺数的总和
            /// </summary>
            public long arrive_shop_count_sum_1006 { get; set; }
        }
        /// <summary>
        /// 客流性别
        /// </summary>
        public class TripGender
        {
            /// <summary>
            /// 访客性别
            /// </summary>
            public string vistor_gender_dim { get; set; }
            /// <summary>
            /// 视频客流的滞留人数的总和
            /// </summary>
            public long stay_num_sum_1006 { get; set; }
        }
        /// <summary>
        /// BI店铺属性
        /// </summary>
        public class BIShopInfo
        {
            /// <summary>
            /// 店铺ID
            /// </summary>
            public string _shop_id_dim { get; set; }
            /// <summary>
            /// 店铺自定义编号
            /// </summary>
            public string _shop_code_dim { get; set; }
            /// <summary>
            /// 店铺名称
            /// </summary>
            public string _shop_name_dim { get; set; }
            /// <summary>
            /// 所属楼栋(toB)
            /// </summary>
            public string _building_number_to_b_dim { get; set; }
            /// <summary>
            /// 备注
            /// </summary>
            public string _remark_dim { get; set; }
            /// <summary>
            /// 一级业态
            /// </summary>
            public string _commercial_type_dim { get; set; }
            /// <summary>
            /// 合同状态
            /// </summary>
            public string _contract_status_dim { get; set; }
            /// <summary>
            /// 铺位性质
            /// </summary>
            public string _property_dim { get; set; }
            /// <summary>
            /// 店铺面积
            /// </summary>
            public decimal _shop_area_dim { get; set; }
            /// <summary>
            /// 楼层名称
            /// </summary>
            public string _floor_name_dim { get; set; }
        }
        #endregion

        #region C端报表 DYCConsume

        /// <summary>
        /// 获取今日数据
        /// 2022-11-14 增加AD区域客流及销售板块，竞品客流从前1-2天调整为2-3天
        /// </summary>
        /// <returns></returns>
        public async Task<object> GetDYCTodayConsumeData(long mallId, DateTime? date = null)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }

            var request = new BIHelperService.BaseBIVSRequest()
            {
                MallID = mallId,
                StartDate = date.Value.ToString("yyyy-MM-dd"),
                EndDate = date.Value.ToString("yyyy-MM-dd"),
                VsStartDate = date.Value.AddYears(-1).ToString("yyyy-MM-dd"),
                VsEndDate = date.Value.AddYears(-1).ToString("yyyy-MM-dd"),
            };
            var tasks = new List<Task>();
            var tripTotalResponse = BIHelperService.Value.GetBIData<TripByMall>("TC_TripTotal", request, options =>
            {
                options.HasBIWebData = true;
            });
            tasks.Add(tripTotalResponse);
            var carStreamTotalResponse = BIHelperService.Value.GetBIData<CarStream>("TC_CarStreamTotal", request);
            tasks.Add(carStreamTotalResponse);
            var tripStayResponse = BIHelperService.Value.GetBIVSData<TripStay>("TC_TripStay", request);
            tasks.Add(tripStayResponse);
            var tripByHourResponse = BIHelperService.Value.GetBIDatas<TripByTime>("TC_TripByHour", request);
            tasks.Add(tripByHourResponse);
            var tripByFloorResponse = BIHelperService.Value.GetBIDatas<TripByFloor>("TC_TripByFloor", request);
            tasks.Add(tripByFloorResponse);
            var tripByDoorResponse = BIHelperService.Value.GetBIDatas<TripByDoor>("TC_TripByDoor", request);
            tasks.Add(tripByDoorResponse);
            var tripByMallResponse = BIHelperService.Value.GetBIDatas<TripByMall>("TC_TripByMall", request, options =>
            {
                //竞品客流是查前天+环比1天,
                options.StartDateTime = options.StartDateTime.AddDays(-2);
                options.EndDateTime = options.EndDateTime.AddDays(-2);
                options.HasBIWebData = true;
            });
            tasks.Add(tripByMallResponse);
            var biShopInfoResponse = BIHelperService.Value.GetBIDatas<BIShopInfo>("ShopInfo", request);
            tasks.Add(biShopInfoResponse);
            var stayTimeAvgResponse = BIHelperService.Value.GetBIVSData<StayTime>("TC_StayTimeAvg", request);
            tasks.Add(stayTimeAvgResponse);
            var arriveShopResponse = BIHelperService.Value.GetBIVSData<ArriveShop>("TC_ArriveShop", request);
            tasks.Add(arriveShopResponse);
            var tripGenderResponse = BIHelperService.Value.GetBIDatas<TripGender>("TC_TripGender", request);
            tasks.Add(tripGenderResponse);
            //获取AD区域客流
            var tripADArea = BIHelperService.Value.GetBIDatas<TripByArea>("TC_TripADArea", request);
            tasks.Add(tripADArea);

            //获取同比
            //总销售
            var consumePriceResponse = BIHelperService.Value.GetBIData<SalesByTenant>("YC_ConsumePrice", request, options =>
            {
                options.StartDate = request.VsStartDate;
                options.EndDate = request.VsEndDate;
            });
            tasks.Add(consumePriceResponse);
            //新会员
            var newMemberResponse = BIHelperService.Value.GetBIDataSingelElement<long>("YC_NewMember", request, options =>
            {
                options.StartDate = request.VsStartDate;
                options.EndDate = request.VsEndDate;
            });
            tasks.Add(newMemberResponse);

            await Task.WhenAll(tasks);
            var salesTotal = await DYCBigScreenService.Value.GetShopSaleTotalRAW(mallId, date.Value);
            var salesTotalByHour = await DYCBigScreenService.Value.GetShopSaleTotalHourRAW(mallId, date.Value);
            var floorSales = await DYCBigScreenService.Value.GetFloorSale(mallId, date.Value);
            var shopSales = await DYCBigScreenService.Value.GetShopSaleList(mallId, date.Value);
            var newMember = await DYCBigScreenService.Value.GetNewMemberRAW(mallId, date.Value);
            var salesADArea = new Dictionary<string, decimal>() { { "A区", 0m }, { "D区", 0m } };
            var salesByShop = new List<SalesByShop>();
            foreach (var item in shopSales)
            {
                var shop = new SalesByShop()
                {
                    ShopCode = item.ItemCode,
                    Brand = item.ItemName,
                    Amount = (decimal)Math.Round(item.Data, 2, MidpointRounding.AwayFromZero),
                    Count = (decimal)Math.Ceiling(item.Data2),
                };
                salesByShop.Add(shop);
                var tagShop = biShopInfoResponse.Result.Items.FirstOrDefault(o => o._shop_code_dim == item.ItemCode);
                if (tagShop == null)
                {
                    item.TypeName = "";
                }
                else
                {
                    item.TypeName = tagShop._commercial_type_dim;
                    shop.ComType = tagShop._commercial_type_dim;
                    shop.Area = tagShop._building_number_to_b_dim;
                    if (salesADArea.ContainsKey(shop.Area))
                    {
                        salesADArea[shop.Area] += shop.Amount;
                    }
                }
            }
            //shopSales = shopSales.OrderByDescending(o => o.Data).ToList();
            //for (int i = 0; i < shopSales.Count; i++)
            //{
            //    shopSales[i].ID = i + 1;
            //}
            salesByShop.Sort((a, b) =>
            {
                return a.Amount.CompareTo(b.Amount);
            });
            for (int i = 0; i < salesByShop.Count; i++)
            {
                salesByShop[i].Rank = i + 1;
            }
            return new
            {
                SalesTotal = salesTotal,
                SalesTotalDiffP = new
                {
                    amount = GetDiffP(Convert.ToDecimal(salesTotal.Data), consumePriceResponse.Result.payment_amount_sum_1001),
                    count = GetDiffP(Convert.ToDecimal(salesTotal.Data2), consumePriceResponse.Result.sales_number_sum_1001)
                },
                TripTotal = tripTotalResponse.Result.vistor_num_sum_1006,
                TripTotalDiffP = GetDiffP(tripTotalResponse.Result.vistor_num_sum_1006, tripTotalResponse.Result.vistor_num_sum_1006_value),
                CarStreamTotal = carStreamTotalResponse.Result.totalcount_18003,
                CarStreamTotalDiffP = GetDiffP(carStreamTotalResponse.Result.totalcount_18003, carStreamTotalResponse.Result.totalcount_18003_value),
                TripStay = tripStayResponse.Result.Now.traffic_flow_max_1006,
                TripStayDiffP = GetDiffP(tripStayResponse.Result.Now.traffic_flow_max_1006, tripStayResponse.Result.VS?.traffic_flow_max_1006 ?? 0),
                NewMember = newMember,
                NewMemberDiffP = GetDiffP(Convert.ToDecimal(newMember.Data), newMemberResponse.Result),

                TripByHour = tripByHourResponse.Result.Items,
                TripByFloor = tripByFloorResponse.Result.Items,
                TripByDoor = tripByDoorResponse.Result.Items,
                TripByMall = tripByMallResponse.Result.Items,
                TripADArea = tripADArea.Result.Items?.GroupBy(o => o.position_point_dim).ToDictionary(o => o.Key, o => o.FirstOrDefault()),
                SalesTotalByHour = salesTotalByHour,
                StayTimeAvg = stayTimeAvgResponse.Result.Now.duration_sum_1006,
                StayTimeAvgDiffP = GetDiffP(stayTimeAvgResponse.Result.Now.duration_sum_1006, stayTimeAvgResponse.Result.VS.duration_sum_1006),
                ArriveShop = arriveShopResponse.Result.Now.arrive_shop_count_sum_1006,
                ArriveShopDiffP = GetDiffP(arriveShopResponse.Result.Now.arrive_shop_count_sum_1006, arriveShopResponse.Result.VS.arrive_shop_count_sum_1006),
                tripGender = tripGenderResponse.Result.Items,

                FloorSales = floorSales,
                ShopSales = salesByShop,
                SalesADArea = salesADArea,
                LastUpdateTime = shopSales?.OrderByDescending(o => o.UpdateTime).FirstOrDefault()?.UpdateTime.ToString("HH:mm") ?? "--"
            };
        }

        /// <summary>
        /// 获取历史报表数据
        /// 2022-11-14 增加AD区域客流及销售板块
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<object> GetDYCHistoryConsumeData(DYCHistoryConsumeRequest request)
        {
            int days = 1;
            DateTime StartDate = DateTime.Parse(request.StartDate);
            DateTime EndDate = DateTime.Parse(request.EndDate);
            DateTime yesterday = DateTime.Now.Date.AddDays(-1);
            try
            {
                days = Convert.ToInt32((DateTime.Parse(request.EndDate) - DateTime.Parse(request.StartDate)).TotalDays) + 1;
            }
            catch
            {
                //nothing
            }
            var tasks = new List<Task>();
            var salesByTenantResponse = BIHelperService.Value.GetBIVSDatas<SalesByTenant>("YC_SalesByTenant", request);
            tasks.Add(salesByTenantResponse);
            var salesTotalResponse = BIHelperService.Value.GetBIVSDataSingelElement<decimal>("YC_SalesTotal", request);
            tasks.Add(salesTotalResponse);
            var tripTotalResponse = BIHelperService.Value.GetBIVSDataSingelElement<long>("YC_TripTotal", request);
            tasks.Add(tripTotalResponse);
            var salesRatioResponse = BIHelperService.Value.GetBIData<SalesRatio>("YC_SalesRatio", request);
            tasks.Add(salesRatioResponse);
            var tripRatioResponse = BIHelperService.Value.GetBIData<TripRatio>("YC_TripRatio", request);
            tasks.Add(tripRatioResponse);
            var carStreamTotalResponse = BIHelperService.Value.GetBIVSDataSingelElement<long>("YC_CarStreamTotal", request);
            tasks.Add(carStreamTotalResponse);
            var arpuResponse = BIHelperService.Value.GetBIData<ARPU>("YC_ARPU", request);
            tasks.Add(arpuResponse);

            var consumePriceResponse = BIHelperService.Value.GetBIData<SalesByTenant>("YC_ConsumePrice", request);
            tasks.Add(consumePriceResponse);
            var consumeAvgResponse = BIHelperService.Value.GetBIData<ARPU>("YC_ConsumeAvg", request);
            tasks.Add(consumeAvgResponse);

            var memberTotalResponse = BIHelperService.Value.GetBIDataSingelElement<long>("YC_MemberTotal", request);
            tasks.Add(memberTotalResponse);
            var activeTotalResponse = BIHelperService.Value.GetBIDataSingelElement<long>("YC_ActiveTotal", request);
            tasks.Add(activeTotalResponse);
            var newMemberResponse = BIHelperService.Value.GetBIDataSingelElement<long>("YC_NewMember", request);
            tasks.Add(newMemberResponse);
            var crmSalesTotalResponse = BIHelperService.Value.GetBIDataSingelElement<decimal>("YC_CRMRatio_CRMSales", request);
            tasks.Add(crmSalesTotalResponse);
            //var mallSalesTotalResponse = BIHelperService.Value.GetBIDataSingelElement<decimal>("YC_CRMRatio_MallSales", request);
            //tasks.Add(mallSalesTotalResponse);
            var salesByComTypeResponse = BIHelperService.Value.GetBIVSDatas<SalesByTenant>("YC_SalesByComType", request);
            tasks.Add(salesByComTypeResponse);
            var biShopInfoResponse = BIHelperService.Value.GetBIDatas<BIShopInfo>("ShopInfo", request);
            tasks.Add(biShopInfoResponse);
            //获取AD区域客流
            var tripADArea = BIHelperService.Value.GetBIDatas<TripByArea>("TC_TripADArea", request);
            tasks.Add(tripADArea);
            await Task.WhenAll(tasks);


            //为店铺销售补全店铺信息
            foreach (var item in biShopInfoResponse.Result.Items)
            {
                var tagShopSale = salesByTenantResponse.Result.Now.FirstOrDefault(o => o._shop_code_dim == item._shop_code_dim);
                if (tagShopSale == null)
                {
                    tagShopSale = new SalesByTenant();
                    salesByTenantResponse.Result.Now.Add(tagShopSale);
                    tagShopSale._shop_code_dim = item._shop_code_dim;
                    tagShopSale._shop_area_dim = item._shop_area_dim;
                    tagShopSale._commercial_type_dim = item._commercial_type_dim;
                    tagShopSale._brand_number_to_b_dim = item._shop_name_dim;
                    tagShopSale._commercial_type_dim = item._commercial_type_dim;
                    tagShopSale._floor_name_dim = item._floor_name_dim;
                    tagShopSale._shop_area_dim = item._shop_area_dim;
                    tagShopSale._shop_id_dim = item._shop_id_dim;
                    tagShopSale._building_number_to_b_dim = item._building_number_to_b_dim;
                }
                tagShopSale._building_number_to_b_dim = item._building_number_to_b_dim;

                var tagVSShopSale = salesByTenantResponse.Result.VS.FirstOrDefault(o => o._shop_code_dim == item._shop_code_dim);
                if (tagVSShopSale == null)
                {
                    tagVSShopSale = new SalesByTenant();
                    salesByTenantResponse.Result.VS.Add(tagVSShopSale);
                    tagVSShopSale._shop_code_dim = item._shop_code_dim;
                    tagVSShopSale._shop_area_dim = item._shop_area_dim;
                    tagVSShopSale._commercial_type_dim = item._commercial_type_dim;
                    tagVSShopSale._brand_number_to_b_dim = item._shop_name_dim;
                    tagVSShopSale._commercial_type_dim = item._commercial_type_dim;
                    tagVSShopSale._floor_name_dim = item._floor_name_dim;
                    tagVSShopSale._shop_area_dim = item._shop_area_dim;
                    tagVSShopSale._shop_id_dim = item._shop_id_dim;
                    tagVSShopSale._building_number_to_b_dim = item._building_number_to_b_dim;
                }
                tagVSShopSale._building_number_to_b_dim = item._building_number_to_b_dim;
            }

            //昨日数据补充
            if (StartDate <= yesterday && EndDate >= yesterday)
            {
                var shopNotTodaySales = await DYCBigScreenService.Value.GetNotTodayShopSaleList(request.MallID, yesterday);

                foreach (var item in shopNotTodaySales)
                {
                    decimal amount = Convert.ToDecimal(item.Data);
                    decimal count = Convert.ToDecimal(item.Data2);
                    var tagShopSale = salesByTenantResponse.Result.Now.FirstOrDefault(o => o._shop_code_dim == item.ItemCode);
                    if (tagShopSale != null)
                    {
                        //业态销售
                        var tagComTypeSale = salesByComTypeResponse.Result.Now.FirstOrDefault(o => o._commercial_type_dim == tagShopSale._commercial_type_dim);
                        if (tagComTypeSale == null)
                        {
                            tagComTypeSale = new SalesByTenant()
                            {
                                _commercial_type_dim = tagShopSale._commercial_type_dim,
                            };
                            salesByComTypeResponse.Result.Now.Add(tagComTypeSale);
                        }
                        tagComTypeSale.payment_amount_sum_1001 += amount;
                        tagComTypeSale.sales_number_sum_1001 += count;
                        tagShopSale.payment_amount_sum_1001 += amount;
                        tagShopSale.sales_number_sum_1001 += count;

                        //总销售
                        salesTotalResponse.Result.Now += amount;
                        //总笔数
                        consumePriceResponse.Result.sales_number_sum_1001 += count;
                    }
                }
            }
            var salesByTenant = salesByTenantResponse.Result.Now;
            var salesADArea = new Dictionary<string, decimal>() { { "A区", 0m }, { "D区", 0m } };
            //var zeroShop = salesByTenantResponse.Result.Now?.Where(o => o.payment_amount_sum_1001 == 0) ?? new List<SalesByTenant>();
            foreach (var item in salesByComTypeResponse.Result.Now)
            {
                item.payment_amount_sum_1001 = Math.Ceiling(item.payment_amount_sum_1001 / 100) / 100;
            }
            foreach (var item in salesByComTypeResponse.Result.VS)
            {
                item.payment_amount_sum_1001 = Math.Ceiling(item.payment_amount_sum_1001 / 100) / 100;
            }
            foreach (var item in salesByTenant)
            {
                item.payment_amount_sum_1001_VS = salesByTenantResponse.Result.VS.FirstOrDefault(o => o._shop_code_dim == item._shop_code_dim)?.payment_amount_sum_1001 ?? 0;
                //item.payment_amount_sum_1001_origin = item.payment_amount_sum_1001;
                item.aar_1001 = Math.Round(GetDivision(item.payment_amount_sum_1001, item._shop_area_dim, 2) ?? 0 / days, 2);
                //item.payment_amount_sum_1001_VS = Math.Round(item.payment_amount_sum_1001_VS / 10000, 2);
                //item.payment_amount_sum_1001 = Math.Round(item.payment_amount_sum_1001 / 10000, 2);

                //AD区域销售额
                if (!string.IsNullOrWhiteSpace(item._building_number_to_b_dim) && salesADArea.ContainsKey(item._building_number_to_b_dim))
                {
                    salesADArea[item._building_number_to_b_dim] += item.payment_amount_sum_1001;
                }
            }
            salesByTenant = salesByTenant.OrderByDescending(o => o._shop_code_dim).ToList();
            var salesByTenantDic = new Dictionary<string, SalesByTenant>();

            foreach (var item in salesByTenant)
            {
                if (!string.IsNullOrWhiteSpace(item._shop_id_dim))
                {
                    if (!salesByTenantDic.ContainsKey(item._shop_id_dim))
                    {
                        salesByTenantDic.Add(item._shop_id_dim, item);
                    }
                    else
                    {
                        //笔数
                        salesByTenantDic[item._shop_id_dim].sales_number_sum_1001 += item.sales_number_sum_1001;
                        //金额
                        salesByTenantDic[item._shop_id_dim].payment_amount_sum_1001 += item.payment_amount_sum_1001;
                        //客流
                        salesByTenantDic[item._shop_id_dim].vistor_num_sum_103003 += item.vistor_num_sum_103003;
                        //平效
                        salesByTenantDic[item._shop_id_dim].aar_1001 = Math.Round(GetDivision(salesByTenantDic[item._shop_id_dim].payment_amount_sum_1001, salesByTenantDic[item._shop_id_dim]._shop_area_dim, 2) ?? 0 / days, 2);
                    }
                }
            }
            salesByTenant = salesByTenantDic.Values.Where(o => o.payment_amount_sum_1001 != 0 || o._contract_status_dim == "营业").ToList();
            foreach (var item in salesByTenant)
            {
                item.payment_amount_sum_1001_diffP = GetDiffP(item.payment_amount_sum_1001, item.payment_amount_sum_1001_VS);
                item.payment_amount_sum_1001 = Math.Round(item.payment_amount_sum_1001 / 10000, 2);
                item.payment_amount_sum_1001_VS = Math.Round(item.payment_amount_sum_1001_VS / 10000, 2);
            }
            return new
            {
                Days = days,
                SalesTotal = salesTotalResponse.Result,
                SalesTotalDiffP = GetDiffP(salesTotalResponse.Result.Now, salesTotalResponse.Result.VS),
                TripTotal = tripTotalResponse.Result,
                TripTotalDiffP = GetDiffP(tripTotalResponse.Result.Now, tripTotalResponse.Result.VS),
                SalesRatio = GetRatio(salesTotalResponse.Result.Now, salesRatioResponse.Result.targetmeasure_1051_sum_1001),
                TripRatio = GetRatio(tripRatioResponse.Result.vistor_num_sum_1006, tripRatioResponse.Result.targetmeasure_1052_sum_1006),
                CarStreamTotal = carStreamTotalResponse.Result.Now,
                CarStreamTotalDiffP = GetDiffP(carStreamTotalResponse.Result.Now, carStreamTotalResponse.Result.VS),
                ARPU = GetDivision(salesTotalResponse.Result.Now, arpuResponse.Result.vistor_num_sum_1006),
                ConsumePrice = GetDivision(salesTotalResponse.Result.Now, consumePriceResponse.Result.sales_number_sum_1001),
                ConsumeAvg = GetDivision(salesTotalResponse.Result.Now, consumeAvgResponse.Result.vistor_num_sum_1006),
                MemberTotal = memberTotalResponse.Result,
                ActiveTotal = activeTotalResponse.Result,
                NewMember = newMemberResponse.Result,
                CRMSalesRatio = GetRatio(crmSalesTotalResponse.Result, salesTotalResponse.Result.Now),
                SalesByComType = salesByComTypeResponse.Result,
                SalesByTenant = salesByTenant,
                TripADArea = tripADArea.Result.Items?.GroupBy(o => o.position_point_dim).ToDictionary(o => o.Key, o => o.FirstOrDefault()),
                SalesADArea = salesADArea,
                //ZeroShopName = String.Join(", ", zeroShop.Select(o => o._brand_number_to_b_dim)),
            };
        }


        #endregion

        /// <summary>
        /// 除法
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="decimals"></param>
        /// <returns></returns>
        private decimal? GetDivision(decimal a, decimal b, int decimals = 0)
        {
            if (b == 0)
            {
                return null;
            }
            return Math.Round((a / b), decimals);
        }
        /// <summary>
        /// 获取占比
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="decimals"></param>
        /// <returns></returns>
        private string GetRatio(decimal a, decimal b, int decimals = 0)
        {
            if (b == 0)
            {
                return "100%";
            }
            return Math.Round((a / b) * 100, decimals) + "%";
        }

        /// <summary>
        /// 获取差异%
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="decimals"></param>
        /// <returns></returns>
        private decimal? GetDiffP(decimal a, decimal b, int decimals = 0)
        {
            if (b == 0)
            {
                return null;
            }
            return Math.Round(((a - b) / b) * 100, decimals);
        }

    }
}
