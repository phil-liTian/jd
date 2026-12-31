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
    /// 麟恒中心广场iCITY 测试|10521  正式|10520 废弃20200113
    /// </summary>
    public class LhzxgcParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public LhzxgcParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        static readonly string reqpath = "dchy";
        static readonly string secret = "&secret=z3ydBD2-bC84b9@6$3f2C_d08o9-6969C7eB";

        string Init(Dictionary<string, string> dataDict)
        {
            dataDict.Add("reqpath", reqpath);
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = secret
            };
            string sign = verifier.GetSign(dataDict).ToLower();

            dataDict.Add("sign", sign);
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(dataDict);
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
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("plateNo", plateNo);
                dataDict.Add("barcode", "0");
                dataDict.Add("freeMinutes", freeMinutes.ToString());
                dataDict.Add("freeAmount", freeAmount.ToString("f2"));
                var pars = Init(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { pars }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = ((int)contentJO["parkingMinutes"]),    // 停车时长（分钟）
                            ParkingTotalFee = ((double)contentJO["totalAmount"]), // 单位(分)                          
                            ParkingFee = ((double)contentJO["unPayAmount"]), // 单位(分)
                            FreeAmount = ((double)contentJO["deductionAmount"]), // 优惠总金额
                            PaidAmount = ((double)contentJO["paidAmount"]), // 已经支付过的金额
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
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dataDict = new Dictionary<string, string>();
                        dataDict.Add("plateNo", order.PlateNo);
                        dataDict.Add("feeId", order.FeeID);
                        dataDict.Add("payTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        dataDict.Add("unPayAmount", order.ParkingFee.ToString("f2"));
                        dataDict.Add("amount", order.ParkingTotalFee.ToString("f2"));
                        dataDict.Add("deductionAmount", order.FreeAmount.ToString("f2"));
                        dataDict.Add("payChannel", "0");//支付渠道(0:线上支付, 1:线下支付)
                        dataDict.Add("payType", "3");//1：支付宝、2：银联、3：微信等
                        var pars = Init(dataDict);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>() { pars }, 1, IsProduct, pid: PID);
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
        #endregion 


        //string GeneratePars(Dictionary<string, string> dataDict)
        //{
        //    var pars = new Dictionary<string, string>();
        //    pars.Add("version", "1.0");
        //    pars.Add("partner", partner);
        //    pars.Add("timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        //    pars.Add("charset", "utf-8");
        //    //pars.Add("service", method);

        //    if (dataDict != null)
        //    {
        //        foreach (var d in dataDict)
        //        {
        //            pars.Add(d.Key, d.Value);
        //        }
        //    }

        //    string[] arrKeys = pars.Keys.ToArray();
        //    Array.Sort(arrKeys, string.CompareOrdinal);

        //    StringBuilder data = new StringBuilder();
        //    foreach (var key in arrKeys)
        //    {
        //        data.AppendFormat("{0}={1}&", key, pars[key]);
        //    }
        //    data.Remove(data.Length - 1, 1);
        //    data.Append(secret);
        //    string sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(data.ToString());
        //    pars.Add("sign", sign);
        //    pars.Add("signType", "md5");
        //    var json = Newtonsoft.Json.JsonConvert.SerializeObject(pars);
        //    return json;
        //}
    }
}
