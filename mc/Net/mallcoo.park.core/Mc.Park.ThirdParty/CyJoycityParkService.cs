using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 朝阳大悦城停车缴费接口
    /// </summary>
    public class CyJoycityParkService : BaseParkService
    {
        #region 构造函数 48
        /// <summary>
        /// 构造函数 48
        /// </summary>
        /// <param name="mid"></param>
        public CyJoycityParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {
            //MallIDList = new List<long> { 48 };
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
                var paramObjs = new
                {
                    method = "parkfee.orderInfo",
                    tradeId = "",
                    serialNumber = Guid.NewGuid().ToString(),
                    merchantId = MerchantId,
                    carNum = plateNo,
                    phone = memberMobile,
                    freeMins = (freeMinutes).ToString(),
                    freeAmount = (freeAmount / 100.0).ToString("f2"),
                    dateTime = DateTime.Now.ToString("yyyyMMddHHmmss")
                };

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> { paramObjs.serialNumber, paramObjs.merchantId, paramObjs.carNum, paramObjs.phone, paramObjs.freeMins, paramObjs.freeAmount, paramObjs.dateTime, EncryptHelper.GetSignByMD5(ParkFeeEncryptKey, paramObjs) }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["tradeId"],//停简单交易号                          
                            EntryTime = DateTime.ParseExact((string)contentJO["dateIn"], "yyyyMMddHHmmss", null),//入场时间
                            ParkingMinutes = (int)Math.Ceiling((int)contentJO["parkTime"] / (double)60.0),    // 停车时长（分钟）
                            ParkingTotalFee = Math.Round((double)contentJO["totalAmount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)                          
                            ParkingFee = Math.Round((double)contentJO["unPayAmount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 单位(分)
                            FreeAmount = Math.Round((double)contentJO["deductionAmount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 优惠总金额
                            PaidAmount = Math.Round((double)contentJO["paidAmount"] * (double)100.0, 2, MidpointRounding.AwayFromZero), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["errorMSG"];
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
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    var paramObj = new
                    {
                        method = "parkfee.deductioninfo",
                        serialNumber = Guid.NewGuid().ToString(),
                        merchantId = MerchantId,
                        dateTime = DateTime.Now.ToString("yyyyMMddHHmmss"),
                        tradeId = order.FeeID, // 停简单订单号
                        deductionAmount = (Math.Round(order.ParkingFee / (double)100.0, 2, MidpointRounding.AwayFromZero)).ToString()//抵扣金额(停车场折扣券抵扣金额，非停简单支付金额)
                    };

                    if (order.ParkingFee > 0)
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> { paramObj.serialNumber, paramObj.merchantId, paramObj.dateTime, paramObj.tradeId, paramObj.deductionAmount, EncryptHelper.GetSignByMD5(ParkFeeEncryptKey, paramObj) }, 1, IsProduct, pid: PID);
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((string)contentJO["code"] == "0")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["errorMSG"];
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

        /// <summary>
        /// 接收某用户(车牌号)获得了哪些项权益的接口
        /// </summary>
        /// <param name="couponId">权益Id</param>
        /// <param name="plateNo">车牌号</param>
        /// <param name="mobile">手机号</param>
        /// <returns></returns>
        public async Task<ResponseModel<bool>> SetUserRight(string couponId, string plateNo, string mobile)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "SetUserRights", new List<string>{
                            couponId,
                            Guid.NewGuid().ToString(),
                            plateNo,
                            mobile,
                            DateTime.Now.ToString("yyyyMMddHHmmss"),
                            DateTime.Now.Date.AddSeconds(86100).ToString("yyyyMMddHHmmss"),
                        }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["result"] == "success")
                        res.Data = true;
                    else
                        err = (string)contentJO["message"];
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
        /// 停简单云支付平台
        /// </summary>
        /// <param name="plateNo">车牌号</param>
        /// <param name="payAmount">支付金额(保留到小数点后两位)</param>
        /// <param name="phone">手机号</param>
        /// <param name="notifyUrl">回调地址</param>
        /// <param name="pageUrl">支付成功后，页面跳转地址</param>
        /// <param name="payUrl">停简单支付地址(返回值)</param>
        /// <returns>transactionNumber</returns>
        public override async Task<ResponseModel<string>> PayToWechat(ParkFeeOrder order, string phone, string notifyUrl, string pageUrl)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            try
            {
                string plateNo = order.PlateNo;
                string payAmount = (order.OrderPrice / 100.0).ToString("0.##");
                string orderNo = order.OrderTradeNo;

                // 参数签名
                string ts = EncryptHelper.StrToMd5All(string.Format("{0}carNum={1}merchantId={2}mkNumber={7}notifyUrl={3}pageUrl={4}payAmount={5}phone={6}{0}", ParkFeeEncryptKey, plateNo, MerchantId, notifyUrl, pageUrl, payAmount, phone, orderNo));

                result = await HttpRequestUtil.SendRequest(MallID, "PayToWechat", new List<string> { MerchantId, plateNo, payAmount, phone, ts, notifyUrl, pageUrl, orderNo }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["code"] == "0")
                    {
                        res.Data = string.Concat((string)contentJO["transactionNumber"], ",", (string)contentJO["payUrl"]);
                    }
                    else
                    {
                        err = (string)contentJO["errorMSG"];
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
                var paramObj = new
                {
                    service = "tcsearch.findCar",
                    version = "1.0",
                    partner = Token,
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    charset = "utf-8",
                    carNum = plateNo,
                };
                pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    EncryptHelper.GetSignByMD5(ParkEncryptKey, paramObj, false, true, "=", "&"),
                    paramObj.partner,
                    paramObj.timestamp,
                    plateNo
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["returnCode"] == "T")
                    {
                        if ((int)contentJO["isSuccess"] == 0)
                        {
                            JArray array = (JArray)contentJO["data"];
                            if (array == null || array.Count == 0)
                                err = "无相关记录";
                            else
                            {
                                res.Data = new List<CarLocInfo>();
                                res.Data.Add(new CarLocInfo()
                                {
                                    ParkName = (string)array[0]["parkName"],
                                    AreaName = (string)array[0]["area"],//区域
                                    SpaceNo = (string)array[0]["carPortCode"],//停车位编号
                                    PlateNo = (string)array[0]["carNum"],//车牌
                                    FloorName = (string)array[0]["floor"],//楼层名称
                                    CarImage = (string)array[0]["carImg"],//车辆图片
                                    EntryTime = DateTime.ParseExact((string)array[0]["inTime"], "yyyyMMddHHmmss", null).ToString("yyyy-MM-dd HH:mm:ss"),//进场时间
                                    ParkingMinutes = Math.Floor((double)array[0]["parkTime"] / 60.0).ToString(),//已停放时长(分钟)
                                });
                            }
                        }
                        else
                        {
                            err = (string)contentJO["errorMSG"];
                        }
                    }
                    else
                    {
                        err = (string)contentJO["returnMsg"];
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
