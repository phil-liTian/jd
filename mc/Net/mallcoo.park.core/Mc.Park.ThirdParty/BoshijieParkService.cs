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
    public class BoshijieParkService : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 【12201七彩城】【对接停车场泊时捷】
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public BoshijieParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }

        #region 初始化
        private async Task<string> Init(string method,string postData)
        {
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string appid = string.Empty;
            string appKey = string.Empty;
            string url = string.Empty;
            string methodName = string.Empty;
            string version = string.Empty;
            methodName = MethodConfig.RelativeUrl;
            if (IsProduct)
            {
                url = Config.ProConfig.ParkUrl;
                appid = Config.ProConfig.ParkEncryptKey;
                appKey = Config.ProConfig.ParkFeeEncryptKey;
                version = Config.ProConfig.Token;
            }
            else
            {
                url = Config.PreConfig.ParkUrl;
                appid = Config.PreConfig.ParkEncryptKey;
                appKey = Config.PreConfig.ParkFeeEncryptKey;
                version = Config.PreConfig.Token;
            }

            var pars = new Dictionary<string, string>();
            pars.Add("postdata", postData);
            pars.Add("appid", appid);
            pars.Add("timestamp", timestamp);
            pars.Add("version", version);
            pars.Add("methodname", methodName);

            string[] arrKeys = pars.Keys.ToArray();
            Array.Sort(arrKeys, string.CompareOrdinal);

            StringBuilder data = new StringBuilder();
            //data.Append(secret);
            foreach (var key in arrKeys)
            {
                if (!string.IsNullOrEmpty(pars[key]))
                {
                    data.AppendFormat("{0}={1}&", key, pars[key]);
                }
            }
            string signStr = data.ToString();
            signStr = signStr.TrimEnd('&') ;

            string sign = EncryptHelper.StrToMd5All(signStr + appKey).ToLower();
            signStr = signStr + "&sign=" + sign;
            return url + "?" + signStr;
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
                var dataDict = new Dictionary<string, object>();
                dataDict.Add("parkingid", parkId);
                dataDict.Add("plateno", plateNo);

                var data = Newtonsoft.Json.JsonConvert.SerializeObject(dataDict);
                var url = await  Init("GetParkingPaymentInfo", data);

               

                result = await HttpRequestUtil.SendRequest( MallID, "GetParkingPaymentInfo", url, data, MethodConfig.ContentType, MethodConfig.Method, "", null);

                if (result.Code == 1)
                {
                    JObject contentResult = JObject.Parse(result.Data.Response);
                    if ((int)contentResult["Status"] == 1)
                    {
                        var contentJO = JObject.Parse(contentResult["Data"].ToString());
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["calcid"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["entrytime"]),
                            ParkingMinutes = (int)contentJO["parkingtimes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["receivable"] *100, // 单位(分)                          
                            ParkingFee = (double)contentJO["paidamt"] * 100, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = ((double)contentJO["receivable"]- (double)contentJO["paidamt"] )* 100, // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentResult["Message"];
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
                string payType = "120901";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "121001";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "120401";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "120901";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "120101";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var dataDictOrder = new Dictionary<string, object>();
                dataDictOrder.Add("parkingid", order.ThirdParkCode);
                dataDictOrder.Add("plateno", order.PlateNo);
                dataDictOrder.Add("receivable", order.ParkingFee.ConvertUnit('/'));
                dataDictOrder.Add("calcid", order.FeeID);
                dataDictOrder.Add("paymenttype", Convert.ToInt32(payType));
                

                var dataOrder = Newtonsoft.Json.JsonConvert.SerializeObject(dataDictOrder);
                var urlOrder = await Init("GetPayParkingFee", dataOrder);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    var orderId = string.Empty;
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "GetPayParkingFee", urlOrder, dataOrder, MethodConfig.ContentType, MethodConfig.Method, "", null);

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
                        if (!((int)contentJO["Status"] == 1))
                        {
                            err = (string)contentJO["Message"];
                            await Task.Delay(retryInterval * 1000);
                            continue;
                        }
                        orderId = (string)contentJO["Data"];
                    }
                    else
                    {
                        err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                        await Task.Delay(retryInterval * 1000);
                        continue;
                    }

                    if (order.ParkingFee > 0)
                    {
                        string transId = order.PaymentPlatformTradeNo;
                        if (string.IsNullOrEmpty(transId)) {
                            transId = Guid.NewGuid().ToString("N");
                        }
                        var dataDict = new Dictionary<string, object>();
                        dataDict.Add("parkingid", order.ThirdParkCode);
                        dataDict.Add("orderid", orderId);
                        dataDict.Add("transid", transId);
                        dataDict.Add("paidin", order.ParkingFee.ConvertUnit('/'));
                        dataDict.Add("discount", 0);
                        //dataDict.Add("returninfo", "");
                        dataDict.Add("paytime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        dataDict.Add("status", 1);

                        var data = Newtonsoft.Json.JsonConvert.SerializeObject(dataDict);
                        var url = await Init("PayParkingFee", data);

                       

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", url, data, MethodConfig.ContentType, MethodConfig.Method, "", null);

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

                        if ((int)contentJO["Status"] == 1)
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
