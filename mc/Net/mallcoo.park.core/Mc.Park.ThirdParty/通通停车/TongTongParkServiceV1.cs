using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 供应商：通通停车
    /// 分应用，不同接口不同配置
    /// </summary>
    public class TongTongParkServiceV1 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public TongTongParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 加密
        private Tuple<string, Dictionary<string, string>> Init(string method, string dataJsonString)
        {
            string appid = string.Empty;
            string secret = string.Empty;
            string groupCode = string.Empty;
            appid =  MerchantId;
            secret =  ParkFeeEncryptKey;
            groupCode =  Token;
            if (method.ToLower() == "getparkspace")
            {
                var tempParam = ParkEncryptKey;
                appid = tempParam.Split(",")[0];
                if (tempParam.Split(",").Length > 1)
                {
                    secret = tempParam.Split(",")[1];
                }
                if (tempParam.Split(",").Length > 2)
                {
                    groupCode = tempParam.Split(",")[2];
                }
            }
            var publicParam = new Dictionary<string, string>();
            publicParam.Add("accessID", HttpUtility.UrlEncode(appid));
            publicParam.Add("apiCode", HttpUtility.UrlEncode(method));
            publicParam.Add("groupCode", HttpUtility.UrlEncode(groupCode));
            var ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            // var ts = "2023-10-30 15:55:01";
            publicParam.Add("timestamp", HttpUtility.UrlEncode(ts).ToUpper());

            publicParam.Add("param", UrlEncodeByJava(dataJsonString));
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = secret
            };
            var signModel = verifier.GetSignWithSecretName(publicParam, "secretKey");

            var signMD5 = signModel.Item2;
            publicParam.Add("sign", signMD5);
            return new Tuple<string, Dictionary<string, string>>(signModel.Item1, publicParam);
        }

        public string UrlEncodeByJava(string str)
        {
            StringBuilder builder = new StringBuilder();
            foreach (char c in str)
            {
                if (HttpUtility.UrlEncode(c.ToString()).Length > 1)
                {
                    builder.Append(HttpUtility.UrlEncode(c.ToString()).ToUpper());
                }
                else
                {
                    // 时间中间空格转为+
                    if (c == ' ')
                    {
                        builder.Append("+"); 
                    }
                    else
                    {
                        builder.Append(c);
                    }
                }
            }
            return builder.ToString();
        }
        #endregion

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
                var data = new SortedDictionary<string, object>();
                data.Add("plate", plateNo);
                data.Add("parkCode", parkId);
                if (freeMinutes > 0)
                {
                    data.Add("onlineFreeMinute", freeMinutes);
                }
                if (freeAmount > 0)
                {
                    data.Add("onlineFreeAmount", freeAmount.ConvertUnit('/'));
                }

                var signRes = Init("calfee", Newtonsoft.Json.JsonConvert.SerializeObject(data));
                var temp = signRes.Item2;

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   GetParam(temp)
                }, 1, IsProduct, pid: PID, postData: signRes.Item1); 

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["resultCode"] == "200" && (bool)contentJO["success"])
                    {
                        var dataJO = contentJO["data"];
                        int ParkingMinutes = 0;
                        try
                        {
                            var EntryTime = DateTime.Parse((string)dataJO["startTime"]);
                            var EndTime = DateTime.Parse((string)dataJO["endTime"]);
                            ParkingMinutes = (int)(EndTime - EntryTime).TotalMinutes;
                        }
                        catch (Exception ex){
                        }
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["billID"],//停车场交易号                         
                            EntryTime = DateTime.Parse((string)dataJO["startTime"]),
                            ParkingMinutes = ParkingMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = (double)dataJO["should"] * 100.0 + (double)dataJO["freeMoney"] * 100.0 + (double)dataJO["advPaid"] * 100.0, // 单位(分)                          
                            ParkingFee = (double)dataJO["should"] * 100.0 + (double)dataJO["freeMoney"] * 100.0, // 单位(分)
                            FreeAmount = (double)dataJO["freeMoney"] * 100.0, // 优惠总金额
                            PaidAmount = (double)dataJO["advPaid"] * 100.0,
                            FeeAttachID = (string)dataJO["endTime"]
                        };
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
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        int payType = 0;// 付方式 0现金（默认） 1 支付宝 2 微信 3 银联支付 6 翼支付 7 招行一网通支付 8 工 行支付 9 招行停车云 10 POS机 11 建行龙支付 12 深圳建行龙支付 13 成都招行无感支付 14 银联商务 20 ETC
                        switch (order.PayType)
                        {
                            case Park.Enum.PayType.AliAppPay:
                            case Park.Enum.PayType.AliWapPay:
                            case Park.Enum.PayType.AliPay:
                            case Park.Enum.PayType.AliPayWap:
                            case Park.Enum.PayType.AliNoSec:
                            case Park.Enum.PayType.AliJsPay:
                            case Park.Enum.PayType.AliMinPay:
                                payType = 1;
                                break;
                            case Park.Enum.PayType.MpPay:
                            case Park.Enum.PayType.WeixinPay:
                            case Park.Enum.PayType.WftWx:
                            case Park.Enum.PayType.WxNoSec:
                            case Park.Enum.PayType.WxMin:
                            case Park.Enum.PayType.WxPointNoSec:
                                payType = 2;
                                break;
                        }
                        var data = new SortedDictionary<string, object>();
                        data.Add("plate", order.PlateNo); 
                        data.Add("parkCode", order.ThirdParkCode); 
                        data.Add("time", order.FeeAttachID);
                        data.Add("paid", order.OrderPrice.ConvertUnit('/'));
                        data.Add("payType", payType);
                        data.Add("orderID", order.OrderTradeNo);
                        data.Add("payTime", order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        if(!string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo))
                        {
                            data.Add("tradeNo", order.PaymentPlatformTradeNo);
                        }
                        if (order.TotalDiscount > 0)
                        {
                            data.Add("thirdDetail", "猫酷优惠");
                            data.Add("onlineFreeMoney", ((double)order.TotalDiscount).ConvertUnit('/'));
                        }

                        var signRes = Init("addbill", Newtonsoft.Json.JsonConvert.SerializeObject(data));
                        var temp = signRes.Item2;

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           GetParam(temp)
                        }, 1, IsProduct, pid: PID, postData: signRes.Item1);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resultCode\":\"200\",\"success\":\"true\",\"message\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((string)contentJO["resultCode"] == "200" && (bool)contentJO["success"])
                        {
                            res.Data = true;
                            err = "";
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

                    //只有获取数据出错时延迟
                    if (!res.Data)
                    {
                        await Task.Delay(retryInterval* 1000);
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
                var data = new SortedDictionary<string, object>();
                data.Add("parkCode", parkId);
                var signRes = Init("getparkspace", Newtonsoft.Json.JsonConvert.SerializeObject(data));
                var temp = signRes.Item2;
                
                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string>
                {
                    GetParam(temp)
                }, 0, IsProduct, pid: PID, postData: signRes.Item1);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["resultCode"] == "200" && (bool)contentJO["success"])
                    {
                        var dataJO = contentJO["data"];
                        if (dataJO != null)
                        {
                            res.Data = new List<FreeSpaceNumInfo>();
                            res.Data.Add(new FreeSpaceNumInfo()
                            {
                                ParkCode = parkId,
                                ParkName = "",
                                FreeSpaceNum = (int)dataJO["space"]//剩余车位数
                            });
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


        private string GetParam(Dictionary<string, string> dataDict)
        {
            var pars = dataDict;

            string[] arrKeys = pars.Keys.ToArray();
            Array.Sort(arrKeys, string.CompareOrdinal);

            StringBuilder data = new StringBuilder();
            foreach (var key in arrKeys)
            {
                if (!string.IsNullOrEmpty(pars[key]))
                {
                    data.AppendFormat("{0}={1}&", key, pars[key]);
                }
            }
            data.Remove(data.Length - 1, 1);
            return data.ToString();
        }
    }
}
