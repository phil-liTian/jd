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
    ///  BjHjParkServiceV4  衍生过来。
    /// 捷顺车场  serviceFee (总金额,含二次缴费) discountFee（优惠金额） totalFee（应付金额）
    /// totalFee 随着 discountFee 变动而变动
    /// </summary>
    public class BjHjParkServiceV4_3 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数  
        /// </summary>
        /// <param name="mid"></param>
        public BjHjParkServiceV4_3(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 登录取令牌
        private async Task<ResponseModel<string>> LoginForToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            string cacheKey = string.Format("{0}_{1}_{2}", MallID, PID, "JsToken");
            var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
            if (cacheObj != null)
            {
                res.Data = cacheObj.Token;
                return res;
            }

            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> {
                    MerchantId
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        res.Data = (string)contentJO["token"];
                        cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, res.Data);
                        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(110));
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
            //parkId = "0010028888";
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                string paramStr = "";
                string coupontype = freeMinutes == 0 ? "0" : "1";
                decimal couponvalue = Math.Round(freeMinutes == 0 ? (decimal)freeAmount / 100 : (decimal)freeMinutes / 60, 2);

                List<object> couponList = new List<object>();
                if (freeMinutes > 0)
                {
                    var coupon = new
                    {
                        name = 1,
                        type = 1,
                        value = Math.Round((decimal)freeMinutes / 60, 2),
                        code = memberCardID ?? ""
                    };
                    couponList.Add(coupon);
                }
                if (freeAmount > 0)
                {
                    var coupon = new
                    {
                        name = 1,
                        type = 0,
                        value = Math.Round((decimal)freeAmount / 100, 2),
                        code = memberCardID ?? ""
                    };
                    couponList.Add(coupon);
                }

                if (!string.IsNullOrEmpty(plateNo))
                {
                    if (couponList?.Count > 0)
                    {
                        paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            serviceId = "3c.pay.createorderbycarno",
                            requestType = "DATA",
                            attributes = new
                            {
                                businesserCode = MerchantId,
                                parkCode = parkId,
                                orderType = "VNP",
                                carNo = plateNo.IndexOf("-") > -1 ? plateNo : plateNo.Insert(1, "-"), //车牌特殊处理
                                couponType = coupontype,
                                couponValue = couponvalue,
                                couponList = couponList
                            }
                        });
                    }
                    else
                    {
                        paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            serviceId = "3c.pay.createorderbycarno",
                            requestType = "DATA",
                            attributes = new
                            {
                                businesserCode = MerchantId,
                                parkCode = parkId,
                                orderType = "VNP",
                                carNo = plateNo.IndexOf("-") > -1 ? plateNo : plateNo.Insert(1, "-"), //车牌特殊处理
                            }
                        });
                    }
                }
                else
                {
                    if (couponList?.Count > 0)
                    {
                        paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            serviceId = "3c.pay.createorderbycard",
                            requestType = "DATA",
                            attributes = new
                            {
                                businesserCode = MerchantId,
                                parkCode = parkId,
                                orderType = "SP",
                                cardNo = barcode,
                                couponType = coupontype,
                                couponValue = couponvalue,
                                couponList = couponList
                            }
                        });
                    }
                    else
                    {
                        paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            serviceId = "3c.pay.createorderbycard",
                            requestType = "DATA",
                            attributes = new
                            {
                                businesserCode = MerchantId,
                                parkCode = parkId,
                                orderType = "SP",
                                cardNo = barcode,
                            }
                        });
                    }
                }
                var token = await LoginForToken();
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                   MerchantId,
                   token.Data,
                   EncryptHelper.StrToMd5All(string.Concat(paramStr, ParkFeeEncryptKey)),
                   paramStr
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        int code = (int)contentJO["dataItems"][0]["attributes"]["retcode"];
                        if (code == 0 || code == 10 || code == 11 || code == 12 || code == 13 || code == 31)
                        {
                            try
                            {
                                res.Data = new ParkingFeeInfo()
                                {
                                    FeeId = (string)contentJO["dataItems"][0]["attributes"]["orderNo"],//停车场交易号   
                                    PlateNo = string.IsNullOrEmpty(plateNo) ? "" : plateNo,
                                    Barcode = barcode,
                                    EntryTime = DateTime.Parse((string)contentJO["dataItems"][0]["attributes"]["startTime"]),//入场时间
                                    ParkingMinutes = (int)contentJO["dataItems"][0]["attributes"]["serviceTime"] / 60,    // 停车时长（分钟）
                                    ParkingTotalFee = (double)contentJO["dataItems"][0]["attributes"]["serviceFee"] * 100.0, // 单位(分)                          
                                    ParkingFee = ((double)contentJO["dataItems"][0]["attributes"]["totalFee"] + (double)contentJO["dataItems"][0]["attributes"]["discountFee"]) * 100.0, // 单位(分)
                                    FreeAmount = (double)((decimal)contentJO["dataItems"][0]["attributes"]["discountFee"] * (decimal)100.0 /* + (decimal)freeAmount 不支持自算金额优惠*/), // 优惠总金额单位(分) 
                                    PaidAmount = 0, // 已经支付过的金额
                                };
                            }
                            catch(Exception ex)
                            {
                                err = "线下车场返回的字段有缺失";
                            }
                        }
                        else
                        {
                            err = (string)contentJO["dataItems"][0]["attributes"]["retmsg"];
                        }
                    }
                    else if ((int)contentJO["resultCode"] == 6)
                    {
                        string cacheKey = string.Format("{0}_{1}_{2}", MallID, PID, "JsToken");
                        await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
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

                string payType = "OTHER";//修改的是PayTypeDict
                string payTypeName = "其他";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "LIVAT_Alipay";
                        payTypeName = "支付宝";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "YL";
                        payTypeName = "银联";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxPointNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "LIVAT_wechatpay";
                        payTypeName = "微信";
                        break;
                }
                if (order.OrderPrice == 0)
                {
                    payType = "YHJM";
                    payTypeName = "优惠全免（全免）";
                }

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    var token = await LoginForToken();
                    var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        serviceId = "3c.pay.notifyorderresult",
                        requestType = "DATA",
                        attributes = new
                        {
                            orderNo = order.FeeID,
                            tradeStatus = 0,
                            isCallBack = 0,
                            payType = payType,
                            payTypeName = payTypeName
                        }
                    });


                    result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> {
                        MerchantId,
                        token.Data,
                        EncryptHelper.StrToMd5All(string.Concat(paramStr, ParkFeeEncryptKey)),
                        paramStr
                    }, 1, IsProduct, pid: PID);


                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["resultCode"] == 0)
                        {
                            var code = (int)contentJO["dataItems"][0]["attributes"]["retCode"];
                            if (code == 0)
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = string.Format("车场通知失败（Code:{0}）", code);
                            }
                        }
                        else if ((int)contentJO["resultCode"] == 6)
                        {
                            string cacheKey = string.Format("{0}_{1}_{2}", MallID, PID, "JsToken");
                            await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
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
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                // pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;　//无分页
                var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    serviceId = "3c.park.querycarparkingspot",
                    requestType = "DATA",
                    attributes = new
                    {
                        parkCode = parkId,
                        carNo = plateNo  //.IndexOf("-") > -1 ? plateNo : plateNo.Insert(1, "-") //车牌特殊处理 捷惠通寻车车牌不用做特殊处理
                    }
                });
                var token = await LoginForToken();
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string> {
                   MerchantId,
                   token.Data,
                   EncryptHelper.StrToMd5All(string.Concat(paramStr, ParkEncryptKey)),
                   paramStr
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        //if ((int)contentJO["dataItems"][0]["attributes"]["retcode"] == 0)
                        //{
                        res.Data = new List<CarLocInfo>();
                        res.Data.Add(new CarLocInfo()
                        {
                            AreaName = (string)contentJO["dataItems"][0]["attributes"]["areaName"],
                            FloorName = (string)contentJO["dataItems"][0]["attributes"]["floor"],
                            SpaceNo = (string)contentJO["dataItems"][0]["attributes"]["parkPlaceCode"],
                            PlateNo = string.IsNullOrWhiteSpace((string)contentJO["dataItems"][0]["attributes"]["carNo"]) ? "" : (string)contentJO["dataItems"][0]["attributes"]["carNo"],
                        });
                        //}
                        //else
                        //{
                        //    err = (string)contentJO["dataItems"][0]["attributes"]["retmsg"];
                        //}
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

        #region 空余车位数
        /// <summary>
        /// 空余车位数查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="floorId"></param>
        /// <param name="areaId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {
                var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
                var sign = EncryptHelper.StrToMd5All(string.Format("timestamp={0}&{1}", timestamp, ParkEncryptKey));

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> {
                   timestamp,
                   sign,
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = parkId,
                            ParkName = (string)contentJO["dataItems"]["ScreenItems"][0]["ScreenName"],
                            FreeSpaceNum = (int)contentJO["dataItems"]["ScreenItems"][0]["RemainCount"],
                        });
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
