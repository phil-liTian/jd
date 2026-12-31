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
    /// 柳州现代
    /// </summary>
    public class LzxdParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 柳州现代 正式10854
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public LzxdParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        string Init(string method, Dictionary<string, string> dataDict)
        {
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = "&Key=" + ParkFeeEncryptKey,
                IncludeEmptyStr = true,
            };
            string sign = verifier.GetSign1(dataDict);

            dataDict.Add("Key", ParkFeeEncryptKey);
            dataDict.Add("Sign", sign.ToLower());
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
                dataDict.Add("ParkingID", parkId);
                dataDict.Add("PlateNumber", plateNo);
                dataDict.Add("Barcode", barcode);
                dataDict.Add("FreeMinutes", freeMinutes.ToString());
                dataDict.Add("FreeAmount", freeAmount.ToString());
                var data = Init("", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    data
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["ResultCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["TradeNo"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)contentJO["EntryTime"]),
                            ParkingMinutes = (int)contentJO["UseTime"],    // 停车时长（分钟）
                            ParkingTotalFee = ((double)contentJO["Amount"]), // 单位(分)                          
                            ParkingFee = ((double)contentJO["PaidIn"]), // 单位(分) 应付金额（优惠前）
                            FreeAmount = ((double)contentJO["Discount"]), // 
                            PaidAmount = ((double)contentJO["AlreadyPay"]), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["ResultMsg"];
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
                dataDict.Add("ParkingID", order.ThirdParkCode);
                dataDict.Add("TradeNumber", order.FeeID);
                dataDict.Add("OrderID", order.FeeID);

                dataDict.Add("PlateNumber", order.PlateNo);
                dataDict.Add("Discount", ((decimal)order.FreeAmount).ToString());
                dataDict.Add("PaidIn", ((decimal)order.OrderPrice).ToString());
                dataDict.Add("Amount", ((decimal)order.ParkingFee).ToString());
                dataDict.Add("PayTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                dataDict.Add("PayWay", "0");
                var data = Init("", dataDict);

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
                        if ((int)contentJO["ResultCode"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["ResultMsg"];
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
