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
    /// 深圳海上世界,token添加缓存，2小时
    /// </summary>
    public class SzHssjParkServiceV2_3 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        ///  url根地址不一样，直接全地址配置到相对地址里
        /// 深圳海上世界 11028，11027
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public SzHssjParkServiceV2_3(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private readonly string SZHSSJTwo_TOKEN = "SZHSSJTwo_TOKEN";

        public async Task<string> GetToken()
        {
            string token = string.Empty;
            try
            {
                var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(SZHSSJTwo_TOKEN + PID);
                if (cacheObj != null)
                {
                    return cacheObj.Token;
                }

                var result = await HttpRequestUtil.SendRequest(MallID, "GetToken", new List<string>(), 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 1)
                    {
                        token = (string)contentJO["token"];
                        if (!string.IsNullOrWhiteSpace(token))
                        {
                            cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, SZHSSJTwo_TOKEN + PID, token);
                            //await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(2));
                            await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddHours(2));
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

        public async Task ClearToken()
        {
            try
            {
                await Cache.ParkLoginTokenCache.Instance.RemoveAsync(SZHSSJTwo_TOKEN + PID);
            }
            catch{ }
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
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    token,plateNo,freeAmount.ToString(),freeMinutes.ToString()
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject dataJO = JObject.Parse(result.Data.Response);
                    if ((int)dataJO["code"] == 1)
                    {
                        JObject contentJO = (JObject)dataJO["data"];
                        if ((int)contentJO["present"] == 1)//已在场
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJO["id"],//停车场交易号      
                                EntryTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)contentJO["timestamp"]),
                                ParkingMinutes = (int)contentJO["duration"],    // 停车时长（分钟）
                                ParkingTotalFee = ((double)contentJO["fee"]) + ((double)contentJO["discount"]), // 单位(分)                          
                                ParkingFee = ((double)contentJO["fee"]) + ((double)contentJO["discount"]), // 单位(分) 应付金额（优惠前）
                                FreeAmount = ((double)contentJO["discount"]), // 
                            };
                        }
                        else
                        {
                            err = "车辆未入场";
                        }
                    }
                    else
                    {
                        if ((int)dataJO["code"] == 0)
                        {
                            await ClearToken();
                        }
                        try
                        {
                            err = (string)dataJO["error"];
                        }
                        catch (Exception ex)
                        {
                            err = "线下车场未正常返回数据！";
                        }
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
                var token = await GetToken();

                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;


                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            token,
                            order.PlateNo,
                            string.IsNullOrEmpty(order.PayOrderID)?"":"5253"+order.PayOrderID,
                            order.OrderTradeNo,
                            TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString(),
                            order.OrderPrice.ToString(),
                            order.FreeAmount.ToString(),
                            "停车优惠",
                            TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString(),
                            order.FeeID,
                            order.ParkingMinutes.ToString(),
                            TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Parse(order.EntryTime)).ToString(),
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"1\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["code"] == 1)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            if ((int)contentJO["code"] == 0)
                            {
                                await ClearToken();
                            }
                            try
                            {
                                err = (string)contentJO["error"];
                            }
                            catch (Exception ex)
                            {
                                err = "线下车场未正常返回数据!!";
                            }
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


    }
}

