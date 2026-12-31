using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 中科平台车场
    /// https://zkhjht.justh5.com/wx/openapi/getOrderCost
    /// </summary>
    public class ZhongKeParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ZhongKeParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();

        public MethodConfig MethodConfig { get; private set; }

        #region 初始化配置信息
        private async Task<string> Init(string method, string data)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            
            string WorkSign = ParkFeeEncryptKey;

            string sign = string.Empty;
            string tempData = string.Format("{0}{1}", data, WorkSign);
            sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(tempData).ToLower();

            return sign;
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
                string method = "GetParkingPaymentInfo";
                List<string> list = new List<string>();
                string ts  = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();

                //ts = "1737357844381";

                string waitSign = $"{parkId}{plateNo}{ts}";

                string sign = await Init(method, waitSign);

                list = new List<string>
                {  
                    parkId,
                    plateNo,
                    ts,
                    sign,
                };
                //发送请求
                result = await HttpRequestUtil.SendRequest(MallID, method, list, 1, IsProduct, Config, MethodConfig, pid: PID, postData: waitSign);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        var resO = contentJO["data"];

                        DateTime enterTime = DateTime.Now;
                        int ParkingMinutes = 0;

                        try
                        {
                            var driveinTime = (string)resO["driveinTime"];
                            enterTime = TimeHelper.ConvertUnixTimeStampToDateTime(driveinTime, 10000);
                            ParkingMinutes = (int)(DateTime.Now - enterTime).TotalMinutes;
                        }
                        catch { }

                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)resO["orderSerial"],//停车场交易号      
                            EntryTime = enterTime,
                            ParkingMinutes = ParkingMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = (double)resO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)resO["receivableAmount"], // 单位(分)
                            PaidAmount = (double)resO["totalAmount"] - (double)resO["receivableAmount"],
                            FreeAmount = freeAmount, // 优惠总金额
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
                string sign = string.Empty;

                string method = "PayParkingFee";

                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == method);
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string payType = "0";//4其他支付方式
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Enum.PayType.AliMinPay:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxPointNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "3";
                        break;
                }
                 
                #region
                List<string> list = new List<string>();
                string ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();

                string waitSign = $"{order.ThirdParkCode}{order.PlateNo}{ts}";

                sign = await Init(method, waitSign);
                DateTime payTimeD = order.PayTime.HasValue ? order.PayTime.Value : DateTime.Now;
                string payTime = TimeHelper.ConvertDateTimeToUnixTimeStamp(payTimeD, 10000).ToString();
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        list = new List<string>
                        {
                            order.ThirdParkCode,
                            order.PlateNo,
                            ts,
                            order.FeeID,
                            order.OrderPrice.ToString(),
                            order.TotalDiscount.ToString(),
                            payType,
                            payTime,
                            sign
                        };
                        //发送请求
                        result = await HttpRequestUtil.SendRequest(MallID, method, list, 1, IsProduct, Config, MethodConfig, pid: PID, postData: waitSign);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0\",\"message\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["code"] == 0)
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
                #endregion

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