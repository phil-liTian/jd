using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 瑞虹天地
    /// </summary>
    public class RhtdParkService : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 瑞虹天地 测试|10774  正式|10775
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public RhtdParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private async Task<string> Init(string method, Dictionary<string, string> dataDict)
        {
            //Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            string secret = string.Empty;
            if (IsProduct)
            {
                secret = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                secret = Config.PreConfig.ParkFeeEncryptKey;
            }
            //IDictionary<string,string> pars = new Dictionary<string, string>();
            //pars.Add("version", "1.0");
            //pars.Add("partner", partner);
            //pars.Add("timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            //pars.Add("charset", "utf-8");
            //pars.Add("service", method);

            //if (dataDict != null)
            //{
            //    foreach (var d in dataDict)
            //    {
            //        pars.Add(d.Key, d.Value);
            //    }
            //}

            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = "&key="+ secret
            };
            string sign = verifier.GetSign1(dataDict);

            //pars.Add("sign", sign);
            //pars.Add("signType", "md5");
            //var json = Newtonsoft.Json.JsonConvert.SerializeObject(pars);
            //return json;
            return sign;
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
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                var _plateNo = HttpUtility.UrlEncode(plateNo).ToUpper();
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("plateNo", _plateNo);
                dataDict.Add("parkId", parkId);
                dataDict.Add("freeMinutes", freeMinutes.ToString());
                dataDict.Add("freeAmount", freeAmount.ToString());
                var sign = await Init("", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { sign, _plateNo, parkId, freeMinutes.ToString(), freeAmount.ToString() }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200)
                    {
                        var contentJT = contentJO["data"];
                        if ((int)contentJT["resCode"] == 0)
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJT["feeId"],//停车场交易号      
                                EntryTime = DateTime.Parse((string)contentJT["entryTime"]),
                                ParkingMinutes = ((int)contentJT["parkingMinutes"]),    // 停车时长（分钟）
                                ParkingTotalFee = ((double)contentJT["totalAmount"]), // 单位(分)                          
                                ParkingFee = ((double)contentJT["unPayAmount"]), // 单位(分)
                                FreeAmount = ((double)contentJT["deductionAmount"]), // 优惠总金额
                                PaidAmount = ((double)contentJT["paidAmount"]), // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = (string)contentJT["resMsg"];
                        }
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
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
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var orderTradeNo = order.OrderTradeNo ?? DateTime.Now.ToString("yyyyMMddHHmmss");
                var feeId = HttpUtility.UrlEncode(order.FeeID).ToUpper();
                var paymentPlatformTradeNo = order.PaymentPlatformTradeNo ?? orderTradeNo;
                var plateNo = HttpUtility.UrlEncode(order.PlateNo).ToUpper();
                var barcode = order.Barcode ?? "";
                var payTime = HttpUtility.UrlEncode(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).ToUpper();

                //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, "", 0, 0));
                //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.ThirdPrivilege, "", 0, 0));
                //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, "", 0, 0));
                //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, "", 0, 0));
                //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, "0", 0, order.BonusAmountOffset));


                //对象处理
                var deduction = new List<DeductionDetail_Rhtd>();
                if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                {
                    foreach (var item in order.DeductionDetails)
                    {
                        DeductionDetail_Rhtd model = new DeductionDetail_Rhtd();
                        try
                        {
                            model.Amount = Convert.ToInt32(item.Amount);
                        }
                        catch
                        {
                            model.Amount = 0;
                        }
                        try
                        {
                            model.Identify = Convert.ToInt32(item.Identify);
                        }
                        catch
                        {
                            model.Identify = 0;
                        }
                        model.Minutes = item.Minutes;
                        model.Type = item.Type;
                        deduction.Add(model);
                    }
                }
                else
                {
                    DeductionDetail_Rhtd model = new DeductionDetail_Rhtd();
                    try
                    {
                        model.Amount =0;
                    }
                    catch
                    {
                        model.Amount = 0;
                    }
                    try
                    {
                        model.Identify = 0;
                    }
                    catch
                    {
                        model.Identify = 0;
                    }
                    model.Minutes = 0;
                    model.Type = 0;
                    deduction.Add(model);
                }

                var dedu = HttpUtility.UrlEncode(Newtonsoft.Json.JsonConvert.SerializeObject(deduction)).ToUpper();
                var payType = Dict.Get_PayTypeDict_Rhtd(order.PayType);
                if (order.OrderPrice == 0)
                {
                    payType = "0";
                }
                //var mem = HttpUtility.UrlEncode(Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo??new ParkMemberInfo()));

                var dataDict = new Dictionary<string, string>();
                //dataDict.Add("service", "parkhub.order.deductionNotSettle");
                dataDict.Add("parkId", order.ThirdParkCode);
                dataDict.Add("feeId", feeId);
                dataDict.Add("orderNo", orderTradeNo);
                dataDict.Add("thirdTradeNo", paymentPlatformTradeNo);
                dataDict.Add("plateNo", plateNo);
                //dataDict.Add("barcode", barcode);
                dataDict.Add("payTime", payTime);
                dataDict.Add("unPayAmount", order.ParkingFee.ToString());
                dataDict.Add("amount", order.OrderPrice.ToString());
                dataDict.Add("deductionAmount", order.FreeAmount.ToString());
                dataDict.Add("payChannel", order.PayChannel.ToString());
                dataDict.Add("payType", payType);
                dataDict.Add("deductionDetails", dedu); 
                //dataDict.Add("memberInfo", mem);
                var sign = await Init("", dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            order.ThirdParkCode,
                           feeId,
                           orderTradeNo,
                           paymentPlatformTradeNo,
                           plateNo,
                           payTime,
                           order.ParkingFee.ToString(),
                           order.OrderPrice.ToString(),
                           order.FreeAmount.ToString(),
                           order.PayChannel.ToString(),
                           payType,
                           //mem,
                           dedu,
                            sign,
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
                        if ((int)contentJO["code"] == 200)
                        {
                            var contentJT = contentJO["data"];
                            if ((int)contentJT["resCode"] == 0)
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = (string)contentJT["resMsg"];
                            }
                        }
                        else
                        {
                            err = (string)contentJO["msg"];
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
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkKey", "XTD");
                dataDict.Add("optCode", "db2b41a1-1c31-483a-ab9c-edcdb3b7e97c");
                var sign = await Init("", dataDict);

                result = await HttpRequestUtil.SendRequest(MallID,  "GetFreeSpaceNum", new List<string> { sign , dataDict["parkKey"], dataDict["optCode"] }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<FreeSpaceNumInfo>();
                            for (int i = 0; i < array.Count; i++)
                            {
                                res.Data.Add(new FreeSpaceNumInfo()
                                {
                                    ParkCode = parkId.ToString(),
                                    ParkName = (string)array[i]["parkName"],
                                    FreeSpaceNum = (int)array[i]["freeSpaceNum"]//剩余车位数
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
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

class DeductionDetail_Rhtd
{
    /// <summary>
    /// 抵扣类型
    /// </summary>
    public Mc.Park.Enum.DeductionType Type { get; set; }

    /// <summary>
    /// 抵扣标识 （积分为积分数，其他均为ID）
    /// </summary>
    public int Identify { get; set; }

    /// <summary>
    /// 抵扣时长
    /// </summary>
    public int Minutes { get; set; }

    /// <summary>
    /// 抵扣金额
    /// </summary>
    public int Amount { get; set; }
}