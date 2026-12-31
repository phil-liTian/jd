using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.BI;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HengTai;
//using Mc.Custom.Code;
using Mc.MallCardHelper;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 恒泰集团
    /// </summary>
    public class HengTaiService
    {
        private static BIRequestConfigRepo biRequestConfigRepo => RepositoryContainer.Resolve<BIRequestConfigRepo>();
        private static CommonService commonService => new CommonService();
        #region 销售数据上报9001
        /// <summary>
        /// 同步销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> SyncSalesDataJob(BaseRequest request)
        {
            #region 获取销售数据上报的商场配置
            var mallConfigRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = 10000,
                ConfigKey = "HengTai-SyncSalesDataJob"
            });
            if (mallConfigRes.Code != 1 || mallConfigRes.Data == null || string.IsNullOrEmpty(mallConfigRes.Data.ConfigValue))
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "没有配置可同步的商场"
                };
            }
            var syncList = new List<ConfigDataInfo>();
            try
            {
                syncList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ConfigDataInfo>>(mallConfigRes.Data.ConfigValue);
            }
            catch (Exception)
            {

                return new ResponseModel()
                {
                    Code = 0,
                    Message = "研发配置格式不正确"
                };
            }
            if (syncList == null || syncList.Count <= 0)
            {

                return new ResponseModel()
                {
                    Code = 0,
                    Message = "没有可同步的商场"
                };
            }
            #endregion
            foreach (var syncItem in syncList)
            {
                var endtime = DateTime.Parse("2021-03-31");
                await SyncSalesDataJobByTime(new SyncSalesDataRequest()
                {
                    Mallid = syncItem.MallID,
                    V_Mktid = syncItem.V_Mktid,
                    StartTime = syncItem.MallTime,
                    EndTime = endtime
                });
            }
            return new ResponseModel();
        }
        /// <summary>
        /// 给定特定的区间同步数据
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> SyncSalesDataJobByTime(SyncSalesDataRequest request)
        {
            #region 判断是否配置BI接口
            var config = await biRequestConfigRepo.GetConfigByAPIKey(request.Mallid, "SalesData");
            if (config == null)
            {
                await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                {
                    Type = 4,
                    TypeName = "恒泰集团-销售数据上报",
                    Exception = $"【{request.Mallid}】未配置【SalesData】BI接口"
                });
                return new ResponseModel()
                {
                    Code = 0,
                    Message = $"【{request.Mallid}】未配置【SalesData】BI接口"
                };
            }
            #endregion
            var timeDatas = GetTimeData(request.StartTime, request.EndTime);
            foreach (var item in timeDatas)
            {
                await SyncSalesData(item, config, request.V_Mktid);
            }
            return new ResponseModel() { };
        }
        /// <summary>
        /// 销售数据上报
        /// </summary>
        /// <param name="TimeData"></param>
        /// <param name="config"></param>
        /// <param name="V_Mktid"></param>
        /// <returns></returns>
        private static async Task SyncSalesData(Tuple<DateTime, DateTime> TimeData, Entity.BI.BIRequestConfig config, string V_Mktid)
        {
            var biRequest = new BIRequest()
            {
                Action = config.Action,
                APIType = config.APIType,
                APIKey = config.APIKey,
                ProjectId = config.ProjectId,
                APIId = config.APIID,
                SelectedGroups = null,
                StartDate = TimeData.Item1.ToString("yyyy-MM-dd"),
                EndDate = TimeData.Item2.ToString("yyyy-MM-dd")
            };
            var salesDataList = await BIService.BIAPI_New<SalesDataInfo>(biRequest);
            if (salesDataList == null || salesDataList.Count <= 0)
            {
                await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                {
                    Type = 4,
                    TypeName = "恒泰集团-销售数据上报",
                    Exception = $"【{config.MallID}】未查询到销售数据；请求值：{Newtonsoft.Json.JsonConvert.SerializeObject(biRequest)}"
                });
                return;
            }
            // 异步上报销售数据
            new Task(async () =>
            {
                string redisKey = $"HengTaiSyncSalesData:SyncSalesData_{config.MallID}";
                if (TimeData.Item1.Month <= 6)
                {
                    redisKey = $"{redisKey}_{TimeData.Item1.Year}_1_6";
                }
                else
                {
                    redisKey = $"{redisKey}_{TimeData.Item1.Year}_7_12";
                }
                var redisModel = await RedisServiceClient.CacheInstance.GetAsync<List<string>>(redisKey);
                if (redisModel == null)
                {
                    redisModel = new List<string>();
                }
                var existsList = new List<string>();
                await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                {
                    Type = 4,
                    TypeName = "恒泰集团-销售数据上报数量",
                    Exception = $"【{config.MallID}】:一共上报{salesDataList.Count}条数据"
                });
                foreach (var item in salesDataList)
                {
                    try
                    {
                        if (item.sales_number_sum_1001 <= 0)
                        {
                            continue;
                        }
                        if (item.payment_amount_sum_1001 < 0)
                        {
                            continue;
                        }
                        var num = 0;
                        var isSuccess = false;
                        string v_supid = "";
                        string v_storeid = "";
                        string v_goodsid = "";
                        if (!string.IsNullOrEmpty(item._shop_code_dim))
                        {
                            var v_supids = item._shop_code_dim.Split(',');
                            if (v_supids.Length == 4)
                            {
                                v_storeid = v_supids[0];
                                v_supid = v_supids[1];
                                v_goodsid = v_supids[2];
                            }
                        }
                        string v_billnum = DesUtil.MD5EncryptTo16($"{item._shop_code_dim},{item.day_dim.ToString("yyyy-MM-dd HH:mm:ss")},{item.payment_method_dim},{item._shop_id_dim},{item.payment_amount_dim},{item._floor_name_dim}");
                        if (redisModel.Exists(x => x == v_billnum))
                        {
                            existsList.Add(v_billnum);
                            continue;
                        }
                        double v_price = item.sales_number_sum_1001 != 0 ? (item.payment_amount_sum_1001 / item.sales_number_sum_1001).ToString("F2").ToDouble() : 0;
                        var v_item = new
                        {
                            v_mktid = V_Mktid,
                            v_storeid = v_storeid,
                            v_supid = v_supid,
                            v_posid = V_Mktid,
                            v_billnum = v_billnum,
                            v_billdate = item.day_dim.ToString("yyyy/MM/ddHH:mm:ss"),
                            v_billtype = "1",
                            v_goodsid = v_goodsid,
                            v_price = v_price,
                            v_num = item.sales_number_sum_1001,
                            v_amount = (decimal.Parse(v_price.ToString()) * decimal.Parse(item.sales_number_sum_1001.ToString())).ToString("F2").ToDouble(),
                            v_paycode = GetPaycode(item.payment_method_dim),
                            v_oposid = "",
                            v_obillnum = ""
                        };
                        do
                        {
                            var result = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                            {
                                MallID = config.MallID == 10296 ? 10451 : config.MallID,
                                Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(v_item) },
                                Method = "SyncSalesDataV2"
                            });
                            if (result.Code != 1)
                            {
                                if (result.Message == $"1.0->交易流水号在铺位[{v_storeid}]中已经使用!请检查!")
                                {
                                    isSuccess = true;
                                    redisModel.Add(v_billnum);
                                }
                                await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                                {
                                    Type = 4,
                                    TypeName = "恒泰集团-销售数据上报",
                                    Exception = $"【{config.MallID}】；请求值：{Newtonsoft.Json.JsonConvert.SerializeObject(v_item)}；结果值：{result.Message}"
                                });
                            }
                            else
                            {
                                isSuccess = true;
                                redisModel.Add(v_billnum);
                            }
                            num++;
                        } while (!isSuccess && num < 3);
                    }
                    catch (Exception ex)
                    {
                        await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                        {
                            Type = 4,
                            TypeName = "恒泰集团-销售数据上报",
                            Exception = $"【{config.MallID}】；BI数据：{Newtonsoft.Json.JsonConvert.SerializeObject(item)}；错误原因：{ex.Message}"
                        });
                    }

                }
                await RedisServiceClient.CacheInstance.SetAsync<List<string>>(redisKey, redisModel);
            }).Start();
        }
        #endregion
        #region 处理数据
        /// <summary>
        /// 获取付款方式
        /// </summary>
        /// <returns></returns>
        private static string GetPaycode(string key)
        {
            if (SalesDataDict.payCodeDic.ContainsKey(key))
            {
                return SalesDataDict.payCodeDic[key];
            }
            return "7";
        }
        /// <summary>
        /// 获取时间两个时间的时间段
        /// </summary>
        /// <returns></returns>
        public static List<Tuple<DateTime, DateTime>> GetTimeData(DateTime StartTime, DateTime EndTime)
        {
            var timeData = new List<Tuple<DateTime, DateTime>>();
            var startYear = StartTime.Year;//开始时间的年
            var endYear = EndTime.Year;//结束时间的年
            if (startYear == endYear)
            {
                return GetTimeDataBySameYear(StartTime, EndTime);
            }
            for (int year = startYear; year <= endYear; year++)
            {
                if (year == startYear) //跟开始时间同年
                {
                    timeData.AddRange(GetTimeDataBySameYear(StartTime, DateTime.Parse($"{year}-12-31")));
                }
                else if (year == endYear)  //跟结束时间同年
                {
                    timeData.AddRange(GetTimeDataBySameYear(DateTime.Parse($"{year}-01-01"), EndTime));
                }
                else
                {
                    timeData.AddRange(GetTimeDataBySameYear(DateTime.Parse($"{year}-01-01"), DateTime.Parse($"{year}-12-31")));
                }
            }
            return timeData;
        }
        /// <summary>
        /// 获取同一年的两个时间段
        /// </summary>
        /// <returns></returns>
        public static List<Tuple<DateTime, DateTime>> GetTimeDataBySameYear(DateTime StartTime, DateTime EndTime)
        {
            var timeData = new List<Tuple<DateTime, DateTime>>();
            var startMonth = StartTime.Month;//开始时间的月
            var endMonth = EndTime.Month;//结束时间的月
            var year = StartTime.Year;//开始时间的年
            if (endMonth <= 6)
            { //结束月份小于等于6，说明都是前半年
                timeData.Add(new Tuple<DateTime, DateTime>(StartTime, EndTime));
            }
            else if (startMonth > 6)
            {//开始月份大于6，说明都是后前半年
                timeData.Add(new Tuple<DateTime, DateTime>(StartTime, EndTime));
            }
            else
            {//同时存在前半年和后半年
                timeData.Add(new Tuple<DateTime, DateTime>(StartTime, DateTime.Parse($"{year}-06-30")));//上半年
                timeData.Add(new Tuple<DateTime, DateTime>(DateTime.Parse($"{year}-07-01"), EndTime));//下半年
            }
            return timeData;
        }
        #endregion
        #region 销售数据上报9002
        /// <summary>
        /// 同步销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> SyncSalesDataV2Job(BaseRequest request)
        {
            #region 获取销售数据上报的商场配置
            var mallConfigRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = 10000,
                ConfigKey = "HengTai-SyncSalesDataJobV2"
            });
            if (mallConfigRes.Code != 1 || mallConfigRes.Data == null || string.IsNullOrEmpty(mallConfigRes.Data.ConfigValue))
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "没有配置可同步的商场V2"
                };
            }
            var syncList = new List<ConfigDataInfo>();
            try
            {
                syncList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ConfigDataInfo>>(mallConfigRes.Data.ConfigValue);
            }
            catch (Exception)
            {

                return new ResponseModel()
                {
                    Code = 0,
                    Message = "研发配置格式不正确V2"
                };
            }
            if (syncList == null || syncList.Count <= 0)
            {

                return new ResponseModel()
                {
                    Code = 0,
                    Message = "没有可同步的商场V2"
                };
            }
            #endregion
            foreach (var syncItem in syncList)
            {
                #region 计算时间
                var endTime = DateTime.Parse("2021-07-07");
                var startTime = DateTime.Now.AddDays(-61).Date;
                if (startTime < syncItem.MallTime)
                {
                    startTime = syncItem.MallTime;
                }
                if (startTime > endTime)
                {
                    continue;
                }
                #endregion
                await SyncSalesDataV2JobByTime(new SyncSalesDataRequest()
                {
                    Mallid = syncItem.MallID,
                    V_Mktid = syncItem.V_Mktid,
                    StartTime = startTime,
                    EndTime = endTime
                });
            }
            return new ResponseModel();
        }
        /// <summary>
        /// 给定特定的区间同步数据
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> SyncSalesDataV2JobByTime(SyncSalesDataRequest request)
        {
            #region 判断是否配置BI接口
            var config = await biRequestConfigRepo.GetConfigByAPIKey(request.Mallid, "SalesDataV2");
            if (config == null)
            {
                await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                {
                    Type = 4,
                    TypeName = "恒泰集团-销售数据上报V2",
                    Exception = $"【{request.Mallid}】未配置【SalesDataV2】BI接口"
                });
                return new ResponseModel()
                {
                    Code = 0,
                    Message = $"【{request.Mallid}】未配置【SalesDataV2】BI接口"
                };
            }
            #endregion
            var timeDatas = GetTimeDataV2(request.StartTime, request.EndTime);
            foreach (var item in timeDatas)
            {
                await SyncSalesDataV2(item, config, request.V_Mktid);
            }
            return new ResponseModel() { };
        }
        /// <summary>
        /// 销售数据上报
        /// </summary>
        /// <param name="TimeData"></param>
        /// <param name="config"></param>
        /// <param name="V_Mktid"></param>
        /// <returns></returns>
        private static async Task SyncSalesDataV2(Tuple<DateTime, DateTime> TimeData, Entity.BI.BIRequestConfig config, string V_Mktid)
        {
            var biRequest = new BIRequest()
            {
                Action = config.Action,
                APIType = config.APIType,
                APIKey = config.APIKey,
                ProjectId = config.ProjectId,
                APIId = config.APIID,
                SelectedGroups = null,
                StartDate = TimeData.Item1.ToString("yyyy-MM-dd"),
                EndDate = TimeData.Item2.ToString("yyyy-MM-dd")
            };
            var salesDataList = await BIService.BIAPI_New<SalesDataInfoV2>(biRequest);
            if (salesDataList == null || salesDataList.Count <= 0)
            {
                await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                {
                    Type = 4,
                    TypeName = "恒泰集团-销售数据上报V2",
                    Exception = $"【{config.MallID}】未查询到销售数据；请求值：{Newtonsoft.Json.JsonConvert.SerializeObject(biRequest)}"
                });
                return;
            }
            // 异步上报销售数据
            new Task(async () =>
            {
                string redisKey = $"HengTaiSyncSalesData:SyncSalesDataV2_{config.MallID}";
                redisKey = $"{redisKey}_{TimeData.Item1.Year}_{TimeData.Item1.Month}";
                var redisModel = await RedisServiceClient.CacheInstance.GetAsync<List<string>>(redisKey);
                if (redisModel == null)
                {
                    redisModel = new List<string>();
                }
                var existsList = new List<string>();
                await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                {
                    Type = 4,
                    TypeName = "恒泰集团-销售数据上报数量V2",
                    Exception = $"【{config.MallID}】:一共上报{salesDataList.Count}条数据"
                });
                foreach (var item in salesDataList)
                {
                    try
                    {
                        if (item.sales_number_sum_1001 <= 0)
                        {
                            continue;
                        }
                        if (item.payment_amount_sum_1001 < 0)
                        {
                            continue;
                        }
                        var num = 0;
                        var isSuccess = false;
                        string v_supid = "";
                        string v_storeid = "";
                        string v_goodsid = "";
                        if (!string.IsNullOrEmpty(item._shop_code_dim))
                        {
                            var v_supids = item._shop_code_dim.Split(',');
                            if (v_supids.Length == 4)
                            {
                                v_storeid = v_supids[0];
                                v_supid = v_supids[1];
                                v_goodsid = v_supids[2];
                            }
                        }
                        string v_billnum = DesUtil.MD5EncryptTo16($"{item._shop_code_dim},{item.day_dim.ToString("yyyy-MM-dd HH:mm:ss")},{item.payment_method_dim},{item._shop_id_dim},{item.payment_amount_dim},{item._floor_name_dim},{item.dealno_dim}");
                        string v_obillnum = "";
                        if (item.payment_amount_sum_1001 < 0)
                        { //小于0.默认退货
                            if (string.IsNullOrEmpty(item.dealno_dim) || item.dealno_dim == "-")
                            {
                                await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                                {
                                    Type = 4,
                                    TypeName = "恒泰集团-销售数据上报V2-退货",
                                    Exception = $"【{config.MallID}】；请求值：{Newtonsoft.Json.JsonConvert.SerializeObject(item)}；结果值：退货失败，没有交易流水号"
                                });
                                continue;
                            }
                            v_obillnum = DesUtil.MD5EncryptTo16(item.dealno_dim);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(item.dealno_dim) && item.dealno_dim != "-")
                            {
                                v_billnum = DesUtil.MD5EncryptTo16(item.dealno_dim);
                            }
                        }
                        if (redisModel.Exists(x => x == v_billnum))
                        {
                            existsList.Add(v_billnum);
                            continue;
                        }
                        double v_price = item.sales_number_sum_1001 != 0 ? (item.payment_amount_sum_1001 / item.sales_number_sum_1001).ToString("F2").ToDouble() : 0;
                        var v_item = new
                        {
                            v_mktid = V_Mktid,
                            v_storeid = v_storeid,
                            v_supid = v_supid,
                            v_posid = V_Mktid,
                            v_billnum = v_billnum,
                            v_billdate = item.day_dim.ToString("yyyy/MM/ddHH:mm:ss"),
                            v_billtype = item.payment_amount_sum_1001 <= 0 ? "4" : "1",
                            v_goodsid = v_goodsid,
                            v_price = v_price,
                            v_num = item.sales_number_sum_1001,
                            v_amount = (decimal.Parse(v_price.ToString()) * decimal.Parse(item.sales_number_sum_1001.ToString())).ToString("F2").ToDouble(),
                            v_paycode = GetPaycode(item.payment_method_dim),
                            v_oposid = item.payment_amount_sum_1001 <= 0 ? V_Mktid : "",
                            v_obillnum = v_obillnum
                        };
                        do
                        {
                            var result = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                            {
                                MallID = config.MallID == 10296 ? 10451 : config.MallID,
                                Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(v_item) },
                                Method = "SyncSalesDataV2"
                            });
                            if (result.Code != 1)
                            {
                                if (result.Message == $"1.0->交易流水号在铺位[{v_storeid}]中已经使用!请检查!")
                                {
                                    isSuccess = true;
                                    redisModel.Add(v_billnum);
                                }
                                await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                                {
                                    Type = 4,
                                    TypeName = "恒泰集团-销售数据上报V2",
                                    Exception = $"【{config.MallID}】；请求值：{Newtonsoft.Json.JsonConvert.SerializeObject(v_item)}；结果值：{result.Message}"
                                });
                            }
                            else
                            {
                                isSuccess = true;
                                redisModel.Add(v_billnum);
                            }
                            num++;
                        } while (!isSuccess && num < 3);
                    }
                    catch (Exception ex)
                    {
                        await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                        {
                            Type = 4,
                            TypeName = "恒泰集团-销售数据上报V2",
                            Exception = $"【{config.MallID}】；BI数据：{Newtonsoft.Json.JsonConvert.SerializeObject(item)}；错误原因：{ex.Message}"
                        });
                    }

                }
                await RedisServiceClient.CacheInstance.SetAsync<List<string>>(redisKey, redisModel);
            }).Start();
        }
        /// <summary>
        /// 获取以月为单位的两个时间段
        /// </summary>
        /// <returns></returns>
        public static List<Tuple<DateTime, DateTime>> GetTimeDataV2(DateTime StartTime, DateTime EndTime)
        {
            var timeData = new List<Tuple<DateTime, DateTime>>();
            var startYear = StartTime.Year;//开始时间的年
            var endYear = EndTime.Year;//结束时间的年
            if (startYear == endYear)
            {
                return GetGetTimeDataBySameYearV2(StartTime, EndTime);
            }
            for (int year = startYear; year <= endYear; year++)
            {
                if (year == startYear) //跟开始时间同年
                {
                    timeData.AddRange(GetGetTimeDataBySameYearV2(StartTime, DateTime.Parse($"{year}-12-31")));
                }
                else if (year == endYear)  //跟结束时间同年
                {
                    timeData.AddRange(GetGetTimeDataBySameYearV2(DateTime.Parse($"{year}-01-01"), EndTime));
                }
                else
                {
                    timeData.AddRange(GetGetTimeDataBySameYearV2(DateTime.Parse($"{year}-01-01"), DateTime.Parse($"{year}-12-31")));
                }
            }
            return timeData;
        }

        public static List<Tuple<DateTime, DateTime>> GetGetTimeDataBySameYearV2(DateTime StartTime, DateTime EndTime)
        {
            var timeData = new List<Tuple<DateTime, DateTime>>();
            var startMonth = StartTime.Month;//开始时间的月
            var endMonth = EndTime.Month;//结束时间的月
            var year = StartTime.Year;//开始时间的年
            if (startMonth == endMonth)  //开始月份等于结束月份
            {
                timeData.Add(new Tuple<DateTime, DateTime>(StartTime, EndTime));
            }
            for (int month = startMonth; month <= endMonth; month++)
            {
                DateTime d1 = new DateTime(year, month, 1);
                DateTime d2 = d1.AddMonths(1).AddDays(-1);
                if (month == startMonth) //跟开始时间同月
                {
                    timeData.Add(new Tuple<DateTime, DateTime>(StartTime, d2));
                }
                else if (month == endMonth)  //跟结束时间同年
                {
                    timeData.Add(new Tuple<DateTime, DateTime>(d1, EndTime));
                }
                else
                {
                    timeData.Add(new Tuple<DateTime, DateTime>(d1, d2));
                }
            }
            return timeData;
        }
        #endregion
        #region 销售数据上报-新的流水号生成
        /// <summary>
        /// 同步销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> SyncSalesDataV3Job(BaseRequest request)
        {
            #region 获取销售数据上报的商场配置
            var mallConfigRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = 10000,
                ConfigKey = "HengTai-SyncSalesDataJobV3"
            });
            if (mallConfigRes.Code != 1 || mallConfigRes.Data == null || string.IsNullOrEmpty(mallConfigRes.Data.ConfigValue))
            {
                return new ResponseModel()
                {
                    Code = 0,
                    Message = "没有配置可同步的商场V3"
                };
            }
            var syncList = new List<ConfigDataInfo>();
            try
            {
                syncList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ConfigDataInfo>>(mallConfigRes.Data.ConfigValue);
            }
            catch (Exception)
            {

                return new ResponseModel()
                {
                    Code = 0,
                    Message = "研发配置格式不正确V3"
                };
            }
            if (syncList == null || syncList.Count <= 0)
            {

                return new ResponseModel()
                {
                    Code = 0,
                    Message = "没有可同步的商场V3"
                };
            }
            #endregion
            foreach (var syncItem in syncList)
            {
                #region 计算时间
                var endTime = DateTime.Now.AddDays(-1);
                var startTime = DateTime.Now.AddDays(-61);
                if (startTime < syncItem.MallTime)
                {
                    startTime = syncItem.MallTime;
                }
                #endregion
                await SyncSalesDataV3JobByTime(new SyncSalesDataRequest()
                {
                    Mallid = syncItem.MallID,
                    V_Mktid = syncItem.V_Mktid,
                    StartTime = startTime,
                    EndTime = endTime
                });
            }
            return new ResponseModel();
        }
        /// <summary>
        /// 给定特定的区间同步数据
        /// </summary>
        /// <returns></returns>
        public static async Task<ResponseModel> SyncSalesDataV3JobByTime(SyncSalesDataRequest request)
        {
            var _ = Task.Run(async () =>
              {
                  #region 判断是否配置BI接口
                  var config = await biRequestConfigRepo.GetConfigByAPIKey(request.Mallid, "SalesDataV2");
                  if (config == null)
                  {
                      await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                      {
                          Type = 4,
                          TypeName = "恒泰集团-销售数据上报V3",
                          Exception = $"【{request.Mallid}】未配置【SalesDataV2】BI接口"
                      });
                  }
                  #endregion
                  else
                  {
                      var timeDatas = GetTimeDataV3(request.StartTime, request.EndTime);
                      foreach (var item in timeDatas)
                      {
                          await SyncSalesDataV3(item, config, request.V_Mktid);
                      }
                  }
              });
            return new ResponseModel() { };
        }
        /// <summary>
        /// 销售数据上报
        /// 2022-09-14 caoxiaokang 使用BI2.0的事件ID计算MD5_16作为流水号，替换Redis的List(流水号)为HashSet(流水号)，且数据为本次更新后的数据。
        /// </summary>
        /// <param name="TimeData"></param>
        /// <param name="config"></param>
        /// <param name="V_Mktid"></param>
        /// <returns></returns>
        private static async Task SyncSalesDataV3(Tuple<DateTime, DateTime> TimeData, Entity.BI.BIRequestConfig config, string V_Mktid)
        {
            var biRequest = new BIRequest()
            {
                Action = config.Action,
                APIType = config.APIType,
                APIKey = config.APIKey,
                ProjectId = config.ProjectId,
                APIId = config.APIID,
                SelectedGroups = null,
                StartDate = TimeData.Item1.ToString("yyyy-MM-dd"),
                EndDate = TimeData.Item2.ToString("yyyy-MM-dd")
            };
            var salesDataList = await BIService.BIAPI_New<SalesDataInfoV3>(biRequest);
            if (salesDataList == null || salesDataList.Count <= 0)
            {
                await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                {
                    Type = 4,
                    TypeName = "恒泰集团-销售数据上报V3",
                    Exception = $"【{config.MallID}】未查询到销售数据；请求值：{Newtonsoft.Json.JsonConvert.SerializeObject(biRequest)}"
                });
                return;
            }
            string redisKey = $"HengTaiSyncSalesData:SyncSalesDataV3_{config.MallID}";
            redisKey = $"{redisKey}_{TimeData.Item1.Year}_{TimeData.Item1.Month}";
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<HashSet<string>>(redisKey);
            if (redisModel == null)
            {
                redisModel = new HashSet<string>();
            }
            var existsList = new HashSet<string>();
            await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
            {
                Type = 4,
                TypeName = "恒泰集团-销售数据上报数量V3",
                Exception = $"【{config.MallID}】:一共上报{salesDataList.Count}条数据"
            });
            foreach (var item in salesDataList)
            {
                try
                {
                    if (item.approve_number_sum_1011 <= 0)
                    {
                        continue;
                    }
                    if (item.approve_payment_sum_1011 < 0)
                    {
                        continue;
                    }
                    var num = 0;
                    var isSuccess = false;
                    string v_supid = "";
                    string v_storeid = "";
                    string v_goodsid = "";
                    if (string.IsNullOrEmpty(item._shop_code_dim) || item._shop_code_dim == "-")
                    {
                        await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                        {
                            Type = 4,
                            TypeName = "恒泰集团-销售数据上报V3-数据上报",
                            Exception = $"【{config.MallID}】；请求值：{Newtonsoft.Json.JsonConvert.SerializeObject(item)}；结果值：上报失败，没有店铺编号(店铺)"
                        });
                        continue;
                    }
                    if (!string.IsNullOrEmpty(item._shop_code_dim))
                    {
                        var v_supids = item._shop_code_dim.Split(',');
                        if (v_supids.Length == 4)
                        {
                            v_storeid = v_supids[0];
                            v_supid = v_supids[1];
                            v_goodsid = v_supids[2];
                        }
                    }
                    //string v_billnum = DesUtil.MD5EncryptTo16($"{item.time_dim.ToString("yyyy-MM-dd HH:mm:ss")},{item.payment_method_dim},{item._shop_id_dim},{item.approve_payment_dim}");
                    string v_billnum = DesUtil.MD5EncryptTo16(item.event_id_dim);
                    string v_obillnum = "";
                    if (redisModel.Contains(v_billnum))
                    {
                        existsList.Add(v_billnum);
                        continue;
                    }
                    double v_price = item.approve_number_sum_1011 != 0 ? (item.approve_payment_sum_1011 / item.approve_number_sum_1011).ToString("F2").ToDouble() : 0;
                    var v_item = new
                    {
                        v_mktid = V_Mktid,
                        v_storeid = v_storeid,
                        v_supid = v_supid,
                        v_posid = V_Mktid,
                        v_billnum = v_billnum,
                        v_billdate = item.time_dim.ToString("yyyy/MM/ddHH:mm:ss"),
                        v_billtype = item.approve_payment_sum_1011 <= 0 ? "4" : "1",
                        v_goodsid = v_goodsid,
                        v_price = v_price,
                        v_num = item.approve_number_sum_1011,
                        v_amount = (decimal.Parse(v_price.ToString()) * decimal.Parse(item.approve_number_sum_1011.ToString())).ToString("F2").ToDouble(),
                        v_paycode = GetPaycode(item.payment_method_dim),
                        v_oposid = item.approve_number_sum_1011 <= 0 ? V_Mktid : "",
                        v_obillnum = v_obillnum
                    };
                    do
                    {
                        var result = await MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                        {
                            MallID = config.MallID == 10296 ? 10451 : config.MallID,
                            Args = new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(v_item) },
                            Method = "SyncSalesDataV2"
                        });
                        if (result.Code != 1)
                        {
                            if (result.Message == $"1.0->交易流水号在铺位[{v_storeid}]中已经使用!请检查!")
                            {
                                isSuccess = true;
                                redisModel.Add(v_billnum);
                                existsList.Add(v_billnum);
                            }
                            await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                            {
                                Type = 4,
                                TypeName = "恒泰集团-销售数据上报V3",
                                Exception = $"【{config.MallID}】；请求值：{Newtonsoft.Json.JsonConvert.SerializeObject(v_item)}；结果值：{result.Message}"
                            });
                        }
                        else
                        {
                            isSuccess = true;
                            redisModel.Add(v_billnum);
                            existsList.Add(v_billnum);
                        }
                        num++;
                    } while (!isSuccess && num < 3);
                }
                catch (Exception ex)
                {
                    await commonService.AddExLog(new ContractModel.Logs.ExceptionLogRequest()
                    {
                        Type = 4,
                        TypeName = "恒泰集团-销售数据上报V3",
                        Exception = $"【{config.MallID}】；BI数据：{Newtonsoft.Json.JsonConvert.SerializeObject(item)}；错误原因：{ex.Message}"
                    });
                }

            }
            //await RedisServiceClient.CacheInstance.SetAsync<HashSet<string>>(redisKey, redisModel);
            //替换缓存为新的已存在ID，预期为60天数据，终止无限增长
            await RedisServiceClient.CacheInstance.SetAsync<HashSet<string>>(redisKey, existsList);
        }
        /// <summary>
        /// 获取以月为单位的两个时间段
        /// </summary>
        /// <returns></returns>
        public static List<Tuple<DateTime, DateTime>> GetTimeDataV3(DateTime StartTime, DateTime EndTime)
        {
            var timeData = new List<Tuple<DateTime, DateTime>>();
            var startYear = StartTime.Year;//开始时间的年
            var endYear = EndTime.Year;//结束时间的年
            if (startYear == endYear)
            {
                return GetGetTimeDataBySameYearV3(StartTime, EndTime);
            }
            for (int year = startYear; year <= endYear; year++)
            {
                if (year == startYear) //跟开始时间同年
                {
                    timeData.AddRange(GetGetTimeDataBySameYearV3(StartTime, DateTime.Parse($"{year}-12-31")));
                }
                else if (year == endYear)  //跟结束时间同年
                {
                    timeData.AddRange(GetGetTimeDataBySameYearV3(DateTime.Parse($"{year}-01-01"), EndTime));
                }
                else
                {
                    timeData.AddRange(GetGetTimeDataBySameYearV3(DateTime.Parse($"{year}-01-01"), DateTime.Parse($"{year}-12-31")));
                }
            }
            return timeData;
        }

        public static List<Tuple<DateTime, DateTime>> GetGetTimeDataBySameYearV3(DateTime StartTime, DateTime EndTime)
        {
            var timeData = new List<Tuple<DateTime, DateTime>>();
            var startMonth = StartTime.Month;//开始时间的月
            var endMonth = EndTime.Month;//结束时间的月
            var year = StartTime.Year;//开始时间的年
            if (startMonth == endMonth)  //开始月份等于结束月份
            {
                timeData.Add(new Tuple<DateTime, DateTime>(StartTime, EndTime));
            }
            else
            {
                for (int month = startMonth; month <= endMonth; month++)
                {
                    DateTime d1 = new DateTime(year, month, 1);
                    DateTime d2 = d1.AddMonths(1).AddDays(-1);
                    if (month == startMonth) //跟开始时间同月
                    {
                        timeData.Add(new Tuple<DateTime, DateTime>(StartTime, d2));
                    }
                    else if (month == endMonth)  //跟结束时间同年
                    {
                        timeData.Add(new Tuple<DateTime, DateTime>(d1, EndTime));
                    }
                    else
                    {
                        timeData.Add(new Tuple<DateTime, DateTime>(d1, d2));
                    }
                }
            }
            return timeData;
        }

        #endregion
    }
}
