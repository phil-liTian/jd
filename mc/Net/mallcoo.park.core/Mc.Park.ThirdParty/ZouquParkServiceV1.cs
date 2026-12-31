using Mc.Park.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Mc.Mall.Enum;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// Park1903
    /// </summary>
    public class ZouquParkServiceV1 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 【12174】【泰富时代广场】
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ZouquParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();


        private static DateTime ConvertLongToDateTime(long d)
        {
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(d + "0000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime dtResult = dtStart.Add(toNow);
            return dtResult;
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
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkname", "邹区");
                dataDict.Add("carNo", plateNo);
                dataDict.Add("type", "park_query");
                dataDict.Add("sign", ParkFeeEncryptKey);
                var data = JsonConvert.SerializeObject(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    data
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        var dataJO = JObject.Parse(contentJO["data"].ToString());
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["parkingSerial"],//停车场交易号      
                            EntryTime = ConvertLongToDateTime((long)dataJO["inTime"]),
                            ParkingMinutes = (int)(ConvertLongToDateTime((long)dataJO["billTime"])-ConvertLongToDateTime((long)dataJO["inTime"])).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["totalMoney"]), // 单位(分)                          
                            ParkingFee = ((double)dataJO["needMoney"]) , // 单位(分) 应付金额（优惠前）
                            FreeAmount = freeAmount, // shouldPay|实付金额（优惠后）
                            PaidAmount = ((double)dataJO["payMoney"]), // 已经支付过的金额
                            ParkName = (string)dataJO["parkName"]
                        };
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
            string sign = string.Empty;
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID && x.PID == PID);
            if (IsProduct)
            {
                sign = Config?.ProConfig?.ParkFeeEncryptKey;
            }
            else {
                sign = Config?.PreConfig?.ParkFeeEncryptKey;
            }
            try
            {
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string payType = "";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "支付宝";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "银联";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "微信";
                        break;
                }

                var dataDict = new Dictionary<string, object>();
                dataDict.Add("parkname", order.ParkName);
                dataDict.Add("carNo", order.PlateNo);
                dataDict.Add("parkingSerial", order.FeeID);
                dataDict.Add("payMoney", order.ParkingFee);
                dataDict.Add("type", "park_pay");
                dataDict.Add("orderNo", order.OrderNo);
                dataDict.Add("sign", sign);//线上支付
                dataDict.Add("mobilephone", order.MemberInfo.Mobile);
                dataDict.Add("access-token", "abcd1234");
                List<object> pays = new List<object>();
                if (order.OrderPrice > 0)
                {
                    var pay = new { method = payType, amt = order.OrderPrice, transid =order.PaymentPlatformTradeNo??Guid.NewGuid().ToString().Replace("-","")};
                    pays.Add(pay);
                }
                if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                {
                   
                    foreach (var item in order.DeductionDetails)
                    {
                        var pay = new { method = item.Type.Description(), amt = (double)item.Amount, transid=item.Identify };
                        pays.Add(pay);
                    }
                }
                dataDict.Add("pay", pays);
                var data = JsonConvert.SerializeObject(dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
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
                        if ((int)contentJO["code"] == 0)
                        {
                            res.Data = true;
                            err = "";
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

    }
}

