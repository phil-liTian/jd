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
    public class ThcParkService : BaseParkService
    {
        private string token = string.Empty;
        #region 构造函数
        /// <summary>
        /// 商场ID   10159
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ThcParkService(long mid, bool isProduct = false, long pid = 0)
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
                var memberInfo = new
                {
                    cardID = memberCardID,
                    mobile = memberMobile,
                    cardCode = memberCardNo,
                    birthDay = "",
                    cardTypeID = 0,
                    validCent = 0.0
                };

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   parkId.ToString(),
                   MerchantId,
                   plateNo,
                   barcode,
                   freeMinutes.ToString(),
                   freeAmount.ToString(),
                   Newtonsoft.Json.JsonConvert.SerializeObject(memberInfo)
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            //ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingMinutes = (int)(DateTime.Now - (DateTime)contentJO["entryTime"]).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                            OfflineDeduction = (double)contentJO["offlineDeductionAmount"] > 0 ? string.Format("线下已优惠{0}元", ((double)contentJO["offlineDeductionAmount"] / 100.0).ToString("f2")) : "",
                            PaidAmount = 0, // 已经支付过的金额
                        };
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

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {

                        //对象处理
                        var deduction = new List<DeductionDetail_WS>();
                        if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                        {
                            foreach (var item in order.DeductionDetails)
                            {
                                DeductionDetail_WS model = new DeductionDetail_WS();
                                model.Amount = item.Amount;
                                model.Identify = item.Identify;
                                model.Minutes = item.Minutes;
                                model.Type = item.Type;
                                deduction.Add(model);
                            }
                        }

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           order.ThirdParkCode,
                           MerchantId,
                           order.FeeID,
                           order.OrderNo,
                           order.PaymentPlatformTradeNo,
                           order.PlateNo,
                           order.Barcode,
                           order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss"),
                           order.ParkingFee.ToString(),
                           order.OrderPrice.ToString(),
                           order.FreeAmount.ToString(),
                           Newtonsoft.Json.JsonConvert.SerializeObject(deduction),
                           order.PayChannel.ToString(),
                           payType,
                           ""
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

                        if ((int)contentJO["resCode"] == 0)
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

        #region 登录取令牌
        private async Task<ResponseModel<string>> LoginForToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> {
                    MerchantId
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        res.Data = (string)contentJO["token"];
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

        #region 预约车位（天河定制）
        /// <summary>
        /// 预约历史
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarPlaceHistory>>> GetCarPlaceHistory(string plateNo, string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarPlaceHistory>> res = new ResponseModel<List<CarPlaceHistory>>();
            try
            {
                var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    serviceId = "3c.park.queryparkspacebooklist",
                    requestType = "DATA",
                    attributes = new
                    {
                        parkCode = parkId,
                        carNo = plateNo.IndexOf("-") > -1 ? plateNo : plateNo.Insert(1, "-"), //车牌特殊处理
                        endDate = DateTime.Now.ToString("yyyy-MM-dd"),
                        beginDate = DateTime.Now.ToString("yyyy-MM-dd"),
                        pageSize = 10,
                        pageIndex = 1
                    }
                });
                var loginForToken = await LoginForToken();
                token = loginForToken.Data;
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarPlaceHistory", new List<string>()
                {
                   MerchantId,
                   token,
                   EncryptHelper.StrToMd5All(string.Concat(paramStr, ParkEncryptKey)),
                   paramStr
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["dataItems"];
                        if (array == null || array.Count == 0)
                            err = "无预约历史记录";
                        else
                        {
                            res.Data = new List<CarPlaceHistory>();
                            foreach (var item in array)
                            {
                                res.Data.Add(new CarPlaceHistory()
                                {
                                    ObligateTime = (DateTime)item["attributes"]["obligateTime"],
                                    Status = (int)item["attributes"]["status"],
                                    SpaceNo = (string)item["attributes"]["parkSpaceNo"]
                                });
                            }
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

        /// <summary>
        /// 获取预约车位详情
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<NoCarplaceList>> GetCarPlaceList(string plateNo, string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<NoCarplaceList> res = new ResponseModel<NoCarplaceList>();
            try
            {
                var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    serviceId = "3c.park.bookparkspace",
                    requestType = "DATA",
                    attributes = new
                    {
                        parkCode = parkId,
                        carNo = plateNo.IndexOf("-") > -1 ? plateNo : plateNo.Insert(1, "-"), //车牌特殊处理
                    }
                });
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarPlaceList", new List<string>()
                {
                   MerchantId,
                   token,
                   EncryptHelper.StrToMd5All(string.Concat(paramStr, ParkEncryptKey)),
                   paramStr
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        if ((int)contentJO["dataItems"][0]["attributes"]["retcode"] == 0)
                        {
                            res.Data = new NoCarplaceList()
                            {
                                OrderNo = (string)contentJO["dataItems"][0]["attributes"]["orderNo"],
                                SpaceNo = (string)contentJO["dataItems"][0]["attributes"]["parkSpaceNo"],
                                BookTime = (DateTime)contentJO["dataItems"][0]["attributes"]["bookTime"],
                                TimeLength = (int)contentJO["dataItems"][0]["attributes"]["timeLength"]
                            };
                        }
                        else
                        {
                            err = (string)contentJO["dataItems"][0]["attributes"]["retmsg"];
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

        /// <summary>
        /// 预约车位
        /// </summary>
        /// <param name="orderNo">订单号</param>
        /// <returns></returns>
        public override async Task<ResponseModel<bool>> BookCarPlace(string orderNo)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    serviceId = "3c.pay.notifyorderresult",
                    requestType = "DATA",
                    attributes = new
                    {
                        orderNo = orderNo,
                        tradeStatus = 0,
                        isCallBack = 0,
                        notifyUrl = ""
                    }
                });

                result = await HttpRequestUtil.SendRequest(MallID, "BookCarPlace", new List<string>
                {
                        MerchantId,
                        token,
                        EncryptHelper.StrToMd5All(string.Concat(paramStr, ParkEncryptKey)),
                        paramStr
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        var code = (int)contentJO["dataItems"][0]["attributes"]["retCode"];
                        if (code == 0)
                        {
                            res.Data = true;
                        }
                        else
                        {
                            err = string.Format("预约失败（支付订单失败）", code);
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
    }
}
