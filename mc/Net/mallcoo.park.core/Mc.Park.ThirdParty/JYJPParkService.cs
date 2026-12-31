using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 金隅佳品mall 测试|  正式|10174
    /// </summary>
    public class JYJPParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public JYJPParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        //static readonly string partner = "f9bfb6ec05624c5ab61b1e7cdcacf01a";
        //static readonly string secret = "f9553f4ea53f403caf201ec5954e433d";
        public virtual string partner { get { return "d6a374762dca4d86ae3f339af62705a3"; } }
        public virtual string secret { get { return "e3297d844ec244e2b119e51c59b8d9ea"; } }

        string Init(string method, Dictionary<string, string> dataDict)
        {
            var pars = new Dictionary<string, string>();
            pars.Add("version", "1.0");
            pars.Add("partner", partner);
            pars.Add("timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            pars.Add("charset", "utf-8");
            pars.Add("service", method);

            if (dataDict != null)
            {
                foreach (var d in dataDict)
                {
                    pars.Add(d.Key, d.Value);
                }
            }

            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = secret
            };
            string sign = verifier.GetSign(pars);

            pars.Add("sign", sign);
            pars.Add("signType", "md5");
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(pars);
            return json;
        }

        public string Init1(string method, Dictionary<string, string> dataDict = null)
        {
            var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
            var pars = new Dictionary<string, string>();
            pars.Add("appId", "aaa28a91466cf4a57ae58447312f030b");
            //pars.Add("params", "");
            pars.Add("partnerId", "P0005");
            pars.Add("seqNo", timestamp);
            pars.Add("action", method);
            pars.Add("timestamp", timestamp);
            pars.Add("version", "1.0");

            if (dataDict != null)
            {
                foreach (var d in dataDict)
                {
                    pars.Add(d.Key, d.Value);
                }
            }

            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = "&f0573b1517e9e746358fb18880a846d6"
            };
            string sign = verifier.GetSign(pars);
            pars.Add("sign", sign.ToLower());

            //pars.Remove("params");
            //string data = verifier.GetData(pars);
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(pars);

            var jObject = JObject.Parse(json);
            jObject["timestamp"] = long.Parse(jObject["timestamp"].ToString());
            json = Newtonsoft.Json.JsonConvert.SerializeObject(jObject);

            return json;
        }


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
        public async Task<ResponseModel<ParkingFeeInfo>> test(string json)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "test", new List<string>() { json }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["isSuccess"] == 0 && contentJO["returnCode"].ToString().Equals("T", StringComparison.OrdinalIgnoreCase))
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            //FeeId = (string)contentJO["tradeId"],//停车场交易号      
                            //FeeAttachID = (string)contentJO["accountId"],//订单核算id
                            //EntryTime = DateTime.ParseExact((string)contentJO["inDt"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                            //ParkingMinutes = ((int)contentJO["parkTime"]).ConvertUnit('/'),    // 停车时长（分钟）
                            //ParkingTotalFee = ((double)contentJO["totalAmount"]).ConvertUnit(), // 单位(分)                          
                            //ParkingFee = ((double)contentJO["unPayAmount"]).ConvertUnit(), // 单位(分)
                            //FreeAmount = ((double)contentJO["freeMinsAmount"]).ConvertUnit() + freeAmount, // 优惠总金额
                            //PaidAmount = ((double)contentJO["paidAmount"]).ConvertUnit(), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["errorMSG"];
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
                var dataDict = new Dictionary<string, string>();
                //dataDict.Add("service", "parkhub.order.infoForFreeMins");
                dataDict.Add("carNum", plateNo);
                dataDict.Add("freeMins", freeMinutes.ToString());
                //var pars = GeneratePars(dataDict);
                var pars = Init("parkhub.order.infoForFreeMins", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { pars }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["isSuccess"] == 0 && contentJO["returnCode"].ToString().Equals("T", StringComparison.OrdinalIgnoreCase))
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["tradeId"],//停车场交易号      
                            FeeAttachID = (string)contentJO["accountId"],//订单核算id
                            EntryTime = DateTime.ParseExact((string)contentJO["inDt"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                            ParkingMinutes = ((int)contentJO["parkTime"]).ConvertUnit('/'),    // 停车时长（分钟）
                            ParkingTotalFee = ((double)contentJO["totalAmount"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)contentJO["unPayAmount"]).ConvertUnit(), // 单位(分)
                            FreeAmount = ((double)contentJO["freeMinsAmount"]).ConvertUnit() + freeAmount, // 优惠总金额
                            PaidAmount = ((double)contentJO["paidAmount"]).ConvertUnit(), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["errorMSG"];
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

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dataDict = new Dictionary<string, string>();
                        //dataDict.Add("service", "parkhub.order.deductionNotSettle");
                        dataDict.Add("tradeId", order.FeeID);
                        dataDict.Add("deductionAmount", order.ParkingFee.ConvertUnit('/').ToString("f2"));
                        dataDict.Add("outTradeNo", DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                        dataDict.Add("accountId", order.FeeAttachID);
                        //var pars = GeneratePars(dataDict);
                        var pars = Init("parkhub.order.deductionNotSettle", dataDict);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>() { pars }, 1, IsProduct, pid: PID);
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
                        if ((int)contentJO["isSuccess"] == 0 && contentJO["returnCode"].ToString().Equals("T", StringComparison.OrdinalIgnoreCase))
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["errorMSG"];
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

        //string GeneratePars(Dictionary<string, string> dataDict)
        //{
        //    var pars = new Dictionary<string, string>();
        //    pars.Add("version", "1.0");
        //    pars.Add("partner", partner);
        //    pars.Add("timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        //    pars.Add("charset", "utf-8");
        //    //pars.Add("service", method);

        //    if (dataDict != null)
        //    {
        //        foreach (var d in dataDict)
        //        {
        //            pars.Add(d.Key, d.Value);
        //        }
        //    }

        //    string[] arrKeys = pars.Keys.ToArray();
        //    Array.Sort(arrKeys, string.CompareOrdinal);

        //    StringBuilder data = new StringBuilder();
        //    foreach (var key in arrKeys)
        //    {
        //        data.AppendFormat("{0}={1}&", key, pars[key]);
        //    }
        //    data.Remove(data.Length - 1, 1);
        //    data.Append(secret);
        //    string sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(data.ToString());
        //    pars.Add("sign", sign);
        //    pars.Add("signType", "md5");
        //    var json = Newtonsoft.Json.JsonConvert.SerializeObject(pars);
        //    return json;
        //}
    }
}
