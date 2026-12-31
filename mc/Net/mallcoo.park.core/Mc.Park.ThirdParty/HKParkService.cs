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
    /// 厂商： 海康威视
    /// 新华联购物中心（10011）
    /// </summary>
    public class HKParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mid"></param>
        public HKParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {
        }
        #endregion

        #region 查询停车费
        /// <summary>
        /// 查询停车费
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="cardID"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                string time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                string token = string.Format("/webapi/service/pms/getParkingPaymentInfoparkId={0}&plateNo={1}&freeMinutes={2}&freeAmount={3}&appkey={4}&time={5}{6}",
                    parkId, System.Web.HttpUtility.UrlEncode(plateNo).ToUpper(), freeMinutes, freeAmount, ParkFeeEncryptKey, time, Token);
                string MD5 = EncryptHelper.StrToMd5All(token);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                    parkId.ToString(),
                    plateNo,
                    freeMinutes.ToString(),
                    freeAmount.ToString(),
                    ParkFeeEncryptKey,
                    time,
                    MD5
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["errorCode"] == 0)
                    {
                        JObject array = (JObject)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)array["feeId"],//停车场交易号                          
                                EntryTime = DateTime.Parse((string)array["entryTime"]),
                                ParkingMinutes = (int)array["parkingMinutes"],    // 停车时长（分钟）
                                ParkingTotalFee = (double)array["totalAmount"], // 单位(分)                          
                                ParkingFee = (double)array["unPayAmount"], // 单位(分)
                                FreeAmount = (double)array["deductionAmount"], // 优惠总金额
                                PaidAmount = (double)array["paidAmount"], // 已经支付过的金额
                                OfflineDeduction = (string)array["offlineDeduction"], //线下优惠描述
                            };
                        }
                    }
                    else
                    {
                        err = (string)contentJO["errorMessage"];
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
        /// 支付停车费
        /// </summary>
        /// <param name="order">订单</param>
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

                string time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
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

                var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    feeId = order.FeeID,
                    unPayAmount = order.ParkingFee,
                    amount = order.OrderPrice,
                    deductionAmount = order.FreeAmount,
                    payChannel = order.PayChannel,
                    payType = payType,
                    parkId = order.ThirdParkCode,
                    orderNo = order.OrderTradeNo,
                    thirdTradeNo = order.PaymentPlatformTradeNo,
                    plateNo = order.PlateNo,
                    barcode = order.Barcode,
                    payTime = order.PayTime,
                    deductionDetails = order.DeductionDetails,
                    memberInfo = order.MemberInfo,
                    appkey = ParkFeeEncryptKey,
                    time = time
                });

                string token = string.Format("/webapi/service/pms/payParkingFee{0}{1}", paramStr, Token);
                string MD5 = EncryptHelper.StrToMd5All(token);//拼接在url后

                //post请求
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>
                            {
                                MD5,
                                paramStr
                            }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"errorCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((string)contentJO["errorCode"] == "0")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["errorMessage"];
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
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }

            return res;
        }
        #endregion

        #region 车辆停放位置
        /// <summary>
        /// 车辆停放位置查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            string err = string.Empty;
            string pn = System.Web.HttpUtility.UrlEncode(plateNo, Encoding.GetEncoding("UTF-8")).ToUpper();
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();
            //pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
            string time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
            string token = string.Format("/webapi/service/pms/getCarLocListplateNo={0}&pageNo={1}&pageSize={2}&appkey={3}&time={4}{5}", pn, pageIndex, pageSize, ParkEncryptKey, time, MerchantId);
            string MD5 = EncryptHelper.StrToMd5All(token);

            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    pn,
                    pageIndex.ToString(),
                    pageSize.ToString(),
                    ParkEncryptKey,
                    time,
                    MD5
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["errorCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"]["list"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                res.Data.Add(new CarLocInfo()
                                {

                                    PlateNo = (string)pls["plateNo"],
                                    ParkID = (int)pls["parkId"],
                                    ParkName = (string)pls["parkName"],
                                    SpaceNo = ((string)pls["spaceNo"]).Replace(string.Concat((string)pls["floorName"], "#"), ""),//停车位编号
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = (string)pls["carImage"],//车辆图片
                                    EntryTime = (string)pls["inTime"],//进场时间
                                    ParkingMinutes = (string)pls["parkTime"],//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["errorMessage"];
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

        #region 车场流量

        public override async Task<ResponseModel<ParkTrafficInfo>> GetTraffic(string parkId, string startTime, string endTime)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkTrafficInfo> res = new ResponseModel<ParkTrafficInfo>();
            try
            {
                string time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    parkId = parkId,
                    startTime = startTime,
                    endTime = endTime,
                    appkey = ParkFeeEncryptKey,
                    time = time
                });

                string token = string.Format("/webapi/service/pms/getTraffic{0}{1}", paramStr, Token);
                string MD5 = EncryptHelper.StrToMd5All(token);//拼接在url后

                result = await HttpRequestUtil.SendRequest(MallID, "GetTraffic", new List<string> {
                    MD5,
                    paramStr
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["errorCode"] == 0)
                    {
                        JObject array = (JObject)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new ParkTrafficInfo()
                            {
                                InNum = (int)array["inNum"], // 已经支付过的金额
                                OutNum = (int)array["outNum"], //线下优惠描述
                            };
                        }
                    }
                    else
                    {
                        err = (string)contentJO["errorMessage"];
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
    }
}
