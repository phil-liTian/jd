using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 供应商：惠达
    /// 蓝色港湾(11613)
    /// </summary>
    public class HuiDaParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HuiDaParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public MethodConfig MethodConfig { get; private set; }

        #region 加密

        private async Task InitHeader(string method)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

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
                await InitHeader("GetParkingPaymentInfo");
                // 如果是barcode，需要特殊处理，含有匝道号
                string plateNow = plateNo;
                if (string.IsNullOrWhiteSpace(plateNow))
                {
                    plateNow = barcode;
                    if (barcode.IndexOf('_') > -1)
                    {
                        plateNow = barcode.Split('_')[0];
                    }
                }
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   parkId,
                   plateNow
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers)); 

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["code"] == "ok" && (bool)contentJO["success"])
                    {
                        var dataJO = contentJO["data"];
                        if (dataJO == null)
                        {
                            err = "未查询到相关费用信息";
                        }
                        else
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJO["park_order_no"],//停车场交易号                          
                                EntryTime = DateTime.Parse((string)dataJO["in_time"]),
                                ParkingMinutes = (int)dataJO["duration"],    // 停车时长（分钟）
                                ParkingTotalFee = (double)dataJO["total_money"] * 100.0, // 单位(分)                          
                                ParkingFee = (double)dataJO["should_pay_money"] * 100.0, // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                FeeAttachID = (string)dataJO["park_order_id"],
                                PaidAmount = (double)dataJO["payed_money"] * 100.0

                            };
                        }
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
                await InitHeader("PayParkingFee");
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string pay_method = "0"; //1-微信 2-支付宝
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliMinPay:
                        pay_method = "2";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxPointNoSec:
                    case Park.Enum.PayType.WxMin:
                        pay_method = "1";
                        break;
                }

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        string gateway_id = string.Empty;
                        var plateNow = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
                        if (plateNow.IndexOf("_") > -1)
                        {
                            var plateNowArr = plateNow.Split('_');
                            gateway_id = plateNowArr[1];
                            plateNow = plateNowArr[0];
                        }
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           order.ThirdParkCode,
                           gateway_id,
                           plateNow,
                           order.OrderTradeNo,
                           order.FeeID,
                           order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                           order.ParkingFee.ConvertUnit('/').ToString(),
                           order.OrderPrice.ConvertUnit('/').ToString(),
                           ((double)order.TotalDiscount).ConvertUnit('/').ToString(),
                           pay_method
                        }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers));
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"ok\",\"message\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((string)contentJO["code"] == "ok" && (bool)contentJO["success"])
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
