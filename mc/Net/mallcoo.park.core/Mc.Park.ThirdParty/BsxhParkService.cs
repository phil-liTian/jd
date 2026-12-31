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
     public class BsxhParkService : BaseParkService
    {
        #region 构造函数 
        /// <summary>
        /// 宝山旭辉 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public BsxhParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion



        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string sign = string.Empty;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                StringBuilder st = new StringBuilder();
                st.AppendFormat("{0}", MerchantId);
                st.AppendFormat("plate={0}", plateNo);
                sign = EncryptHelper.StrToMd5All(st.ToString()).ToUpper();
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   "300",
                   plateNo,
                   sign
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);

                    if (contentJO["status"].ToString() == "Y")
                    {
                        var contentJOD = contentJO["object"];
                        var IsShoworder = contentJO["object"].ToString().Contains("order_no");
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJOD["order_no"],//停简单交易号                          
                            EntryTime = DateTime.Parse((string)contentJOD["inTime"]),//入场时间
                            ParkingMinutes = (int)((double)contentJOD["parkTime"] * 60),    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJOD["price"] * 100, // 单位(分)                          
                            ParkingFee = (double)contentJOD["price"] * 100, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, //  已经支付过的金额
                        };
                        if (!IsShoworder)
                        {
                            res.Data.ParkingFee = 0;
                            res.Data.PaidAmount = (double)contentJOD["actualFee"] * 100;//已经支付过的金额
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
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }

            return res;
        }


        #region 支付停车费
        /// <summary>
        /// 停车费支付接口
        /// </summary>
        /// <param name="order">车费订单</param>
        /// <returns></returns>
        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            string sign = string.Empty;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                string payType = "0";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.WxMin:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "4";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                StringBuilder sb = new StringBuilder();
                Dictionary<string, object> dic = new Dictionary<string, object>();
                dic.Add("order_no", order.FeeID);
                dic.Add("actualFee", string.Format("{0:N}", order.ParkingFee / 100));
                dic.Add("paySerialid", order.OrderNo);
                dic.Add("payTime", string.Format("{0:yyyy-MM-dd HH:mm:ss}", order.PayTime));
                dic.Add("payStatus", "SUCCESS");
                dic.Add("tradeType", "MALLCOO");
                Dictionary<string, object> dics = dic.OrderBy(x => x.Key).ToDictionary(x => x.Key, p => p.Value);
                string[] arr = dics.Keys.ToArray();
                sb.AppendFormat("{0}", MerchantId);
                foreach (var key in arr)
                {
                    if (!string.IsNullOrEmpty(dics[key].ToString()))
                    {
                        sb.AppendFormat("{0}={1}&", key, dics[key].ToString());
                    }
                }
                string param = sb.Remove(sb.Length - 1, 1).ToString();
                sign = EncryptHelper.StrToMd5All(param.ToString()).ToUpper();
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           "310",
                           order.FeeID,
                           order.OrderNo,
                           string.Format("{0:yyyy-MM-dd HH:mm:ss}", order.PayTime),
                           "SUCCESS",
                           "MALLCOO",
                           string.Format("{0:N}", order.ParkingFee/100),
                           sign
                        }, 1, IsProduct, pid: PID);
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
                        if (contentJO["status"].ToString() == "Y")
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
