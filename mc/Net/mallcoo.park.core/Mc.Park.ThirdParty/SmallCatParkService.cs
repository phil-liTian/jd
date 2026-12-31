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
    /// 厂商： 小猫
    /// 海岸城（2.0） 10241
    /// </summary>
    public class SmallCatParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public SmallCatParkService(long mid, bool isProduct = false, long pid = 0)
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
                var paramObj = new
                {
                    accessKeyId = MerchantId,
                    plateNo = plateNo,
                    chargeType = "0",
                    startTime = "",
                    stopTime = "",
                    carType = "",
                    intMethodTypeList ="0"
                };

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    paramObj.plateNo,
                    paramObj.chargeType,
                    paramObj.accessKeyId,
                    EncryptHelper.GetSignByMD5(string.Concat("&accessKeyValue=",ParkFeeEncryptKey), paramObj, false, true, "=", "&").ToLower(),
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    result.Data.Response = System.Web.HttpUtility.UrlDecode(result.Data.Response);
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["flag"] == 1)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["data"]["orderId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["data"]["startTime"]),
                            ParkingMinutes = (int)(DateTime.Parse((string)contentJO["data"]["stopTime"]) - DateTime.Parse((string)contentJO["data"]["startTime"])).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = Math.Round((double)contentJO["data"]["money"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)                          
                            ParkingFee = Math.Round((double)contentJO["data"]["money"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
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

                JObject getParkFeeReturn = JObject.Parse(order.Extensions);
                var paramObj = new
                {
                    accessKeyId = MerchantId,
                    plateNo = order.PlateNo,
                    orderId = order.FeeID,
                    chargeType = "0",
                    chargeMethod = "猫酷缴费",
                    startTime = order.EntryTime,
                    stopTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    amount = (order.OrderPrice / 100.0).ToString("f2"),
                    deductionAmount = (order.FreeAmount / 100.0).ToString("f2"),
                    sourceID = "公众号缴费",
                    remark = ""
                };

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            paramObj.plateNo,
                            paramObj.orderId,
                            paramObj.chargeType,
                            paramObj.chargeMethod,
                            paramObj.startTime,
                            paramObj.stopTime,
                            paramObj.amount,
                            paramObj.deductionAmount,
                            paramObj.sourceID,
                            paramObj.accessKeyId,
                            EncryptHelper.GetSignByMD5(string.Concat("&accessKeyValue=",ParkFeeEncryptKey), paramObj, false, true, "=", "&").ToLower()
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"flag\":\"1\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        result.Data.Response = System.Web.HttpUtility.UrlDecode(result.Data.Response);
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["flag"] == 1)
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


                            
