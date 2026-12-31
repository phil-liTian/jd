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
    /// 成都仁恒置地 核账发券信息
    /// </summary>
    public class CDRHComsumeCouponJob : IJob
    {
        const long exMallID = 10923L;
        const string MallExConfigKey = "CustomService_ComsumeCouponStatistics";
        const string MallExConfigKey_Reflush = "CustomService_ComsumeCouponStatistics_Reflush";
        public void Execute(IJobExecutionContext context)
        {
            ExecuteAsync(context).Wait();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            try
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"开始统计消费信息");
                var tagTime = DateTime.Now.AddDays(-1);
                var startTime = new DateTime(tagTime.Year, tagTime.Month, tagTime.Day, 0, 0, 0);
                var endTime = startTime.AddDays(1);
                //读取扩展配置
                var exConfig = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                {
                    MallID = exMallID,
                    ConfigKey = MallExConfigKey
                });
                if (exConfig.Code != 1)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo("未配置消费核账发券");
                    return;
                }
                var mallIds = exConfig.Data.ConfigValue.Split(',').Select(o => long.Parse(o)).ToArray();

                var exConfig_Reflush = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest()
                {
                    MallID = exMallID,
                    ConfigKey = MallExConfigKey_Reflush
                });

                foreach (var mallId in mallIds)
                {
                    ////预发布环境不处理数据
                    //if (Config.EnvironmentType == "1")
                    //{
                    //    return;
                    //}
                    //debug
                    //await BuildCDRHConsume(mallId, new DateTime(2019, 03, 01), DateTime.Now);
                    //#if DEBUG
                    //await BuildCDRHConsume(mallId, new DateTime(2019, 03, 27), DateTime.Now);
                    //#else
                    //await BuildCDRHConsume(mallId, startTime, endTime);
                    await BuildConsumeSendCouponData(mallId, startTime, endTime);

                    //刷新数据
                    if (exConfig_Reflush.Code == 1 && exConfig_Reflush.Data != null && (!string.IsNullOrEmpty(exConfig_Reflush.Data.ConfigValue)))
                    {
                        var reflushConfig = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.CDRH.CDRHComsumeCouponReflushConfigModel>(exConfig_Reflush.Data.ConfigValue);
                        if (DateTime.Now.Date == reflushConfig.RunData.Date)
                        {
                            //按天刷新
                            for (DateTime reflushStartTime = reflushConfig.StartTime; reflushStartTime < reflushConfig.EndTime; reflushStartTime = reflushStartTime.AddDays(1))
                            {
                                Mc.Util.LocalLog.GetInstance.LogInfo($"统计时间-{reflushStartTime}-{reflushStartTime.AddDays(1)}");
                                //await ReflushCDRHConsume(reflushConfig.MallID, reflushStartTime, reflushStartTime.AddDays(1));
                                await BuildConsumeSendCouponData(reflushConfig.MallID, reflushStartTime, reflushStartTime.AddDays(1));
                            }
                            //修改配置
                            await MallExtentionConfigBusiness.RemoveConfig(MallExConfigKey_Reflush, exMallID, 0, "消费发券统计服务");
                        }
                    }
                    //#endif
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo(ex.ToString());
            }
            finally
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"统计结束{Environment.NewLine}");
            }
        }

        public async static Task BuildCDRHConsume(long mallId, DateTime startTime, DateTime endTime)
        {
            Mc.Util.LocalLog.GetInstance.LogInfo($"开始统计商场{mallId}");
            int pageIndex = 1;
            int pageSize = 100;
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
                        pageCount = ((res.Data.Count - 1) / pageSize) + 1;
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
            //var requestData = new { mallID = mallId, tradeIDs = allConsumeList.Select(o => o.TradeID).ToArray() };
            var tradeIDs = allConsumeList.Select(o => o.TradeID).ToList();

            //分页读取
            //var biConsumeList = GetBIConsumeInfos(mallId, tradeIDs);
            var biConsumeList = await GetBatchOrderSendRes(mallId, tradeIDs);

            //var biConsumeListResult = new Mc.Custom.ConsumeCoupon.Service.ContractModel.BIConsumeList();
            ////HttpWebRequest模式
            //HttpWebRequest request = WebRequest.Create(Config.BIApiUrl + "Query/GetBatchOrderSendRes") as HttpWebRequest;
            //request.Method = "POST";
            //request.ContentType = "application/json; charset=utf-8";
            //using (StreamWriter sw = new StreamWriter(request.GetRequestStream()))
            //{
            //    sw.Write(JsonConvert.SerializeObject(requestData));
            //}
            //HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            //using (StreamReader sr = new StreamReader(response.GetResponseStream()))
            //{
            //    string responseString = sr.ReadToEnd();
            //    biConsumeListResult = Newtonsoft.Json.JsonConvert.DeserializeObject<BIConsumeList>(responseString);
            //    if (biConsumeListResult.code != 1)
            //    {
            //        Mc.Util.LocalLog.GetInstance.LogInfo($"BI查券失败：{biConsumeListResult.code},{biConsumeListResult.msg}");
            //        return;
            //    }
            //}
            //if (biConsumeListResult.result == null)
            //{
            //    biConsumeListResult.result = new List<BIConsumeListItem>();
            //}
            //Mc.Util.LocalLog.GetInstance.LogInfo($"BI查券：{biConsumeListResult.result.Count}");
            //if (biConsumeListResult.result.Count == 0)
            //{
            //    Mc.Util.LocalLog.GetInstance.LogInfo("无记录，终止");
            //    return;
            //}

            //整理BusinessID
            var tradeIDBusinessIDsDic = new Dictionary<string, HashSet<string>>();
            var AllBusinessIDs = new Dictionary<string, HashSet<string>>();
            foreach (var item in biConsumeList)
            {
                if (!tradeIDBusinessIDsDic.ContainsKey(item.TradeID))
                {
                    tradeIDBusinessIDsDic[item.TradeID] = new HashSet<string>();
                }
                tradeIDBusinessIDsDic[item.TradeID].Add(item.BussinessID);
                if (!AllBusinessIDs.ContainsKey(item.BussinessID))
                {
                    AllBusinessIDs.Add(item.BussinessID, new HashSet<string>());
                }
                AllBusinessIDs[item.BussinessID].Add(item.TradeID);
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
            if (AllBusinessIDs.Count == 0)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"无有效的BusinessId");
                return;
            }

            //<内部订单ID，券列表>
            Dictionary<string, List<GetCouponListByBusinessIDs_Out>> consumeCouponDic = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();
            //券规则Ids
            var couponRuleIds = new HashSet<long>();

            for (int i = 0; i < AllBusinessIDs.Count; i += 5)
            {
                //使用BusinessID获取券信息
                var businessCouponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
                {
                    MallID = mallId,
                    BusinessIDList = AllBusinessIDs.Keys.Skip(i).Take(5).ToList()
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
                foreach (var item in businessCouponList.Data.GetCouponListByBusinessIDsDic)
                {
                    if (AllBusinessIDs.ContainsKey(item.Key))
                    {
                        foreach (var tradeId in AllBusinessIDs[item.Key])
                        {
                            if (!consumeCouponDic.ContainsKey(tradeId))
                            {
                                consumeCouponDic.Add(tradeId, new List<GetCouponListByBusinessIDs_Out>());
                            }
                            foreach (var bcl in item.Value)
                            {
                                consumeCouponDic[tradeId].Add(bcl);
                                if (!couponRuleIds.Contains(bcl.CouponRuleID))
                                {
                                    couponRuleIds.Add(bcl.CouponRuleID);
                                }
                            }
                        }
                    }
                }
                await Task.Delay(200);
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
                    var consumeCouponInfos = coupons.Select(o => new ConsumeCouponInfo()
                    {
                        MallID = mallId,
                        TradeSerialNo = item.TradeSerialNo,
                        UID = item.UserID,
                        Mobile = item.Mobile,
                        CardNo = item.CardNo,
                        ShopID = item.ShopID,
                        ShopName = item.ShopName,
                        TradeAmount = item.Amount,
                        TradeTime = item.TradeTime,
                        CouponID = o.CouponID,
                        CouponName = o.Name,
                        VCode = o.VCode,
                        Deductible = couponRuleDic[o.CouponRuleID].Deductible,
                        CouponAmount = couponRuleDic[o.CouponRuleID].ReduceMoney,
                        CouponStatus = (int)o.UseState
                    }).ToList();
                    //获取已核销券的核销信息
                    var usedCoupons = new List<ConsumeCouponInfo>();
                    if (consumeCouponInfos != null)
                    {
                        consumeCouponInfos.ForEach((o) =>
                        {
                            if (o.CouponStatus == (int)CouponCenter.Enum.UseCouponState.Used)
                            {
                                usedCoupons.Add(o);
                            }
                        });
                    }
                    if (usedCoupons != null && usedCoupons.Count() > 0)
                    {
                        foreach (var usedCoupon in usedCoupons)
                        {
                            var usedCouponDetailRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new CouponByIDOrVCodeParam()
                            {
                                MallID = usedCoupon.MallID,
                                CouponID = usedCoupon.CouponID,
                            });
                            if (usedCouponDetailRes.Code == Coupon.API.ClientCode.APIClientCode.Success && usedCouponDetailRes.Data != null)
                            {
                                usedCoupon.VCode = usedCouponDetailRes.Data.VCode;
                                if (usedCouponDetailRes.Data.OperatorShopID == 0)
                                {
                                    usedCoupon.OperatorShopID = usedCouponDetailRes.Data.OperatorID;
                                    usedCoupon.OperatorShopName = usedCouponDetailRes.Data.OperatorName;
                                }
                                else
                                {
                                    usedCoupon.OperatorShopID = usedCouponDetailRes.Data.OperatorShopID;
                                    usedCoupon.OperatorShopName = usedCouponDetailRes.Data.OperatorShopName;
                                }
                            }
                        }
                    }
                    //写入数据库
                    await ConsumeCouponBusiness.AddListAsync(consumeCouponInfos);
                }
            }

            Mc.Util.LocalLog.GetInstance.LogInfo($"已处理商场 {mallId} 下的 {allConsumeList.Count} 条发券消费记录，发券业务：{AllBusinessIDs.Count}");
        }


        public async static Task<string> ReflushCDRHConsume(long mallId, DateTime startTime, DateTime endTime)
        {
            string markString = $"{mallId}-{startTime.ToString("yyyy_MM_dd HH;mm:ss")}-{endTime.ToString("yyyy_MM_dd HH;mm:ss")}";
            Mc.Util.LocalLog.GetInstance.LogInfo($"开始刷新数据-{markString}");
            int pageIndex = 1;
            int pageSize = 100;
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
                        return "无消费记录";
                    }
                    if (pageCount == 1)
                    {
                        consumeCount = res.Data.Count;
                        pageCount = ((res.Data.Count - 1) / pageSize) + 1;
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
                Mc.Util.LocalLog.GetInstance.LogInfo($"{markString}-未取出全部消费记录，终止");
                return $"{markString}-未取出全部消费记录，终止";
            }

            //内部交易单号
            //var requestData = new { mallID = mallId, tradeIDs = allConsumeList.Select(o => o.TradeID).ToArray() };
            var tradeIDs = allConsumeList.Select(o => o.TradeID).Distinct().ToList();

            //分页读取
            //var biConsumeList = GetBIConsumeInfos(mallId, tradeIDs);
            var biConsumeList = await GetBatchOrderSendRes(mallId, tradeIDs);


            //整理BusinessID
            var tradeIDBusinessIDsDic = new Dictionary<string, HashSet<string>>();
            var AllBusinessIDs = new Dictionary<string, HashSet<string>>();
            foreach (var item in biConsumeList)
            {
                if (!tradeIDBusinessIDsDic.ContainsKey(item.TradeID))
                {
                    tradeIDBusinessIDsDic[item.TradeID] = new HashSet<string>();
                }
                tradeIDBusinessIDsDic[item.TradeID].Add(item.BussinessID);
                if (!AllBusinessIDs.ContainsKey(item.BussinessID))
                {
                    AllBusinessIDs.Add(item.BussinessID, new HashSet<string>());
                }
                AllBusinessIDs[item.BussinessID].Add(item.TradeID);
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
            if (AllBusinessIDs.Count == 0)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"{markString}-无有效的BusinessId");
                return $"{markString}-无有效的BusinessId";
            }

            //<内部订单ID，券列表>
            Dictionary<string, List<GetCouponListByBusinessIDs_Out>> consumeCouponDic = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();
            //券规则Ids
            var couponRuleIds = new HashSet<long>();
            var businessToCouponsPageSize = 1;
            //使用BusinessID获取券信息
            for (int i = 0; i < AllBusinessIDs.Count; i += businessToCouponsPageSize)
            {
                var businessCouponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
                {
                    MallID = mallId,
                    BusinessIDList = AllBusinessIDs.Keys.Skip(i).Take(businessToCouponsPageSize).ToList()
                });
                if (businessCouponList.Code != Coupon.API.ClientCode.APIClientCode.Success)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo($"卡券Service失败：{businessCouponList.Code},{businessCouponList.Message}");
                    return $"卡券Service失败：{businessCouponList.Code},{businessCouponList.Message}";
                }
                if (businessCouponList.Data.GetCouponListByBusinessIDsDic == null)
                {
                    businessCouponList.Data.GetCouponListByBusinessIDsDic = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>();
                }
                Mc.Util.LocalLog.GetInstance.LogInfo($"卡券Service：{businessCouponList.Data.GetCouponListByBusinessIDsDic.Count}");

                foreach (var item in businessCouponList.Data.GetCouponListByBusinessIDsDic)
                {
                    if (AllBusinessIDs.ContainsKey(item.Key))
                    {
                        var tradeIds = AllBusinessIDs[item.Key];
                        foreach (var tradeId in tradeIds)
                        {
                            if (!consumeCouponDic.ContainsKey(tradeId))
                            {
                                consumeCouponDic.Add(tradeId, new List<GetCouponListByBusinessIDs_Out>());
                            }
                            foreach (var bcl in item.Value)
                            {
                                consumeCouponDic[tradeId].Add(bcl);
                                if (!couponRuleIds.Contains(bcl.CouponRuleID))
                                {
                                    couponRuleIds.Add(bcl.CouponRuleID);
                                }
                            }
                        }
                    }
                }
                await Task.Delay(200);
            }

            //券规则信息
            var couponRules = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new GetCouponRuleListParam()
            {
                GetCouponRuleInList = couponRuleIds.Select(o => new GetCouponRuleList_In() { CVRID = o }).ToList()
            });
            if (couponRules.Code != Coupon.API.ClientCode.APIClientCode.Success)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"{markString}-券规则查询失败：{couponRules.Code},{couponRules.Message}");
            }
            if (couponRules.Data.GetCouponRuleOutList == null)
            {
                couponRules.Data.GetCouponRuleOutList = new List<GetCouponRuleList_Out>();
            }
            Mc.Util.LocalLog.GetInstance.LogInfo($"{markString}-券规则：{couponRules.Data.GetCouponRuleOutList.Count}");
            var couponRuleDic = couponRules.Data.GetCouponRuleOutList.ToDictionary(o => o.ID, p => p);
            long usedCouponCount = 0;
            long couponCount = 0;
            foreach (var item in allConsumeList)
            {
                //通过内部订单ID获取券
                if (consumeCouponDic.ContainsKey(item.TradeID))
                {
                    var coupons = consumeCouponDic[item.TradeID];
                    var consumeCouponInfos = coupons.Select(o => new ConsumeCouponInfo()
                    {
                        MallID = mallId,
                        TradeSerialNo = item.TradeSerialNo,
                        UID = item.UserID,
                        Mobile = item.Mobile,
                        CardNo = item.CardNo,
                        ShopID = item.ShopID,
                        ShopName = item.ShopName,
                        TradeAmount = item.Amount,
                        TradeTime = item.TradeTime,
                        CouponID = o.CouponID,
                        CouponName = o.Name,
                        VCode = o.VCode,
                        Deductible = couponRuleDic[o.CouponRuleID].Deductible,
                        CouponAmount = couponRuleDic[o.CouponRuleID].ReduceMoney,
                        CouponStatus = (int)o.UseState
                    }).ToList();
                    //获取已核销券的核销信息
                    var usedCoupons = new List<ConsumeCouponInfo>();
                    if (consumeCouponInfos != null)
                    {
                        couponCount += consumeCouponInfos.Count;
                        consumeCouponInfos.ForEach((o) =>
                        {
                            if (o.CouponStatus == (int)CouponCenter.Enum.UseCouponState.Used)
                            {
                                usedCoupons.Add(o);
                            }
                        });
                    }
                    if (usedCoupons != null && usedCoupons.Count() > 0)
                    {
                        foreach (var usedCoupon in usedCoupons)
                        {
                            var usedCouponDetailRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new CouponByIDOrVCodeParam()
                            {
                                MallID = usedCoupon.MallID,
                                CouponID = usedCoupon.CouponID,
                            });
                            if (usedCouponDetailRes.Code == Coupon.API.ClientCode.APIClientCode.Success && usedCouponDetailRes.Data != null)
                            {
                                usedCoupon.VCode = usedCouponDetailRes.Data.VCode;
                                usedCoupon.VerifyTime = usedCouponDetailRes.Data.OperatorTime;
                                if (usedCouponDetailRes.Data.OperatorShopID == 0)
                                {
                                    usedCoupon.OperatorShopID = usedCouponDetailRes.Data.OperatorID;
                                    usedCoupon.OperatorShopName = usedCouponDetailRes.Data.OperatorName;
                                }
                                else
                                {
                                    usedCoupon.OperatorShopID = usedCouponDetailRes.Data.OperatorShopID;
                                    usedCoupon.OperatorShopName = usedCouponDetailRes.Data.OperatorShopName;
                                }
                            }
                        }
                        usedCouponCount += usedCoupons.Count();
                    }
                    //更新数据库
                    foreach (var coupon in consumeCouponInfos)
                    {
                        await ConsumeCouponBusiness.UpdateOneByWinSAsync(coupon);
                    }
                }
            }

            Mc.Util.LocalLog.GetInstance.LogInfo($"已刷新商场 {mallId} 下的 {allConsumeList.Count} 条发券消费记录，发券业务：{AllBusinessIDs.Count},券总数：{couponCount},已核销券：{usedCouponCount}。{markString}");
            return $"已刷新商场 {mallId} 下的 {allConsumeList.Count} 条发券消费记录，发券业务：{AllBusinessIDs.Count},券总数：{couponCount},已核销券：{usedCouponCount}。{markString}";
        }


        /// <summary>
        /// 获取BI消费信息数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tradeIDs"></param>
        /// <returns></returns>
        public static List<BIConsumeListItem> GetBIConsumeInfos(long mallId, List<string> tradeIDs)
        {
            var res = new List<BIConsumeListItem>();
            int pageIndex = 0;
            int pageSize = 3;
            int totalPage = (tradeIDs.Count - 1) / pageSize + 1;
            while (pageIndex < totalPage)
            {
                var requestData = new { mallID = mallId, tradeIDs = tradeIDs.Skip(pageIndex * pageSize).Take(pageSize) };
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
                        Mc.Util.LocalLog.GetInstance.LogInfo($"BI查券-页:{pageIndex + 1}-失败：{biConsumeListResult.code},{biConsumeListResult.msg}");
                        //return res;
                        continue;
                    }
                }
                if (biConsumeListResult.result == null)
                {
                    biConsumeListResult.result = new List<BIConsumeListItem>();
                }
                Mc.Util.LocalLog.GetInstance.LogInfo($"BI查券-页:{pageIndex + 1}：{biConsumeListResult.result.Count}");
                //if (biConsumeListResult.result.Count == 0)
                //{
                //    Mc.Util.LocalLog.GetInstance.LogInfo("无记录");
                //    //return res;
                //    continue;
                //}
                if (biConsumeListResult.result.Count > 0)
                {
                    res = res.Union(biConsumeListResult.result).ToList();
                }
                pageIndex++;
            }
            return res;
        }

        public static async Task<string> BuildConsumeSendCouponData(long mallId, DateTime startTime, DateTime endTime)
        {
            //调用BI接口获取数据
            var imsSendRequest = new IMS.Service.ContractModel.GetConsumeRecordsRequest()
            {
                MallId = mallId,
                EventBeginTime = startTime,
                EventEndTime = endTime,
                PageNum = 1,
                PageSize = 100,
            };
            //循环获取
            long readCount = 0;
            long totalCount = 0;

            long couponCount = 0;
            //var cvrDic = new Dictionary<long, GetCouponRuleList_Out>();

            do
            {
                var imsSendRes = IMS.Client.ServiceClient.GetInstance.GetConsumeRecordsNoUserID(imsSendRequest);
                totalCount = imsSendRes.totalCount;
                readCount += imsSendRequest.PageSize;

                if (imsSendRes.Code == 1 && imsSendRes.list.Count > 0)
                {
                    Mc.Util.LocalLog.GetInstance.LogInfo($"满赠追溯:{imsSendRes.list.Count}");
                    foreach (var imsSendItem in imsSendRes.list)
                    {
                        if (imsSendItem.Coupons?.Count > 0)
                        {
                            var consume = imsSendItem.EventRecords?.OrderByDescending(o => o.RealEventTime).FirstOrDefault();
                            if (consume != null)
                            {
                                var consumeRes = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeByTradeIDAsync(new Consume.Service.ContractModel.GetConsumeByTradeIDRequest()
                                {
                                    MallID = mallId,
                                    TradeID = consume.TradeID,
                                });
                                //var orderSendRes = await GetOrderSendRes(mallId, consume.TradeID);
                                var businessIds = imsSendItem.Coupons.Select(o => o.BatchID).Distinct().ToList();
                                if (businessIds?.Count > 0)
                                {
                                    //var businessIds = orderSendRes.Select(o => o.BussinessID).Distinct().ToList();
                                    var businessCouponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
                                    {
                                        MallID = mallId,
                                        BusinessIDList = businessIds,
                                    });
                                    var usedCoupons = new List<ConsumeCouponInfo>();
                                    foreach (var clbi in businessCouponList.Data.GetCouponListByBusinessIDsDic)
                                    {
                                        if (clbi.Value?.Count > 0)
                                        {
                                            //var _newCVRIDs = clbi.Value.Select(o => o.CouponRuleID).Where(o => !cvrDic.ContainsKey(o));
                                            //if (_newCVRIDs?.Count() > 0)
                                            //{
                                            //    //券规则信息
                                            //    var couponRuleRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new GetCouponRuleListParam()
                                            //    {
                                            //        GetCouponRuleInList = _newCVRIDs.Select(o => new GetCouponRuleList_In() { CVRID = o }).ToList()
                                            //    });
                                            //    if (couponRuleRes.Code == Coupon.API.ClientCode.APIClientCode.Success && couponRuleRes.Data?.GetCouponRuleOutList?.Count > 0)
                                            //    {
                                            //        foreach (var cvr in couponRuleRes.Data.GetCouponRuleOutList)
                                            //        {
                                            //            if (!cvrDic.ContainsKey(cvr.ID))
                                            //            {
                                            //                cvrDic.Add(cvr.ID, cvr);
                                            //            }
                                            //        }
                                            //    }
                                            //}
                                            foreach (var coupon in clbi.Value)
                                            {
                                                //获取券信息
                                                var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new CouponByIDOrVCodeParam()
                                                {
                                                    MallID = mallId,
                                                    VCode = coupon.VCode,
                                                });
                                                if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                                                {
                                                    var _entity = new ConsumeCouponInfo()
                                                    {
                                                        MallID = mallId,

                                                        UID = imsSendItem.UserId,
                                                        CardNo = imsSendItem.UserCardId,
                                                        Mobile = imsSendItem.Mobile,

                                                        ShopID = consumeRes.Data.ShopID,
                                                        ShopName = consumeRes.Data.ShopName,
                                                        TradeAmount = consumeRes.Data.Amount,
                                                        TradeSerialNo = consumeRes.Data.TradeSerialNo,
                                                        TradeTime = consumeRes.Data.TradeTime,

                                                        CouponID = coupon.CVIID,
                                                        VCode = coupon.VCode,
                                                        CouponStatus = (int)coupon.UseState,

                                                        CouponName = couponRes.Data.Name,
                                                        CouponAmount = couponRes.Data.ReduceMoney,
                                                        Deductible = couponRes.Data.Deductible,
                                                        //未核销也有值
                                                        //VerifyTime = couponRes.Data.OperatorTime,
                                                        OperatorShopID = couponRes.Data.OperatorShopID,
                                                        OperatorShopName = couponRes.Data.OperatorShopName,
                                                    };
                                                    if (couponRes.Data.OperatorTime.Year > 2000)
                                                    {
                                                        _entity.VerifyTime = couponRes.Data.OperatorTime;
                                                    }
                                                    usedCoupons.Add(_entity);
                                                }
                                            }
                                        }
                                    }
                                    if (usedCoupons.Count > 0)
                                    {
                                        couponCount += usedCoupons.Count;
                                        ////写入数据库
                                        //await ConsumeCouponBusiness.AddListAsync(usedCoupons);
                                        //更新数据库
                                        foreach (var coupon in usedCoupons)
                                        {
                                            await ConsumeCouponBusiness.UpdateOneByWinSAsync(coupon);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    return "满赠追溯失败";
                }
            }
            while (readCount < totalCount);
            return $"成功处理{couponCount}张券信息";
        }

        public static async Task<List<IMS.Service.ContractModel.GetOrderSendResUnit>> GetOrderSendRes(long mallId, string tradeId)
        {
            var res = await IMSSend.Client.ServiceClient.GetInstance.GetOrderSendRes(new IMS.Service.ContractModel.GetOrderSendRequest()
            {
                mallID = mallId,
                tradeID = tradeId,
            });
            return res.result ?? new List<IMS.Service.ContractModel.GetOrderSendResUnit>();
        }
        /// <summary>
        /// 兼容形式处理,有BussinessID和tradeId，返回字段不全
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tradeIds"></param>
        /// <returns></returns>
        public static async Task<List<BIConsumeListItem>> GetBatchOrderSendRes(long mallId, List<string> tradeIds)
        {
            var res = new List<BIConsumeListItem>();
            foreach (var tradeId in tradeIds)
            {
                var sendRes = await IMSSend.Client.ServiceClient.GetInstance.GetOrderSendRes(new IMS.Service.ContractModel.GetOrderSendRequest()
                {
                    mallID = mallId,
                    tradeID = tradeId,
                });
                if (sendRes.Code == 1 && sendRes.result?.Count > 0)
                {
                    res.AddRange(sendRes.result.Select(o => new BIConsumeListItem()
                    {
                        BussinessID = o.BussinessID,
                        PlanID = o.PlanID,
                        PlanName = o.PlanName,
                        TradeID = tradeId,
                        Type = o.Type,
                    }));
                }
            }
            return res;
        }
    }
}
