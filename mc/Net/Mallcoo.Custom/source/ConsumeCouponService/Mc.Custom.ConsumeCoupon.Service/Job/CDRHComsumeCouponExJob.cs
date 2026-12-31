using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ConsumeCoupon.Service.ContractModel;
using Mc.Custom.ConsumeCoupon.Service.Util;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.MP.Business;
using Newtonsoft.Json;
using Quartz;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ConsumeCoupon.Service.Job
{
    /// <summary>
    /// 成都仁恒置地 核账发券信息-读取配置导入指定时间段数据
    /// 10分钟一次
    /// </summary>
    public class CDRHComsumeCouponExJob : IJob
    {
        const long exMallID = 10923L;
        const string MallExConfigKey = "CustomService_ComsumeCouponStatisticsEx";
        const long logMallID = 10924L;
        const string MallExConfigLogKey = "CustomService_ComsumeCouponStatisticsEx_Log";
        public void Execute(IJobExecutionContext context)
        {
            ExecuteAsync(context).Wait();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            bool isRun = false;
            try
            {
                //读取扩展配置
                var exConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                {
                    MallID = exMallID,
                    ConfigKey = MallExConfigKey
                });
                if (exConfig.Code != 1)
                {
                    //无配置则忽略
                    //Mc.Util.LocalLog.GetInstance.LogInfo("未配置消费核账发券");
                    return;
                }
                var configs = new List<CDRHComsumeCouponExJobConfigModel>();
                //配置错误则忽略
                try
                {
                    configs = JsonConvert.DeserializeObject<List<CDRHComsumeCouponExJobConfigModel>>(exConfig.Data.ConfigValue);
                }
                catch
                {
                    //Mc.Util.LocalLog.GetInstance.LogInfo($"非常规模式配置错误，终止");
                    return;
                }
                if (configs.Count > 0)
                {
                    isRun = true;
                    Mc.Util.LocalLog.GetInstance.LogInfo($"开始统计消费信息-非常规模式");
                }
                foreach (var config in configs)
                {
                    ////预发布环境不处理数据
                    //if (Config.EnvironmentType == "1")
                    //{
                    //    return;
                    //}
                    //debug
                    //await BuildCDRHConsume(mallId, new DateTime(2019, 03, 01), DateTime.Now);
                    //#if DEBUG
                    //                    await BuildCDRHConsume(mallId, new DateTime(2019, 03, 27), DateTime.Now);
                    //#else
                    //在指定时间则运行
                    if (config.JobRunTime.ToString("yyyy-MM-dd HH:mm") == DateTime.Now.ToString("yyyy-MM-dd HH:mm"))
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo($"非常规模式-{config.MallID}");

                        await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                        {
                            MallID = logMallID,
                            ConfigKey = $"{MallExConfigLogKey}_非常规模式-{config.MallID}",
                        });

                        try
                        {
                            for (DateTime thisTime = config.StartTime; thisTime < config.EndTime; thisTime = thisTime.AddDays(1))
                            {
                                DateTime _startTime = thisTime;
                                DateTime _endTime = thisTime.AddDays(1);
                                if (_endTime > config.EndTime)
                                {
                                    _endTime = config.EndTime;
                                }
                                var resAStr = await CDRHComsumeCouponJob.BuildConsumeSendCouponData(config.MallID, _startTime, _endTime);
                                await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                                {
                                    MallID = logMallID,
                                    ConfigKey = $"{MallExConfigLogKey}_{thisTime.ToString("yyyyMMdd")}_{resAStr}",
                                });
                            }
                        }
                        catch (Exception ex)
                        {
                            await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                            {
                                MallID = logMallID,
                                ConfigKey = $"{MallExConfigLogKey}_{ex.Message}_{ex.StackTrace}",
                            });
                        }

                        return;


                        //if (config.TagMallID != 0)
                        //{
                        //    Mc.Util.LocalLog.GetInstance.LogInfo($"非常规模式-存储到-{config.MallID}");
                        //    await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                        //    {
                        //        MallID = exMallID,
                        //        ConfigKey = $"{MallExConfigLogKey}_非常规模式-存储到-{config.MallID}",
                        //    });
                        //    await CopyData(config.MallID, config.TagMallID, config.StartTime, config.EndTime);
                        //}
                        //else
                        //{
                        //    Mc.Util.LocalLog.GetInstance.LogInfo($"非常规模式-刷新{config.MallID}");
                        //    await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                        //    {
                        //        MallID = exMallID,
                        //        ConfigKey = $"{MallExConfigLogKey}_非常规模式-刷新{config.MallID}",
                        //    });
                        //    for (var startTime = config.StartTime; startTime < config.EndTime; startTime = startTime.AddDays(1))
                        //    {
                        //        DateTime _endTime = startTime.AddDays(1);
                        //        if (_endTime > config.EndTime)
                        //        {
                        //            _endTime = config.EndTime;
                        //        }
                        //        var resStr = await CDRHComsumeCouponJob.ReflushCDRHConsume(config.MallID, startTime, _endTime);
                        //        await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                        //        {
                        //            MallID = exMallID,
                        //            ConfigKey = $"{MallExConfigLogKey}_{resStr}",
                        //        });
                        //    }
                        //}
                    }
                    //#endif
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError("手动统计错误", ex);
                await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                {
                    MallID = logMallID,
                    ConfigKey = $"{MallExConfigLogKey}_{ex.Message}_{ex.StackTrace}",
                });
            }
            finally
            {
                if (isRun)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo($"统计结束-非常规模式{Environment.NewLine}");
                }
            }
        }


        //private async Task UpdateCoupon(long mallId, DateTime startTime, DateTime endTime, string type = "")
        //{
        //    Mc.Util.LocalLog.GetInstance.LogInfo($"开始统计商场{mallId}");
        //    int pageIndex = 1;
        //    int pageSize = 1000;
        //    //循环处理

        //    var allConsumeList = new List<Mc.Consume.Service.ContractModel.ConsumeHistoryModel>();

        //    //bool isOver = false;
        //    //当前请求是否为重试操作
        //    bool isReTry = false;
        //    long pageCount = 1;
        //    long consumeCount = 0;
        //    do
        //    {
        //        //查询消费记录
        //        var res = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(new Consume.Service.ContractModel.GetConsumeListRequest()
        //        {
        //            MallID = mallId,
        //            PageIndex = pageIndex,
        //            PageSize = pageSize,
        //            ConsumeStartTime = startTime,
        //            ConsumeEndTime = endTime
        //        });
        //        if (res.Code == 1)
        //        {
        //            //无消费记录
        //            if (res.Data.Count == 0)
        //            {
        //                Mc.Util.LocalLog.GetInstance.LogInfo("无消费记录");
        //                return;
        //            }
        //            if (pageCount == 1)
        //            {
        //                consumeCount = res.Data.Count;
        //                pageCount = (res.Data.Count / (pageSize - 1)) + 1;
        //            }
        //            allConsumeList.AddRange(res.Data.consumeHistoryList);
        //            pageIndex++;
        //        }
        //        else
        //        {
        //            if (isReTry == true)
        //            {
        //                isReTry = false;
        //                pageIndex++;
        //            }
        //            else
        //            {
        //                Mc.Util.LocalLog.GetInstance.LogInfo($"查询消费记录失败：{res.Code},{res.Message}");
        //            }
        //            isReTry = true;
        //        }
        //    }
        //    while (pageIndex <= pageCount);
        //    Mc.Util.LocalLog.GetInstance.LogInfo($"消费记录：{consumeCount}");

        //    //未取出全部数据则退出
        //    if (consumeCount != allConsumeList.Count)
        //    {
        //        Mc.Util.LocalLog.GetInstance.LogInfo($"未取出全部消费记录，终止");
        //        return;
        //    }

        //    //内部交易单号
        //    var requestData = new { mallID = mallId, tradeIDs = allConsumeList.Select(o => o.TradeID).ToArray() };

        //    var biConsumeListResult = new Mc.Custom.ConsumeCoupon.Service.ContractModel.BIConsumeList();
        //    //HttpWebRequest模式
        //    HttpWebRequest request = WebRequest.Create(Config.BIApiUrl + "Query/GetBatchOrderSendRes") as HttpWebRequest;
        //    request.Method = "POST";
        //    request.ContentType = "application/json; charset=utf-8";
        //    using (StreamWriter sw = new StreamWriter(request.GetRequestStream()))
        //    {
        //        sw.Write(JsonConvert.SerializeObject(requestData));
        //    }
        //    HttpWebResponse response = request.GetResponse() as HttpWebResponse;
        //    using (StreamReader sr = new StreamReader(response.GetResponseStream()))
        //    {
        //        string responseString = sr.ReadToEnd();
        //        biConsumeListResult = Newtonsoft.Json.JsonConvert.DeserializeObject<BIConsumeList>(responseString);
        //        if (biConsumeListResult.code != 1)
        //        {
        //            Mc.Util.LocalLog.GetInstance.LogInfo($"BI查券失败：{biConsumeListResult.code},{biConsumeListResult.msg}");
        //            return;
        //        }
        //    }
        //    if (biConsumeListResult.result == null)
        //    {
        //        biConsumeListResult.result = new List<BIConsumeListItem>();
        //    }
        //    Mc.Util.LocalLog.GetInstance.LogInfo($"BI查券：{biConsumeListResult.result.Count}");
        //    if (biConsumeListResult.result.Count == 0)
        //    {
        //        Mc.Util.LocalLog.GetInstance.LogInfo("无记录，终止");
        //        return;
        //    }

        //    //整理BusinessID
        //    var tradeIDBusinessIDsDic = new Dictionary<string, HashSet<string>>();
        //    var AllBusinessIDs = new HashSet<string>();
        //    foreach (var item in biConsumeListResult.result)
        //    {
        //        if (!tradeIDBusinessIDsDic.ContainsKey(item.TradeID))
        //        {
        //            tradeIDBusinessIDsDic[item.TradeID] = new HashSet<string>();
        //        }
        //        tradeIDBusinessIDsDic[item.TradeID].Add(item.BussinessID);
        //        AllBusinessIDs.Add(item.BussinessID);
        //    }
        //    //
        //    //Dictionary<string, List<string>> biConsumeDic = new Dictionary<string, List<string>>();
        //    //foreach (var item in biConsumeListResult.result)
        //    //{
        //    //    if (biConsumeDic.ContainsKey(item.TradeID))
        //    //    {
        //    //        biConsumeDic[item.TradeID].Add(item.BussinessID);
        //    //    }
        //    //}
        //    //使用BusinessID获取券信息
        //    var businessCouponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
        //    {
        //        MallID = mallId,
        //        BusinessIDList = AllBusinessIDs.ToList()
        //    });
        //    if (businessCouponList.Code != Coupon.API.ClientCode.APIClientCode.Success)
        //    {
        //        Mc.Util.LocalLog.GetInstance.LogInfo($"卡券Service失败：{businessCouponList.Code},{businessCouponList.Message}");
        //        return;
        //    }
        //    if (businessCouponList.Data.GetCouponListByBusinessIDsDic == null)
        //    {
        //        businessCouponList.Data.GetCouponListByBusinessIDsDic = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();
        //    }
        //    Mc.Util.LocalLog.GetInstance.LogInfo($"卡券Service：{businessCouponList.Data.GetCouponListByBusinessIDsDic.Count}");
        //    //<内部订单ID，券列表>
        //    Dictionary<string, List<GetCouponListByBusinessIDs_Out>> consumeCouponDic = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();
        //    foreach (var item in tradeIDBusinessIDsDic)
        //    {
        //        if (!consumeCouponDic.ContainsKey(item.Key))
        //        {
        //            consumeCouponDic.Add(item.Key, new List<GetCouponListByBusinessIDs_Out>());
        //        }
        //        foreach (var bid in item.Value)
        //        {
        //            consumeCouponDic[item.Key].AddRange(businessCouponList.Data.GetCouponListByBusinessIDsDic[bid]);
        //        }
        //    }


        //    //券规则Ids
        //    var couponRuleIds = new HashSet<long>();
        //    foreach (var item in businessCouponList.Data.GetCouponListByBusinessIDsDic.Values)
        //    {
        //        foreach (var item2 in item)
        //        {
        //            if (!couponRuleIds.Contains(item2.CouponRuleID))
        //            {
        //                couponRuleIds.Add(item2.CouponRuleID);
        //            }
        //        }
        //    }

        //    //券规则信息
        //    var couponRules = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new GetCouponRuleListParam()
        //    {
        //        GetCouponRuleInList = couponRuleIds.Select(o => new GetCouponRuleList_In() { CVRID = o }).ToList()
        //    });
        //    if (couponRules.Code != Coupon.API.ClientCode.APIClientCode.Success)
        //    {
        //        Mc.Util.LocalLog.GetInstance.LogInfo($"券规则查询失败：{couponRules.Code},{couponRules.Message}");
        //    }
        //    if (couponRules.Data.GetCouponRuleOutList == null)
        //    {
        //        couponRules.Data.GetCouponRuleOutList = new List<GetCouponRuleList_Out>();
        //    }
        //    Mc.Util.LocalLog.GetInstance.LogInfo($"券规则：{couponRules.Data.GetCouponRuleOutList.Count}");
        //    var couponRuleDic = couponRules.Data.GetCouponRuleOutList.ToDictionary(o => o.ID, p => p);
        //    foreach (var item in allConsumeList)
        //    {
        //        //通过内部订单ID获取券
        //        if (consumeCouponDic.ContainsKey(item.TradeID))
        //        {
        //            var coupons = consumeCouponDic[item.TradeID];
        //            //var consumeCouponInfos = coupons.Select(o => new ConsumeCouponInfo()
        //            //{
        //            //    MallID = mallId,
        //            //    TradeSerialNo = item.TradeSerialNo,
        //            //    UID = item.UserID,
        //            //    Mobile = item.Mobile,
        //            //    CardNo = item.CardNo,
        //            //    ShopID = item.ShopID,
        //            //    ShopName = item.ShopName,
        //            //    TradeAmount = item.Amount,
        //            //    TradeTime = item.TradeTime,
        //            //    CouponID = o.CouponID,
        //            //    CouponName = o.Name,
        //            //    Deductible = couponRuleDic[o.CouponRuleID].Deductible,
        //            //    CouponAmount = couponRuleDic[o.CouponRuleID].ReduceMoney,
        //            //    CouponStatus = (int)o.UseState
        //            //});
        //            ////更新数据库

        //            for (int i = 0; i < coupons.Count; i++)
        //            {
        //                var coupon = coupons[i];
        //                await ConsumeCouponBusiness.UpdateOneAsync(new ConsumeCouponInfo()
        //                {
        //                    MallID = mallId,
        //                    TradeSerialNo = item.TradeSerialNo,
        //                    UID = item.UserID,
        //                    Mobile = item.Mobile,
        //                    CardNo = item.CardNo,
        //                    ShopID = item.ShopID,
        //                    ShopName = item.ShopName,
        //                    TradeAmount = item.Amount,
        //                    TradeTime = item.TradeTime,
        //                    CouponID = coupon.CouponID,
        //                    CouponName = coupon.Name,
        //                    Deductible = couponRuleDic[coupon.CouponRuleID].Deductible,
        //                    CouponAmount = couponRuleDic[coupon.CouponRuleID].ReduceMoney,
        //                    CouponStatus = (int)coupon.UseState
        //                });
        //            }
        //        }
        //    }


        //    Mc.Util.LocalLog.GetInstance.LogInfo($"已处理并更新商场 {mallId} 下的 {allConsumeList.Count} 条发券消费记录，发券业务：{AllBusinessIDs.Count}");
        //}


        private async Task CopyData(long mallId, long tagMallId, DateTime startTime, DateTime endTime)
        {
            Mc.Util.LocalLog.GetInstance.LogInfo($"开始统计商场{mallId}");
            int pageIndex = 1;
            int pageSize = 1000;
            //循环处理

            var allConsumeList = new List<Mc.Consume.Service.ContractModel.ConsumeHistoryModel>();

            //bool isOver = false;
            //当前请求是否为重试操作
            bool isReTry = false;
            long pageCount = 1;
            long consumeCount = 0;
            do
            {
                //查询消费记录
                var res = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(new Consume.Service.ContractModel.GetConsumeListRequest()
                {
                    MallID = mallId,
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                    ConsumeStartTime = startTime,
                    ConsumeEndTime = endTime
                });
                if (res.Code == 1)
                {
                    //无消费记录
                    if (res.Data.Count == 0)
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo("无消费记录");
                        return;
                    }
                    if (pageCount == 1)
                    {
                        consumeCount = res.Data.Count;
                        pageCount = (res.Data.Count / (pageSize - 1)) + 1;
                    }
                    allConsumeList.AddRange(res.Data.consumeHistoryList);
                    pageIndex++;
                }
                else
                {
                    if (isReTry == true)
                    {
                        isReTry = false;
                        pageIndex++;
                    }
                    else
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo($"查询消费记录失败：{res.Code},{res.Message}");
                    }
                    isReTry = true;
                }
            }
            while (pageIndex <= pageCount);
            Mc.Util.LocalLog.GetInstance.LogInfo($"消费记录：{consumeCount}");

            //未取出全部数据则退出
            if (consumeCount != allConsumeList.Count)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"未取出全部消费记录，终止");
                return;
            }

            //内部交易单号
            var requestData = new { mallID = mallId, tradeIDs = allConsumeList.Select(o => o.TradeID).ToArray() };

            var biConsumeListResult = new Mc.Custom.ConsumeCoupon.Service.ContractModel.BIConsumeList();
            //HttpWebRequest模式
            HttpWebRequest request = WebRequest.Create(Config.BIApiUrl + "Query/GetBatchOrderSendRes") as HttpWebRequest;
            request.Method = "POST";
            request.ContentType = "application/json; charset=utf-8";
            using (StreamWriter sw = new StreamWriter(request.GetRequestStream()))
            {
                sw.Write(JsonConvert.SerializeObject(requestData));
            }
            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            using (StreamReader sr = new StreamReader(response.GetResponseStream()))
            {
                string responseString = sr.ReadToEnd();
                biConsumeListResult = Newtonsoft.Json.JsonConvert.DeserializeObject<BIConsumeList>(responseString);
                if (biConsumeListResult.code != 1)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo($"BI查券失败：{biConsumeListResult.code},{biConsumeListResult.msg}");
                    return;
                }
            }
            if (biConsumeListResult.result == null)
            {
                biConsumeListResult.result = new List<BIConsumeListItem>();
            }
            Mc.Util.LocalLog.GetInstance.LogInfo($"BI查券：{biConsumeListResult.result.Count}");
            if (biConsumeListResult.result.Count == 0)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo("无记录，终止");
                return;
            }

            //整理BusinessID
            var tradeIDBusinessIDsDic = new Dictionary<string, HashSet<string>>();
            var AllBusinessIDs = new HashSet<string>();
            foreach (var item in biConsumeListResult.result)
            {
                if (!tradeIDBusinessIDsDic.ContainsKey(item.TradeID))
                {
                    tradeIDBusinessIDsDic[item.TradeID] = new HashSet<string>();
                }
                tradeIDBusinessIDsDic[item.TradeID].Add(item.BussinessID);
                AllBusinessIDs.Add(item.BussinessID);
            }
            //
            //Dictionary<string, List<string>> biConsumeDic = new Dictionary<string, List<string>>();
            //foreach (var item in biConsumeListResult.result)
            //{
            //    if (biConsumeDic.ContainsKey(item.TradeID))
            //    {
            //        biConsumeDic[item.TradeID].Add(item.BussinessID);
            //    }
            //}
            //使用BusinessID获取券信息
            var businessCouponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
            {
                MallID = mallId,
                BusinessIDList = AllBusinessIDs.ToList()
            });
            if (businessCouponList.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"卡券Service失败：{businessCouponList.Code},{businessCouponList.Message}");
                return;
            }
            if (businessCouponList.Data.GetCouponListByBusinessIDsDic == null)
            {
                businessCouponList.Data.GetCouponListByBusinessIDsDic = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();
            }
            Mc.Util.LocalLog.GetInstance.LogInfo($"卡券Service：{businessCouponList.Data.GetCouponListByBusinessIDsDic.Count}");
            //<内部订单ID，券列表>
            Dictionary<string, List<GetCouponListByBusinessIDs_Out>> consumeCouponDic = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();
            foreach (var item in tradeIDBusinessIDsDic)
            {
                if (!consumeCouponDic.ContainsKey(item.Key))
                {
                    consumeCouponDic.Add(item.Key, new List<GetCouponListByBusinessIDs_Out>());
                }
                foreach (var bid in item.Value)
                {
                    consumeCouponDic[item.Key].AddRange(businessCouponList.Data.GetCouponListByBusinessIDsDic[bid]);
                }
            }


            //券规则Ids
            var couponRuleIds = new HashSet<long>();
            foreach (var item in businessCouponList.Data.GetCouponListByBusinessIDsDic.Values)
            {
                foreach (var item2 in item)
                {
                    if (!couponRuleIds.Contains(item2.CouponRuleID))
                    {
                        couponRuleIds.Add(item2.CouponRuleID);
                    }
                }
            }

            //券规则信息
            var couponRules = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new GetCouponRuleListParam()
            {
                GetCouponRuleInList = couponRuleIds.Select(o => new GetCouponRuleList_In() { CVRID = o }).ToList()
            });
            if (couponRules.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"券规则查询失败：{couponRules.Code},{couponRules.Message}");
            }
            if (couponRules.Data.GetCouponRuleOutList == null)
            {
                couponRules.Data.GetCouponRuleOutList = new List<GetCouponRuleList_Out>();
            }
            Mc.Util.LocalLog.GetInstance.LogInfo($"券规则：{couponRules.Data.GetCouponRuleOutList.Count}");
            var couponRuleDic = couponRules.Data.GetCouponRuleOutList.ToDictionary(o => o.ID, p => p);
            foreach (var item in allConsumeList)
            {
                //通过内部订单ID获取券
                if (consumeCouponDic.ContainsKey(item.TradeID))
                {
                    var coupons = consumeCouponDic[item.TradeID];
                    //var consumeCouponInfos = coupons.Select(o => new ConsumeCouponInfo()
                    //{
                    //    MallID = mallId,
                    //    TradeSerialNo = item.TradeSerialNo,
                    //    UID = item.UserID,
                    //    Mobile = item.Mobile,
                    //    CardNo = item.CardNo,
                    //    ShopID = item.ShopID,
                    //    ShopName = item.ShopName,
                    //    TradeAmount = item.Amount,
                    //    TradeTime = item.TradeTime,
                    //    CouponID = o.CouponID,
                    //    CouponName = o.Name,
                    //    Deductible = couponRuleDic[o.CouponRuleID].Deductible,
                    //    CouponAmount = couponRuleDic[o.CouponRuleID].ReduceMoney,
                    //    CouponStatus = (int)o.UseState
                    //});
                    //更新数据库
                    for (int i = 0; i < coupons.Count; i++)
                    {
                        var coupon = coupons[i];
                        var consumeCoupon = new ConsumeCouponInfo()
                        {
                            MallID = tagMallId,
                            TradeSerialNo = item.TradeSerialNo,
                            UID = item.UserID,
                            Mobile = item.Mobile,
                            CardNo = item.CardNo,
                            ShopID = item.ShopID,
                            ShopName = item.ShopName,
                            TradeAmount = item.Amount,
                            TradeTime = item.TradeTime,
                            CouponID = coupon.CouponID,
                            CouponName = coupon.Name,
                            Deductible = couponRuleDic[coupon.CouponRuleID].Deductible,
                            CouponAmount = couponRuleDic[coupon.CouponRuleID].ReduceMoney,
                            CouponStatus = (int)coupon.UseState
                        };
                        var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new CouponByIDOrVCodeParam()
                        {
                            MallID = mallId,
                            CouponID = coupon.CouponID,
                        });
                        if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            consumeCoupon.VCode = couponRes.Data.VCode;
                        }
                        await ConsumeCouponBusiness.AddAsync(consumeCoupon);
                    }
                }
            }


            Mc.Util.LocalLog.GetInstance.LogInfo($"已处理并更新商场 {mallId} 下的 {allConsumeList.Count} 条发券消费记录，发券业务：{AllBusinessIDs.Count}");
        }
    }

    public class CDRHComsumeCouponExJobConfigModel
    {
        public long MallID { get; set; }
        public long TagMallID { get; set; }
        /// <summary>
        /// 执行任务的时间
        /// </summary>
        public DateTime JobRunTime { get; set; }
        /// <summary>
        /// 数据的开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 数据的结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
    }
}
