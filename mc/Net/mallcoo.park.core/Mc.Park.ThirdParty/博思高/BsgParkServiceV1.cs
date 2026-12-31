using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// BsgParkService -> BsgParkServiceV1  主要区别
    /// 由于有线下优惠discountAmount。该优惠直接抵扣车费，所以本次缴费直接使用OutstandingAmount + DedunctionAmount 
    /// </summary>
    public class BsgParkServiceV1 : BaseParkService
    {
        #region 构造函数

        /// <summary>
        /// 11083     勤诚达K十广场
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        /// <param name="pid"></param>
        public BsgParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private string Init(SortedDictionary<string, string> dataDict)
        {
            var config = IsProduct ? Config.ProConfig : Config.PreConfig;
            dataDict.Add("Secretkey",config.ParkFeeEncryptKey);
            dataDict.Add("AccessCode", config.Token);
            dataDict.Add("CompanyID", config.MerchantId);
            dataDict.Add("SignType", "SHA1");
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                //字段定义未传递时，不涉及加密,字段值为空字符串需要加密
                if (dataDict[key]!=null)
                {
                    builder.AppendFormat("{0}={1}&", key, dataDict[key]);
                }
            }
            var arrString = builder.ToString().TrimEnd('&');
            var sign = EncryptHelper.SHA1(arrString).ToLower();
            dataDict.Add("Sign", sign);
            dataDict.Remove("Secretkey");
            var json = JsonConvert.SerializeObject(dataDict);
            return json;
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
                var dataDict = new SortedDictionary<string, string>
                {
                    { "BusinessCode", "DeductionAndCalTemp_001" },
                    { "ParkingID", parkId},
                    { "PlateNumber", plateNo },
                    { "FreeMinutes", freeMinutes.ToString() },
                    { "FreeAmount", ((int)freeAmount).ToString() }
                };
                var bodyjson = Init(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    bodyjson
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJo = JObject.Parse(result.Data.Response);
                    if ((int)contentJo["Status"] == 0)
                    {
                        var dataJo = contentJo["Data"];
                        var exitTime = string.IsNullOrEmpty((string) dataJo["OrderTime"])
                            ? DateTime.Now
                            : DateTime.Parse((string) dataJo["OrderTime"]);
                        var parkingFeeInfo = new ParkingFeeInfo
                        {
                            FeeId = (string)dataJo["OrderID"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJo["EntranceDate"]),
                            ParkingMinutes = (int)(exitTime- DateTime.Parse((string)dataJo["EntranceDate"])).TotalMinutes,
                            ParkingTotalFee = ((double)dataJo["TotalAmount"]), // 单位(分)    因为total返回0                      
                            ParkingFee = (double)dataJo["OutstandingAmount"] + (double)dataJo["DedunctionAmount"], 
                            FreeAmount = (double)dataJo["DedunctionAmount"], // 优惠总金额
                            PaidAmount = (double)dataJo["PayAmount"]//已支付金额
                        };
                        res.Data = parkingFeeInfo;
                    }
                    else
                    {
                        err = (string)contentJo["Message"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = $"接口异常：{ex.Message}";
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
            /*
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
                int retryCount = methodconfig?.FailRetry ?? 0;
                int retryInterval = methodconfig != null && methodconfig.RetryInterval > 1 ? methodconfig.RetryInterval : 1;
                string payType = "6";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliMinPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "4";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "1";
                        break;
                }
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dataDict = new SortedDictionary<string, string>
                        {
                            { "BusinessCode", "DeductionAndPayTemp_001" },
                            {"ParkingID", order.ThirdParkCode},
                            {"OrderID", order.FeeID},
                            {"PayWay", payType},
                            {"Amount", order.OrderPrice.ToString(CultureInfo.InvariantCulture)},
                            {"DeductionAmount", order.FreeAmount.ToString(CultureInfo.InvariantCulture)},
                            {"OnLineOrderID", order.OrderNo},
                            {"PayTime", order.PayTime?.ToString("yyyy-MM-dd HH:mm:ss")??DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}
                        };
                        var postjoin = Init(dataDict);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            postjoin
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"Status\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["Status"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["Message"];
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
                err = $"接口异常:{ex.Message}";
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
