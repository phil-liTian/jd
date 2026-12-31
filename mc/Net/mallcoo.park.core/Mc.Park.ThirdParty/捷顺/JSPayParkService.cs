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
    /// 捷顺车场 ,仅查费 。通知接口直接模拟成功。
    /// 用于支持对接捷顺支付平台
    /// </summary>
    public class JSPayParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 构造函数  
        /// </summary>
        /// <param name="mid"></param>
        public JSPayParkService(long mid, bool isProduct = false, long pid = 0)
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

            string cacheKey = string.Format("{0}_{1}", MallID, "JsToken");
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
                        code = Guid.NewGuid().ToString("N")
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
                        code = Guid.NewGuid().ToString("N")
                    };
                    couponList.Add(coupon);
                }

                if (!string.IsNullOrEmpty(plateNo))
                {
                    if (couponList.Count > 0)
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
                    if (couponList.Count > 0)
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
                        if ((int)contentJO["dataItems"][0]["attributes"]["retcode"] == 0)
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
                        else
                        {
                            err = (string)contentJO["dataItems"][0]["attributes"]["retmsg"];
                        }
                    }
                    else if ((int)contentJO["resultCode"] == 6)
                    {
                        string cacheKey = string.Format("{0}_{1}", MallID, "JsToken");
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
                // 如果有优惠的情况下，进行优惠接口发送(全部优惠到0)
                //if (order.TotalDiscount > 0 && order.OrderPrice == 0)
                //{
                //    var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "OrderDiscount");
                //    int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                //    int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                //    var token = await LoginForToken();
                //    var freeValue = order.FreeMinutes > 0 ? order.FreeMinutes / 60.0 : order.FreeAmount / 100.0;

                //    for (int i = -1; (i < retryCount) && !res.Data; i++)
                //    {
                //        var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                //        {
                //            serviceId = "3c.order.discount",
                //            requestType = "DATA",
                //            attributes = new
                //            {
                //                carNo = order.PlateNo,
                //                parkCode = order.ThirdParkCode,
                //                couponType = 0,
                //                couponValue = freeValue,
                //                isRepeat = 1
                //            }
                //        });

                //        result = await HttpRequestUtil.SendRequest(MallID, "OrderDiscount", new List<string> {
                //            MerchantId,
                //            token.Data,
                //            EncryptHelper.StrToMd5All(string.Concat(paramStr, ParkFeeEncryptKey)),
                //            paramStr
                //        }, 1, IsProduct, pid: PID);

                //        if (result.Code == 1)
                //        {
                //            JObject contentJO = JObject.Parse(result.Data.Response);
                //            if ((int)contentJO["resultCode"] == 0)
                //            {
                //                res.Data = true;
                //                err = "";
                //            }
                //            else if ((int)contentJO["resultCode"] == 6)
                //            {
                //                string cacheKey = string.Format("{0}_{1}", MallID, "JsToken");
                //                await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
                //            }
                //            else
                //            {
                //                err = (string)contentJO["message"];
                //            }
                //        }
                //        else
                //        {
                //            err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                //        }

                //        //只有获取数据出错时延迟
                //        if (!res.Data)
                //        {
                //            await Task.Delay(retryInterval * 1000);
                //        }

                //    }
                //}

                // 直接设置成功
                res.Data = true;
                err = "";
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
                var paramStr = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    serviceId = "3c.park.queryparkspace",
                    requestType = "DATA",
                    attributes = new
                    {
                        parkCodes = parkId,
                    }
                });
                var token = await LoginForToken();
                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> {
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
                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = (string)contentJO["dataItems"][0]["attributes"]["parkCode"],
                            ParkName = (string)contentJO["dataItems"][0]["attributes"]["parkName"],
                            FreeSpaceNum = (int)contentJO["dataItems"][0]["attributes"]["restSpace"],
                        });
                        //}
                        //else
                        //{
                        //    err = (string)contentJO["dataItems"][0]["attributes"]["retmsg"];
                        //}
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
    }
}
