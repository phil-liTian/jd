using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    ///  供应商：大华.  在DaHuaParkService的基础上支付通知添加字段。
    /// </summary>
    public class DaHuaParkServiceV2 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        ///  
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public DaHuaParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        /// <summary>
        /// 时间戳转日期
        /// </summary>
        /// <param name="timestamp"></param>
        /// <param name="format">seconds|秒，</param>
        /// <returns></returns>
        public DateTime TimestampToDateTime(string timestamp, string format = "seconds")
        {
            long unixTimeStamp;
            long.TryParse(timestamp, out unixTimeStamp);
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
            if (format.Equals("seconds"))
            {
                return startTime.AddSeconds(unixTimeStamp);
            }
            return startTime.AddMilliseconds(unixTimeStamp);
        }

        async Task<string> GetToken()
        {
            string token = string.Empty;
            try
            {
                string cacheKey = string.Format("{0}_{1}", MallID, "GetToken");
                if (!string.IsNullOrWhiteSpace(Token))
                {
                    var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                    if (cacheObj != null)
                    {
                        return cacheObj.Token;
                    }
                }

                var key = await GetPK();
                await Init("GetToken");
                var result = await HttpRequestUtil.SendRequest(MallID, "GetToken", new List<string>() { key }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["success"])
                    {
                        token = (string)contentJO["data"]["access_token"];
                        if (!string.IsNullOrWhiteSpace(Token))
                        {
                            var expires_in = 7000;
                            try
                            {
                                int.TryParse((string)contentJO["data"]["expires_in"], out expires_in);
                            }
                            catch { }
                            var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, token);
                            await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(expires_in));
                        }
                    }
                }
                return token;
            }
            catch (Exception)
            {
                throw new Exception("获取token失败");
            }
        }


        async Task<string> GetPK()
        {
            string publicKey = string.Empty;
            try
            {
                await Init("GetPK");
                //string cacheKey = string.Format("{0}_{1}", MallID, "GetPK");
                //var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                //if (cacheObj != null)
                //{
                //    return cacheObj.Token;
                //}

                var result = await HttpRequestUtil.SendRequest(MallID, "GetPK", new List<string>(), 1, IsProduct, methodConfig: MethodConfig, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["success"])
                    {
                        publicKey = (string)contentJO["data"]["publicKey"];
                        //cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, publicKey);
                        //await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(115));
                    }
                }
                return publicKey;
            }
            catch (Exception)
            {
                throw new Exception("获取publicKey失败");
            }
        }

        public MethodConfig MethodConfig { get; private set; }
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        private async Task Init(string method, string token = "")
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            if (method.ToUpper() != "GetPK".ToUpper() && method.ToUpper() != "GetToken".ToUpper())
            {
                string headsTemp = MethodConfig.Headers.Replace("{0}", token);
                MethodConfig.Headers = headsTemp;
            }
            MethodConfig.UseHttpsVersion = true;
            MethodConfig.Expect100Continue = false;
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
                
                var token = await GetToken();
                await Init("GetParkingPaymentInfo", token);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo",
                    new List<string>() { plateNo }
                    , 1, IsProduct, methodConfig: MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    if (!string.IsNullOrWhiteSpace(result.Data.Response) && result.Data.Response.IndexOf("access_token") > -1 && result.Data.Response.IndexOf("invalid") > -1)
                    {
                        string cacheKey = string.Format("{0}_{1}", MallID, "GetToken");
                        await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
                        err = "token失效，请重新缴费";
                        return res;
                    }
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    var dataJO = contentJO["data"];
                    if ((bool)contentJO["success"])
                    {
                        if (dataJO != null)
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                //FeeId = (string)contentJO[""],//停车场交易号      
                                EntryTime = TimestampToDateTime((string)dataJO["inParkTime"], "ms"),
                                ParkingMinutes = ((int)dataJO["parkTime"]).ConvertUnit('/'),    // 停车时长（分钟）
                                //ParkingTotalFee = ((double)dataJO["receivableMoney"]).ConvertUnit(), // 单位(分)                          
                                ParkingFee = ((double)dataJO["receivableMoney"]).ConvertUnit(), // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                PaidAmount = dataJO["payedMoney"] != null ? ((double)dataJO["payedMoney"]).ConvertUnit() : 0, // 已经支付过的金额
                            };
                            res.Data.ParkingTotalFee = ((double)dataJO["receivableMoney"]).ConvertUnit() + res.Data.PaidAmount;
                        }
                        else
                        {
                            err = "未查询到相关入场记录";
                        }
                    }
                    else
                    {
                        err = "查询停车费失败";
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
               
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                var token = await GetToken();
                await Init("PayParkingFee", token);
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            order.PlateNo,
                            order.ParkingFee.ConvertUnit('/').ToString("f2"),
                            order.OrderPrice.ConvertUnit('/').ToString("f2"),
                            (double.Parse(order.TotalDiscount.ToString())).ConvertUnit('/').ToString("f2"),
                        }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((bool)contentJO["success"] && (bool)contentJO["data"])
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = "支付停车费失败";
                        }
                    }
                    else
                    {
                        err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                    }

                    //只有获取数据出错时延迟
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

        #region 车辆停放位置
        /// <summary>
        /// 车辆停放位置查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                var token = await GetToken();
                await Init("GetCarLocInfoList", token);
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string> {
                   plateNo.Substring(0,1),plateNo.Substring(1)
                }, 0, IsProduct, methodConfig: MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["success"])
                    {
                        var dataJO = contentJO["data"];
                        JArray array = (JArray)dataJO["pageData"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                string spaceNo = (string)pls["carPortName"];
                                string spaceNo_2 = spaceNo.Substring(0, 1) + "-" + spaceNo.Substring(1);
                                res.Data.Add(new CarLocInfo()
                                {
                                    //ParkID = int.Parse(parkId),
                                    //ParkName = (string)pls["parkName"],
                                    //AreaName = (string)pls["area"],//区域
                                    SpaceNo = spaceNo_2,//停车位编号
                                    PlateNo = string.IsNullOrWhiteSpace((string)pls["carNum"]) ? "" : (string)pls["carNum"],
                                    FloorName = (string)pls["parkLotName"],//楼层名称
                                    CarImage = (string)pls["publicFileUrl"],
                                    //EntryTime = (string)pls["entryTime"],//进场时间
                                    //ParkingMinutes = (string)pls["parkMinutes"],//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["RspMsg"];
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


        #region 空余车位数
        /// <summary>
        /// 空余车位数查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="floorId"></param>
        /// <param name="areaId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {

                var token = await GetToken();
                await Init("GetFreeSpaceNum", token);

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> { token }, 0, IsProduct, methodConfig: MethodConfig, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["success"] && (int)contentJO["code"] == 200)
                    {
                        res.Data = new List<FreeSpaceNumInfo>();

                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = parkId,
                            ParkName = "",
                            FreeSpaceNum = (int)contentJO["data"][0]["idleLot"]//剩余车位数
                        });
                    }
                    else
                    {
                        err = (string)contentJO["errMsg"];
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