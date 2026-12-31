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
    /// 蜜蜂停车
    /// </summary>
    public class ShfParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID 265
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ShfParkService(long mid, bool isProduct = false, long pid = 0)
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
                string timeStamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                string paramStr = string.Format("clientType=java&method=doActivity&module=activity&service=Entrance&typeflag=ThirdQuery&methodname=getOrder&gcode={0}&ms={1}&parameter={{\"carnumber\":\"{2}\",\"amount\":{3},\"time\":{4}}}",
                     MerchantId,
                     timeStamp,
                     plateNo,
                     (freeAmount / 100.0).ToString("f2"),
                     (freeMinutes * 60000).ToString()
                );
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   MerchantId,
                   timeStamp,
                   plateNo,
                   (freeAmount / 100.0).ToString("f2"),
                   (freeMinutes * 60000).ToString(),
                   EncryptHelper.GetSignByMD5Asci(string.Format("requestKey={0}",ParkFeeEncryptKey), paramStr, true, true).ToLower()
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["state"] == 1)
                    {
                        var contentRes = (JArray)contentJO["outList"];
                        if ((int)contentRes[0]["state"] == 1 && (int)contentRes[0]["isparking"] == 1)
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentRes[0]["orderid"],//停车场交易号                          
                                EntryTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)contentRes[0]["intime"], 10000), //入场时间
                                ParkingMinutes = (int)((double)contentRes[0]["parktime"] / 60000),    // 停车时长（分钟）
                                ParkingTotalFee = Math.Round((double)contentRes[0]["orderamount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)                          
                                ParkingFee = Math.Round((double)contentRes[0]["receivableprice"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)
                                FreeAmount = Math.Round((double)contentRes[0]["discountamount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 优惠总金额
                                PaidAmount = Math.Round((double)contentRes[0]["prepaymentamount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = (string)contentRes[0]["resultmsg"];
                            err = string.IsNullOrEmpty(err) ? "车辆停车信息未找到" : err;
                        }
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

                        string timeStamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                        string paramStr = string.Format("clientType=java&method=doActivity&module=activity&service=Entrance&typeflag=ThirdQuery&methodname=payOrder&gcode={0}&ms={1}&parameter={{\"orderid\":\"{2}\",\"amount\":{3},\"time\":{4},\"payAmount\":{5}}}",
                             MerchantId,
                             timeStamp,
                             order.FeeID,
                             ((order.FreeAmount - order.FreeMinutesValue) / 100.0).ToString("f2"),
                             (order.FreeMinutes * 60000).ToString(),
                             (order.OrderPrice / 100.0).ToString("f2")
                        );
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                             MerchantId,
                             timeStamp,
                             order.FeeID,
                             ((order.FreeAmount - order.FreeMinutesValue) / 100.0).ToString("f2"),
                             (order.FreeMinutes * 60000).ToString(),
                             (order.OrderPrice / 100.0).ToString("f2"),
                             EncryptHelper.GetSignByMD5Asci(string.Format("requestKey={0}", ParkFeeEncryptKey), paramStr, true, true).ToLower()
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"state\":\"1\",\"Introduction\":\"猫酷处理0元逻辑\",\"outList\":[{\"state\":1,\"isparking\":1}]}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["state"] == 1)
                        {
                            if ((int)(((JArray)contentJO["outList"])[0]["state"]) == 1 && (int)(((JArray)contentJO["outList"])[0]["isparking"]) == 1)
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = (string)(((JArray)contentJO["outList"])[0]["resultmsg"]);
                                err = string.IsNullOrEmpty(err) ? "车场异常" : err;
                            }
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
