using Mc.Park.BaseRepository;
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
    /// 深圳海上世界
    /// </summary>
    public class SzHssjParkServiceV2 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        ///  url根地址不一样，直接全地址配置到相对地址里
        /// 深圳海上世界 11028，11027
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public SzHssjParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public async Task<string> GetToken(string method)
        {
            string token = string.Empty;
            try
            {
                var result = await HttpRequestUtil.SendRequest(MallID, method, new List<string>(), 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 1)
                    {
                        token = (string)contentJO["token"];
                    }
                }
                return token;
            }
            catch (Exception)
            {
                throw new Exception("获取token失败");
            }
        }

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
            if (GetIndex(parkId) == 1)
            {
                return await GetParkingPaymentInfo1(plateNo, barcode, cardNo, memberCardID, memberCardNo, memberMobile, freeMinutes, freeAmount, couponId, parkId);
            }
            if (GetIndex(parkId) == 2)
            {
                return await GetParkingPaymentInfo2(plateNo, barcode, cardNo, memberCardID, memberCardNo, memberMobile, freeMinutes, freeAmount, couponId, parkId);
            }
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var token = await GetToken(GetIndex(parkId)==0? "GetToken": "GetToken2");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    token,plateNo,freeAmount.ToString(),freeMinutes.ToString()
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject dataJO = JObject.Parse(result.Data.Response);
                    if ((int)dataJO["code"] == 1)
                    {
                        JObject contentJO = (JObject)dataJO["data"];
                        if ((int)contentJO["present"] == 1)//已在场
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJO["id"],//停车场交易号      
                                EntryTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)contentJO["timestamp"]),
                                ParkingMinutes = (int)contentJO["duration"],    // 停车时长（分钟）
                                ParkingTotalFee = ((double)contentJO["fee"]) + ((double)contentJO["discount"]), // 单位(分)                          
                                ParkingFee = ((double)contentJO["fee"]) + ((double)contentJO["discount"]), // 单位(分) 应付金额（优惠前）
                                FreeAmount = ((double)contentJO["discount"]), // 
                                                                              // PaidAmount = ((double)contentJO["AlreadyPay"]), // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = "车辆未入场";
                        }
                    }
                    else
                    {
                        err = (string)dataJO["error"];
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
            /*
             {"code":"200","data":{"deductionAmount":10200,"entryTime":"2018-07-12 11:45:57","feeId":"100130,220010525,243514","paidAmount":0,"parkingMinutes":16036,"resCode":0,"resMsg":"ok","totalAmount":53500,"unPayAmount":53500},"msg":"ok"}
             */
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
            if (GetIndex(order.ThirdParkCode) == 1)
            {
                return await PayParkingFee1(order);
            }
            if (GetIndex(order.ThirdParkCode) == 2)
            {
                return await PayParkingFee2(order);
            }
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var token = await GetToken(GetIndex(order.ThirdParkCode) == 0 ? "GetToken" : "GetToken2");

                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;


                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            token,
                            order.PlateNo,
                            string.IsNullOrEmpty(order.PayOrderID)?"":"5253"+order.PayOrderID,
                            order.OrderTradeNo,
                            TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString(),
                            order.OrderPrice.ToString(),
                            order.FreeAmount.ToString(),
                            "停车优惠",
                            TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString(),
                            order.FeeID,
                            order.ParkingMinutes.ToString(),
                            TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Parse(order.EntryTime)).ToString(),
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
                        if ((int)contentJO["code"] == 1)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["error"];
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


        private async Task<string> Init(string method, Dictionary<string, string> dataDict)
        {
            string keyId = string.Empty;
            string keyValue = string.Empty;
            if (IsProduct)
            {
                keyId = Config.ProConfig.MerchantId;
                keyValue = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                keyId = Config.PreConfig.MerchantId;
                keyValue = Config.PreConfig.ParkFeeEncryptKey;
            }

            dataDict.Add("accessKeyId", keyId);
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = "&accessKeyValue=" + keyValue
            };
            string sign = verifier.GetSign1(dataDict);

            dataDict.Add("sign", sign.ToLower());
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(dataDict);
            return json;
        }

        /// <summary>
        /// Token配置车场编号逗号隔开
        /// </summary>
        /// <param name="parkId"></param>
        /// <returns>0|GetParkingPaymentInfo,1|GetParkingPaymentInfo1</returns>
        public int GetIndex(string parkId)
        {
            string token = IsProduct ? Config.ProConfig.Token : Config.PreConfig.Token;
            if (string.IsNullOrEmpty(token))
                return 0;
            int index = token.Split(',').ToList().IndexOf(parkId);
            return index < 0 ? 0 : index;
        }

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
        public async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo1(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                //var _plateNo = HttpUtility.UrlEncode(plateNo).ToUpper();
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkId);
                dataDict.Add("plateNo", plateNo);
                //dataDict.Add("freeTime", "0");
                //dataDict.Add("freeMoney", "0");
                dataDict.Add("freeTime", freeMinutes.ToString());
                dataDict.Add("freeMoney", ((decimal)freeAmount).ToString());
                var data = await Init("", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo1", new List<string>() {
                    data
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["flag"] == "success")
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["orderId"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)contentJO["startTime"]),
                            ParkingMinutes = (int)(DateTime.Parse((string)contentJO["chargeTime"]) - DateTime.Parse((string)contentJO["startTime"])).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = ((double)contentJO["totalPay"]), // 单位(分)                          
                            ParkingFee = ((double)contentJO["totalPay"]), // 单位(分) 应付金额（优惠前）
                            FreeAmount = ((double)contentJO["totalPay"]) - ((double)contentJO["shouldPay"]), // shouldPay|实付金额（优惠后）
                            //PaidAmount = ((double)contentJO["paidAmount"]), // 已经支付过的金额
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
            /*
             {"code":"200","data":{"deductionAmount":10200,"entryTime":"2018-07-12 11:45:57","feeId":"100130,220010525,243514","paidAmount":0,"parkingMinutes":16036,"resCode":0,"resMsg":"ok","totalAmount":53500,"unPayAmount":53500},"msg":"ok"}
             */
        }

        #endregion

        #region 支付停车费
        /// <summary>
        /// 停车费支付接口
        /// </summary>
        /// <param name="order">车费订单</param>
        /// <returns></returns>
        public async Task<ResponseModel<bool>> PayParkingFee1(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee1");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", order.ThirdParkCode);
                dataDict.Add("plateNo", order.PlateNo);
                dataDict.Add("orderId", order.FeeID);
                dataDict.Add("freeMoney", ((decimal)order.FreeAmount).ToString());
                dataDict.Add("payMoney", ((decimal)order.OrderPrice).ToString());
                var data = await Init("", dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee1", new List<string>()
                        {
                            data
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
                        if ((string)contentJO["flag"] == "success")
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
        public  async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo2(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var token = await GetToken(GetIndex(parkId) == 0 ? "GetToken" : "GetToken2");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo2", new List<string>() {
                    token,plateNo,freeAmount.ToString(),freeMinutes.ToString()
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject dataJO = JObject.Parse(result.Data.Response);
                    if ((int)dataJO["code"] == 1)
                    {
                        JObject contentJO = (JObject)dataJO["data"];
                        if ((int)contentJO["present"] == 1)//已在场
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJO["id"],//停车场交易号      
                                EntryTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)contentJO["timestamp"]),
                                ParkingMinutes = (int)contentJO["duration"],    // 停车时长（分钟）
                                ParkingTotalFee = ((double)contentJO["fee"]) + ((double)contentJO["discount"]), // 单位(分)                          
                                ParkingFee = ((double)contentJO["fee"]) + ((double)contentJO["discount"]), // 单位(分) 应付金额（优惠前）
                                FreeAmount = ((double)contentJO["discount"]), // 
                                                                              // PaidAmount = ((double)contentJO["AlreadyPay"]), // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = "车辆未入场";
                        }
                    }
                    else
                    {
                        err = (string)dataJO["error"];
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
        public  async Task<ResponseModel<bool>> PayParkingFee2(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var token = await GetToken(GetIndex(order.ThirdParkCode) == 0 ? "GetToken" : "GetToken2");
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee2");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;


                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee2", new List<string>()
                        {
                            token,
                            order.PlateNo,
                            string.IsNullOrEmpty(order.PayOrderID)?"":"5253"+order.PayOrderID,
                            order.OrderTradeNo,
                            TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString(),
                            order.OrderPrice.ToString(),
                            order.FreeAmount.ToString(),
                            "停车优惠",
                            TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString(),
                            order.FeeID,
                            order.ParkingMinutes.ToString(),
                            TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Parse(order.EntryTime)).ToString(),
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
                        if ((int)contentJO["code"] == 1)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["error"];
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

