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
    /// 【11555】【嘉乐城购物中心】 智慧停车云 优惠自算
    /// </summary>
    public class JlcgwzxParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public JlcgwzxParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private void Init1(string method, Dictionary<string, string> dataDict)
        {
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = $"&key={ParkFeeEncryptKey}"
            };
            string sign = verifier.GetSign1(dataDict);
            dataDict.Add("sign", sign);
        }
        private string Init(object jsonParams)
        {
            var jsonData = JsonConvert.SerializeObject(jsonParams);
            var jObjectData = JObject.Parse(jsonData);
            var jsonPost = JsonConvert.SerializeObject(jObjectData["data"]);
            var jsonValue = $"{jsonPost}key={ParkFeeEncryptKey}";
            string sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(jsonValue);

            jObjectData["sign"] = sign;
            return JsonConvert.SerializeObject(jObjectData);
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
                var jsonParams = new
                {
                    data = new
                    {
                        comid = parkId,
                        union_id = MerchantId,
                        car_number = plateNo,
                    }
                };
                //var dataDict = new Dictionary<string, string>();
                //dataDict.Add("comid", parkId);
                //dataDict.Add("union_id", MerchantId);
                //dataDict.Add("car_number", plateNo);
                var jsonPost = Init(jsonParams);
                //var jsonParams = JsonConvert.SerializeObject(jsonParams);
                var base64Params = Convert.ToBase64String(Encoding.UTF8.GetBytes(jsonPost));

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo",
                    new List<string>() { base64Params }, 1, IsProduct, pid: PID, postData: jsonPost);

                if (result.Code == 1)
                {
                    //解密返回值 
                    var response = Encoding.UTF8.GetString(Convert.FromBase64String(result.Data.Response));
                    JObject contentJO = JObject.Parse(response);
                    var dataJO = contentJO["data"];
                    if ((int)dataJO["state"] == 1)
                    {
                        if (dataJO["prepay"] != null && (int)dataJO["prepay"] - (int)dataJO["money"] == 0)
                        {
                            err = "已预付过，请尽快离场";
                        }
                        else
                        {
                            var parkingFeeInfo = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJO["order_id"],//停车场交易号      
                                EntryTime = DateTime.Parse(DateTime.Now.Year + "-" + (string)dataJO["start_time"]),
                                //ParkingMinutes = (int)(dataJO["parkingMinutes"]),// 停车时长（分钟）
                                ParkingTotalFee = ((double)dataJO["money"]) * 100.0, // 单位(分)    因为total返回0                      
                                ParkingFee = ((double)dataJO["money"]) * 100.0, // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                                         // PaidAmount = ((double)dataJO["prepay"]) * 100.0, // 已经支付过的金额
                            };
                            parkingFeeInfo.ParkingMinutes = (int)(DateTime.Now - parkingFeeInfo.EntryTime).TotalMinutes;
                            res.Data = parkingFeeInfo;
                        }
                    }
                    else
                    {
                        err = (string)dataJO["errmsg"];
                        if (string.IsNullOrWhiteSpace(err) && !string.IsNullOrWhiteSpace(Token))
                        {
                            err = (string)dataJO["message"];
                        }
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

                string pt = "0";//1：现金,2:微信,3:支付宝
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliJsPay:
                        pt = "2";
                        break;
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                    case Park.Enum.PayType.UnionPayAllWay:
                        pt = "3";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        pt = "1";
                        break;
                }
                if (order.OrderPrice == 0)
                {
                    pt = "0";
                }

                var jsonParams = new
                {
                    data = new
                    {
                        comid = order.ThirdParkCode,
                        union_id = MerchantId,
                        car_number = order.PlateNo,
                        order_id = order.FeeID,
                        trade_no = order.OrderNo,
                        pay_time = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000000),
                        payable = (order.ParkingFee / 100.0).ToString(),
                        act_total = (order.OrderPrice / 100.0).ToString(),
                        reduce_amount = (order.FreeAmount / 100.0).ToString(),
                        pay_type = pt,
                    }
                };
                var jsonPost = Init(jsonParams);
                var base64Params = Convert.ToBase64String(Encoding.UTF8.GetBytes(jsonPost));

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            base64Params
                        }, 1, IsProduct, pid: PID, postData: jsonPost);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        //解密返回值 
                        var response = Encoding.UTF8.GetString(Convert.FromBase64String(result.Data.Response));
                        JObject contentJO = JObject.Parse(response);
                        var dataJO = contentJO["data"];
                        if ((int)dataJO["state"] == 1)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)dataJO["errmsg"];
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


