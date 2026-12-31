using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.ThirdParty
{
    public class HFYYLParkService : BaseParkService
    {
        #region 构造函数

        /// <summary>
        /// 11950 合肥禹悦里
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        /// <param name="pid"></param>
        public HFYYLParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private string GetToken(string method, Dictionary<string, string> dataDict)
        {
            var config = IsProduct ? Config.ProConfig : Config.PreConfig;

            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                builder.Append(key + "=" + dataDict[key] + "&");
            }
            var arrString = builder.ToString().TrimEnd('&');
            var m5dstr =$"{config.ParkFeeUrl.ToLower()}{method.ToLower()}?{arrString.ToLower()}{config.ParkFeeEncryptKey.ToLower()}";
            var token = EncryptHelper.StrToMd5All(m5dstr).ToLower();
            return token;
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
                var dic = new Dictionary<string, string>();
                dic.Add("ParkNo", parkId);
                dic.Add("CarNo", plateNo);
                dic.Add("ParkSize", "BIG");
                var token = GetToken("getTmpFee.aspx", dic);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                  parkId,
                  plateNo,
                  "BIG",
                  token
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    XmlDocument docRoot = new XmlDocument();
                    docRoot.XmlResolver = null;
                    docRoot.LoadXml(result.Data.Response);
                    XmlNode node = docRoot.ChildNodes[1];                   
                    if (node.SelectSingleNode("ReMsg").SelectSingleNode("ErrNo").InnerText == "0000")
                    {
                        var parkingFeeInfo = new ParkingFeeInfo
                        {
                            FeeId = node.SelectSingleNode("OrderNo").InnerText,//停车场交易号      
                             EntryTime = DateTime.Parse(node.SelectSingleNode("InTime").InnerText),
                            ParkingMinutes = (int)(DateTime.Parse(node.SelectSingleNode("PayTime").InnerText)- DateTime.Parse(node.SelectSingleNode("InTime").InnerText)).TotalMinutes,
                            ParkingTotalFee = double.Parse(node.SelectSingleNode("PayFee").InnerText),//实付金额                      
                            ParkingFee = double.Parse(node.SelectSingleNode("PayFee").InnerText),//实付金额
                            FreeAmount = 0,
                            PaidAmount = 0,
                        };
                        res.Data = parkingFeeInfo;
                    }
                    else
                    {
                        err = node.SelectSingleNode("ReMsg").SelectSingleNode("ErrMsg").InnerText;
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
                string channel = "other";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                        channel = "alipay";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        channel = "unionpay";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        channel = "weixin";
                        break;
                    case Park.Enum.PayType.Cash:
                        channel = "unline";
                        break;
                }
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dic = new Dictionary<string, string>
                        {
                            
                            {"ParkNo", order.ThirdParkCode},
                            {"OrderNo", order.FeeID},
                            {"PayStatus", "OK"},
                            {"Channel", channel},
                            {"PayType", "hostscan"},
                            {"PayNo", order.PaymentPlatformTradeNo??"无"},
                            {"OutTradeNo",order.OrderTradeNo}
                        };
                        var token= GetToken("UpPayNotify.aspx", dic);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            order.ThirdParkCode,
                            order.FeeID,
                            "OK",
                            channel,
                            "hostscan",
                            order.PaymentPlatformTradeNo??"无",
                            order.OrderTradeNo,
                            token
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "<?xml version=\"1.0\" encoding=\"gb2312\"?><root><ReMsg><ErrNo>0000</ErrNo></ReMsg></root>";
                    }

                    if (result.Code == 1)
                    {
                        XmlDocument docRoot = new XmlDocument();
                        docRoot.XmlResolver = null;
                        docRoot.LoadXml(result.Data.Response);
                        XmlNode node = docRoot.ChildNodes[1];
                        if (node.SelectSingleNode("ReMsg").SelectSingleNode("ErrNo").InnerText == "0000")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = node.SelectSingleNode("ReMsg").SelectSingleNode("ErrMsg").InnerText;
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
