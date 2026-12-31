using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty
{
    public class JrhParkServiceV2 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public JrhParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion
        private string UrlEncode(string temp, Encoding encoding)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < temp.Length; i++)
            {
                string t = temp[i].ToString();
                string k = HttpUtility.UrlEncode(t, encoding);
                if (t == k)
                {
                    stringBuilder.Append(t);
                }
                else
                {
                    stringBuilder.Append(k.ToUpper());
                }
            }
            return stringBuilder.ToString();
        }

        Dictionary<string, string> Init(string method, Dictionary<string, string> dataDict)
        {
            var param = JsonConvert.SerializeObject(dataDict);
            Dictionary<string, string> pars = new Dictionary<string, string>();
            pars.Add("accessID", System.Web.HttpUtility.UrlEncode(MerchantId));
            pars.Add("apiCode", System.Web.HttpUtility.UrlEncode(method));
            pars.Add("groupCode", System.Web.HttpUtility.UrlEncode(Token));
            pars.Add("timestamp", UrlEncode(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), Encoding.UTF8));
            pars.Add("param", UrlEncode(param, Encoding.UTF8));
            //if (dataDict != null)
            //{
            //    foreach (var d in dataDict)
            //    {
            //        pars.Add(d.Key, d.Value);
            //    }
            //}

            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = $"&secretKey={ParkFeeEncryptKey}",
            };
            string sign = verifier.GetSign1(pars);
            pars.Add("sign", sign);

            return pars;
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
                dataDict.Add("parkCode", parkId);
                dataDict.Add("plate", plateNo);
                dataDict.Add("onlineFreeMinute", freeMinutes.ToString(""));
                dataDict.Add("onlineFreeAmount", (freeAmount/100.0).ToString("#.##"));
                var data = Init("calfee", dataDict);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", data.Values.ToList(), 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 200)
                    {
                        var dataJO = contentJO["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["billID"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJO["startTime"]),
                            ParkingMinutes = (int)(DateTime.Now - DateTime.Parse((string)dataJO["startTime"])).TotalMinutes,// 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["should"] + (double)dataJO["freeMoney"] + (double)dataJO["advPaid"]) * 100.0, // 单位(分)                          
                            ParkingFee = (double)dataJO["should"] * 100.0 + (double)dataJO["freeMoney"] * 100.0, // 单位(分)
                            FreeAmount = (double)dataJO["freeMoney"] * 100.0, // 优惠总金额
                            PaidAmount = (double)dataJO["advPaid"] * 100.0, // 已经支付过的金额
                            FeeAttachID = DateTime.Parse((string)dataJO["endTime"]).ToString("yyyy-MM-dd HH:mm:ss")
                        };
                    }
                    else
                    {
                        err = string.IsNullOrEmpty((string)contentJO["message"]) ? "车辆未入场" : (string)contentJO["message"];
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
            /*
            
             */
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

                string payType = "0";//默认 现金
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.CmbPay:
                        payType = "7";
                        break;
                }

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("plate", order.PlateNo);
                dataDict.Add("parkCode", order.ThirdParkCode);
                dataDict.Add("time", order.FeeAttachID);
                dataDict.Add("paid", order.OrderPrice.ConvertUnit('/').ToString());
                dataDict.Add("billID", order.FeeID);
                dataDict.Add("payType", payType);
                dataDict.Add("orderID", order.OrderTradeNo);
                var data = Init("addbill", dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", data.Values.ToList(), 1, IsProduct, pid: PID);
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
                        if ((int)contentJO["resultCode"] == 200)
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
