using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 旭辉乐活城 11173 11172
    /// </summary>
    public class XhlhcParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 旭辉乐活城 11173 11172
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public XhlhcParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        string Init(string method, Dictionary<string, string> dataDict)
        {
            Config = RepositoryContainer.Resolve<InterfaceConfigRepo>().GetAsync(x => x.MallID == MallID).Result;

            string appid = string.Empty;
            string publickey = string.Empty;
            string privatekey = string.Empty;
            if (IsProduct)
            {
                appid = Config.ProConfig.MerchantId;
                publickey = Config.ProConfig.Token;
                privatekey = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                appid = Config.PreConfig.MerchantId;
                publickey = Config.PreConfig.Token;
                privatekey = Config.PreConfig.ParkFeeEncryptKey;
            }
            var param = JsonConvert.SerializeObject(dataDict);
            Dictionary<string, string> pars = new Dictionary<string, string>();
            pars.Add("app_id", appid);
            pars.Add("method", method);
            pars.Add("charset", "utf-8");
            pars.Add("sign_type", "RSA");
            pars.Add("biz_content", param);
            pars.Add("format", "json");
            pars.Add("version", "1.0");
            pars.Add("timestamp", DateTime.Now.ToString("yyyyMMddHHmmss"));
            //if (dataDict != null)
            //{
            //    foreach (var d in dataDict)
            //    {
            //        pars.Add(d.Key, d.Value);
            //    }
            //}

            KmJdltParameterVerifier verifier = new KmJdltParameterVerifier
            {
                EncryptType = "RSAFromPkcs8",
                PrivateKey = privatekey,
            };
            string sign = verifier.GetSign1(pars);
            pars.Add("sign", sign);
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(pars);
            return json;
            //return sign;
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
                dataDict.Add("parkcode", parkId);
                dataDict.Add("platenum", plateNo);
                dataDict.Add("ticketno", barcode);
                var data = Init("parking.openapi.v1.third.getBillInfo", dataDict);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { data }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["content"]["code"] == "200")
                    {
                        var contentJT = contentJO["content"];
                        var dataJO = JObject.Parse(contentJT.ToString());
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["data"]["billid"],//停车场交易号      
                            EntryTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)dataJO["data"]["entertime"]),
                            ParkingMinutes = (int)dataJO["data"]["parkingtime"],// 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["data"]["total_price"]) * 100.0, // 单位(分)                          
                            ParkingFee = (((double)dataJO["data"]["unpay_price"])+ ((double)dataJO["data"]["discount_price"])) * 100.0, // 单位(分)
                            FreeAmount = ((double)dataJO["data"]["discount_price"]) * 100.0 + freeAmount, // 优惠总金额
                            PaidAmount = ((double)dataJO["data"]["payed_price"]) * 100.0, // 已经支付过的金额
                            FeeAttachID = ((double)dataJO["data"]["unpay_price"]).ToString()+","+ ((double)dataJO["data"]["discount_price"]).ToString()
                        };
                    }
                    else
                    {
                        err = (string)contentJO["content"]["data"];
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

                string payType = "1";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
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
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "2";
                        break;
                }
           
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkcode", order.ThirdParkCode);
                dataDict.Add("billid", order.FeeID);
                dataDict.Add("paytype", payType);
                dataDict.Add("payed_price", order.FeeAttachID.Split(',')[0]);
                dataDict.Add("discount_price", order.FeeAttachID.Split(',')[1]);
                var data = Init("parking.openapi.v1.third.paymentNotify", dataDict);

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
                        if ((string)contentJO["content"]["code"] == "200")
                        {
                            res.Data = true;
                        }
                        else
                        {
                            err = (string)contentJO["content"]["msg"];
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
