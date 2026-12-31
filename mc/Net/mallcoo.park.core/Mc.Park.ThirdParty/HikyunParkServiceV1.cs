using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class HikyunParkServiceV1 : BaseParkService
    {

        /// <summary>
        /// 12246 烟台芝罘湾广场
        /// </summary> 海康云曜
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HikyunParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #region 停车费查询
        /// <summary>
        /// 停车费查询接口
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="cardID"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="couponId"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var authorizationResult = await GetAuthorization();
                var methodConfig = Config.MethodConfigs.Find(x => x.Method.Equals("GetParkingPaymentInfo", StringComparison.CurrentCultureIgnoreCase));
                string headsTemp = methodConfig.Headers.Replace("{0}", authorizationResult.Item1).Replace("{1}", authorizationResult.Item2);
                methodConfig.Headers = headsTemp;
                var obj = new Dictionary<string, object>();
                if (freeMinutes > 0)
                {
                    obj.Add("couponRuleType", 4);
                    obj.Add("couponContent", freeMinutes.ToString());
                }
                if (!string.IsNullOrEmpty(plateNo))
                {
                    obj.Add("plateNo", plateNo);
                }
                else
                {
                    obj.Add("CarNo", barcode);
                }
                var parkID = await GetParkId(authorizationResult.Item2, authorizationResult.Item1);
                obj.Add("parkId", parkID);
                obj.Add("chargeSource", "THIRD");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { JsonConvert.SerializeObject(obj) }, 1, IsProduct, pid: PID, methodConfig: methodConfig);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["code"]=="0")
                    {

                        var dataJO = contentJO["data"];
                        if ((string)dataJO["entranceTime"] != null)
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJO["id"],//停车场交易号      
                                EntryTime = DateTime.Parse((string)dataJO["entranceTime"]),
                                ParkingMinutes = (int)dataJO["parkTime"],// 停车时长（分钟）
                                ParkingTotalFee = ((double)dataJO["totalCost"])*100, // 单位(分)                          
                                ParkingFee = (double)dataJO["shouldCost"]*100 + (double)dataJO["thisTimeCouponCost"]*100, // 单位(分)
                                FreeAmount = (double)dataJO["thisTimeCouponCost"]*100, // 单位(分)
                                PaidAmount = (double)dataJO["paidCost"]*100,
                            };
                        }
                        else
                        {
                            err = "车辆未入场";
                        }
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = $"接口异常：{ex.Message}";
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 支付停车费
        /// <summary>
        /// 停车费支付接口
        /// </summary>
        /// <param name="order">车费订单</param>
        /// <returns></returns>
        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var authorizationResult = await GetAuthorization();
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig.FailRetry ;
                int retryInterval =  (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                string headsTemp = methodconfig.Headers.Replace("{0}", authorizationResult.Item1).Replace("{1}", authorizationResult.Item2);
                methodconfig.Headers = headsTemp;


                var obj = new Dictionary<string, object>
                {
                    {"billId", order.FeeID},
                    {"payType", 1},
                    {"totalCost", (order.ParkingTotalFee/100).ToString()},
                    {"shouldCost", (order.ParkingFee/100).ToString()},
                    {"actualCost", (order.OrderPrice/100).ToString()},
                    {"billType", "NORMAL_BILL"},
                };
                

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            JsonConvert.SerializeObject(obj)
                        }, 1, IsProduct, pid: PID, methodConfig: methodconfig);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((string)contentJO["code"] == "0")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["msg"];
                        }
                    }
                    else
                    {
                        err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                    }
                    if (!res.Data)
                    {
                        await Task.Delay(retryInterval * 1000);
                    }
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 获取token,挑战码,Authorization
        private async Task<string> GetToken()
        {
            var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync("Hikyun_TOKEN");
            if (cacheObj != null&& Token != "nocache")
            {
                return cacheObj.Token;
            }
            var result = await HttpRequestUtil.SendRequest(MallID, "GetToken", new List<string>()
            {

            }, 1, IsProduct, pid: PID);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                var expire = (int)contentJO["expires_in"];
                string token = (string)contentJO["access_token"];
                cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, "Hikyun_TOKEN", token);
                await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(expire-60));
                return token;
            }
            else
            {
                throw new Exception(string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message);
            }
        }
        private async Task<Tuple<string,string,string,string>> GetChallengeCode()
        {

            var token = await GetToken();
            var methodConfig = Config.MethodConfigs.Find(x => x.Method.Equals("GetChallengeCode", StringComparison.CurrentCultureIgnoreCase));
            string headsTemp = methodConfig.Headers.Replace("{0}", token);
            methodConfig.Headers = headsTemp;
            var username = ParkFeeEncryptKey.Split(',')[0];
            var result = await HttpRequestUtil.SendRequest(MallID, "GetChallengeCode", new List<string>()
            {
                MerchantId,
                username
            }, 1, IsProduct, pid: PID,methodConfig:methodConfig);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if ((string)contentJO["code"] == "200")
                {
                    return new Tuple<string, string,string,string>(token, (string)contentJO["data"]["codeId"], (string)contentJO["data"]["salt"], (string)contentJO["data"]["vCode"]);
                }
                else
                {
                    throw new Exception((string)contentJO["msg"]);
                }
            }
            else
            {
                throw new Exception(string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message);
            }
        }
        private async Task<Tuple<string,string>> GetAuthorization()
        {
            var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync("Hikyun_Authorization");
            if (cacheObj != null && Token != "nocache")
            {
                var accessToken= await Cache.ParkLoginTokenCache.Instance.GetAsync("Hikyun_TOKEN");
                if (accessToken != null && Token != "nocache")
                {
                    return new Tuple<string, string>(accessToken.Token, cacheObj.Token);
                }

            }
            var codeResult = await GetChallengeCode();
            var methodConfig = Config.MethodConfigs.Find(x => x.Method.Equals("GetAuthorization", StringComparison.CurrentCultureIgnoreCase));
            string headsTemp = methodConfig.Headers.Replace("{0}", codeResult.Item1);
            methodConfig.Headers = headsTemp;
            var username = ParkFeeEncryptKey.Split(',')[0];
            var password = ParkFeeEncryptKey.Split(',')[1];
            var temp_password = EncryptHelper.GetSHA256Str(EncryptHelper.GetSHA256Str(password + codeResult.Item3) + codeResult.Item4);     
            var result = await HttpRequestUtil.SendRequest(MallID, "GetAuthorization", new List<string>()
            {
                codeResult.Item2,
                temp_password,
                MerchantId,
                username

            }, 1, IsProduct, pid: PID, methodConfig: methodConfig);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if ((string)contentJO["code"] == "200")
                {

                    string authorization = (string)contentJO["data"]["Authorization"];
                    cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, "Hikyun_Authorization", authorization);
                    await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(30));
                    return  new Tuple<string, string>(codeResult.Item1, authorization);
                }
                else
                {
                    throw new Exception((string)contentJO["msg"]);
                }
            }
            else
            {
                throw new Exception(string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message);
            }
        }

        private async Task<long> GetParkId(string authorization,string accessToken)
        {
            var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync("Hikyun_parkId");
            if (cacheObj != null && Token != "nocache")
            {
                return long.Parse(cacheObj.Token);
            }
            var methodConfig = Config.MethodConfigs.Find(x => x.Method.Equals("GetParkId", StringComparison.CurrentCultureIgnoreCase));
            string headsTemp = methodConfig.Headers.Replace("{0}", accessToken).Replace("{1}", authorization);
            methodConfig.Headers = headsTemp;
            var result = await HttpRequestUtil.SendRequest(MallID, "GetParkId", new List<string>()
            {
                JsonConvert.SerializeObject(new {})
            }, 1, IsProduct, pid: PID, methodConfig: methodConfig); 
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if ((string)contentJO["code"] == "0")
                {
                    var parkId = (long)contentJO["data"]["list"][0]["id"];
                    cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, "Hikyun_parkId", parkId.ToString());
                    await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddDays(24));
                    return parkId;
                }
                else
                {
                    throw new Exception((string)contentJO["msg"]);
                }
            }
            else
            {
                throw new Exception(string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message);
            }
        }
        #endregion

        #region 车辆停放位置
        /// <summary>
        /// 车辆停放位置查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 15)
        {
            string err = string.Empty;

            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();
            try
            {
                var authorizationResult = await GetAuthorization();
                var methodConfig = Config.MethodConfigs.Find(x => x.Method.Equals("GetCarLocInfoList", StringComparison.CurrentCultureIgnoreCase));
                string headsTemp = methodConfig.Headers.Replace("{0}", authorizationResult.Item1).Replace("{1}", authorizationResult.Item2);
                methodConfig.Headers = headsTemp;

                var obj = new Dictionary<string, object>
                {
                    {"queryType", 1},
                    {"parkSyscode", parkId},
                    {"plateNo", plateNo},
                    {"pageNo", pageIndex - 1},
                    {"pageSize", pageSize}
                };
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>() { 
                    JsonConvert.SerializeObject(obj) 
                }, 0, IsProduct, pid: PID, methodConfig: methodConfig);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"]["list"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                res.Data.Add(new CarLocInfo()
                                {
                                    PlateNo = (string)pls["plateNo"],
                                    ParkID = int.Parse(parkId),
                                    ParkName = (string)pls["parkName"],
                                    SpaceNo = ((string)pls["spaceNo"]).Replace("#", "-"),//停车位编号
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = (string)pls["spacePicUri"],//车辆图片
                                    ParkingMinutes = (string)pls["parkingTime"],//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["errorMessage"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }

            return res;
        }
        #endregion
    }
}
