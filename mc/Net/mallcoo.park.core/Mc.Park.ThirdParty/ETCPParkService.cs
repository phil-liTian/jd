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
    public class ETCPParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 供应商：ETCP
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ETCPParkService(long mid, bool isProduct = false, long pid = 0)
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
                var appId = "MK";
                var secretKey = "ETCP&MK2017";
                var validateValue = EncryptHelper.StrToMd5All(plateNo + freeMinutes.ToString() + appId + secretKey).ToUpper();
                var unixTime = DateTime.Now.ToString("yyyyMMddHHmmss");
                var obj = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    plateNumber = plateNo,
                    freeMinutes = freeMinutes,
                    appId = appId,
                    validateValue = validateValue
                });
                var sign = (EncryptHelper.ETCPEncrypt((obj + ParkFeeEncryptKey + unixTime.ToString()).Replace(" ", "").Replace("\t", "").Replace("\r", "").Replace("\n", ""))).ToUpper();

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    CommonHelper.UrlEncode(obj, Encoding.UTF8),
                    sign,
                    MerchantId,
                    unixTime.ToString()
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        JObject data = (JObject)contentJO["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)data["orderId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)data["entranceTime"]),
                            ParkingMinutes = (int)(DateTime.Parse((string)data["exitTime"]) - DateTime.Parse((string)data["entranceTime"])).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = (double)data["parkingFee"], // 单位(分)                          
                            ParkingFee = (double)data["remainingFee"], // 单位(分)
                            FreeAmount = (double)data["discountAmount"], // 优惠总金额
                            PaidAmount = (double)data["parkingFee"] - (double)data["remainingFee"], // 已经支付过的金额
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
                JObject getParkFeeReturn = JObject.Parse(order.Extensions);
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var unixTime = DateTime.Now.ToString("yyyyMMddHHmmss");
                        var obj = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            appId = (string)getParkFeeReturn["data"]["token"],
                            orderId = order.FeeID,
                            externalOrderId = order.OrderNo,
                            payment = order.ParkingFee,
                            payTime = order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                            discountAmount = order.FreeAmount
                        });
                        var sign = (EncryptHelper.ETCPEncrypt((obj + ParkFeeEncryptKey + unixTime.ToString()).Replace(" ", "").Replace("\t", "").Replace("\r", "").Replace("\n", ""))).ToUpper();

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                          CommonHelper.UrlEncode(obj, Encoding.UTF8),
                          sign,
                          MerchantId,
                          unixTime.ToString()
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["code"] == 0)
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
