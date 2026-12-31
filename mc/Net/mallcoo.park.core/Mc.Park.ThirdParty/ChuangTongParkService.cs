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
using static Mc.Park.ThirdParty.Util.EncryptHelper;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 供应商：创通云
    /// 金光华12326
    /// </summary>
    public class ChuangTongParkService : CommonParkServiceV3
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ChuangTongParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 加密
        private string GetSign(string data)
        {
            var keyStr = ParkFeeEncryptKey.Split(',');
            var str = data + "key=" + keyStr[0];
            return EncryptHelper.EncryptionRSA(str,keyStr[1]);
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
                var data = new
                {
                    version="1.0",
                    merchantId = MerchantId,
                    parkCode = parkId,
                    payScene=0,
                    carNumber=plateNo,
                    id=Guid.NewGuid().ToString(),
                    parkID=Token,
                    queryOrderID= Guid.NewGuid().ToString().Replace("-","")

                };
                var obj = new
                {
                    data = data,
                    sign = GetSign(JsonConvert.SerializeObject(data))
                };
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   JsonConvert.SerializeObject(obj)
                }, 1, IsProduct, pid: PID); 

                if (result.Code == 1)
                {
                    var rst = JObject.Parse(result.Data.Response);
                    var  contentJO = (JObject)rst["data"];
                    if ((string)contentJO["retCode"] == "200")
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["tradeOrderId"],                    
                            EntryTime = DateTime.Parse((string)contentJO["inTime"]),
                            ParkingMinutes = (int)(DateTime.Now- DateTime.Parse((string)contentJO["inTime"])).TotalMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["total"] * 100.0, // 单位(分)                          
                            ParkingFee = (double)contentJO["price"] * 100.0, // 单位(分)
                            FreeAmount = freeAmount, 
                            FeeAttachID = (string)contentJO["id"]

                        };
                    }
                    else
                    {
                        err = (string)contentJO["retMsg"];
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
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {

                        int payType = 1;//4其他支付方式
                        switch (order.PayType)
                        {
                            case Park.Enum.PayType.AliAppPay:
                            case Park.Enum.PayType.AliWapPay:
                            case Park.Enum.PayType.AliPay:
                            case Park.Enum.PayType.AliPayWap:
                            case Park.Enum.PayType.AliJsPay:
                            case Park.Enum.PayType.AliNoSec:
                                payType = 2;
                                break;
      
                            case Park.Enum.PayType.WeixinPay:
                            case Park.Enum.PayType.MpPay:
                            case Park.Enum.PayType.WftWx:
                            case Park.Enum.PayType.UmsWxPay:
                            case Park.Enum.PayType.WxNoSec:
                            case Park.Enum.PayType.WxMin:
                                payType = 1;
                                break;
                        }
                        var data = new
                        {
                            paytype=payType,
                            version = "1.0",
                            merchantId = MerchantId,
                            payChannel = 2,
                            payScene = 0,
                            carNumber = order.PlateNo,
                            feeMoney=0,
                            arriveMoney=order.PaidAmount,
                            payTime = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            id = order.FeeAttachID,
                            parkID = Token,
                            parkCode=order.ThirdParkCode,
                            queryOrderID = order.FeeID

                        };
                        var obj = new
                        {
                            data = data,
                            sign = GetSign(JsonConvert.SerializeObject(data))
                        };
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           JsonConvert.SerializeObject(obj)
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"retCode\":\"200\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        var rst = JObject.Parse(result.Data.Response);
                        var contentJO = (JObject)rst["data"];
                        if ((string)contentJO["retCode"] == "200")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["retMsg"];
                        }
                    }
                    else
                    {
                        err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                    }

                    //只有获取数据出错时延迟
                    if (!res.Data)
                    {
                        await Task.Delay(retryInterval* 1000);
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
