using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty
{
    public class JBHParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 金宝汇 12002
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public JBHParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion
        private MethodConfig Init(string method, string param, string apiCode)
        {
            var dataDict = new SortedDictionary<string, string>();
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            dataDict.Add("accessID", MerchantId);
            dataDict.Add("apiCode", apiCode);
            dataDict.Add("timestamp", timestamp);
            dataDict.Add("groupCode", Token);
            dataDict.Add("param", param);
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                var urlStr = HttpUtility.UrlEncode(dataDict[key], Encoding.UTF8);
                var urlCode = Regex.Matches(urlStr, "%[a-f0-9]{2}", RegexOptions.Compiled).Cast<Match>().Select(m => m.Value).Distinct();
                foreach (string item in urlCode)
                {
                    urlStr = urlStr.Replace(item, item.ToUpper());
                }
                builder.AppendFormat("{0}={1}&", key, urlStr);
            }
            var arrString = builder.ToString() + "secretKey=" + ParkFeeEncryptKey;
            var sign = EncryptHelper.StrToMd5All(arrString).ToUpper();
            var url = builder.ToString() + "sign=" + sign;
            var methodConfig = Config.MethodConfigs.FirstOrDefault(n => n.Method == method);
            methodConfig.RelativeUrl = "?" + url;
            return methodConfig;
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

                var obj = new
                {
                    plate = plateNo,
                    parkCode = parkId,
                    onlineFreeMinute = freeMinutes,
                    onlineFreeAmount = freeAmount / 100.0,
                };
                var methodConfig = Init("GetParkingPaymentInfo",JsonConvert.SerializeObject(obj), "calfee");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { }, 1, IsProduct, pid: PID, methodConfig: methodConfig);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["success"])
                    {
                        var dataJo = contentJO["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeAttachID = (string)dataJo["endTime"],
                            FeeId = (string)dataJo["billID"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJo["startTime"]),
                            ParkingMinutes = (int)(DateTime.Parse((string)dataJo["endTime"]) - DateTime.Parse((string)dataJo["startTime"])).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJo["advPaid"]).ConvertUnit('*') + ((double)dataJo["should"]).ConvertUnit('*')+ ((double)dataJo["freeMoney"]).ConvertUnit('*'), // 单位(分)                          
                            ParkingFee = ((double)dataJo["should"]).ConvertUnit('*')+ ((double)dataJo["freeMoney"]).ConvertUnit('*'), // 单位(分)
                            FreeAmount = ((double)dataJo["freeMoney"]).ConvertUnit('*'), // 优惠总金额
                            PaidAmount = ((double)dataJo["advPaid"]).ConvertUnit('*'), // 已经支付过的金额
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
        /// <summary>
        /// 缴费
        /// </summary>
        /// <param name="order"></param>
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
                int payType = 0;//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliNoSec:
                        payType = 1;
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = 2;
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = 3;
                        break;
                    case Park.Enum.PayType.CmbPay:
                        payType = 7;
                        break;
                    case Park.Enum.PayType.UmsWxPay:
                        payType = 14;
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var obj =new 
                        {
                            plate = order.PlateNo,
                            parkCode= order.ThirdParkCode,
                            time= order.FeeAttachID,
                            paid =order.OrderPrice / 100.0,
                            payType=payType,
                            orderID = order.OrderNo,
                            billID=order.FeeID,
                            payTime=(order.PayTime ?? DateTime.Now).ToString("yyyy-MM-dd HH:mm:ss"),
                            inTime= order.EntryTime,
                            thirdDetail= JsonConvert.SerializeObject(order.DeductionDetails),
                            onlineFreeMoney= (order.FreeAmount / 100).ToString(),
                            tradeNo= order.OrderTradeNo
                        };
                        var methodConfig =Init("PayParkingFee",JsonConvert.SerializeObject(obj), "addbill");
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {

                        }, 1, IsProduct, pid: PID, methodConfig: methodConfig);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"success\":true,\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject conentJO = JObject.Parse(result.Data.Response);

                        if (((bool)conentJO["success"]))
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)conentJO["message"];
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
    }
}
