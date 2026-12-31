using Mc.Park.BaseRepository;
using Mc.Park.Entity;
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
    /// 宁波高鑫广场 10836
    /// </summary>
    public class GxgcParkService : BaseParkService
    {
        private readonly string version = "2016-01-08";
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public GxgcParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private Dictionary<string, string> Init(string pid, Dictionary<string, string> dataDict)
        {
            Dictionary<string, string> pars = new Dictionary<string, string>();
            string encodePostData = UrlEncode(JsonConvert.SerializeObject(dataDict), Encoding.UTF8);
            pars.Add("data", encodePostData);
            pars.Add("accessKeyID", MerchantId);
            pars.Add("version", version);
            pars.Add("timestamp", TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString());
            pars.Add("commKey", pid);
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = $"&accessKeySecret={ParkFeeEncryptKey}"
            };
            string sign = verifier.GetSign1(pars);
            pars.Add("sign", sign.ToLower());
            pars.Remove("data");
            var content = verifier.GetFormContent(pars);
            pars.Add("urldata", content);
            pars.Add("formdata", encodePostData);
            return pars;
        }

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
                if (!string.IsNullOrEmpty(plateNo))
                    dataDict.Add("plateNum", plateNo);
                else
                    dataDict.Add("cardNo", cardNo);
                var newDataDict = Init(parkId, dataDict);
                var content = newDataDict["urldata"];
                var data = newDataDict["formdata"];

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo",
                    new List<string>() { content, data }, 1, IsProduct, pid: PID, postData: JsonConvert.SerializeObject(dataDict));

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["ecode"] == 0)
                    {
                        var dataJO = contentJO["data"];
                        string FeeId = string.Empty;
                        var FeeIdT = (string)dataJO["outTime"];
                        try
                        {
                            FeeId = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Parse(FeeIdT)).ToString();
                        }
                        catch { }
                        var parkingFeeInfo = new ParkingFeeInfo()
                        {
                            FeeId = FeeId,//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJO["inTime"]),
                            ParkingMinutes = (int)dataJO["parkTimeLong"],
                            ParkingTotalFee = ((double)dataJO["chargeMoney"]) * 100.0, // 单位(分)    因为total返回0                      
                            ParkingFee = ((double)dataJO["money"]) * 100.0, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = (double)dataJO["payOfMoney"] * 100.0
                        };
                        res.Data = parkingFeeInfo;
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
        /// 1.生成订单 2.支付停车费
        /// </summary>
        /// <param name="order">车费订单</param>
        /// <returns></returns>
        public async Task<string> PayOrder(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;

            var dataDict = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(order.PlateNo))
                dataDict.Add("plateNum", order.PlateNo);
            else
                dataDict.Add("cardNo", order.MemberInfo?.CardNo);
            dataDict.Add("money", ((decimal)order.ParkingFee / 100m).ToString());
            dataDict.Add("otime", order.FeeID);

            var newDataDict = Init(order.ThirdParkCode, dataDict);
            var content = newDataDict["urldata"];
            var data = newDataDict["formdata"];

            result = await HttpRequestUtil.SendRequest(MallID, "PayOrder", new List<string>()
            {
                content,
                data
            }, 1, IsProduct, pid: PID, postData: JsonConvert.SerializeObject(dataDict));

            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if ((int)contentJO["ecode"] == 0)
                {
                    err = "";
                    var dataJO = contentJO["data"];
                    return (string)dataJO["orderNo"];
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
            if (!string.IsNullOrEmpty(err))
            {
                throw new Exception(err);
            }
            return "";
        }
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

                string pt = "0";//0：现金 99:其他
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliJsPay:
                        pt = "2";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        pt = "1";
                        break;
                    default:
                        pt = "99";
                        break;
                }
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var orderNo = await PayOrder(order);

                        var dataDict = new Dictionary<string, string>();
                        if (!string.IsNullOrEmpty(order.PlateNo))
                            dataDict.Add("plateNum", order.PlateNo);
                        else
                            dataDict.Add("cardNo", order.MemberInfo?.CardNo);
                        dataDict.Add("payType", pt);
                        dataDict.Add("orderNo", orderNo);
                        dataDict.Add("tradeNo", order.PaymentPlatformTradeNo ?? "");
                        dataDict.Add("realMoney", ((decimal)order.OrderPrice / 100m).ToString());
                        dataDict.Add("payTime", TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString());
                        dataDict.Add("reduceCost", ((decimal)order.FreeAmount / 100m).ToString());
                        var newDataDict = Init(order.ThirdParkCode, dataDict);
                        var content = newDataDict["urldata"];
                        var data = newDataDict["formdata"];

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            content,
                            data
                        }, 1, IsProduct, pid: PID, postData: JsonConvert.SerializeObject(dataDict));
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
                        if ((int)contentJO["ecode"] == 0)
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


