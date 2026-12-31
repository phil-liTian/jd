using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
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
    /// http://it-wy.cn/api-standard/%E6%A0%87%E5%87%86%E4%BA%91%E6%8E%A5%E5%8F%A3/%E7%AD%BE%E5%90%8D%E8%A7%84%E5%88%99.html
    /// </summary>
    public class ITWYParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ITWYParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }

        private int successCode = 1;
        private string couponName = "券名称";
        private string keyName = "key";
        #endregion

        #region 加密
        private string Init(SortedDictionary<string, object> dataDict, string concatStr = "&")
        {
            dataDict.Add(keyName, ParkFeeEncryptKey);
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
              builder.AppendFormat("{0}{1}{2}", key, dataDict[key], concatStr);
            }
            var paramStr = builder.ToString();
            var sign = EncryptHelper.StrToMd5All(paramStr).ToUpper();
            // 检查是否包含"key"键，如果包含则移除
            if (dataDict.ContainsKey(keyName))
            {
                dataDict.Remove(keyName);
            }
            return sign;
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
                data.Add("parkingID", parkId);
                data.Add("plate", plateNo);
                data.Add("timestamp", TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000));
                var sign = Init(data);
                data.Add("sign", sign);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   Newtonsoft.Json.JsonConvert.SerializeObject(data)
                }, 1, IsProduct, pid: PID); 

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == successCode)
                    {
                        var dataJO = contentJO["data"];
                        if ((int)dataJO["isOnPark"] == 1)
                        {
                            int ParkingMinutes = 0;
                            DateTime EntryTime = DateTime.Parse((string)dataJO["inTime"]);
                            try
                            {
                                DateTime now = DateTime.Now;
                                ParkingMinutes = CommonHelper.GetParkingMunitesByTime(now, EntryTime);
                            }
                            catch { }
                            res.Data = new ParkingFeeInfo()
                            {
                                //FeeId = (string)dataJO[""],//停车场交易号                  
                                EntryTime = EntryTime,
                                ParkingMinutes = ParkingMinutes,    // 停车时长（分钟）
                                ParkingTotalFee = (double)dataJO["totalAmount"], // 单位(分)                          
                                ParkingFee = (double)dataJO["needPayAmount"], // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                PaidAmount = (double)dataJO["paidAmount"]
                            };
                        }
                        else
                        {
                            err = "车辆不在场";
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
                        if (order.TotalDiscount > 0 && isSendCouponSuc)
                        {
                            // 券发送
                            isSendCouponSuc = await SendCoupon(order.ParkName, order.ThirdParkCode, order.PlateNo, 2, (int)((double)order.TotalDiscount).ConvertUnit('/'));
                            if (!isSendCouponSuc)
                            {
                                res.Data = false;
                                await Task.Delay(retryInterval * 1000);
                                continue;
                            }
                        }

                        int feeTypeV = 0;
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
                        data.Add("parkingID", order.ThirdParkCode);
                        data.Add("timestamp", TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000));
                        data.Add("plate", order.PlateNo);
                        data.Add("amount", order.OrderPrice.ConvertUnit('/'));
                        data.Add("payType", feeTypeV);
                        data.Add("payTime", CommonHelper.GetPayedTime(order.PayTime));
                        data.Add("tradeNo", order.OrderTradeNo);
                        var signRes = Init(data);
                        data.Add("sign", signRes);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           Newtonsoft.Json.JsonConvert.SerializeObject(data)
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\": 1,\"msg\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["code"] == successCode)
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
                var data = new SortedDictionary<string, object>();
                data.Add("ParkID", parkingno);
                data.Add("PlateNumber", plateNo);
                data.Add("CouponType", couponType);
                //时长券单位分钟，金额券单位元
                data.Add("Discount", discount);
                data.Add("CouponName", couponName);
                var sign = Init(data, "");
                data.Add("Sign", sign);
                var result = await HttpRequestUtil.SendRequest(MallID, "SendCoupon", new List<string>()
                {
                   Newtonsoft.Json.JsonConvert.SerializeObject(data)
                }, 1, IsProduct, pid: PID);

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
