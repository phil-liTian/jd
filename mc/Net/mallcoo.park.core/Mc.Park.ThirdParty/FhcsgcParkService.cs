using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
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
    /// 泛海城市广场
    /// </summary>
    public class FhcsgcParkService : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 泛海城市广场 10826 10825
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public FhcsgcParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private async Task<string> Init(string method, Dictionary<string, string> dataDict)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            string keyId = string.Empty;
            string keyValue = string.Empty;
            if (IsProduct)
            {
                keyId = Config.ProConfig.MerchantId;
                keyValue = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                keyId = Config.PreConfig.MerchantId;
                keyValue = Config.PreConfig.ParkFeeEncryptKey;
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

            dataDict.Add("accessKeyId", keyId);
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = "&accessKeyValue=" + keyValue
            };
            string sign = verifier.GetSign1(dataDict);

            dataDict.Add("sign", sign.ToLower());
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(dataDict);
            return json;
            //return sign.ToLower();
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
            //parkId = "11111999991542014312";
            //freeAmount = 500;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                //var _plateNo = HttpUtility.UrlEncode(plateNo).ToUpper();
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkId);
                dataDict.Add("plateNo", plateNo);
                //dataDict.Add("freeTime", "0");
                //dataDict.Add("freeMoney", "0");
                dataDict.Add("freeTime", freeMinutes.ToString());
                dataDict.Add("freeMoney", ((decimal)freeAmount / 100m).ToString());
                var data = await Init("", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    data
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["flag"] == 1)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["orderId"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)contentJO["startTime"]),
                            ParkingMinutes = (int)(DateTime.Parse((string)contentJO["chargeTime"]) -DateTime.Parse((string)contentJO["startTime"])).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = ((double)contentJO["totalPay"])*100, // 单位(分)                          
                            ParkingFee = ((double)contentJO["totalPay"])*100, // 单位(分) 应付金额（优惠前）
                            FreeAmount = ((double)contentJO["totalPay"]) * 100 - ((double)contentJO["shouldPay"]) * 100, // shouldPay|实付金额（优惠后）
                            //PaidAmount = ((double)contentJO["paidAmount"]), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["message"];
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

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", order.ThirdParkCode);
                dataDict.Add("plateNo", order.PlateNo);
                dataDict.Add("orderId", order.FeeID);
                dataDict.Add("freeMoney", ((decimal)order.FreeAmount / 100m).ToString());
                dataDict.Add("payMoney", ((decimal)order.OrderPrice / 100m).ToString());
                var data = await Init("", dataDict);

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
                        if ((int)contentJO["flag"] == 1)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["message"];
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
