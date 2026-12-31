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
    /// <summary>
    /// 星汇生活广场
    /// </summary>
    public class XhshgcParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数  测试：11077 ，11076
        /// </summary>
        /// <param name="mid"></param>
        public XhshgcParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion
        //static string publicKey = @"MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAkvoUGnQ7SIC/XW5ztCWCZXz95DtlveYkK/JgqL5XrPK+mNuO5kHErzVuJqWEMmZCk/8eFkUmGffo3azqr/Heu4vOw7NanNxZ2KnWDlmXwLLEEqOYnRssisax6+Rw64PkvkO8GUadXzKO2sQRgvna0Rev6nVQuoMgKpZHxgamtBba5epeWjEJ+oan/diDPrUn/bNXB/+c5XtpE4D1QN4OKno/VLCt0eHBi3Y6ignXy9Jv6nkr6aXeXkQ73DGAI4xP/MCiE4x2cz1js0uQpPUEqSlg9B8mHKzG+pR85ac5El38ZPuo9CqcPbG5BiqXHg6DZp/+8Ct4lx+5pbW4y5bGDwIDAQAB";
        //static string privateKey = @"MIIEvQIBADANBgkqhkiG9w0BAQEFAASCBKcwggSjAgEAAoIBAQCS+hQadDtIgL9dbnO0JYJlfP3kO2W95iQr8mCovles8r6Y247mQcSvNW4mpYQyZkKT/x4WRSYZ9+jdrOqv8d67i87Ds1qc3FnYqdYOWZfAssQSo5idGyyKxrHr5HDrg+S+Q7wZRp1fMo7axBGC+drRF6/qdVC6gyAqlkfGBqa0Ftrl6l5aMQn6hqf92IM+tSf9s1cH/5zle2kTgPVA3g4qej9UsK3R4cGLdjqKCdfL0m/qeSvppd5eRDvcMYAjjE/8wKITjHZzPWOzS5Ck9QSpKWD0HyYcrMb6lHzlpzkSXfxk+6j0Kpw9sbkGKpceDoNmn/7wK3iXH7mltbjLlsYPAgMBAAECggEAXf1amcg2mRjsR514lH1gM/KIkkmBuLzR6OCo+4AtpUXeqPXPHmR0mO78L+6s6WYHsYj1/pvdz8F/wzLvKfDs1NaFNRUfHyyysCF759VXfD1Vse24jM9x3pVN9mIx7Ap+X0YFpcxImzZDsJat9Co/ynLxZmf7ZiqwiUttPq/GL2dtkjeES6a2KYFy2D+PwUB6Jfo8JUVZWFTnSxyjhBULdQu0DMaC8+VJTsMGvN/YWgl7KMHDyYcsHjYIY/m/tdC88PjB+h/TvzUaioYAOT5kG/adQuGa9793b0z2HRaAq55fCvXuMDlu6fXiPyZbV1AoBh6n2/pUkrEm1s5+l17V0QKBgQDPbidPenBQ4NC2LyluW37PjnJi7C7PtQp+rSII8Zk95ugw/NNmcG1rKKtvMOwLjxOZsdf3UJSf12/WVe2lG/DXf0OSMsN/Rk7uRgUkmrzmnPg147C5J9JwCgkm7GR3KLE0/1q6MSgcQWMWQyfdaT+dfR5d4UAMnF+ApEWQE/oyqwKBgQC1ZDVqQntPJOEOFBvSb6puiB/evqeN6K3OQ8xOoxiXkN7UvR/yX+0H2EDVrxsaRyrTIQJfl7e5Bt8bXoxA3tNL0M7Voslk1o31/ChjkPDTLop26IOlmMkYPTOM76R630jOU/H4jv5Z/tfmnnRpHXJo6/6RqVMjSL5hfertimOaLQKBgC8JTnayT/e3EvzM8vsoWjgcmAmgfvjwl6GkBty6VEJ6Mtqw6gsHoXg0L7O2B0CTwCEQ9+UH67vXMXAL6iiPjmx/WkYzpqscuVdEn3PudrlgjNRDflZuFkT7sZmW7y0qGAzpfpxL+0l09lAdCFQnwpomvhURt+FkMC/OkEucjBajAoGBALL3hPArWehTda1jT7QHsrtNmUw3BbAw81NAd1La/keEiyaQ1vVXidEkn4t1MiNyNiGLPwE7+uwWiIhDd9QFRapXAcusylGwku4xdVQPTFzAXaNGc6UuIrLEp5kVVE5bAUV5c5MO2ovGshP7INYZVKmKtmfXDY0Rl60vBFyMHwudAoGAXE9ZYKPG2h7itfeINb1FQU4Do6qD3+3Qfaih6K784dNrOOCUSKAMkMZ3ZgSAGG2tgj//cT6Mco19dzeLYp9pK6ijHHSjiJ6cFvvfoVJBowT+2NxfURmJPJ3boRBt1kjuPb1M333pz/boBlO/8iYy3d6tRrOsFaKCxvihxeVTDik=";

        #region 登录取令牌
        private async Task<ResponseModel<string>> LoginForToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            try
            {
                var postData = JsonConvert.SerializeObject(new { appId = MerchantId, appKey = GetParkFeeEncryptKeyConfig(0), publicKey = GetParkFeeEncryptKeyConfig(1), signType = "MD5" });
                //var sign = EncryptHelper.RSAFromPkcs8Sign(postData, privateKey);
                //sign = System.Web.HttpUtility.UrlEncode(sign);
                var sign = EncryptHelper.StrToMd5All(postData).ToUpper();
                result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> {
                    MerchantId,
                    sign
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 100)
                    {
                        res.Data = (string)contentJO["token"];
                    }
                    else
                    {
                        err = (string)contentJO["result"];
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
            if (!string.IsNullOrEmpty(err))
                throw new Exception(err);
            return res;
        }
        #endregion

        #region 查询停车费
        /// <summary>
        /// 查询停车费
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="cardID"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            //barcode有正常值->门前付,否则->提前付
            if (!string.IsNullOrEmpty(barcode))
            {
                return await GetParkingPaymentInfo1(plateNo, barcode, cardNo, memberCardID, memberCardNo, memberMobile, freeMinutes, freeAmount, couponId, parkId);
            }
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var tokenRes = await LoginForToken();
                var plgId = GetIndexConfig(parkId);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                   tokenRes.Data,
                  plgId,
                  parkId,
                  plateNo
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 100)
                    {
                        JObject contentData = JObject.Parse((string)contentJO["result"]);
                        var info = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentData["prcId"],
                            PlateNo = plateNo,
                            Barcode = barcode,
                            EntryTime = DateTime.Parse((string)contentData["enterTime"]),//入场时间
                            //ParkingMinutes = (int)contentJO["dataItems"][0]["attributes"]["serviceTime"] / 60,    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentData["paymoney"] * 100.0, // 单位(分)                          
                            ParkingFee = (double)contentData["paymoney"] * 100.0, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额单位(分) 
                            PaidAmount = (double)contentData["onlinePaymoney"] * 100.0,  // 已经支付过的金额
                        };
                        info.ParkingMinutes = (int)(DateTime.Now - info.EntryTime).TotalMinutes;
                        res.Data = info;
                    }
                    else
                    {
                        err = (string)contentJO["result"];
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

        public async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo1(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                //barcode有正常值->门前付,否则->提前付
                var tokenRes = await LoginForToken();
                var plgId = GetIndexConfig(parkId);

                //测试代码
                if ("20200703".Equals(DateTime.Now.ToString("yyyyMMdd")))
                    barcode = "6DFEC39821BD46C1A4D90FB6AC5B8284,71550165692D11EABC8E7CD30AC20B5E";
                //测试代码end

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo1", new List<string> {
                   tokenRes.Data,
                  plgId,
                  barcode.Split(',')[0],
                  barcode.Split(',')[1]
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 100)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["result"]["prcId"],
                            PlateNo = (string)contentJO["result"]["licensePlate"],
                            Barcode = barcode,
                            EntryTime = DateTime.Parse((string)contentJO["result"]["enterTime"]),//入场时间
                            ParkingMinutes = (int)contentJO["dataItems"][0]["attributes"]["serviceTime"] / 60,    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["result"]["paymoney"] * 100.0, // 单位(分)                          
                            ParkingFee = (double)contentJO["result"]["paymoney"] * 100.0, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额单位(分) 
                            PaidAmount = (double)contentJO["result"]["onlinePaymoney"] * 100.0,  // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["result"];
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
        /// 支付停车费
        /// </summary>
        /// <param name="order">订单</param>
        /// <returns></returns>
        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            //barcode有正常值->门前付,否则->提前付
            if (!string.IsNullOrEmpty(order.Barcode))
            {
                return await PayParkingFee1(order);
            }
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var tokenRes = await LoginForToken();
                var plgId = GetIndexConfig(order.ThirdParkCode);
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> {
                        tokenRes.Data,
                        plgId,
                        order.ThirdParkCode,
                        order.FeeID,
                        (order.ParkingFee/100).ToString(),
                        order.OrderTradeNo,
                        order.PlateNo
                    }, 1, IsProduct, pid: PID);

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["code"] == 100)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["result"];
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
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }

            return res;
        }


        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="order">订单</param>
        /// <returns></returns>
        public async Task<ResponseModel<bool>> PayParkingFee1(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee1");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var tokenRes = await LoginForToken();
                var plgId = GetIndexConfig(order.ThirdParkCode);
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee1", new List<string> {
                        tokenRes.Data,
                        plgId,
                        order.ThirdParkCode,
                        order.FeeID,
                        (order.ParkingFee/100).ToString(),
                        order.OrderTradeNo,
                        order.Barcode,
                        order.Barcode,
                    }, 1, IsProduct, pid: PID);


                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["code"] == 100)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["result"];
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
                err = string.Format("接口异常：{0}", ex.Message);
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
                // pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;　//无分页
                var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    serviceId = "3c.park.querycarparkingspot",
                    requestType = "DATA",
                    attributes = new
                    {
                        parkCode = parkId,
                        carNo = plateNo  //.IndexOf("-") > -1 ? plateNo : plateNo.Insert(1, "-") //车牌特殊处理 捷惠通寻车车牌不用做特殊处理
                    }
                });
                var token = await LoginForToken();
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string> {
                   MerchantId,
                   token.Data,
                   EncryptHelper.StrToMd5All(string.Concat(paramStr, ParkEncryptKey)),
                   paramStr
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        //if ((int)contentJO["dataItems"][0]["attributes"]["retcode"] == 0)
                        //{
                        res.Data = new List<CarLocInfo>();
                        res.Data.Add(new CarLocInfo()
                        {
                            AreaName = (string)contentJO["dataItems"][0]["attributes"]["areaName"],
                            FloorName = (string)contentJO["dataItems"][0]["attributes"]["floor"],
                            SpaceNo = (string)contentJO["dataItems"][0]["attributes"]["parkPlaceCode"],
                            PlateNo = string.IsNullOrWhiteSpace((string)contentJO["dataItems"][0]["attributes"]["carNo"]) ? "" : (string)contentJO["dataItems"][0]["attributes"]["carNo"],
                        });
                        //}
                        //else
                        //{
                        //    err = (string)contentJO["dataItems"][0]["attributes"]["retmsg"];
                        //}
                    }
                    else
                    {
                        err = (string)contentJO["message"];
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
                var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
                var sign = EncryptHelper.StrToMd5All(string.Format("timestamp={0}&{1}", timestamp, ParkEncryptKey));

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> {
                   timestamp,
                   sign,
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = parkId,
                            ParkName = (string)contentJO["dataItems"]["ScreenItems"][0]["ScreenName"],
                            FreeSpaceNum = (int)contentJO["dataItems"]["ScreenItems"][0]["RemainCount"],
                        });
                    }
                    else
                    {
                        err = (string)contentJO["message"];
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

        /// <summary>
        /// Token配置：星汇生活广场商业区停车场停车场组唯一标示_停车场ID,星汇生活广场住宅区停车场停车场组唯一标示_停车场ID
        /// </summary>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public string GetIndexConfig(string parkId)
        {
            if (string.IsNullOrEmpty(Token))
                return "";
            var text = Token.Split('_', ',');
            if (text[1] == parkId)
                return text[0];
            else
                return text[2];
        }

        /// <summary>
        /// 付费加密秘钥配置：appKey,publicKey
        /// </summary>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public string GetParkFeeEncryptKeyConfig(int index)
        {
            if (string.IsNullOrEmpty(ParkFeeEncryptKey))
                return "";
            var text = ParkFeeEncryptKey.Split(',');
            return text[index];
        }
    }
}
/*
 星汇商业区2号大门出口
大门ID:6DFEC39821BD46C1A4D90FB6AC5B8284
车道ID：71550165692D11EABC8E7CD30AC20B5E  

星汇商业区1号大门出口
大门ID：B604F4921FC24AF7AA82CF7A9283B8E0
车道ID：7157129F692D11EABC8E7CD30AC20B5E
 */
