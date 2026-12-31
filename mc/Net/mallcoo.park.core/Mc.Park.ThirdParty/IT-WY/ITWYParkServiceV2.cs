using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Nest;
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
    /// 文档地址：
    /// http://it-wy.cn/api-cloud4g-v2/%E6%A0%87%E5%87%86%E6%8E%A5%E5%8F%A3/%E6%9F%A5%E8%AF%A2%E5%81%9C%E8%BD%A6%E8%B4%B9.html
    /// </summary>
    public class ITWYParkServiceV2 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ITWYParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }

        private int successCode = 1;
        private string couponName = "第三方优惠券";
        private string keyName = "Key";

        #endregion

        #region 加密
        private Tuple<string, string> Init(SortedDictionary<string, object> dataDict, string concatStr = "&")
        {
            //dataDict.Add(keyName, ParkFeeEncryptKey);
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                builder.AppendFormat("{0}={1}{2}", key, dataDict[key], concatStr);
            }
            builder.AppendFormat("{0}={1}", keyName, ParkFeeEncryptKey);
            var paramStr = builder.ToString();
            if (!string.IsNullOrEmpty(paramStr) && paramStr.EndsWith(concatStr))
            {
                paramStr = paramStr.Substring(0, paramStr.Length - concatStr.Length);
            }
            var sign = EncryptHelper.StrToMd5All(paramStr).ToUpper();
            // 检查是否包含"key"键，如果包含则移除
            if (dataDict.ContainsKey(keyName))
            {
                dataDict.Remove(keyName);
            }
            return new Tuple<string, string>(sign, paramStr);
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
                data.Add("ParkID", parkId);
                data.Add("PlateNumber", plateNo);
                data.Add("Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                var sign = Init(data);
                data.Add("Sign", sign.Item1);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   Newtonsoft.Json.JsonConvert.SerializeObject(data)
                }, 1, IsProduct, pid: PID, postData: sign.Item2); 

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["Code"] == successCode)
                    {
                        var dataJO = contentJO["Data"];
                        int ParkingMinutes = 0;
                        DateTime EntryTime = DateTime.Parse((string)dataJO["InTime"]);
                        try
                        {
                            DateTime now = DateTime.Now;
                            ParkingMinutes = CommonHelper.GetParkingMunitesByTime(now, EntryTime);
                        }
                        catch { }
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["OrderID"],//停车场交易号                  
                            EntryTime = EntryTime,
                            ParkingMinutes = ParkingMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = (double)dataJO["PayMoney"] - (double)dataJO["CouponMoney"] - (double)dataJO["HavePaid"], // 单位(分)                          
                            ParkingFee = (double)dataJO["PayMoney"] - (double)dataJO["CouponMoney"] - (double)dataJO["HavePaid"], // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0
                        };
                    }
                    else
                    {
                        err = (string)contentJO["Msg"];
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
                bool isSendCouponSuc = false;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        if (order.TotalDiscount > 0 && !isSendCouponSuc)
                        {
                            // 券发送
                            isSendCouponSuc = await SendCoupon(order.ParkName, order.ThirdParkCode, order.PlateNo, 3, order.TotalDiscount);
                            if (!isSendCouponSuc)
                            {
                                res.Data = false;
                                await Task.Delay(retryInterval * 1000);
                                continue;
                            }
                            isSendCouponSuc = true;
                        }

                        int feeTypeV = 3;
                        switch (order.PayType)
                        {
                            case Park.Enum.PayType.AliAppPay:
                            case Park.Enum.PayType.AliWapPay:
                            case Park.Enum.PayType.AliPay:
                            case Park.Enum.PayType.AliPayWap:
                            case Park.Enum.PayType.AliNoSec:
                            case Park.Enum.PayType.AliJsPay:
                            case Park.Enum.PayType.AliMinPay:
                                feeTypeV = 1;
                                break;
                            case Park.Enum.PayType.WeixinPay:
                            case Park.Enum.PayType.WftWx:
                            case Park.Enum.PayType.WxNoSec:
                            case Park.Enum.PayType.WxMin:
                            case Park.Enum.PayType.WxPointNoSec:
                                feeTypeV = 2;
                                break;
                        }
                        var data = new SortedDictionary<string, object>();
                        data.Add("ParkID", order.ThirdParkCode);
                        data.Add("Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        data.Add("PlateNumber", order.PlateNo);
                        data.Add("PayMoney", order.OrderPrice);
                        data.Add("PayType", feeTypeV);
                        data.Add("PayTime", CommonHelper.GetPayedTime(order.PayTime));
                        data.Add("PaySN", order.OrderTradeNo);
                        var signRes = Init(data);
                        data.Add("Sign", signRes.Item1);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           Newtonsoft.Json.JsonConvert.SerializeObject(data)
                        }, 1, IsProduct, pid: PID, postData: signRes.Item2);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"Code\": 1,\"Msg\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["Code"] == successCode)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["Msg"];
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


        /// <summary>
        /// 商场发券
        /// </summary>
        /// <param name="parkName"></param>
        /// <param name="parkingno"></param>
        /// <param name="plateNo"></param>
        /// <param name="shopName"></param>
        /// <param name="deductionName"></param>
        /// <returns></returns>
        private async Task<bool> SendCoupon(string parkName, string parkingno, string plateNo, int couponType, int discount)
        {
            bool parking = false;
            string err = string.Empty;
            try
            {
                string CouponEndTime = DateTime.Now.AddMinutes(5).ToString("yyyy-MM-dd HH:mm:ss");
                var data = new SortedDictionary<string, object>();
                data.Add("ParkID", parkingno);
                data.Add("PlateNumber", plateNo);
                data.Add("CouponType", couponType);
                data.Add("CouponSN", Guid.NewGuid().ToString("N"));
                //时长券单位分钟，金额券单位元
                data.Add("CouponValue", discount);
                data.Add("CouponName", couponName);
                data.Add("CouponEndTime", CouponEndTime);
                data.Add("Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                var sign = Init(data);
                data.Add("Sign", sign.Item1);
                var result = await HttpRequestUtil.SendRequest(MallID, "SendCoupon", new List<string>()
                {
                   Newtonsoft.Json.JsonConvert.SerializeObject(data)
                }, 1, IsProduct, pid: PID, postData: sign.Item2);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["Code"] == successCode)
                    {
                        parking = true;
                    }
                    else
                    {
                        err = (string)contentJO["ErrMsg"];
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
            return parking;

        }


    }
}
