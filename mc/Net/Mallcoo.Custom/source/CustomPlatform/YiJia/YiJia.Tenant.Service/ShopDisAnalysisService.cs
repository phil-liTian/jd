using Mc.Custom.BIAPIClient.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiJia.Tenant.ContractModel;
using YiJia.Tenant.ContractModel.BI;
using YiJia.Tenant.ContractModel.YJ;
using YiJia.Tenant.Entity;
using YiJia.Tenant.Repository;
using YiJia.Tenant.Repository.Custom;

namespace YiJia.Tenant.Service
{
    public class ShopDisAnalysisService
    {
        private static BIRequestConfigRepo biRequestConfigRepo = RepositoryContainer.Resolve<BIRequestConfigRepo>();
        private static LeaseShopRepo leaseShopRepo = RepositoryContainer.Resolve<LeaseShopRepo>();


        /// <summary>
        /// 店铺销售分析
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<ShopSalesAnalysisModel>>> SalesAnalysis(ShopSalesRequest request)
        {
            var actions = new List<string> {
                //"ShopSalesData",
                "ShopThirdSalesAvg",
                //"ShopSalesAvg",
                "FiscalAmount",
                "LastFiscalAmount",
                "ShopCurrentSalesAvg",
                "LastFiscalShopSalesAvg",
                "FiscalShopThirdSalesAvg",
                "LastFiscalShopThirdSalesAvg",
                //"LastFiscalThirdSalesAvg"
            };
            bool isContrast = false;
            //有楼层信息才出对比同比环比
            if (string.IsNullOrEmpty(request.FloorName))
            {
                actions.Add("ShopSalesData");
            }
            else
            {
                switch (request.ContrastType)
                {
                    case Enum.ContrastType.contrast:
                        actions.Add("ShopSalesData");
                        actions.Add("ShopSalesData_Contrast");
                        isContrast = true;
                        break;
                    case Enum.ContrastType.last:
                        actions.Add("ShopSalesData_Last");
                        break;
                    case Enum.ContrastType.circle:
                        actions.Add("ShopSalesData_Circle");
                        break;
                    default:
                        actions.Add("ShopSalesData");
                        break;
                }
            }
            var tasks = new List<Task>();
            var analysisConfigs = await biRequestConfigRepo.GetListAsync(e => actions.Contains(e.APIKey));
            var biConditionGroupCommon = new BIConditionGroupModel { Conditions = new List<BIConditionModel> { } };
            var biConditionGroupWithShopAndFloor = new BIConditionGroupModel { Conditions = new List<BIConditionModel> { } };
            #region 组装过滤参数
            biConditionGroupCommon.Conditions.Add(new BIConditionModel()
            {
                Code = "_status",
                Operator = "equals",
                Type = "string",
                Values = new List<string> { "正常" },
            });
            if (request.MallID > 0)
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "mallid",
                    Operator = "equals",
                    Values = new List<string> { request.MallID.ToString() }
                });
            }
            if (!string.IsNullOrEmpty(request.FirstCategory))
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_commercial_type_to_b",
                    Operator = "equals",
                    Values = new List<string> { request.FirstCategory }
                });
            }
            if (!string.IsNullOrEmpty(request.SecondCategory))
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_sub_commercial_type_to_b",
                    Operator = "equals",
                    Values = new List<string> { request.SecondCategory }
                });
            }
            if (request.ThirdCategorys != null && request.ThirdCategorys.Count > 0)
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_third_commercial_type_to_b",
                    Operator = "in",
                    Values = request.ThirdCategorys
                });
            }
            biConditionGroupWithShopAndFloor.Conditions = biConditionGroupCommon.Conditions.Select(o => o).ToList();
            if (!string.IsNullOrEmpty(request.FloorName))
            {
                biConditionGroupWithShopAndFloor.Conditions.Add(new BIConditionModel
                {
                    Code = "_floor_name",
                    Operator = "equals",
                    Values = new List<string> { request.FloorName },
                });
            }
            if (request.Shops != null && request.Shops.Count > 0)
            {
                biConditionGroupWithShopAndFloor.Conditions.Add(new BIConditionModel
                {
                    Code = "_shop_name",
                    Operator = "in",
                    Values = request.Shops.Select(e => e.Name),
                });
            }
            #endregion
            Task<List<ShopSalesDataModel>> shopSalesDataList = null;
            Task<List<ShopSalesDataModel>> shopSalesDataContrastList = null;
            Task<List<ShopThirdSalesAvgModel>> shopThirdSalesAvgList = null;
            Task<List<ShopSalesAvgModel>> shopSalesAvgList = null;
            Task<List<LastFiscalAmountModel>> lastFiscalAmountList = null;
            Task<List<ShopCurrentSalesAvgModel>> shopCurrentSalesAvgList = null;
            Task<List<LastFiscalShopSalesAvgModel>> lastFiscalShopSalesAvgList = null;
            Task<List<FiscalShopThirdSalesAvgModel>> fiscalShopThirdSalesAvgList = null;
            Task<List<FiscalAmountModel>> fiscalAmountList = null;
            Task<List<LastFiscalShopThirdSalesAvgModel>> lastFiscalShopThirdSalesAvgList = null;
            //Task<List<LastFiscalAmountModel>> lastFiscalThirdSalesAvgList = null;

            // 财年计算
            var fiscalStartTime = new DateTime(DateTime.Now.Year, 9, 1);
            var lastfiscalStartTime = new DateTime(DateTime.Now.Year - 1, 9, 1);
            var lastfiscalEndTime = new DateTime(DateTime.Now.Year, 8, 31);
            if (DateTime.Now.Month < 9)
            {
                fiscalStartTime = fiscalStartTime.AddYears(-1);
                lastfiscalStartTime = lastfiscalStartTime.AddYears(-1);
                lastfiscalEndTime = lastfiscalEndTime.AddYears(-1);
            }
            var fiscalEndTime = DateTime.Now.AddDays(-1);
            //  财年至今月份
            var fiscalMonth = (fiscalEndTime.Year - fiscalStartTime.Year) * 12 + (fiscalEndTime.Month - fiscalStartTime.Month) + 1;
            fiscalMonth = fiscalMonth > 0 ? fiscalMonth : 1;

            foreach (var action in actions)
            {
                var analysisConfig = analysisConfigs.FirstOrDefault(e => e.APIKey == action);
                if (analysisConfig == null)
                {
                    return new ResponseModel<List<ShopSalesAnalysisModel>>
                    {
                        Code = 0,
                        Message = "配置有误"
                    };
                }
                var re_request = new BIRequest()
                {
                    ProjectId = analysisConfig.ProjectId,
                    APIId = analysisConfig.APIID,
                    Action = analysisConfig.Action,
                    APIType = analysisConfig.APIType,
                    HasBIWebData = false,
                    ContrastType = request.ContrastType.ToString(),
                    ConditionGroup = biConditionGroupCommon
                };
                if (request.StartTime.HasValue)
                    re_request.StartDate = request.StartTime.Value.ToString("yyyy-MM-dd");
                if (request.EndTime.HasValue)
                    re_request.EndDate = request.EndTime.Value.ToString("yyyy-MM-dd");


                switch (action)
                {
                    case "ShopSalesData":
                        //re_request.HasBIWebData = true;
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        shopSalesDataList = BaseServive.BIInvoke<ShopSalesDataModel, BIRequest>(re_request);
                        tasks.Add(shopSalesDataList);
                        break;
                    case "ShopSalesData_Last":
                        re_request.HasBIWebData = true;
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        shopSalesDataList = BaseServive.BIInvoke<ShopSalesDataModel, BIRequest>(re_request);
                        tasks.Add(shopSalesDataList);
                        break;
                    case "ShopSalesData_Circle":
                        re_request.HasBIWebData = true;
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        shopSalesDataList = BaseServive.BIInvoke<ShopSalesDataModel, BIRequest>(re_request);
                        tasks.Add(shopSalesDataList);
                        break;
                    case "ShopSalesData_Contrast":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        re_request.StartDate = request.CompareStartTime.Value.ToString("yyyy-MM-dd");
                        re_request.EndDate = request.CompareEndTime.Value.ToString("yyyy-MM-dd");
                        shopSalesDataContrastList = BaseServive.BIInvoke<ShopSalesDataModel, BIRequest>(re_request);
                        tasks.Add(shopSalesDataContrastList);
                        break;
                    case "ShopThirdSalesAvg":
                        shopThirdSalesAvgList = BaseServive.BIInvoke<ShopThirdSalesAvgModel, BIRequest>(re_request);
                        tasks.Add(shopThirdSalesAvgList);
                        break;
                    //case "ShopSalesAvg":
                    //    re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                    //    shopSalesAvgList = BaseServive.BIInvoke<ShopSalesAvgModel, BIRequest>(re_request);
                    //    tasks.Add(shopSalesAvgList);
                    //    break;
                    case "FiscalAmount":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        // 财年计算
                        re_request.StartDate = fiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = fiscalEndTime.ToString("yyyy-MM-dd");
                        fiscalAmountList = BaseServive.BIInvoke<FiscalAmountModel, BIRequest>(re_request);
                        tasks.Add(fiscalAmountList);
                        break;
                    case "LastFiscalAmount":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        re_request.StartDate = lastfiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = lastfiscalEndTime.ToString("yyyy-MM-dd");
                        lastFiscalAmountList = BaseServive.BIInvoke<LastFiscalAmountModel, BIRequest>(re_request);
                        tasks.Add(lastFiscalAmountList);
                        break;
                    case "ShopCurrentSalesAvg":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        // 财年计算
                        re_request.StartDate = fiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = fiscalEndTime.ToString("yyyy-MM-dd");
                        shopCurrentSalesAvgList = BaseServive.BIInvoke<ShopCurrentSalesAvgModel, BIRequest>(re_request);
                        tasks.Add(shopCurrentSalesAvgList);
                        break;
                    case "LastFiscalShopSalesAvg":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        re_request.StartDate = lastfiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = lastfiscalEndTime.ToString("yyyy-MM-dd");
                        lastFiscalShopSalesAvgList = BaseServive.BIInvoke<LastFiscalShopSalesAvgModel, BIRequest>(re_request);
                        tasks.Add(lastFiscalShopSalesAvgList);
                        break;
                    case "FiscalShopThirdSalesAvg":
                        re_request.StartDate = fiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = fiscalEndTime.ToString("yyyy-MM-dd");
                        fiscalShopThirdSalesAvgList = BaseServive.BIInvoke<FiscalShopThirdSalesAvgModel, BIRequest>(re_request);
                        tasks.Add(fiscalShopThirdSalesAvgList);
                        break;
                    case "LastFiscalShopThirdSalesAvg":
                        re_request.StartDate = lastfiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = lastfiscalEndTime.ToString("yyyy-MM-dd");
                        lastFiscalShopThirdSalesAvgList = BaseServive.BIInvoke<LastFiscalShopThirdSalesAvgModel, BIRequest>(re_request);
                        tasks.Add(lastFiscalShopThirdSalesAvgList);
                        break;
                }
            }
            await Task.WhenAll(tasks.ToArray());
            var retList = new List<ShopSalesAnalysisModel>();
            var month = (request.EndTime.Value.Year - request.StartTime.Value.Year) * 12 + (request.EndTime.Value.Month - request.StartTime.Value.Month);
            month = month > 0 ? month : 1;


            if (shopSalesDataList.Result.Count > 0)
            {
                Dictionary<string, float> shopSalesDataContrastDic = null;
                if (isContrast == true)
                {
                    shopSalesDataContrastDic = shopSalesDataContrastList.Result.Where(o => o._open_time_dim != "-").ToDictionary(o => $"{o._shop_id_dim}_{o._shop_name_dim}", o => o.payment_amount_sum_1001);
                }
                foreach (var item in shopSalesDataList.Result)
                {
                    var analysisModel = new ShopSalesAnalysisModel
                    {
                        ShopID = item._shop_id_dim,
                        DoorNo = item._door_no_dim,
                        FloorName = item._floor_name_dim,
                        HouseNo = item._house_number_dim,
                        MallName = item.mallname_dim,
                        ShopName = item._shop_name_dim,
                        FirstCategory = item._commercial_type_to_b_dim,
                        SecondCategory = item._sub_commercial_type_to_b_dim,
                        ThirdCategory = item._third_commercial_type_to_b_dim,
                        Efficiency = item.custommeasure209_1001,
                        MonthlyAvg = item.payment_amount_sum_1001 / month,
                        AmountLoop = item.payment_amount_sum_1001_loop ?? 0f,
                        StructureArea = item._shop_structure_area_dim,
                        OpenTime = item._open_time_dim,
                        EndTime = item._end_time_dim,
                    };
                    if (isContrast == true)
                    {
                        string _key = $"{item._shop_id_dim}_{item._shop_name_dim}";
                        if (shopSalesDataContrastDic.ContainsKey(_key) && shopSalesDataContrastDic[_key] != 0)
                        {
                            analysisModel.AmountLoop = item.payment_amount_sum_1001 / shopSalesDataContrastDic[_key];
                        }
                    }
                    // 时间段内所属三级业态月均坪效
                    if (shopThirdSalesAvgList.Result.Count > 0)
                    {
                        var shopThirdSalesAvg = shopThirdSalesAvgList.Result.FirstOrDefault(e =>
                        e._commercial_type_to_b_dim == item._commercial_type_to_b_dim &&
                        e._sub_commercial_type_to_b_dim == item._sub_commercial_type_to_b_dim &&
                        e._third_commercial_type_to_b_dim == item._third_commercial_type_to_b_dim);
                        analysisModel.ThirdComEfficiency = shopThirdSalesAvg?.custommeasure209_1001 ?? 0;
                    }
                    // 财年至今月均销售额
                    if (fiscalAmountList.Result.Count > 0)
                    {
                        var fiscalAmount = fiscalAmountList.Result.FirstOrDefault(e => e._shop_id_dim == item._shop_id_dim);
                        analysisModel.FiscalAmountAvg = (fiscalAmount?.payment_amount_sum_1001 ?? 0) / fiscalMonth;
                    }
                    // 财年至今月均坪效
                    if (shopCurrentSalesAvgList.Result.Count > 0)
                    {
                        var shopCurrentSalesAvg = shopCurrentSalesAvgList.Result.FirstOrDefault(e => e._shop_id_dim == item._shop_id_dim);
                        analysisModel.FiscalMonthlyEfficiency = shopCurrentSalesAvg?.custommeasure209_1001 ?? 0;
                    }
                    // 上一财年月均销售额
                    if (lastFiscalAmountList.Result.Count > 0)
                    {
                        var lastFiscalAmount = lastFiscalAmountList.Result.FirstOrDefault(e => e._shop_id_dim == item._shop_id_dim);
                        analysisModel.LastFiscalAmountAvg = (lastFiscalAmount?.payment_amount_sum_1001 ?? 0) / 12;
                    }
                    // 上一财年月均坪效
                    if (lastFiscalShopSalesAvgList.Result.Count > 0)
                    {
                        var lastFiscalShopSalesAvg = lastFiscalShopSalesAvgList.Result.FirstOrDefault(e => e._shop_id_dim == item._shop_id_dim);
                        analysisModel.LastFiscalMonthlyEfficiency = lastFiscalShopSalesAvg?.custommeasure209_1001 ?? 0;
                    }
                    // 财年至今三级业态月均坪效
                    if (fiscalShopThirdSalesAvgList.Result.Count > 0)
                    {
                        var fiscalShopThirdSalesAvg = fiscalShopThirdSalesAvgList.Result.FirstOrDefault(e => e.mallname_dim == item.mallname_dim
                        && e._third_commercial_type_to_b_dim == item._third_commercial_type_to_b_dim);
                        analysisModel.ThirdComMonthlyEfficiency = fiscalShopThirdSalesAvg?.custommeasure209_1001 ?? 0;
                    }
                    // 上一财年三级业态月均坪效
                    if (lastFiscalShopThirdSalesAvgList.Result.Count > 0)
                    {
                        var lastFiscalShopThirdSalesAvg = lastFiscalShopThirdSalesAvgList.Result.FirstOrDefault(e => e.mallname_dim == item.mallname_dim && e._third_commercial_type_to_b_dim == item._third_commercial_type_to_b_dim);
                        analysisModel.LastFiscalThirdComMonthlyEfficiency = lastFiscalShopThirdSalesAvg?.custommeasure209_1001 ?? 0;
                    }
                    //// 财年至今坪效/所属三级业态平均坪效
                    //if (shopSalesAvgList.Result.Count > 0)
                    //{
                    //    var shopSalesAvg = shopSalesAvgList.Result.FirstOrDefault(e => e._shop_id_dim == item._shop_id_dim
                    //            && e._third_commercial_type_to_b_dim == item._third_commercial_type_to_b_dim);
                    //    analysisModel.FiscalEfficiency = shopSalesAvg?.custommeasure232_1001 ?? 0;
                    //    analysisModel.FiscalEfficiency = shopSalesAvg?.custommeasure209_1001 ?? 0;
                    //}
                    retList.Add(analysisModel);
                }
            }
            return new ResponseModel<List<ShopSalesAnalysisModel>>
            {
                Data = retList.OrderBy(o=>o.MallName).ThenBy(o=>o.ShopName).ToList()
            };
        }

        public static async Task AddOrUpdateShop(LeaseShop leaseShop, Mc.MPUserIdentity.ContractModel.CMSUserSModel cMSUser)
        {
            leaseShop.SyncID = cMSUser.ID;
            leaseShop.Syncor = cMSUser.RealName;
            leaseShop.SyncTime = DateTime.Now;
            if (!await leaseShopRepo.ExistsAsync(e => e.ShopID == leaseShop.ShopID))
            {
                await leaseShopRepo.InsertAsync(leaseShop);
            }
            else
            {
                // 更新
                await leaseShopRepo.FindOneAndUpdateAsync(LeaseShopRepo.Filter.Where(e => e.ShopID == leaseShop.ShopID),
                    LeaseShopRepo.Update.Set(e => e.FloorName, leaseShop.FloorName)
                        .Set(e => e.FloorName, leaseShop.FloorName)
                        .Set(e => e.ShopName, leaseShop.ShopName)
                        //.Set(e => e.EfftiveDate, leaseShop.EfftiveDate)
                        //.Set(e => e.ExpiredDate, leaseShop.ExpiredDate)
                        .Set(e => e.DoorNo, leaseShop.DoorNo)
                        .Set(e => e.HouseNo, leaseShop.HouseNo)
                        .Set(e => e.UpdateTime, DateTime.Now)
                        .Set(e => e.Updator, cMSUser.Updator)
                        .Set(e => e.UpdatorID, cMSUser.ID)
                        .Set(e => e.FirstCategory, leaseShop.FirstCategory)
                        .Set(e => e.SecondCategory, leaseShop.SecondCategory)
                        .Set(e => e.ThirdCategory, leaseShop.ThirdCategory));
            }
        }

        public static async Task<ContractModel.ResponseModel> DeleteShop(UpdateShopRequest request, Mc.MPUserIdentity.ContractModel.CMSUserSModel cMSUser)
        {
            var shop = await leaseShopRepo.GetAsync(e => e.ID == request.ID);
            if (shop == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "无效的商户"
                };
            }
            shop.Status = Enum.ShopStatus.Delete;
            shop.UpdateTime = DateTime.Now;
            shop.Updator = cMSUser.RealName;
            shop.UpdatorID = shop.ID;
            await leaseShopRepo.UpdateOneAsync(e => e.ID == request.ID, shop);
            return new ResponseModel { };
        }

        /// <summary>
        /// 更新商户营业时间
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cMSUser"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> UpdateShop(UpdateShopRequest request, Mc.MPUserIdentity.ContractModel.CMSUserSModel cMSUser)
        {
            var shop = await leaseShopRepo.GetAsync(e => e.ID == request.ID);
            if (shop == null)
            {
                return new ResponseModel
                {
                    Code = 0,
                    Message = "无效的商户"
                };
            }
            shop.EfftiveDate = null;
            if (!string.IsNullOrEmpty(request.EfftiveDate))
            {
                var efftiveDate = DateTime.Now;
                if (DateTime.TryParseExact(request.EfftiveDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out efftiveDate))
                {
                    shop.EfftiveDate = efftiveDate;
                }
            }
            shop.ExpiredDate = null;
            if (!string.IsNullOrEmpty(request.ExpiredDate))
            {
                var expiredDate = DateTime.Now;
                if (DateTime.TryParseExact(request.ExpiredDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out expiredDate))
                {
                    shop.ExpiredDate = expiredDate;
                }
            }
            shop.UpdateTime = DateTime.Now;
            shop.Updator = cMSUser.RealName;
            shop.UpdatorID = shop.ID;
            await leaseShopRepo.UpdateOneAsync(e => e.ID == request.ID, shop);
            return new ResponseModel { };
        }



        /// <summary>
        /// 店铺合同分析
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<ShopContractsAnalysisModel>>> ContractAnalysis(ShopContractRequest request)
        {
            var actions = new List<string> {
                "Contract_FiscalAmount",
                "FiscalAmount",
                "LastFiscalAmount",
                "ShopCurrentSalesAvg",
                "LastFiscalShopSalesAvg",
                "FiscalShopThirdSalesAvg",
                //"ShopSalesAvg",
                "LastFiscalShopThirdSalesAvg"
            };

            var tasks = new List<Task>();
            var analysisConfigs = await biRequestConfigRepo.GetListAsync(e => actions.Contains(e.APIKey));
            var biConditionGroupCommon = new BIConditionGroupModel { Conditions = new List<BIConditionModel> { } };
            var biConditionGroupWithShopAndFloor = new BIConditionGroupModel { Conditions = new List<BIConditionModel> { } };
            #region 组装过滤参数
            biConditionGroupCommon.Conditions.Add(new BIConditionModel()
            {
                Code = "_status",
                Operator = "equals",
                Type = "string",
                Values = new List<string> { "正常" },
            });
            if (request.MallID > 0)
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "mallid",
                    Operator = "equals",
                    Values = new List<string> { request.MallID.ToString() }
                });
            }
            if (!string.IsNullOrEmpty(request.FirstCategory))
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_commercial_type_to_b",
                    Operator = "equals",
                    Values = new List<string> { request.FirstCategory }
                });
            }
            if (!string.IsNullOrEmpty(request.SecondCategory))
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_sub_commercial_type_to_b",
                    Operator = "equals",
                    Values = new List<string> { request.SecondCategory }
                });
            }
            if (request.ThirdCategorys != null && request.ThirdCategorys.Count > 0)
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_third_commercial_type_to_b",
                    Operator = "in",
                    Values = request.ThirdCategorys
                });
            }


            biConditionGroupWithShopAndFloor.Conditions = biConditionGroupCommon.Conditions.Select(o => o).ToList();
            if (request.ExpireStartTime.HasValue)
            {
                biConditionGroupWithShopAndFloor.Conditions.Add(new BIConditionModel
                {
                    Code = "_end_time",
                    Operator = "day_between",
                    Values = new List<string> { request.ExpireStartTime.Value.ToString("yyyy-MM-dd"), request.ExpireEndTime.Value.ToString("yyyy-MM-dd") }
                });
            }
            if (!string.IsNullOrEmpty(request.FloorName))
            {
                biConditionGroupWithShopAndFloor.Conditions.Add(new BIConditionModel
                {
                    Code = "_floor_name",
                    Operator = "equals",
                    Values = new List<string> { request.FloorName }
                });
            }
            if (request.Shops != null && request.Shops.Count > 0)
            {
                biConditionGroupWithShopAndFloor.Conditions.Add(new BIConditionModel
                {
                    Code = "_shop_name",
                    Operator = "in",
                    Values = request.Shops.Select(e => e.Name)
                });
            }

            #endregion
            Task<List<ShopContractAnalysisModel>> shopContractsDataList = null;
            //Task<List<ShopSalesAvgModel>> shopSalesAvgList = null;
            Task<List<LastFiscalAmountModel>> lastFiscalAmountList = null;
            Task<List<ShopCurrentSalesAvgModel>> shopCurrentSalesAvgList = null;
            Task<List<LastFiscalShopSalesAvgModel>> lastFiscalShopSalesAvgList = null;
            Task<List<FiscalShopThirdSalesAvgModel>> fiscalShopThirdSalesAvgList = null;
            Task<List<FiscalAmountModel>> fiscalAmountList = null;
            Task<List<LastFiscalShopThirdSalesAvgModel>> lastFiscalShopThirdSalesAvgList = null;

            // 财年计算
            var fiscalStartTime = new DateTime(DateTime.Now.Year, 9, 1);
            var lastfiscalStartTime = new DateTime(DateTime.Now.Year - 1, 9, 1);
            var lastfiscalEndTime = new DateTime(DateTime.Now.Year, 8, 31);
            if (DateTime.Now.Month < 9)
            {
                fiscalStartTime = fiscalStartTime.AddYears(-1);
                lastfiscalStartTime = lastfiscalStartTime.AddYears(-1);
                lastfiscalEndTime = lastfiscalEndTime.AddYears(-1);
            }
            var fiscalEndTime = DateTime.Now.AddDays(-1);
            //  财年至今月份
            var fiscalMonth = (fiscalEndTime.Year - fiscalStartTime.Year) * 12 + (fiscalEndTime.Month - fiscalStartTime.Month) + 1;
            fiscalMonth = fiscalMonth > 0 ? fiscalMonth : 1;

            foreach (var action in actions)
            {
                var analysisConfig = analysisConfigs.FirstOrDefault(e => e.APIKey == action);
                if (analysisConfig == null)
                {
                    return new ResponseModel<List<ShopContractsAnalysisModel>>
                    {
                        Code = 0,
                        Message = "配置有误"
                    };
                }
                var re_request = new BIRequest()
                {
                    ProjectId = analysisConfig.ProjectId,
                    APIId = analysisConfig.APIID,
                    Action = analysisConfig.Action,
                    APIType = analysisConfig.APIType,
                    HasBIWebData = false,
                    ContrastType = request.ContrastType.ToString(),
                    ConditionGroup = biConditionGroupCommon
                };
                re_request.StartDate = fiscalStartTime.ToString("yyyy-MM-dd");
                re_request.EndDate = fiscalEndTime.ToString("yyyy-MM-dd");


                switch (action)
                {
                    case "Contract_FiscalAmount":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        shopContractsDataList = BaseServive.BIInvoke<ShopContractAnalysisModel, BIRequest>(re_request);
                        tasks.Add(shopContractsDataList);
                        break;
                    //case "ShopSalesAvg":
                    //    re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                    //    shopSalesAvgList = BaseServive.BIInvoke<ShopSalesAvgModel, BIRequest>(re_request);
                    //    tasks.Add(shopSalesAvgList);
                    //    break;
                    case "FiscalAmount":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        // 财年计算
                        re_request.StartDate = fiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = fiscalEndTime.ToString("yyyy-MM-dd");
                        fiscalAmountList = BaseServive.BIInvoke<FiscalAmountModel, BIRequest>(re_request);
                        tasks.Add(fiscalAmountList);
                        break;
                    case "LastFiscalAmount":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        re_request.StartDate = lastfiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = lastfiscalEndTime.ToString("yyyy-MM-dd");
                        lastFiscalAmountList = BaseServive.BIInvoke<LastFiscalAmountModel, BIRequest>(re_request);
                        tasks.Add(lastFiscalAmountList);
                        break;
                    case "ShopCurrentSalesAvg":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        // 财年计算
                        re_request.StartDate = fiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = fiscalEndTime.ToString("yyyy-MM-dd");
                        shopCurrentSalesAvgList = BaseServive.BIInvoke<ShopCurrentSalesAvgModel, BIRequest>(re_request);
                        tasks.Add(shopCurrentSalesAvgList);
                        break;
                    case "LastFiscalShopSalesAvg":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        re_request.StartDate = lastfiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = lastfiscalEndTime.ToString("yyyy-MM-dd");
                        lastFiscalShopSalesAvgList = BaseServive.BIInvoke<LastFiscalShopSalesAvgModel, BIRequest>(re_request);
                        tasks.Add(lastFiscalShopSalesAvgList);
                        break;
                    case "FiscalShopThirdSalesAvg":
                        re_request.StartDate = fiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = fiscalEndTime.ToString("yyyy-MM-dd");
                        fiscalShopThirdSalesAvgList = BaseServive.BIInvoke<FiscalShopThirdSalesAvgModel, BIRequest>(re_request);
                        tasks.Add(fiscalShopThirdSalesAvgList);
                        break;
                    case "LastFiscalShopThirdSalesAvg":
                        re_request.StartDate = lastfiscalStartTime.ToString("yyyy-MM-dd");
                        re_request.EndDate = lastfiscalEndTime.ToString("yyyy-MM-dd");
                        lastFiscalShopThirdSalesAvgList = BaseServive.BIInvoke<LastFiscalShopThirdSalesAvgModel, BIRequest>(re_request);
                        tasks.Add(lastFiscalShopThirdSalesAvgList);
                        break;
                }
            }
            await Task.WhenAll(tasks.ToArray());
            var retList = new List<ShopContractsAnalysisModel>();
            if (shopContractsDataList.Result.Count > 0)
            {
                foreach (var item in shopContractsDataList.Result)
                {
                    var analysisModel = new ShopContractsAnalysisModel
                    {
                        ShopID = item._shop_id_dim,
                        DoorNo = item._door_no_dim,
                        FloorName = item._floor_name_dim,
                        HouseNo = item._house_number_dim,
                        MallName = item.mallname_dim,
                        ShopName = item._shop_name_dim,
                        FirstCategory = item._commercial_type_to_b_dim,
                        SecondCategory = item._sub_commercial_type_to_b_dim,
                        ThirdCategory = item._third_commercial_type_to_b_dim,
                        EfftiveDate = item._open_time_dim,
                        ExpiredDate = item._end_time_dim,
                        StructureArea = item._shop_structure_area_dim,
                    };

                    if (!string.IsNullOrEmpty(analysisModel.EfftiveDate) && !string.IsNullOrEmpty(analysisModel.ExpiredDate))
                    {
                        var ends = analysisModel.ExpiredDate.Split('-');
                        if (ends.Length == 3)
                        {
                            analysisModel.MonthDiff = (int.Parse(ends[0]) - DateTime.Now.Year) * 12 + (int.Parse(ends[1]) - DateTime.Now.Month);
                            analysisModel.MonthDiff = analysisModel.MonthDiff < 0 ? 0 : analysisModel.MonthDiff;
                        }
                    }
                    // 财年至今月均销售额
                    if (fiscalAmountList.Result.Count > 0)
                    {
                        var fiscalAmount = fiscalAmountList.Result.FirstOrDefault(e => e._shop_id_dim == item._shop_id_dim);
                        analysisModel.FiscalAmountAvg = (fiscalAmount?.payment_amount_sum_1001 ?? 0) / fiscalMonth;
                    }
                    // 财年至今月均坪效
                    if (shopCurrentSalesAvgList.Result.Count > 0)
                    {
                        var shopCurrentSalesAvg = shopCurrentSalesAvgList.Result.FirstOrDefault(e => e._shop_id_dim == item._shop_id_dim);
                        analysisModel.FiscalMonthlyEfficiency = shopCurrentSalesAvg?.custommeasure209_1001 ?? 0;
                    }
                    // 上一财年月均销售额
                    if (lastFiscalAmountList.Result.Count > 0)
                    {
                        var lastFiscalAmount = lastFiscalAmountList.Result.FirstOrDefault(e => e._shop_id_dim == item._shop_id_dim);
                        analysisModel.LastFiscalAmountAvg = (lastFiscalAmount?.payment_amount_sum_1001 ?? 0) / 12;
                    }
                    // 上一财年月均坪效
                    if (lastFiscalShopSalesAvgList.Result.Count > 0)
                    {
                        var lastFiscalShopSalesAvg = lastFiscalShopSalesAvgList.Result.FirstOrDefault(e => e._shop_id_dim == item._shop_id_dim);
                        analysisModel.LastFiscalMonthlyEfficiency = lastFiscalShopSalesAvg?.custommeasure209_1001 ?? 0;
                    }
                    // 财年至今三级业态月均坪效
                    if (fiscalShopThirdSalesAvgList.Result.Count > 0)
                    {
                        var fiscalShopThirdSalesAvg = fiscalShopThirdSalesAvgList.Result.FirstOrDefault(e => e.mallname_dim == item.mallname_dim &&
                        e._third_commercial_type_to_b_dim == item._third_commercial_type_to_b_dim);
                        analysisModel.ThirdComMonthlyEfficiency = fiscalShopThirdSalesAvg?.custommeasure209_1001 ?? 0;
                    }
                    // 上一财年三级业态月均坪效
                    if (lastFiscalShopThirdSalesAvgList.Result.Count > 0)
                    {
                        var lastFiscalShopThirdSalesAvg = lastFiscalShopThirdSalesAvgList.Result.FirstOrDefault(e => e.mallname_dim == item.mallname_dim && e._third_commercial_type_to_b_dim == item._third_commercial_type_to_b_dim);
                        analysisModel.LastFiscalThirdComMonthlyEfficiency = lastFiscalShopThirdSalesAvg?.custommeasure209_1001 ?? 0;
                    }
                    //// 财年至今坪效/所属三级业态平均坪效
                    //if (shopSalesAvgList.Result.Count > 0)
                    //{
                    //    var shopSalesAvg = shopSalesAvgList.Result.FirstOrDefault(e => e._shop_id_dim == item._shop_id_dim
                    //            && e._third_commercial_type_to_b_dim == item._third_commercial_type_to_b_dim);
                    //    analysisModel.FiscalEfficiency = shopSalesAvg?.custommeasure232_1001 ?? 0;
                    //    analysisModel.FiscalEfficiency = shopSalesAvg?.custommeasure209_1001 ?? 0;
                    //}
                    retList.Add(analysisModel);
                }
            }
            return new ResponseModel<List<ShopContractsAnalysisModel>>
            {
                Data = retList.OrderBy(o => o.MallName).ThenBy(o => o.ShopName).ToList()
            };
        }


        /// <summary>
        /// 租约店铺分布分析
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<ShopContractsAnalysisModel>>> DistributeAnalysis(ShopContractRequest request)
        {
            var actions = new List<string> {
                "Contract_FiscalAmount"
            };

            var tasks = new List<Task>();
            var analysisConfigs = await biRequestConfigRepo.GetListAsync(e => actions.Contains(e.APIKey));
            var biConditionGroupCommon = new BIConditionGroupModel { Conditions = new List<BIConditionModel> { } };
            var biConditionGroupWithShopAndFloor = new BIConditionGroupModel { Conditions = new List<BIConditionModel> { } };
            #region 组装过滤参数
            if (request.MallID > 0)
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "mallid",
                    Operator = "equals",
                    Values = new List<string> { request.MallID.ToString() }
                });
            }
            if (!string.IsNullOrEmpty(request.FirstCategory))
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_commercial_type_to_b",
                    Operator = "equals",
                    Values = new List<string> { request.FirstCategory }
                });
            }
            if (!string.IsNullOrEmpty(request.SecondCategory))
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_sub_commercial_type_to_b",
                    Operator = "equals",
                    Values = new List<string> { request.SecondCategory }
                });
            }
            if (request.ThirdCategorys != null && request.ThirdCategorys.Count > 0)
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_third_commercial_type_to_b",
                    Operator = "in",
                    Values = request.ThirdCategorys
                });
            }

            if (request.ExpireStartTime.HasValue)
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_end_time",
                    Operator = "day_between",
                    Values = new List<string> { request.ExpireStartTime.Value.ToString("yyyy-MM-dd"), request.ExpireEndTime.Value.ToString("yyyy-MM-dd") }
                });
            }

            biConditionGroupWithShopAndFloor.Conditions = biConditionGroupCommon.Conditions.Select(o => o).ToList();
            if (!string.IsNullOrEmpty(request.FloorName))
            {
                biConditionGroupWithShopAndFloor.Conditions.Add(new BIConditionModel
                {
                    Code = "_floor_name",
                    Operator = "equals",
                    Values = new List<string> { request.FloorName }
                });
            }
            if (request.Shops != null && request.Shops.Count > 0)
            {
                biConditionGroupWithShopAndFloor.Conditions.Add(new BIConditionModel
                {
                    Code = "_shop_name",
                    Operator = "in",
                    Values = request.Shops.Select(e => e.Name)
                });
            }
            #endregion
            Task<List<ShopContractAnalysisModel>> shopContractsDataList = null;

            // 财年计算
            var fiscalStartTime = new DateTime(DateTime.Now.Year, 9, 1);
            var lastfiscalStartTime = new DateTime(DateTime.Now.Year - 1, 9, 1);
            var lastfiscalEndTime = new DateTime(DateTime.Now.Year, 8, 31);
            if (DateTime.Now.Month < 9)
            {
                fiscalStartTime = fiscalStartTime.AddYears(-1);
                lastfiscalStartTime = lastfiscalStartTime.AddYears(-1);
                lastfiscalEndTime = lastfiscalEndTime.AddYears(-1);
            }
            var fiscalEndTime = DateTime.Now.AddDays(-1);
            //  财年至今月份
            var fiscalMonth = (fiscalEndTime.Year - fiscalStartTime.Year) * 12 + (fiscalEndTime.Month - fiscalStartTime.Month) + 1;
            fiscalMonth = fiscalMonth > 0 ? fiscalMonth : 1;

            foreach (var action in actions)
            {
                var analysisConfig = analysisConfigs.FirstOrDefault(e => e.APIKey == action);
                if (analysisConfig == null)
                {
                    return new ResponseModel<List<ShopContractsAnalysisModel>>
                    {
                        Code = 0,
                        Message = "配置有误"
                    };
                }
                var re_request = new BIRequest()
                {
                    ProjectId = analysisConfig.ProjectId,
                    APIId = analysisConfig.APIID,
                    Action = analysisConfig.Action,
                    APIType = analysisConfig.APIType,
                    HasBIWebData = false,
                    ContrastType = request.ContrastType.ToString(),
                    ConditionGroup = biConditionGroupCommon
                };
                re_request.StartDate = fiscalStartTime.ToString("yyyy-MM-dd");
                re_request.EndDate = fiscalEndTime.ToString("yyyy-MM-dd");


                switch (action)
                {
                    case "Contract_FiscalAmount":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        shopContractsDataList = BaseServive.BIInvoke<ShopContractAnalysisModel, BIRequest>(re_request);
                        tasks.Add(shopContractsDataList);
                        break;
                }
            }
            await Task.WhenAll(tasks.ToArray());
            var retList = new List<ShopContractsAnalysisModel>();
            if (shopContractsDataList.Result.Count > 0)
            {
                foreach (var item in shopContractsDataList.Result)
                {
                    var analysisModel = new ShopContractsAnalysisModel
                    {
                        ShopID = item._shop_id_dim,
                        MallName = item.mallname_dim,
                        FloorName = item._floor_name_dim,
                        DoorNo = item._door_no_dim,
                        HouseNo = item._house_number_dim,
                        ShopName = item._shop_name_dim,
                        FirstCategory = item._commercial_type_to_b_dim,
                        SecondCategory = item._sub_commercial_type_to_b_dim,
                        ThirdCategory = item._third_commercial_type_to_b_dim,
                        EfftiveDate = item._open_time_dim,
                        ExpiredDate = item._end_time_dim
                    };
                    if (!string.IsNullOrEmpty(analysisModel.EfftiveDate) && !string.IsNullOrEmpty(analysisModel.ExpiredDate))
                    {
                        var ends = analysisModel.ExpiredDate.Split('-');
                        if (ends.Length == 3)
                        {
                            analysisModel.MonthDiff = (int.Parse(ends[0]) - DateTime.Now.Year) * 12 + (int.Parse(ends[1]) - DateTime.Now.Month);
                            analysisModel.MonthDiff = analysisModel.MonthDiff < 0 ? 0 : analysisModel.MonthDiff;
                        }
                    }
                    retList.Add(analysisModel);
                }
            }
            return new ResponseModel<List<ShopContractsAnalysisModel>>
            {
                Data = retList.OrderBy(o => o.MallName).ThenBy(o => o.ShopName).ToList()
            };
        }

        public static async Task<YiJia.Tenant.ContractModel.ResponseModel> SyncBIShop(ShopDefendRequest request, Mc.MPUserIdentity.ContractModel.CMSUserSModel user)
        {

            var actions = new List<string> {
                "Contract_FiscalAmount"
            };

            var tasks = new List<Task>();
            var analysisConfigs = await biRequestConfigRepo.GetListAsync(e => actions.Contains(e.APIKey));
            var biConditionGroupCommon = new BIConditionGroupModel { Conditions = new List<BIConditionModel> { } };
            var biConditionGroupWithShopAndFloor = new BIConditionGroupModel { Conditions = new List<BIConditionModel> { } };
            #region 组装过滤参数
            if (request.MallID > 0)
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "mallid",
                    Operator = "equals",
                    Values = new List<string> { request.MallID.ToString() }
                });
            }
            if (!string.IsNullOrEmpty(request.FirstCategory))
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_commercial_type_to_b",
                    Operator = "equals",
                    Values = new List<string> { request.FirstCategory }
                });
            }
            if (!string.IsNullOrEmpty(request.SecondCategory))
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_sub_commercial_type_to_b",
                    Operator = "equals",
                    Values = new List<string> { request.SecondCategory }
                });
            }
            if (request.ThirdCategorys != null && request.ThirdCategorys.Count > 0)
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_third_commercial_type_to_b",
                    Operator = "in",
                    Values = request.ThirdCategorys
                });
            }

            if (request.ExpireStartTime.HasValue)
            {
                biConditionGroupCommon.Conditions.Add(new BIConditionModel
                {
                    Code = "_end_time",
                    Operator = "day_between",
                    Values = new List<string> { request.ExpireStartTime.Value.ToString("yyyy-MM-dd"), request.ExpireEndTime.Value.ToString("yyyy-MM-dd") }
                });
            }

            biConditionGroupWithShopAndFloor.Conditions = biConditionGroupCommon.Conditions.Select(o => o).ToList();
            if (!string.IsNullOrEmpty(request.FloorName))
            {
                biConditionGroupWithShopAndFloor.Conditions.Add(new BIConditionModel
                {
                    Code = "_floor_name",
                    Operator = "equals",
                    Values = new List<string> { request.FloorName }
                });
            }
            if (!string.IsNullOrEmpty(request.ShopName))
            {
                biConditionGroupWithShopAndFloor.Conditions.Add(new BIConditionModel
                {
                    Code = "_shop_name",
                    Operator = "contains",
                    Values = new List<string> { request.ShopName }
                });
            }
            #endregion
            Task<List<ShopContractAnalysisModel>> shopContractsDataList = null;

            // 财年计算
            var fiscalStartTime = new DateTime(DateTime.Now.Year, 9, 1);
            var lastfiscalStartTime = new DateTime(DateTime.Now.Year - 1, 9, 1);
            var lastfiscalEndTime = new DateTime(DateTime.Now.Year, 8, 31);
            if (DateTime.Now.Month < 9)
            {
                fiscalStartTime = fiscalStartTime.AddYears(-1);
                lastfiscalStartTime = lastfiscalStartTime.AddYears(-1);
                lastfiscalEndTime = lastfiscalEndTime.AddYears(-1);
            }
            var fiscalEndTime = DateTime.Now.AddDays(-1);
            //  财年至今月份
            var fiscalMonth = (fiscalEndTime.Year - fiscalStartTime.Year) * 12 + (fiscalEndTime.Month - fiscalStartTime.Month) + 1;
            fiscalMonth = fiscalMonth > 0 ? fiscalMonth : 1;

            foreach (var action in actions)
            {
                var analysisConfig = analysisConfigs.FirstOrDefault(e => e.APIKey == action);
                if (analysisConfig == null)
                {
                    return new ResponseModel { };
                }
                var re_request = new BIRequest()
                {
                    ProjectId = analysisConfig.ProjectId,
                    APIId = analysisConfig.APIID,
                    Action = analysisConfig.Action,
                    APIType = analysisConfig.APIType,
                    HasBIWebData = false,
                    ContrastType = request.ContrastType.ToString(),
                    ConditionGroup = biConditionGroupCommon
                };
                re_request.StartDate = fiscalStartTime.ToString("yyyy-MM-dd");
                re_request.EndDate = fiscalEndTime.ToString("yyyy-MM-dd");

                switch (action)
                {
                    case "Contract_FiscalAmount":
                        re_request.ConditionGroup = biConditionGroupWithShopAndFloor;
                        shopContractsDataList = BaseServive.BIInvoke<ShopContractAnalysisModel, BIRequest>(re_request);
                        tasks.Add(shopContractsDataList);
                        break;
                }
            }

            new Task(async () =>
            {
                await Task.WhenAll(tasks.ToArray());
                var retList = new List<ShopContractsAnalysisModel>();
                if (shopContractsDataList.Result.Count > 0)
                {
                    foreach (var item in shopContractsDataList.Result)
                    {
                        try
                        {
                            var leaseShop = new LeaseShop
                            {
                                MallName = item.mallname_dim,
                                FloorName = item._floor_name_dim,
                                DoorNo = item._door_no_dim,
                                HouseNo = item._house_number_dim,
                                ShopName = item._shop_name_dim,
                                FirstCategory = item._commercial_type_to_b_dim,
                                SecondCategory = item._sub_commercial_type_to_b_dim,
                                ThirdCategory = item._third_commercial_type_to_b_dim,
                                SyncTime = DateTime.Now,
                                SyncID = user.ID,
                                Syncor = user.RealName,
                                MallID = long.Parse(item._mall_id_dim),
                                ShopID = long.Parse(item._shop_id_dim),
                                Status = Enum.ShopStatus.Normal
                            };
                            if (!string.IsNullOrEmpty(item._open_time_dim))
                            {
                                var efftiveDate = DateTime.Now;
                                if (DateTime.TryParseExact(item._open_time_dim, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out efftiveDate))
                                {
                                    leaseShop.EfftiveDate = efftiveDate;
                                }

                            }

                            if (!string.IsNullOrEmpty(item._end_time_dim))
                            {
                                var expiredDate = DateTime.Now;
                                if (DateTime.TryParseExact(item._end_time_dim, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out expiredDate))
                                {
                                    leaseShop.ExpiredDate = expiredDate;
                                }
                            }
                            if (!await leaseShopRepo.ExistsAsync(e => e.ShopID == leaseShop.ShopID))
                            {
                                await leaseShopRepo.InsertAsync(leaseShop);
                            }
                            else
                            {
                                // 更新
                                await leaseShopRepo.FindOneAndUpdateAsync(LeaseShopRepo.Filter.Where(e => e.ShopID == leaseShop.ShopID),
                            LeaseShopRepo.Update.Set(e => e.FloorName, leaseShop.FloorName)
                            .Set(e => e.FloorName, leaseShop.FloorName)
                            .Set(e => e.ShopName, leaseShop.ShopName)
                            //.Set(e => e.EfftiveDate, leaseShop.EfftiveDate)
                            //.Set(e => e.ExpiredDate, leaseShop.ExpiredDate)
                            .Set(e => e.DoorNo, leaseShop.DoorNo)
                            .Set(e => e.HouseNo, leaseShop.HouseNo)
                            .Set(e => e.FirstCategory, leaseShop.FirstCategory)
                            .Set(e => e.SecondCategory, leaseShop.SecondCategory)
                            .Set(e => e.ThirdCategory, leaseShop.ThirdCategory));
                            }
                        }
                        catch (Exception ex)
                        {
                            continue;
                        }
                    }
                }
            }).Start();

            return new ResponseModel { };
        }

        public static async Task<PageResponseModel<ShopContractsAnalysisModel>> DefendList(ShopDefendPageRequest request)
        {
            var filter = LeaseShopRepo.Filter.Where(e => e.Status != Enum.ShopStatus.Delete);
            if (request.MallID > 0)
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.MallID == request.MallID));
            }
            if (!string.IsNullOrEmpty(request.FloorName))
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.FloorName == request.FloorName));
            }
            if (!string.IsNullOrEmpty(request.FirstCategory))
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.FloorName == request.FloorName));
            }
            if (!string.IsNullOrEmpty(request.SecondCategory))
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.SecondCategory == request.SecondCategory));
            }
            if (request.ThirdCategorys != null && request.ThirdCategorys.Count > 0)
            {
                var thirdCategory = request.ThirdCategorys.FirstOrDefault();
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.ThirdCategory == thirdCategory));
            }

            if (!string.IsNullOrEmpty(request.ShopName))
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.ShopName.Contains(request.ShopName)));
            }
            if (request.ExpireEndTime.HasValue)
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.ExpiredDate <= request.ExpireEndTime.Value));
            }
            var list = await leaseShopRepo.GetListPageAsync(filter, sort: LeaseShopRepo.Sort.Descending(e => e.UpdateTime), sortType: SortType.Descending,
                pageIndex: request.PageIndex, pageSize: request.PageSize);
            var retList = list.Item2.Select(e => new ShopContractsAnalysisModel
            {
                ID = e.ID,
                DoorNo = e.DoorNo,
                FirstCategory = e.FirstCategory,
                FloorName = e.FloorName,
                HouseNo = e.HouseNo,
                ThirdCategory = e.ThirdCategory,
                SecondCategory = e.SecondCategory,
                MallName = e.MallName,
                ShopName = e.ShopName,
                EfftiveDate = e.EfftiveDate.HasValue ? e.EfftiveDate.Value.ToString("yyyy-MM-dd") : "",
                ExpiredDate = e.ExpiredDate.HasValue ? e.ExpiredDate.Value.ToString("yyyy-MM-dd") : "",
            }).ToList();
            return new PageResponseModel<ShopContractsAnalysisModel>
            {
                Data = new PageResponseDataModel<ShopContractsAnalysisModel>
                {
                    Count = list.Item1,
                    Items = retList.OrderBy(o => o.MallName).ThenBy(o => o.ShopName).ToList()
                }
            };
        }


        public static async Task<ResponseModel<List<ShopContractsAnalysisModel>>> DefendAllList(ShopDefendRequest request)
        {
            var filter = LeaseShopRepo.Filter.Where(e => e.Status != Enum.ShopStatus.Delete);
            if (request.MallID > 0)
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.MallID == request.MallID));
            }
            if (!string.IsNullOrEmpty(request.FloorName))
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.FloorName == request.FloorName));
            }
            if (!string.IsNullOrEmpty(request.FirstCategory))
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.FloorName == request.FloorName));
            }
            if (!string.IsNullOrEmpty(request.SecondCategory))
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.SecondCategory == request.SecondCategory));
            }
            if (request.ThirdCategorys != null && request.ThirdCategorys.Count > 0)
            {
                var thirdCategory = request.ThirdCategorys.FirstOrDefault();
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.ThirdCategory == thirdCategory));
            }

            if (!string.IsNullOrEmpty(request.ShopName))
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.ShopName.Contains(request.ShopName)));
            }
            if (request.ExpireEndTime.HasValue)
            {
                filter = LeaseShopRepo.Filter.And(filter, LeaseShopRepo.Filter.Where(e => e.ExpiredDate <= request.ExpireEndTime.Value));
            }
            var list = await leaseShopRepo.GetListAsync(filter, sort: LeaseShopRepo.Sort.Descending(e => e.UpdateTime));
            var retList = list.Select(e => new ShopContractsAnalysisModel
            {
                ID = e.ID,
                DoorNo = e.DoorNo,
                FirstCategory = e.FirstCategory,
                FloorName = e.FloorName,
                HouseNo = e.HouseNo,
                ThirdCategory = e.ThirdCategory,
                SecondCategory = e.SecondCategory,
                MallName = e.MallName,
                ShopName = e.ShopName,
                EfftiveDate = e.EfftiveDate.HasValue ? e.EfftiveDate.Value.ToString("yyyy-MM-dd") : "",
                ExpiredDate = e.ExpiredDate.HasValue ? e.ExpiredDate.Value.ToString("yyyy-MM-dd") : "",
            }).ToList();
            return new ResponseModel<List<ShopContractsAnalysisModel>>
            {
                Data = retList.OrderBy(o => o.MallName).ThenBy(o => o.ShopName).ToList()
            };
        }
    }
}
