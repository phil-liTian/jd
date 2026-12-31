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
    /// 厂商：捷停   
    /// 上海悠方(10214)  已废弃
    /// </summary>
    public class JTParkService : BaseParkService
    {
        #region 构造函数 
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mid"></param>
        public JTParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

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
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "GetParkingPaymentInfo");

                methodconfig.UserAgent = generateUserAgent("/api/parking/feeInfo", MerchantId).Item1;

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   MerchantId,
                   plateNo,
                   freeMinutes.ToString(),
                   freeAmount.ToString()
                }, 1, IsProduct, Config, methodconfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["resCode"] == "000000")
                    {
                        if ((int)contentJO["data"]["payStatus"] == 1)
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJO["data"]["parkingOrderId"],//停车场交易号  
                                EntryTime = DateTime.Parse((string)contentJO["data"]["arriveTime"]),
                                ParkingMinutes = (int)contentJO["data"]["parkingTimeLengthMinutes"],    // 停车时长（分钟）
                                ParkingTotalFee = (double)contentJO["data"]["totalAmt"] * 100.0, // 单位(分)                          
                                ParkingFee = (double)contentJO["data"]["totalAmt"] * 100.0, // 单位(分)
                                FreeAmount = (double)contentJO["data"]["deductionAmount"] * 100.0, // 优惠总金额
                                PaidAmount = 0, // 已经支付过的金额
                            };
                        }
                        else
                        {
                            if ((double)contentJO["data"]["timeoutAmt"] > 0)
                            {
                                err = string.Format("超时费用{0}元，请岗亭支付出场", (double)contentJO["data"]["timeoutAmt"]);
                            }
                            else
                            {
                                err = "您已支付，请尽快离场";
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["resMsg"];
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
                        var signKey = generateUserAgent("/api/parking/paySuccessNotify", MerchantId);
                        methodconfig.UserAgent = signKey.Item1;
                        var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            channelCode = MerchantId,
                            parkingOrderId = order.FeeID,
                            payAmt = (Math.Round(order.ParkingFee / (double)100.0, 2, MidpointRounding.AwayFromZero)).ToString(),
                            payTime = DateTime.Now.ToString("yyyyMMddHHmmss")
                        });

                        var paramBuf = CommonHelper.Compress(
                            Encoding.UTF8.GetBytes(
                                EncryptHelper.AesECBEncrypt(paramStr, signKey.Item2)));
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            paramStr
                        }, 1, IsProduct, Config, methodconfig, paramBuf, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resCode\":\"000000\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((string)contentJO["resCode"] == "000000")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["resMsg"];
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

        #region 内部
        private static Tuple<string, string> generateUserAgent(String url, String channelCode)
        {
            var currTimeHex = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString("x2");
            var signature = EncryptHelper.SHA1(channelCode + currTimeHex + url).ToLower();
            var offset = getLastNum(currTimeHex);
            var securityKey = signature.Substring(0 + offset, 16);
            var userAgent = "jiePark_" + channelCode + "_" + signature + currTimeHex;
            return new Tuple<string, string>(userAgent, securityKey);
        }

        private static int getLastNum(String str)
        {
            int lastNum = 0;
            if ((str != null) && (!str.Trim().Equals("")))
            {
                for (int i = str.Length - 1; i > -1; i--)
                {
                    if (char.IsNumber(str, i))
                        return int.Parse(str.Substring(i, 1));
                }
            }
            return lastNum;
        }
        #endregion
    }
}
