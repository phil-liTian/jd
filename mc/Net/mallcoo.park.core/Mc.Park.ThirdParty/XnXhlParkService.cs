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
    /// 西宁新华联购物中心 10718  10717 ,只支持金额优惠
    /// </summary>
    public class XnXhlParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 西宁新华联购物中心
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public XnXhlParkService(long mid, bool isProduct = false, long pid = 0)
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
                var now = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now);
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("key={0}&", MerchantId);
                sb.AppendFormat("secret={0}&", ParkFeeEncryptKey);
                sb.AppendFormat("plateNo={0}&", plateNo);
                sb.AppendFormat("expectExitTime={0}", now);
                //sb.AppendFormat("expectDeductionHour={0}", 0);

                var sign = EncryptHelper.StrToMd5All(sb.ToString());
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    MerchantId,
                   sign,
                   plateNo,
                   now.ToString(),
                   //"0"
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["resCode"])
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["consumeUUID"],//停车场交易号      
                            EntryTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)contentJO["enterTime"]),
                            ParkingMinutes = (int)(TimeHelper.ConvertUnixTimeStampToDateTime((string)contentJO["exitTime"]) - TimeHelper.ConvertUnixTimeStampToDateTime((string)contentJO["enterTime"])).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalConsumption"], // 单位(分)                          
                            ParkingFee = (double)contentJO["totalConsumption"]- (double)contentJO["paidAmounts"]-(double)contentJO["reducedAmount"], // 单位(分) 应付金额（优惠前）
                            FreeAmount = freeAmount, // 
                            PaidAmount = (double)contentJO["paidAmounts"], // 已经支付过的金额
                        };
                        if (res.Data.ParkingFee < 0)//优惠金额大于总金额的时候，多出来的优惠金额下次缴费可以继续抵用
                            res.Data.ParkingFee = 0;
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
            /*
             * {"key":"{0}","secret":"{1}","plateNo":"{2}","expectDeductionHour":{3}}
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
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("key={0}&", MerchantId);
                sb.AppendFormat("secret={0}&", ParkFeeEncryptKey);
                sb.AppendFormat("consumeUUID={0}&", order.FeeID);
                sb.AppendFormat("orderNo={0}&", order.OrderNo);
                sb.AppendFormat("orderTime={0}&", TimeHelper.ConvertDateTimeToUnixTimeStamp(order.CreateTime));
                sb.AppendFormat("expectExitTime={0}&", 0);
                //sb.AppendFormat("deductionHour={0}&", 0);
                sb.AppendFormat("deductionAmount={0}&", order.FreeAmount);
                sb.AppendFormat("thirdTradeNo={0}&", string.IsNullOrEmpty(order.PaymentPlatformTradeNo)? order.OrderNo : order.PaymentPlatformTradeNo);
                sb.AppendFormat("thirdAmount={0}&", order.OrderPrice);
                sb.AppendFormat("thirdPayType={0}", payType);
                var sign = EncryptHelper.StrToMd5All(sb.ToString());
                
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            MerchantId,
                           sign,
                           order.FeeID,
                           order.OrderNo,
                           TimeHelper.ConvertDateTimeToUnixTimeStamp(order.CreateTime).ToString(),
                           "0",
                           //"0",
                           order.FreeAmount.ToString(),
                           string.IsNullOrEmpty(order.PaymentPlatformTradeNo)?order.OrderNo: order.PaymentPlatformTradeNo,
                           order.OrderPrice.ToString(),
                           payType,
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
                        if ((bool)contentJO["resCode"])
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
            /*{"key":"{0}","sign":"{1}","consumeUUID":"{2}","orderNo":"{3}","orderTime":"{4}","deductionHour":{5},"deductionAmount":{6},"thirdAmount":{7},"thirdPayType":{8}}
             */
        }
        #endregion 
    }
}
