using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 龙岗万科
    /// </summary>
    public class LgwkParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 龙岗万科  正式|10114    测试|10115
        /// </summary>
        /// <param name="mid"></param>
        public LgwkParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {
        }
        #endregion

        #region 登录取令牌
        private async Task<string> LoginForToken()
        {
            var access_token = "";
            try
            {
                string cacheKey = string.Format("{0}_{1}", MallID, "access_token_lgwk");
                var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                if (cacheObj != null)
                {
                    return cacheObj.Token;
                }

                var result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> { }, 2, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    XmlDocument docRoot = new XmlDocument() { XmlResolver = null };
                    docRoot.LoadXml(result.Data.Response);
                    access_token = docRoot.ChildNodes[0].SelectSingleNode("access_token").InnerText;

                    cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, access_token);
                    await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(1440));
                }
                else
                {
                    access_token = "";
                    throw new Exception("get access_token fail");
                }
            }
            catch (Exception ex)
            {
                //if (DateTime.Now.ToString("yyyy-MM-dd") == "2018-08-30")
                //{
                //    access_token = "5fc9a90e-1727-4f46-90ef-081e64dbaa78";
                //    return access_token;
                //}
                access_token = "";
                throw new Exception("get access_token fail");
            }
            return access_token;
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
            int tried = 0;
            try
            {
                //if (string.IsNullOrEmpty(access_token))
                //{
                //    await LoginForToken();
                //}
                var access_token = await LoginForToken();

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> {
                   access_token,
                   parkId,
                   plateNo,
                   freeMinutes.ToString(),
                   freeAmount.ToString()
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    XmlDocument docRoot = new XmlDocument() { XmlResolver = null };
                    docRoot.LoadXml(result.Data.Response);
                    XmlNode node = docRoot.ChildNodes[0];

                    if (node.SelectSingleNode("resCode").InnerText == "0")
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = node.SelectSingleNode("feeId").InnerText,//停车场交易号   
                            PlateNo = plateNo,
                            Barcode = barcode,
                            EntryTime = DateTime.Parse(node.SelectSingleNode("entryTime").InnerText),//入场时间
                            ParkingMinutes = int.Parse(node.SelectSingleNode("parkingMinutes").InnerText),    // 停车时长（分钟）
                            ParkingTotalFee = double.Parse(node.SelectSingleNode("totalAmount").InnerText), // 单位(分)                          
                            ParkingFee = double.Parse(node.SelectSingleNode("unPayAmount").InnerText), // 单位(分)
                            FreeAmount = double.Parse(node.SelectSingleNode("deductionAmount").InnerText), // 优惠总金额单位(分) 
                            PaidAmount = double.Parse(node.SelectSingleNode("paidAmount").InnerText), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = node.SelectSingleNode("resMsg").InnerText;
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
                //if (Retry(tried) && err != null && err.ToLower().Contains("invalidtokenexception"))
                //{
                //    tried++;
                //    await LoginForToken();
                //    return await GetParkingPaymentInfo(plateNo, barcode, cardNo, memberCardID, memberCardNo, memberMobile, freeMinutes, freeAmount, couponId, parkId);
                //}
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
            int tried = 0;

            try
            {
                //if (string.IsNullOrEmpty(access_token))
                //{
                //    await LoginForToken();
                //}
                var access_token = await LoginForToken();

                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                #region 参数设置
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
                }
                if (order.OrderPrice == 0) payType = "0";
                if (order.MemberInfo == null) order.MemberInfo = new ParkMemberInfo("", "", "", "", "", 0);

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
                #endregion

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string> {
                           access_token,
                           order.ThirdParkCode,
                           order.FeeID,
                           DateTime.Now.ToString("yyyyMMddHHmmss"),
                           !string.IsNullOrEmpty(order.PaymentPlatformTradeNo)? order.PaymentPlatformTradeNo: DateTime.Now.ToString("yyyyMMddHHmmss"),//DateTime.Now.ToString("yyyyMMddHHmmss"),
                           order.PlateNo,
                           order.PayTime.HasValue?order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss"):DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                           order.ParkingFee.ToString(),
                           order.OrderPrice.ToString(),
                           order.FreeAmount.ToString(),
                           Newtonsoft.Json.JsonConvert.SerializeObject(deduction),
                           payType,
                           Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo)
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resultCode\":\"0\",\"dataItems\":[{\"attributes\":{\"retCode\":\"0\"}}],\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        XmlDocument docRoot = new XmlDocument() { XmlResolver = null };
                        docRoot.LoadXml(result.Data.Response);
                        XmlNode node = docRoot.ChildNodes[0];

                        if (node.SelectSingleNode("resCode").InnerText == "0")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = node.SelectSingleNode("resMsg").InnerText;
                        }
                    }
                    else
                    {
                        err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                    }
                    //if (Retry(tried) && err != null && err.ToLower().Contains("invalidtokenexception"))
                    //{
                    //    tried++;
                    //    await LoginForToken();
                    //    return await PayParkingFee(order);
                    //}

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


        //static string access_token { get; set; }

        //private bool Retry(int tried)
        //{
        //    int c = 1;//重试1次
        //    return c - tried >= 0;
        //}
    }
}
