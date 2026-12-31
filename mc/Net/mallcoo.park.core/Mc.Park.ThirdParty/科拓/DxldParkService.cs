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

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 北京大兴绿地 11391
    /// </summary>
    public class DxldParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 科拓
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public DxldParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        string Init(string method, Dictionary<string, object> dataDict)
        {
            //ParameterVerifier verifier = new ParameterVerifier
            //{
            //    SignAnd = $"{DateTime.Now.ToString("yyyyMMdd")}{ParkFeeEncryptKey}"
            //};
            //string sign = verifier.GetSign1(dataDict);

            StringBuilder sb = new StringBuilder();
            foreach (var item in dataDict)
            {
                sb.Append(item.Value);
            }
            sb.Append($"{DateTime.Now.ToString("yyyyMMdd")}{ParkFeeEncryptKey}");
            var sign = EncryptHelper.StrToMd5All(sb.ToString());

            dataDict.Add("appId", MerchantId);
            dataDict.Add("key", sign);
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
                var dataDict = new Dictionary<string, object>();
                dataDict.Add("parkId", parkId);
                dataDict.Add("plateNo", plateNo);
                var pars = Init("", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { pars }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        var arrayJA = (JArray)contentJO["data"];
                        if (arrayJA != null && arrayJA.Count > 0)
                        {
                            var dataJO = arrayJA[0];
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJO["orderNo"],//停车场交易号      
                                EntryTime = DateTime.Parse((string)dataJO["entryTime"]),
                                ParkingMinutes = ((int)dataJO["elapsedTime"]),    // 停车时长（分钟）
                                ParkingTotalFee = ((double)dataJO["payable"]), // 单位(分)                          
                                ParkingFee = ((double)dataJO["payable"]), // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                                         //PaidAmount = ((double)contentJO["paidAmount"]).ConvertUnit(), // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = "车辆未入场";
                        }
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

                string payType = "1";//现金
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "5";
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
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "4";
                        break;
                }
                //对象处理
                var deduction = new List<object>();
                if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                {
                    foreach (var item in order.DeductionDetails)
                    {
                        var type = 2;
                        if (item.OrderRecord == "1")
                            type = 2;
                        else if (item.OrderRecord == "2")
                            type = 2;
                        else if (item.OrderRecord == "3")
                            type = 1;
                        else if (item.OrderRecord == "4")
                            type = 0;
                        else if (item.OrderRecord == "5")
                            type = 2;
                        var model = new
                        {
                            type = type,
                            money = (int)item.Amount,
                            time = (int)item.Minutes * 60,//秒
                            code = item.Identify
                        };
                        deduction.Add(model);
                    }
                }

                var dataDict = new Dictionary<string, object>();
                dataDict.Add("orderNo", order.FeeID);
                dataDict.Add("amount", (int)order.OrderPrice);
                dataDict.Add("payType", 4);//4：微信平台
                dataDict.Add("payMethod", int.Parse(payType));//4：微信平台
                dataDict.Add("freeMoney", (int)order.FreeAmount);
                dataDict.Add("freeTime", (int)order.FreeMinutes * 60);
                if (order.FreeAmount > 0 || order.FreeMinutes > 0)
                    dataDict.Add("freeDetail", Newtonsoft.Json.JsonConvert.SerializeObject(deduction));
                var pars = Init("", dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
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

    }
}
