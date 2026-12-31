using Mallcoo;
using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class CCTServiceBase : BaseDiscountService
    {
        protected MemberProRightsLogRepo memberProRightsLogRepo = RepositoryContainer.Resolve<MemberProRightsLogRepo>();
        protected MemberProSettingRepo memberProSettingRepo = RepositoryContainer.Resolve<MemberProSettingRepo>();
        protected BonusProSettingRepo bonusProSettingRepo = RepositoryContainer.Resolve<BonusProSettingRepo>();

        protected async Task<bool> GetRoleInfo(long mallID, long parkID, string parkCode, string plateNo, string barcode)
        {
            // 默认都不能用，通过接口来决定是否可用
            //2.2.2固定车查询接口 GetCarCardInfo
            //2.6.1在场车辆查询  QueryCarInfo
            var config = await interfaceConfigRepo.GetConfig(mallID, pid: parkID);

            Task<bool> [] tasks = new Task<bool>[2];
            bool resultX = true;
            tasks[0] = Task.Run(() => GetCarCardInfo(mallID, parkID, parkCode, plateNo, barcode, config));
            tasks[1] = Task.Run(() => QueryCarInfo(mallID, parkID, parkCode, plateNo, barcode, config));

            Task.WaitAll(tasks);

            var ResultList = tasks.ToList().Select(x => x.Result);
            resultX = (ResultList.Where(x => x).ToList().Count > 0);
            return resultX;
        }

        public async Task<bool> GetCarCardInfo(long mallID, long parkID, string parkCode, string plateNo, string barcode, InterfaceConfig config)
        {
            string cacheKey = $"{plateNo}_{mallID}_GetCarCardInfo";
            bool isSeven = false;
            try
            {
                var useToken = !string.IsNullOrWhiteSpace(ConfigUtil.EnvironmentType == 2 ? config.PreConfig.Token : config.ProConfig.Token);
                // 考虑存redis
                try
                {
                    if (useToken)
                    {
                        var cacheObj = Cache.ParkDiscountCache.Instance.Get(cacheKey);
                        if (cacheObj != null)
                        {
                            return cacheObj.Amount == 1;
                        }
                    }
                }
                catch { }

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkCode);
                if (!string.IsNullOrEmpty(plateNo))
                    dataDict.Add("plateNo", plateNo);
                else
                    dataDict.Add("cardNo", barcode);
                var MerchantId = ConfigUtil.EnvironmentType == 2 ? config.ProConfig.MerchantId : config.PreConfig.MerchantId;
                var ParkFeeEncryptKey = ConfigUtil.EnvironmentType == 2 ? config.ProConfig.ParkFeeEncryptKey : config.PreConfig.ParkFeeEncryptKey;
                var data = Init("getCarCardInfo", dataDict, MerchantId, ParkFeeEncryptKey);

                List<string> resData = new List<string>();
                resData.Add(data);
                var response = await HttpRequestUtil.SendRequest(mallID, "GetCarCardInfo", resData, 2, ConfigUtil.EnvironmentType == 2, pid: parkID, config: config);
                if (response.Code == 1)
                {
                    JObject contentJO = JObject.Parse(response.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        var dataJOStr = (string)contentJO["data"];
                        if (!string.IsNullOrWhiteSpace(dataJOStr))
                        {
                            var dataJO = JObject.Parse(dataJOStr);
                            var carLotListSt = (string)dataJO["carLotList"];
                            if (!string.IsNullOrWhiteSpace(carLotListSt))
                            {
                                var carLot = JArray.Parse(carLotListSt);
                                if (carLot.Count > 0)
                                {
                                    var carType = (int)carLot[0]["carType"];
                                    isSeven = carType == 7;
                                }
                            }
                        }
                    }
                    // 考虑存redis
                    try
                    {
                        if (useToken)
                        {
                            var cacheObj = new CacheEntity.ParkDiscount_CE(mallID, cacheKey, 2 * 60, isSeven ? 1 : 0, "", "");
                            await Cache.ParkDiscountCache.Instance.SetAsync(cacheObj);
                        }
                    }
                    catch { }
                }
                else
                {
                    // 发生异常，直接不能用
                    isSeven = true;
                }
            }
            catch (Exception ex)
            {
                // 发生异常，直接不能用
                isSeven = true;
            }
            return isSeven;
        }

        public async Task<bool> QueryCarInfo(long mallID, long parkID, string parkCode, string plateNo, string barcode, InterfaceConfig config)
        {
            string cacheKey = $"{plateNo}_{mallID}_QueryCarInfo";
            bool isOne = false;
            try
            {
                var useToken = !string.IsNullOrWhiteSpace(ConfigUtil.EnvironmentType == 2 ? config.PreConfig.Token : config.ProConfig.Token);
                // 考虑存redis
                try
                {
                    if (useToken)
                    {
                        var cacheObj = Cache.ParkDiscountCache.Instance.Get(cacheKey);
                        if (cacheObj != null)
                        {
                            return cacheObj.Amount == 1;
                        }
                    }
                }
                catch { }
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkCode);
                if (!string.IsNullOrEmpty(plateNo))
                    dataDict.Add("plateNo", plateNo);
                else
                    dataDict.Add("cardNo", barcode);
                dataDict.Add("pageIndex", "1");
                dataDict.Add("pageSize", "1");
                var MerchantId = ConfigUtil.EnvironmentType == 2 ? config.ProConfig.MerchantId : config.PreConfig.MerchantId;
                var ParkFeeEncryptKey = ConfigUtil.EnvironmentType == 2 ? config.ProConfig.ParkFeeEncryptKey : config.PreConfig.ParkFeeEncryptKey;
                var data = Init("queryCarInfo", dataDict, MerchantId, ParkFeeEncryptKey);

                List<string> resData = new List<string>();
                resData.Add(data);
                var response = await HttpRequestUtil.SendRequest(mallID, "QueryCarInfo", resData, 2, ConfigUtil.EnvironmentType == 2, pid: parkID, config: config);
                if (response.Code == 1)
                {
                    JObject contentJO = JObject.Parse(response.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        var dataJOStr = (string)contentJO["data"];
                        if (!string.IsNullOrWhiteSpace(dataJOStr))
                        {
                            var dataJO = JObject.Parse(dataJOStr);
                            var carLot = (JArray)(dataJO["plateList"]);
                            if (carLot.Count > 0)
                            {
                                var carType = (int)carLot[0]["carType"];
                                isOne = carType == 100;
                            }
                        }
                    }
                    // 考虑存redis
                    try
                    {
                        if (useToken)
                        {
                            var cacheObj = new CacheEntity.ParkDiscount_CE(mallID, cacheKey, 2 * 60, isOne ? 1 : 0, "", "");
                            await Cache.ParkDiscountCache.Instance.SetAsync(cacheObj);
                        }
                    }
                    catch { }
                }
                else
                {
                    // 发生异常，直接不能用
                    isOne = true;
                }
            }
            catch (Exception ex)
            {
                // 发生异常，直接不能用
                isOne = true;
            }
            return isOne;
        }

        private string Init(string method, Dictionary<string, string> dataDict, string merchantId, string parkFeeEncryptKey)
        {
            var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
            dataDict.Add("serviceCode", method);
            dataDict.Add("ts", ts);
            dataDict.Add("reqId", ts);
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = "&" + parkFeeEncryptKey
            };
            string sign = verifier.GetSign(dataDict);

            dataDict.Add("appId", merchantId);
            dataDict.Add("key", sign);
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(dataDict);
            return json;
        }

    }
}
