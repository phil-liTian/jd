using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Nest;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 支付通知中，优惠类型，积分9归类3
    /// 抵扣类型（0：权益,1：补贴，2:券，3：积分,4：第三方优惠）
    /// 添加加密逻辑
    /// </summary>
    public class CommonParkServiceV3_14 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public CommonParkServiceV3_14(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region Header

        private async Task<string> Init(string method, Dictionary<string, object> dataDict)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");

            var encryptString = "{publicKey:" + ParkFeeEncryptKey + ",timeStamp:" + timestamp + ",data:" + Newtonsoft.Json.JsonConvert.SerializeObject(dataDict) + ",privateKey:" + Token + "}";
            var sign = EncryptHelper.MD5EncryptTo16V2(encryptString).ToLower();

            string headsTemp = MethodConfig.Headers.Replace("{0}", MerchantId).Replace("{1}", ParkFeeEncryptKey).Replace("{2}", timestamp.ToString()).Replace("{3}", sign);
            MethodConfig.Headers = headsTemp;

            MethodConfig.UseHttpsVersion = true;
            
            return encryptString + "|" + sign;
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
                var freeAmountStr = freeAmount.ToString();
                var freeMinutesStr = freeMinutes.ToString();
                Dictionary<string, object> data = new Dictionary<string, object>();
                data.Add("parkId", parkId);
                data.Add("plateNo", string.IsNullOrWhiteSpace(plateNo) ? "" : plateNo);
                data.Add("barcode", string.IsNullOrWhiteSpace(barcode) ? "" : barcode);
                data.Add("freeMinutes", freeMinutes);
                data.Add("freeAmount", (int)freeAmount);

                var initHeader = await Init("GetParkingPaymentInfo", data);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   parkId.ToString(),
                   string.IsNullOrWhiteSpace(plateNo) ? "" : plateNo,
                   string.IsNullOrWhiteSpace(barcode) ? "" : barcode,
                   freeMinutesStr,
                   freeAmountStr
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: initHeader + Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers));

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"] + (double)contentJO["deductionAmount"], // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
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
                int payType = 0;//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = 1;
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = 2;
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WxPointNoSec:
                        payType = 3;
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = 4;
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {

                        //对象处理
                        var deduction = new List<DeductionDetail_DTO_V1>();
                        var deductionTemp = new List<DeductionDetail_DTO_V1>();
                        if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                        {
                            foreach (var item in order.DeductionDetails)
                            {
                                DeductionDetail_DTO_V1 model = new DeductionDetail_DTO_V1();
                                model.Amount = item.Amount;
                                model.Identify = item.Identify;
                                model.Minutes = item.Minutes;
                                model.Type = GetDeductionType(item.Type);
                                deductionTemp.Add(model);
                            }
                            // 使用 LINQ 进行分组和合并
                            deduction = deductionTemp
                               .GroupBy(x => x.Type)
                               .Select(g => new DeductionDetail_DTO_V1
                               {
                                   Type = g.Key,
                                   Identify = g.First().Identify,
                                   Minutes = g.Sum(x => x.Minutes),
                                   Amount = g.Sum(x => x.Amount)
                               })
                               .ToList();
                        }

                        var payTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                        Dictionary<string, object> data = new Dictionary<string, object>();
                        data.Add("parkId", order.ThirdParkCode);
                        data.Add("feeId", order.FeeID);
                        data.Add("orderNo", order.OrderNo);
                        data.Add("thirdTradeNo", string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo) ? "" : order.PaymentPlatformTradeNo);
                        data.Add("plateNo", string.IsNullOrWhiteSpace(order.PlateNo) ? "" : order.PlateNo);
                        data.Add("barcode", string.IsNullOrWhiteSpace(order.Barcode) ? "" : order.Barcode);
                        data.Add("payTime", payTime);
                        data.Add("unPayAmount", (int)order.ParkingFee);
                        data.Add("amount", (int)order.OrderPrice);
                        data.Add("deductionAmount", (int)order.FreeAmount);
                        data.Add("deductionDetails", deduction);
                        data.Add("payChannel", order.PayChannel);
                        data.Add("payType", payType);
                        data.Add("memberInfo", order.MemberInfo);

                        var initHeader = await Init("PayParkingFee", data);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           order.ThirdParkCode,
                           order.FeeID,
                           order.OrderNo,
                           string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo) ? "" : order.PaymentPlatformTradeNo,
                           string.IsNullOrWhiteSpace(order.PlateNo) ? "" : order.PlateNo,
                           string.IsNullOrWhiteSpace(order.Barcode) ? "" : order.Barcode,
                           payTime,
                           order.ParkingFee.ToString(),
                           order.OrderPrice.ToString(),
                           order.FreeAmount.ToString(),
                           Newtonsoft.Json.JsonConvert.SerializeObject(deduction),
                           order.PayChannel.ToString(),
                           payType.ToString(),
                           Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo),
                        }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: initHeader);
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

        /// <summary>
        /// 优惠类型转换
        /// </summary>
        /// <param name="deductionType"></param>
        /// <returns></returns>
        private Mc.Park.Enum.DeductionType GetDeductionType(Mc.Park.Enum.DeductionType deductionType)
        {
            Mc.Park.Enum.DeductionType deductionTypeRes = deductionType;
            int deductionTypeInt = (int)deductionType;
            if (deductionTypeInt == 9)
            {
                deductionTypeRes = Enum.DeductionType.Bonus;
            }
            else if (deductionTypeInt > 10)
            {
                deductionTypeRes = Enum.DeductionType.ThirdPrivilege;
            }
            else if(deductionTypeInt > 4)
            {
                deductionTypeRes = Enum.DeductionType.Right;
            }
            return deductionTypeRes;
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
                Dictionary<string, object> data = new Dictionary<string, object>();
                data.Add("parkId", parkId.ToString());

                var initHeader = await Init("GetFreeSpaceNum", data);

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> { parkId.ToString() }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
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
                                    ParkCode = (string)array[i]["parkId"],
                                    ParkName = (string)array[i]["parkName"],
                                    FreeSpaceNum = (int)array[i]["freeSpaceNum"]//剩余车位数
                                });
                            }
                        }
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

class DeductionDetail_DTO_V1
{
    /// <summary>
    /// 抵扣类型
    /// </summary>
    public Mc.Park.Enum.DeductionType Type { get; set; }

    /// <summary>
    /// 抵扣标识 （积分为积分数，其他均为ID）
    /// </summary>
    public string Identify { get; set; }

    /// <summary>
    /// 抵扣时长
    /// </summary>
    public int Minutes { get; set; }

    /// <summary>
    /// 抵扣金额
    /// </summary>
    public int Amount { get; set; }


    public override string ToString()
    {
        return string.Format("<Amount>{3}</Amount><Identify>{0}</Identify><Minutes>{2}</Minutes><Type>{1}</Type>"
            , Identify, (int)Type, Minutes, Amount);
    }
}
