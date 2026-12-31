using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class OPlusParkService : BaseParkService
    {
        #region 构造函数

        /// <summary>
        /// 11958   卓悦汇 11960   卓越intown
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        /// <param name="pid"></param>
        public OPlusParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private string Init(SortedDictionary<string, object> dataDict)
        {
            var config = IsProduct ? Config.ProConfig : Config.PreConfig;
            dataDict.Add("appId", config.MerchantId);
            dataDict.Add("nonceStr", Guid.NewGuid().ToString().Replace("-", "").ToUpper());
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                //字段定义未传递时，不涉及加密,字段值为空字符串需要加密
                if (dataDict[key] != null)
                {
                    if (key == "freeAmount"&& dataDict[key].ToString().IndexOf(".")==-1)
                    {

                        builder.AppendFormat("{0}={1}&", key, dataDict[key]+".0");
                    }
                    else
                    {
                        builder.AppendFormat("{0}={1}&", key, dataDict[key]);
                    }
                }
            }
            var arrString = builder.ToString().TrimEnd('&');
            arrString += "&key=" + config.ParkFeeEncryptKey;
            var sign = EncryptHelper.StrToMd5All(arrString).ToUpper();
            dataDict.Add("sign", sign);
            var json = JsonConvert.SerializeObject(dataDict);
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
                //只支持金额优惠或时长优惠一种
                if (freeAmount > 0)
                {
                    freeMinutes = 0;
                }
                var dataDict = new SortedDictionary<string, object>
                {
                    { "parkId", parkId},
                    { "plateNo", plateNo },
                    { "freeMinutes", freeMinutes},
                    { "freeAmount",freeAmount/100 }
                };
                var bodyjson = Init(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    bodyjson
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJo = JObject.Parse(result.Data.Response);
                    if (contentJo["result_code"].ToString().ToUpper() == "SUCCESS")
                    {
                        var dataJo = contentJo["data"];
                        var parkingFeeInfo = new ParkingFeeInfo
                        {
                            FeeId = (string)dataJo["orderID"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJo["startDate"]),
                            ParkingMinutes = (int)(DateTime.Parse((string)dataJo["endDate"]) - DateTime.Parse((string)dataJo["startDate"])).TotalMinutes,
                            ParkingTotalFee = (double)dataJo["receivableMoney"] *100,//实付金额                      
                            ParkingFee = (double)dataJo["receivableMoney"] *100,//实付金额
                            FreeAmount = (double)dataJo["discountMoney"] * 100,                         
                            PaidAmount = 0,
                            FeeAttachID=JsonConvert.SerializeObject(new {
                                endDate= (string)dataJo["endDate"],
                                startDate=(string)dataJo["startDate"]
                            })
                            
                        };
                        res.Data = parkingFeeInfo;
                    }
                    else
                    {
                        err = (string)contentJo["err_code_des"];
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
                var header= new Regex(@"(?<=<pro>)(.*?)(?=</pro>)", RegexOptions.IgnoreCase).Matches(methodconfig.Headers)[0];
                
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0) 
                    {
                        JObject getParkFeeReturn = JObject.Parse(order.FeeAttachID);
                        var dataDict = new SortedDictionary<string, object>
                        {
                            {"orderId", order.FeeID},
                            {"parkingId", order.ThirdParkCode},
                             {"openId", order.OpenId??Guid.NewGuid().ToString().Replace("-","")},
                            { "businessOrderId",order.OrderTradeNo},
                            { "comeFrom","3"},
                            { "plate",order.PlateNo},
                            { "fee",(order.OrderPrice/100).ToString("f2")},
                            { "payStatus","1"},
                            {"discountMoney",(order.FreeAmount/100).ToString("f2")},
                            { "settleAccount",header.Value.Split(':')[1]},
                            {"payId", order.PaymentPlatformTradeNo??""},
                            {"startDate",(string)getParkFeeReturn["startDate"]},
                            {"endDate", (string)getParkFeeReturn["endDate"]},
                            {"payDate", order.PayTime?.ToString("yyyy-MM-dd HH:mm:ss")??DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}
                        };
                        var postjoin = Init(dataDict);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            postjoin
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"result_code\":\"SUCCESS\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if (contentJO["result_code"].ToString() == "SUCCESS")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["err_code_des"];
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
