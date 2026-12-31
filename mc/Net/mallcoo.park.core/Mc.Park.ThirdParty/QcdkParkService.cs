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
    /// 【11083】【勤诚达K十广场】【对接达实物联车场主动缴费】
    /// </summary>
    public class QcdkParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public QcdkParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct,pid)
        {

        }
        #endregion

        private void Init(string method, Dictionary<string, string> dataDict)
        {
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = $"&key={ParkFeeEncryptKey}"
            };
            string sign = verifier.GetSign1(dataDict);
            dataDict.Add("sign", sign);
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
                dataDict.Add("freeMinutes", freeMinutes.ToString());
                dataDict.Add("freeAmount", ((decimal)freeAmount / 100.0m).ToString());
                Init("GetParkingPaymentInfo", dataDict);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo",
                    new List<string>() { JsonConvert.SerializeObject(dataDict) }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    var contentJT = contentJO["data"];
                    if (contentJT != null && contentJT.ToString() != "")//第三方接口成功时 code!=0,跟文档有出入，对方让判断data是否为空
                    {
                        var dataJO = JObject.Parse(contentJT.ToString());
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["orderNo"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJO["entryTime"]),
                            ParkingMinutes = (int)(dataJO["parkingMinutes"]),// 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["totalAmount"]) * 100.0, // 单位(分)                          
                            ParkingFee = (((double)dataJO["amount"]) + ((double)dataJO["benefitAmount"])) * 100.0, // 单位(分)
                            FreeAmount = ((double)dataJO["benefitAmount"]) * 100.0, // 优惠总金额
                            PaidAmount = ((double)contentJT["paidAmount"]) * 100.0, // 已经支付过的金额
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

            try
            {
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string pt = "1";//1：现金,2:微信,3:支付宝
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliJsPay:
                        pt = "3";
                        break;
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                    case Park.Enum.PayType.UnionPayAllWay:
                        pt = "0";
                        break;
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.WxMin:
                        pt = "2";
                        break;
                }
                if (order.OrderPrice == 0)
                {
                    pt = "0";
                }
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("orderNo", order.FeeID);
                dataDict.Add("paidTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                dataDict.Add("payType", pt);
                dataDict.Add("receivedAmount", (order.OrderPrice / 100.0).ToString());
                dataDict.Add("thirdPayOrderNo", order.OrderTradeNo);
                dataDict.Add("payChannel", "9");
                Init("PayParkingFee", dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            JsonConvert.SerializeObject(dataDict)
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
                        //var contentJT = contentJO["data"];
                        if ((int)contentJO["code"] == 0)//第三方接口未返回data，所以只能判断code
                        {
                            res.Data = true;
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

